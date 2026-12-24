using System.Reflection;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.Helpers.Profile;
using SPTarkov.Server.Core.Helpers.Server;
using SPTarkov.Server.Core.Helpers.Traders;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Eft.ItemEvent;
using SPTarkov.Server.Core.Models.Eft.Repair;
using SPTarkov.Server.Core.Models.Enums;
using SPTarkov.Server.Core.Models.Spt.Config;
using SPTarkov.Server.Core.Models.Spt.Tables;
using SPTarkov.Server.Core.Routers;
using SPTarkov.Server.Core.Services.Commerce;
using SPTarkov.Server.Core.Utils;

namespace MaxDurabilityRepair.Server;

/// <summary>计算价格、扣除卢布，并把物品及其插槽内部件的耐久上限恢复到模板值，按配置修满当前耐久。</summary>
[Injectable(InjectionType.Singleton)]
public class MaxDurabilityService
{
    /// <summary>客户端以此作为维修商 ID，与原版商人维修区分。须与客户端一致。</summary>
    public const string RepairerId = "6d6178647572616265706169";

    /// <summary>小于此值的差异视为浮点误差，不收费也不修复。须与客户端一致。</summary>
    private const double MinLoss = 0.01;

    private static readonly MongoId Roubles = new("5449016a4bdc2d6f028b456f");

    /// <summary>当前耐久按 Prapor 的修理价格收费。</summary>
    private static readonly MongoId PriceTrader = new("54cb50c76803fa8b248b4571");

    private readonly ILogger<MaxDurabilityService> _logger;
    private readonly TemplateTable _templates;
    private readonly PaymentService _payment;
    private readonly EventOutputHolder _outputs;
    private readonly HttpResponseUtil _responses;
    private readonly TraderHelper _traders;
    private readonly ProfileHelper _profiles;
    private readonly RepairConfig _repairConfig;

    public MaxDurabilityService(
        ILogger<MaxDurabilityService> logger,
        ModHelper modHelper,
        TemplateTable templates,
        PaymentService payment,
        EventOutputHolder outputs,
        HttpResponseUtil responses,
        TraderHelper traders,
        ProfileHelper profiles,
        RepairConfig repairConfig)
    {
        _logger = logger;
        _templates = templates;
        _payment = payment;
        _outputs = outputs;
        _responses = responses;
        _traders = traders;
        _profiles = profiles;
        _repairConfig = repairConfig;

        var path = System.IO.Path.Combine(modHelper.GetAbsolutePathToModFolder(Assembly.GetExecutingAssembly()), "config.json");
        try
        {
            Pricing = RepairPricing.Load(path);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or JsonException or InvalidDataException)
        {
            Pricing = new RepairPricing();
            logger.LogError("MaxDurabilityRepair：config.json 无效，使用默认价格。{Reason}", e.Message);
        }
    }

    public RepairPricing Pricing { get; }

    public ClientPricing GetClientPricing(MongoId sessionId) => new(
        Pricing.PriceMultiplier,
        Pricing.FallbackRepairCost,
        Pricing.RepairDurability,
        Pricing.RepairDurability ? GetDurabilityRate(_profiles.GetPmcProfile(sessionId)!) : 0,
        Pricing.Free);

    public ItemEventRouterResponse Repair(MongoId sessionId, TraderRepairActionDataRequest request, PmcData pmcData)
    {
        var output = _outputs.GetOutput(sessionId);
        foreach (var target in request.RepairItems ?? [])
        {
            if (!RepairOne(sessionId, target, pmcData, output))
            {
                break;
            }
        }

        return output;
    }

