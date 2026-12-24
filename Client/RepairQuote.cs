using EFT.InventoryLogic;

namespace MaxDurabilityRepair;

/// <summary>
/// 物品及其插槽内部件失去的耐久上限（Loss）、一并修复的当前耐久（Damage）与总价。
/// 未开启一并修复时，Damage 为 0。
/// </summary>
internal sealed record RepairQuote(double Loss, double Damage, int Price)
{
    /// <summary>小于此值的差异视为浮点误差。须与服务端一致。</summary>
    private const double MinLoss = 0.01;

    /// <summary>没有需要修复的内容时返回 null。</summary>
    public static RepairQuote? Create(Item root, Pricing pricing)
    {
        double loss = 0;
        double damage = 0;
        double price = 0;
        foreach (var item in WithSlottedParts(root))
        {
            var repairable = item.GetItemComponent<RepairableComponent>();
            if (repairable is null)
            {
                continue;
            }

            var max = (double)repairable._template.MaxDurability;
            var itemLoss = IgnoreError(max - repairable.MaxDurability);
            var itemDamage = pricing.RepairDurability ? IgnoreError(max - repairable.Durability) : 0;
            loss += itemLoss;
            damage += itemDamage;
            price += pricing.Price(item.Template.RepairCost, itemLoss, itemDamage);
        }

        return loss > 0 || damage > 0 ? new RepairQuote(loss, damage, (int)Math.Min(Math.Round(price), int.MaxValue)) : null;
    }

    private static double IgnoreError(double difference) => difference >= MinLoss ? difference : 0;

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
