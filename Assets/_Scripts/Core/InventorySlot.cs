using System;
using UnityEngine;

[Serializable]
public class InventorySlot
{
    public ItemData item;
    [Min(0)] public int amount;

    public InventorySlot(ItemData item, int amount)
    {
        this.item = item;
        this.amount = Mathf.Max(0, amount);
    }

    public bool IsEmpty => item == null || amount <= 0;
    public bool IsFull => item != null && amount >= item.MaxStack;
    public int RemainingSpace => item == null ? 0 : Mathf.Max(0, item.MaxStack - amount);

    public bool CanStack(ItemData candidate)
    {
        return item != null && item == candidate && amount < item.MaxStack;
    }

    public int Add(int requestedAmount)
    {
        if (requestedAmount <= 0 || item == null)
        {
            return 0;
        }

        int added = Mathf.Min(requestedAmount, RemainingSpace);
        amount += added;
        return added;
    }

    public int Remove(int requestedAmount)
    {
        if (requestedAmount <= 0)
        {
            return 0;
        }

        int removed = Mathf.Min(requestedAmount, amount);
        amount -= removed;
        return removed;
    }
}