    private bool RepairOne(MongoId sessionId, RepairItem target, PmcData pmcData, ItemEventRouterResponse output)
    {
        var inventory = pmcData.Inventory?.Items;
        var root = inventory?.FirstOrDefault(item => item.Id == target.Id);
        if (inventory is null || root is null)
        {
            return Fail(output, RepairErrors.ItemNotFound);
        }

        var parts = WithSlottedParts(root, inventory).Where(item => item.Upd?.Repairable is not null).ToList();
        var worn = parts.Where(item => GetLoss(item) >= MinLoss).ToList();
        var damaged = Pricing.RepairDurability ? parts.Where(item => GetDamage(item) >= MinLoss).ToList() : [];
        if (worn.Count == 0 && damaged.Count == 0)
        {
            return Fail(output, RepairErrors.NothingToRepair);
        }

        // Count 是客户端向玩家展示的价格。实际价格更高时拒绝，避免多扣。
        var price = Pricing.Free
            ? 0
            : Math.Round(
                worn.Sum(item => GetLoss(item) * GetBaseCost(item)) * Pricing.PriceMultiplier
                + damaged.Sum(item => GetDamage(item) * GetBaseCost(item)) * GetDurabilityRate(pmcData));
        if (target.Count is not { } shown || price > shown * 1.001 + 2)
        {
            return Fail(output, RepairErrors.PriceChanged);
        }

        if (price > 0)
        {
            var warnings = output.Warnings?.Count ?? 0;
            _payment.AddPaymentToOutput(pmcData, Roubles, price, sessionId, output, new HashSet<MongoId>());
            if ((output.Warnings?.Count ?? 0) > warnings)
            {
                return false;
            }
        }

        var changed = output.ProfileChanges[sessionId].Items!.ChangedItems!;
        foreach (var item in worn)
        {
            item.Upd!.Repairable!.MaxDurability = GetTemplateMax(item);
        }

        foreach (var item in damaged)
        {
            item.Upd!.Repairable!.Durability = GetTemplateMax(item);

            // 与原版修理一致，同时清除面罩上的弹痕
            if (item.Upd.FaceShield is { Hits: > 0 } shield)
            {
                shield.Hits = 0;
            }
        }

        changed.AddRange(worn.Union(damaged));

        _logger.LogInformation("MaxDurabilityRepair：已修复 {ItemId}，恢复上限 {Worn} 件，修复耐久 {Damaged} 件，花费 {Price} 卢布", root.Id, worn.Count, damaged.Count, price);
        return true;
    }

    private bool Fail(ItemEventRouterResponse output, string message)
    {
        _logger.LogWarning("MaxDurabilityRepair：{Message}", message);
        _responses.AppendErrorToOutput(output, message, BackendErrorCodes.UnknownTradingError);
        return false;
    }

    /// <summary>物品自身与装在插槽中的部件，例如插板。不含放在胸挂或背包格子里的物品。</summary>
    private IEnumerable<Item> WithSlottedParts(Item root, List<Item> inventory)
    {
        var children = inventory.Where(item => item.ParentId is not null).ToLookup(item => item.ParentId!);
        var visited = new HashSet<MongoId>();
        var pending = new Stack<Item>([root]);
        while (pending.TryPop(out var item))
        {
            if (!visited.Add(item.Id))
            {
                continue;
            }

            yield return item;

            var slots = GetProperties(item)?.Slots?.Select(slot => slot.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
            if (slots is null)
            {
                continue;
            }

            foreach (var child in children[item.Id.ToString()])
            {
                if (slots.Contains(child.SlotId))
                {
                    pending.Push(child);
                }
            }
        }
    }

    private double GetLoss(Item item) =>
        item.Upd?.Repairable?.MaxDurability is { } current ? GetTemplateMax(item) - current : 0;

    /// <summary>当前耐久与出厂上限的差距，恢复上限后需要修复的点数。</summary>
    private double GetDamage(Item item) =>
        item.Upd?.Repairable?.Durability is { } current ? GetTemplateMax(item) - current : 0;

    /// <summary>与原版 RepairService.RepairItemByTrader 的计价一致。</summary>
    private double GetDurabilityRate(PmcData pmcData) =>
        (1 + Math.Max(0, _traders.GetLoyaltyLevel(PriceTrader, pmcData).RepairPriceCoefficient) / 100) * _repairConfig.PriceMultiplier;

    private double GetTemplateMax(Item item) => GetProperties(item)?.MaxDurability ?? 0;

    private double GetBaseCost(Item item)
    {
        var cost = GetProperties(item)?.RepairCost ?? 0;
        return cost > 0 ? cost : Pricing.FallbackRepairCost;
    }

    private TemplateItemProperties? GetProperties(Item item) =>
        _templates.Items.TryGetValue(item.Template, out var template) ? template.Properties : null;
}
