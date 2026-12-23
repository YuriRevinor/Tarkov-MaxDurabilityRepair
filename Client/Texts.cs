using System.Globalization;
using EFT;

namespace MaxDurabilityRepair;

/// <summary>界面文字。游戏语言为中文时显示中文，其他语言显示英文。</summary>
internal static class Texts
{
    /// <summary>服务端返回的英文错误及其中文译文。键须与服务端 RepairErrors 一致。</summary>
    private static readonly Dictionary<string, string> ChineseErrors = new()
    {
        ["Item to repair was not found"] = "未找到要修复的物品",
        ["This item has not lost any maximum durability"] = "该物品的耐久上限没有损失",
        ["The price has changed, please reopen the context menu"] = "价格已变化，请重新打开右键菜单",
    };

    private static bool IsChinese => LocalizationManager.Instance?.Culture == "ch";

    public static string Title => IsChinese ? "修复耐久上限" : "Repair max durability";

    public static string Price(int price) => price.ToString("N0", CultureInfo.InvariantCulture) + " ₽";

    public static string Confirm(RepairQuote quote) => IsChinese
        ? $"恢复 {Points(quote)} 点耐久上限，花费 {Price(quote.Price)}。\n当前耐久不变。"
        : $"Restore {Points(quote)} max durability for {Price(quote.Price)}.\nCurrent durability will not change.";

    public static string Succeeded(RepairQuote quote) => IsChinese
        ? $"已恢复 {Points(quote)} 点耐久上限"
        : $"Restored {Points(quote)} max durability";

    public static string Failed(string? error) => IsChinese
        ? $"修复耐久上限失败：{Translate(error)}"
        : $"Failed to repair max durability: {error}";

    private static string Points(RepairQuote quote) => quote.Loss.ToString("0.#", CultureInfo.InvariantCulture);

    private static string? Translate(string? error)
    {
        foreach (var (english, chinese) in ChineseErrors)
        {
            error = error?.Replace(english, chinese);
        }

        return error;
    }
}
