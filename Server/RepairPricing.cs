using System.Text.Json;

namespace MaxDurabilityRepair.Server;

/// <summary>config.json 中的参数。</summary>
public record RepairPricing
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
    };

    public double PriceMultiplier { get; init; } = 5;

    public double FallbackRepairCost { get; init; } = 50;

    /// <summary>同时把当前耐久修满，上限没有损失时也可修复，另按原版商人修理定价收费。</summary>
    public bool RepairDurability { get; init; }

    /// <summary>免费修复，忽略其他定价参数。</summary>
    public bool Free { get; init; }

    /// <summary>读取并校验配置，文件缺失、格式错误或取值无效时抛出异常。</summary>
    public static RepairPricing Load(string path)
    {
        var pricing = JsonSerializer.Deserialize<RepairPricing>(File.ReadAllText(path), Options)
            ?? throw new InvalidDataException("配置内容为空");

        if (pricing.PriceMultiplier is < 0 or > 100000 || pricing.FallbackRepairCost is < 0 or > 1000000)
        {
            throw new InvalidDataException("PriceMultiplier 须在 0–100000 之间，FallbackRepairCost 须在 0–1000000 之间");
        }

        return pricing;
    }
}

/// <summary>提供给客户端用于显示价格的参数。DurabilityRate 为每点耐久相对基础维修费的倍率。</summary>
public record ClientPricing(
    double PriceMultiplier,
    double FallbackRepairCost,
    bool RepairDurability,
    double DurabilityRate,
    bool Free);
