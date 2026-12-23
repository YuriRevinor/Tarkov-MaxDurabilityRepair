using System.Text.Json;

namespace MaxDurabilityRepair.Server;

/// <summary>定价参数，同时通过路由提供给客户端，用于显示价格。</summary>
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
