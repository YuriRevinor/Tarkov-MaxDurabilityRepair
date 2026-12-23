using Comfort.Common;
using EFT;
using EFT.Communications;
using EFT.InventoryLogic;
using EFT.Repairing;
using EFT.UI;
using HarmonyLib;
using TMPro;

namespace MaxDurabilityRepair;

/// <summary>
/// 在右键菜单中加入修复选项。
/// 检视窗口等处也会调用 GetItemContextInteractions，因此只处理 ShowContextMenu 期间的调用。
/// </summary>
[HarmonyPatch]
internal static class ContextMenuPatch
{
    /// <summary>服务端据此区分原版商人维修。须与服务端一致。</summary>
    private const string RepairerId = "6d6178647572616265706169";

    private static bool _showingMenu;
    private static bool _repairing;

    [HarmonyPatch(typeof(ItemUiContext), nameof(ItemUiContext.ShowContextMenu))]
    [HarmonyPrefix]
    private static void BeforeShow() => _showingMenu = true;

    [HarmonyPatch(typeof(ItemUiContext), nameof(ItemUiContext.ShowContextMenu))]
    [HarmonyFinalizer]
    private static void AfterShow() => _showingMenu = false;

    [HarmonyPatch(typeof(ItemUiContext), nameof(ItemUiContext.GetItemContextInteractions))]
    [HarmonyPostfix]
    private static void AddRepair(ItemUiContext __instance, ItemContext itemContext, ContextInteractions<EItemInfoButton> __result)
    {
        if (!_showingMenu)
        {
            return;
        }

        try
        {
            TryAddRepair(__instance, itemContext?.Item, __result);
        }
        catch (Exception e)
        {
            Plugin.Logger.LogError($"添加修复选项失败：{e}");
        }
    }

    private static void TryAddRepair(ItemUiContext ui, Item? item, ContextInteractions<EItemInfoButton>? menu)
    {
        if (item is null
            || menu?.TryCast<BaseItemContextInteractions>() is not { } itemMenu
            || (menu.TryCast<BaseInventoryItemContextInteractions>() is null
                && menu.TryCast<TradingPlayerContextInteractions>() is null))
        {
            return;
        }

        // Gameplay 表示正在战局中，与原版“维修”选项的判断一致
        var switcher = itemMenu._contextInteractionsSwitcher;
        if (switcher is null || switcher.Gameplay || !switcher.IsOwnedByPlayer || !switcher.Examined)
        {
            return;
        }

        if (Pricing.Current is not { } pricing || RepairQuote.Create(item, pricing) is not { } quote)
        {
            return;
        }

        var affordable = GetRoubles(ui) >= quote.Price;
        var priceColor = affordable ? "#ADB8BC" : "#FF0000";
        var caption = $"<b><color=#C6C4B2>修复耐久上限</color> <color={priceColor}>({quote.Price:N0} ₽)</color></b>";

        menu.AddDynamicInteraction("MaxDurabilityRepair", caption, (Action)(() => Confirm(ui, item, quote)), null, null, null);
        if (!affordable)
        {
            menu._dynamicInteractions[caption].State =
                new FailedResult(ERepairStatusWarning.NotEnoughMoney.ToString()).Cast<IResult>();
        }
    }

    private static int GetRoubles(ItemUiContext ui)
    {
        // 与服务端的扣款范围一致：仓库和身上所有层级的卢布
        var inventory = ui._inventoryController?.Inventory;
        return CountRoubles(inventory?.Stash) + CountRoubles(inventory?.Equipment);
    }

    private static int CountRoubles(CompoundItem? root) =>
        root is null ? 0 : InventoryExtension.GetMoneySums(root.GetAllItems())[ECurrencyType.RUB];

    private static void Confirm(ItemUiContext ui, Item item, RepairQuote quote)
    {
        ui.ShowMessageWindow(
            $"恢复 {quote.Loss:0.#} 点耐久上限，花费 {quote.Price:N0} ₽。\n当前耐久不变。",
            (Action)(() => Repair(ui, item, quote)),
            (Action)(() => { }),
            "修复耐久上限",
            0f,
            false,
            TextAlignmentOptions.Center);
    }

    private static async void Repair(ItemUiContext ui, Item item, RepairQuote quote)
    {
        if (_repairing)
        {
            return;
        }

        _repairing = true;
        try
        {
            var session = ui.Session.Cast<EFT.Trading.ITradingSession>();
            var result = await session.RepairItemsByTrader(RepairerId, new RepairItem(item.Id, quote.Price));
            if (result.Succeed)
            {
                item.RaiseRefreshEvent(true, true);
                Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.RepairComplete);
                NotificationManager.DisplayMessageNotification($"已恢复 {quote.Loss:0.#} 点耐久上限");
            }
            else
            {
                NotificationManager.DisplayWarningNotification($"修复耐久上限失败：{result.Error}");
            }
        }
        catch (Exception e)
        {
            Plugin.Logger.LogError($"修复耐久上限失败：{e}");
        }
        finally
        {
            _repairing = false;
        }
    }
}
