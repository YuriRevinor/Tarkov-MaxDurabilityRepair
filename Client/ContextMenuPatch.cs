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
    private static void BeforeShow()
    {
        _showingMenu = true;
        MenuButton.Reset();
    }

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
        var caption = Texts.Title(quote);
        if (quote.Price > 0)
        {
            var price = $"({Texts.Price(quote.Price)})";
            caption += affordable ? $" {price}" : $" <color=#FF0000>{price}</color>";
        }

        menu.AddDynamicInteraction(MenuButton.Id, caption, (Action)(() => OnClick(ui, item, quote)), MenuButton.Icon, null, null);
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

    private static void OnClick(ItemUiContext ui, Item item, RepairQuote quote)
    {
        if (!Plugin.ShowConfirmation.Value)
        {
            Repair(ui, item, quote);
            return;
        }

        ui.ShowMessageWindow(
            Texts.Confirm(quote),
            (Action)(() => Repair(ui, item, quote)),
            (Action)(() => { }),
            Texts.Title(quote),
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
                NotificationManager.DisplayMessageNotification(Texts.Succeeded(quote));
            }
            else
            {
                NotificationManager.DisplayWarningNotification(Texts.Failed(result.Error));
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
