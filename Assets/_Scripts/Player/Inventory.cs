using System;
using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    [SerializeField] private List<InventorySlot> slots = new List<InventorySlot>();

    public event Action<ItemData, int> OnItemAdded;
    public event Action OnInventoryChanged;

    public IReadOnlyList<InventorySlot> Slots => slots;

    public void Initialize()
    {
        if (slots == null)
        {
            slots = new List<InventorySlot>();
        }
    }

    public int CountItem(ItemData item)
    {
        if (item == null)
        {
            return 0;
        }

        int total = 0;
        for (int i = 0; i < slots.Count; i++)
        {
            InventorySlot slot = slots[i];
            if (slot != null && slot.item == item && slot.amount > 0)
            {
                total += slot.amount;
            }
        }

        return total;
    }

    public bool HasItem(ItemData item, int amount)
    {
        return item != null && amount > 0 && CountItem(item) >= amount;
    }

    public bool AddItem(ItemData item, int amount)
    {
        return AddItem(item, amount, true);
    }

    public bool AddItem(ItemData item, int amount, bool notifyQuest)
    {
        if (item == null || amount <= 0)
        {
            return false;
        }

        int remaining = amount;

        for (int i = 0; i < slots.Count; i++)
        {
            InventorySlot slot = slots[i];
            if (slot == null || !slot.CanStack(item))
            {
                continue;
            }

            remaining -= slot.Add(remaining);

            if (remaining <= 0)
            {
                RaiseChanged(item, amount, notifyQuest);
                return true;
            }
        }

        while (remaining > 0)
        {
            int added = Mathf.Min(remaining, item.MaxStack);
            slots.Add(new InventorySlot(item, added));
            remaining -= added;
        }

        RaiseChanged(item, amount, notifyQuest);
        return true;
    }

    public bool RemoveItem(ItemData item, int amount)
    {
        if (!HasItem(item, amount))
        {
            return false;
        }

        int remaining = amount;

        for (int i = slots.Count - 1; i >= 0 && remaining > 0; i--)
        {
            InventorySlot slot = slots[i];
            if (slot == null || slot.item != item)
            {
                continue;
            }

            remaining -= slot.Remove(remaining);

            if (slot.IsEmpty)
            {
                slots.RemoveAt(i);
            }
        }

        OnInventoryChanged?.Invoke();
        return true;
    }

    public void Clear()
    {
        if (slots.Count == 0)
        {
            return;
        }

        slots.Clear();
        OnInventoryChanged?.Invoke();
    }

    private void RaiseChanged(ItemData item, int amount, bool notifyQuest)
    {
        OnInventoryChanged?.Invoke();

        if (notifyQuest)
        {
            OnItemAdded?.Invoke(item, amount);
        }
    }
}
