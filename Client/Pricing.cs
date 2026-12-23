using System.Text.Json;
using SPTushonka.Common.Http;

namespace MaxDurabilityRepair;

/// <summary>服务端的定价参数。</summary>
internal sealed record Pricing(
    double PriceMultiplier,
    double FallbackRepairCost,
    bool RepairDurability,
    double DurabilityRate,
    bool Free)
{
    private static readonly TimeSpan RetryDelay = TimeSpan.FromSeconds(30);

    private static Pricing? _current;
    private static DateTime _nextAttempt;

    /// <summary>首次使用时从本机服务端读取。未安装服务端 mod 时返回 null，不提供修复选项。</summary>
    public static Pricing? Current
    {
        get
        {
            if (_current is not null || DateTime.UtcNow < _nextAttempt)
            {
                return _current;
            }

            try
            {
                _current = JsonSerializer.Deserialize<Pricing>(RequestHandler.GetJson("/maxdurabilityrepair/pricing"));
            }
            catch (Exception e)
            {
                _nextAttempt = DateTime.UtcNow + RetryDelay;
                Plugin.Logger.LogError($"读取价格失败，请确认已安装服务端 mod：{e.Message}");
            }

            return _current;
        }
    }

    /// <summary>计价方式须与服务端 MaxDurabilityService 一致。</summary>
    public double Price(int repairCost, double loss, double damage) =>
        Free ? 0 : (repairCost > 0 ? repairCost : FallbackRepairCost) * (loss * PriceMultiplier + damage * DurabilityRate);
}
