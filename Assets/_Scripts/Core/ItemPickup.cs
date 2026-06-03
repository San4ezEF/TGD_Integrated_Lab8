using UnityEngine;

[RequireComponent(typeof(Collider))]
public class ItemPickup : MonoBehaviour, IInteractable
{
    [SerializeField] private ItemData item;
    [SerializeField, Min(1)] private int amount = 1;
    [SerializeField] private Inventory targetInventory;
    [SerializeField] private bool pickupOnTriggerEnter = true;
    [SerializeField] private bool destroyAfterPickup = true;
    [SerializeField, Min(0)] private int experienceReward = 1;
    [SerializeField] private string interactionPrompt = "Pick up";

    private Inventory nearbyInventory;

    public string InteractionPrompt => interactionPrompt;

    private void Reset()
    {
        Collider pickupCollider = GetComponent<Collider>();
        pickupCollider.isTrigger = true;
    }

    private void OnValidate()
    {
        amount = Mathf.Max(1, amount);

        Collider pickupCollider = GetComponent<Collider>();
        if (pickupCollider != null)
        {
            pickupCollider.isTrigger = true;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
        {
            return;
        }

        nearbyInventory = other.GetComponentInParent<Inventory>();

        if (pickupOnTriggerEnter)
        {
            Pickup(nearbyInventory);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") && other.GetComponentInParent<Inventory>() == nearbyInventory)
        {
            nearbyInventory = null;
        }
    }

    public void SetItem(ItemData newItem, int newAmount)
    {
        item = newItem;
        amount = Mathf.Max(1, newAmount);
    }

    public void Interact(GameObject interactor)
    {
        Inventory inventory = interactor != null ? interactor.GetComponentInParent<Inventory>() : null;
        Pickup(inventory);
    }

    public void Pickup()
    {
        Inventory inventory = targetInventory != null ? targetInventory : nearbyInventory;

        if (inventory == null && GameManager.Instance != null)
        {
            inventory = GameManager.Instance.PlayerInventory;
        }

        Pickup(inventory);
    }

    private void Pickup(Inventory inventory)
    {
        if (item == null)
        {
            Debug.LogWarning("ItemPickup has no ItemData assigned.", this);
            return;
        }

        Inventory receiver = inventory != null ? inventory : targetInventory;
        if (receiver == null && GameManager.Instance != null)
        {
            receiver = GameManager.Instance.PlayerInventory;
        }

        if (receiver == null || !receiver.AddItem(item, amount))
        {
            Debug.LogWarning("ItemPickup could not find a valid Inventory.", this);
            return;
        }

        if (experienceReward > 0 && GameManager.Instance != null && GameManager.Instance.LevelSystem != null)
        {
            GameManager.Instance.LevelSystem.AddExperience(experienceReward);
        }

        if (destroyAfterPickup)
        {
            Destroy(gameObject);
        }
    }
}
