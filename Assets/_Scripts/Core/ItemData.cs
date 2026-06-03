using UnityEngine;

[CreateAssetMenu(fileName = "NewItem", menuName = "TGD/Items/Item Data")]
public class ItemData : ScriptableObject
{
    [Header("Identity")]
    [Tooltip("Stable id for saves and quest matching. If empty, asset name is used.")]
    public string itemId;
    public string itemName = "Item";
    public Sprite icon;

    [Header("Stacking")]
    [Min(1)] public int maxStack = 64;

    public string ItemId => string.IsNullOrWhiteSpace(itemId) ? name : itemId;
    public string DisplayName => string.IsNullOrWhiteSpace(itemName) ? name : itemName;
    public int MaxStack => Mathf.Max(1, maxStack);

    private void OnValidate()
    {
        maxStack = Mathf.Max(1, maxStack);

        if (string.IsNullOrWhiteSpace(itemName))
        {
            itemName = name;
        }
    }
}
