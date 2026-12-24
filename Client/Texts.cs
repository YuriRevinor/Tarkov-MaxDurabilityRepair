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
        ["This item does not need to be repaired"] = "该物品无需修复",
        ["The price has changed, please reopen the context menu"] = "价格已变化，请重新打开右键菜单",
    };

    private static bool IsChinese => LocalizationManager.Instance?.Culture == "ch";

    public static string Title(RepairQuote quote) => (quote.Loss > 0, quote.Damage > 0) switch
    {
        (true, true) => IsChinese ? "修复耐久与上限" : "Repair durability and max",
        (false, true) => IsChinese ? "修复耐久" : "Repair durability",
        _ => IsChinese ? "修复耐久上限" : "Repair max durability",
    };

    public static string Price(int price) => price > 0
        ? price.ToString("N0", CultureInfo.InvariantCulture) + " ₽"
        : IsChinese ? "免费" : "Free";

    public static string Confirm(RepairQuote quote) => IsChinese
        ? $"{Summary(quote, "恢复", "修复")}，费用：{Price(quote.Price)}。"
            + (quote.Damage > 0 ? "" : "\n当前耐久不变。")
        : $"{Summary(quote, "Restore", "Repair")}. Cost: {Price(quote.Price)}."
            + (quote.Damage > 0 ? "" : "\nCurrent durability will not change.");

    public static string Succeeded(RepairQuote quote) => IsChinese
        ? Summary(quote, "已恢复", "已修复")
        : Summary(quote, "Restored", "Repaired");

    public static string Failed(string? error) => IsChinese
        ? $"修复失败：{Translate(error)}"
        : $"Repair failed: {error}";

    /// <summary>只列出实际修复的部分，上限与当前耐久都有时合并为一句。</summary>
    private static string Summary(RepairQuote quote, string restore, string repair)
    {
        var parts = new List<string>();
        if (quote.Loss > 0)
        {
            parts.Add(IsChinese ? $"{restore} {Points(quote.Loss)} 点耐久上限" : $"{restore} {Points(quote.Loss)} max durability");
        }

        if (quote.Damage > 0)
        {
            parts.Add(IsChinese ? $"{repair} {Points(quote.Damage)} 点耐久" : $"{repair} {Points(quote.Damage)} durability");
        }

        return string.Join(IsChinese ? "，" : ", ", parts);
    }

    private static string Points(double points) => points.ToString("0.#", CultureInfo.InvariantCulture);

    private static string? Translate(string? error)
    {
        foreach (var (english, chinese) in ChineseErrors)
        {
            error = error?.Replace(english, chinese);
        }

        return error;
    }
}
