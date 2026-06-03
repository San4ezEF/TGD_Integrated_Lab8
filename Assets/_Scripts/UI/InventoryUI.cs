using UnityEngine;
using UnityEngine.UI;

public class InventoryUI : MonoBehaviour
{
    [SerializeField] private Inventory inventory;
    [SerializeField] private GameObject slotPrefab;
    [SerializeField] private Transform slotContainer;

    private Inventory subscribedInventory;

    private void OnEnable()
    {
        ResolveInventory();
        SubscribeToInventory();
        RefreshUI();
    }

    private void OnDisable()
    {
        UnsubscribeFromInventory();
    }

    public void RefreshUI()
    {
        Transform parent = slotContainer != null ? slotContainer : transform;

        for (int i = parent.childCount - 1; i >= 0; i--)
        {
            Destroy(parent.GetChild(i).gameObject);
        }

        if (inventory == null || slotPrefab == null)
        {
            return;
        }

        for (int i = 0; i < inventory.Slots.Count; i++)
        {
            InventorySlot slot = inventory.Slots[i];
            if (slot == null || slot.IsEmpty)
            {
                continue;
            }

            GameObject slotObject = Instantiate(slotPrefab, parent);
            Text label = slotObject.GetComponentInChildren<Text>(true);
            if (label != null)
            {
                label.text = slot.item.DisplayName + " x" + slot.amount;
            }

            Transform iconTransform = slotObject.transform.Find("Icon");
            if (iconTransform != null && iconTransform.TryGetComponent(out Image iconImage))
            {
                iconImage.sprite = slot.item.icon;
                iconImage.enabled = slot.item.icon != null;
            }
        }
    }

    private void ResolveInventory()
    {
        if (inventory == null && GameManager.Instance != null)
        {
            inventory = GameManager.Instance.PlayerInventory;
        }
    }

    private void SubscribeToInventory()
    {
        if (subscribedInventory == inventory)
        {
            return;
        }

        UnsubscribeFromInventory();

        if (inventory == null)
        {
            return;
        }

        subscribedInventory = inventory;
        subscribedInventory.OnInventoryChanged += RefreshUI;
    }

    private void UnsubscribeFromInventory()
    {
        if (subscribedInventory != null)
        {
            subscribedInventory.OnInventoryChanged -= RefreshUI;
            subscribedInventory = null;
        }
    }
}
