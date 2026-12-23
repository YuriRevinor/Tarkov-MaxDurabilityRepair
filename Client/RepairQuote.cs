using EFT.InventoryLogic;

namespace MaxDurabilityRepair;

/// <summary>物品及其插槽内部件失去的耐久上限与修复价格。</summary>
internal sealed record RepairQuote(double Loss, int Price)
{
    /// <summary>小于此值的差异视为浮点误差。须与服务端一致。</summary>
    private const double MinLoss = 0.01;

    /// <summary>没有可修复的损失时返回 null。</summary>
    public static RepairQuote? Create(Item root, Pricing pricing)
    {
        double loss = 0;
        double price = 0;
        foreach (var item in WithSlottedParts(root))
        {
            var repairable = item.GetItemComponent<RepairableComponent>();
            if (repairable is null)
            {
                continue;
            }

            var itemLoss = (double)repairable._template.MaxDurability - repairable.MaxDurability;
            if (itemLoss >= MinLoss)
            {
                loss += itemLoss;
                price += itemLoss * pricing.UnitPrice(item.Template.RepairCost);
            }
        }

        return loss > 0 ? new RepairQuote(loss, (int)Math.Min(Math.Round(price), int.MaxValue)) : null;
    }

    /// <summary>只沿插槽查找，不含放在胸挂或背包格子里的物品。</summary>
    private static IEnumerable<Item> WithSlottedParts(Item root)
    {
        var pending = new Stack<Item>();
        pending.Push(root);
        while (pending.TryPop(out var item))
        {
            yield return item;

            var slots = item.TryCast<CompoundItem>()?.Slots;
            if (slots is null)
            {
                continue;
            }

            foreach (var slot in slots)
            {
                if (slot?.ContainedItem is { } child)
                {
                    pending.Push(child);
                }
            }
        }
    }
}
