namespace MaxDurabilityRepair.Server;

/// <summary>返回给客户端的错误，由客户端按游戏语言翻译。修改时需要同步客户端 Texts。</summary>
internal static class RepairErrors
{
    public const string ItemNotFound = "Item to repair was not found";
    public const string NothingToRepair = "This item does not need to be repaired";
    public const string PriceChanged = "The price has changed, please reopen the context menu";
}
