using UnityEngine;
using UnityEngine.UI;

public enum ActionBarSlotType
{
    Ability,
    Weapon
}

public class ActionBarSlotUI : MonoBehaviour
{
    [SerializeField] private Button selectButton;
    [SerializeField] private Image iconImage;
    [SerializeField] private Image cooldownFill;
    [SerializeField] private Text hotkeyText;
    [SerializeField] private Text nameText;
    [SerializeField] private Text typeText;
    [SerializeField] private GameObject selectedIndicator;
    [SerializeField] private Graphic backgroundGraphic;
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color selectedColor = new Color(0.35f, 0.75f, 1f, 1f);

    private ActionBarSlotType slotType;
    private AbilityManager abilityManager;
    private PlayerWeaponInventory weaponInventory;
    private int slotIndex;

    public void InitializeAbility(AbilityManager manager, int index, KeyCode hotkey)
    {
        abilityManager = manager;
        weaponInventory = null;
        slotType = ActionBarSlotType.Ability;
        slotIndex = index;
        InitializeCommon(hotkey, "A");
    }

    public void InitializeWeapon(PlayerWeaponInventory inventory, int index, KeyCode hotkey)
    {
        abilityManager = null;
        weaponInventory = inventory;
        slotType = ActionBarSlotType.Weapon;
        slotIndex = index;
        InitializeCommon(hotkey, "W");
    }

    private void Update()
    {
        RefreshDynamic();
    }

    public void Refresh()
    {
        Sprite icon = null;
        string displayName = string.Empty;
        bool hasContent = false;

        if (slotType == ActionBarSlotType.Ability)
        {
            AbilityData ability = abilityManager != null ? abilityManager.GetAbilityAtSlot(slotIndex) : null;
            icon = ability != null ? ability.icon : null;
            displayName = ability != null ? ability.DisplayName : string.Empty;
            hasContent = ability != null;
        }
        else
        {
            Weapon weapon = weaponInventory != null ? weaponInventory.GetWeaponAtSlot(slotIndex) : null;
            WeaponData data = weapon != null ? weapon.Data : null;
            icon = data != null ? data.icon : null;
            displayName = data != null ? data.DisplayName : string.Empty;
            hasContent = weapon != null;
        }

        if (iconImage != null)
        {
            iconImage.sprite = icon;
            iconImage.enabled = icon != null;
        }

        if (nameText != null)
        {
            nameText.text = displayName;
        }

        if (selectButton != null)
        {
            selectButton.interactable = hasContent;
        }

        RefreshDynamic();
    }

    public void RefreshDynamic()
    {
        bool selected = false;

        if (slotType == ActionBarSlotType.Ability)
        {
            AbilityData ability = abilityManager != null ? abilityManager.GetAbilityAtSlot(slotIndex) : null;
            selected = abilityManager != null && ability != null && abilityManager.SelectedSlotIndex == slotIndex;

            if (cooldownFill != null)
            {
                cooldownFill.fillAmount = ability != null ? abilityManager.GetCooldownNormalized(ability) : 0f;
            }
        }
        else
        {
            Weapon weapon = weaponInventory != null ? weaponInventory.GetWeaponAtSlot(slotIndex) : null;
            selected = weaponInventory != null
                && weapon != null
                && weaponInventory.CurrentSlotIndex == slotIndex
                && !weaponInventory.IsWeaponInputSuppressed;

            if (cooldownFill != null)
            {
                cooldownFill.fillAmount = 0f;
            }
        }

        if (selectedIndicator != null)
        {
            selectedIndicator.SetActive(selected);
        }

        if (backgroundGraphic != null)
        {
            backgroundGraphic.color = selected ? selectedColor : normalColor;
        }
    }

    private void InitializeCommon(KeyCode hotkey, string typeLabel)
    {
        if (selectButton == null)
        {
            selectButton = GetComponent<Button>();
        }

        if (selectButton != null)
        {
            selectButton.onClick.RemoveListener(HandleClick);
            selectButton.onClick.AddListener(HandleClick);
        }

        if (hotkeyText != null)
        {
            hotkeyText.text = hotkey == KeyCode.None ? string.Empty : hotkey.ToString().Replace("Alpha", string.Empty);
        }

        if (typeText != null)
        {
            typeText.text = typeLabel;
        }

        Refresh();
    }

    private void HandleClick()
    {
        if (slotType == ActionBarSlotType.Ability)
        {
            abilityManager?.SelectSlot(slotIndex);
        }
        else
        {
            weaponInventory?.SelectSlot(slotIndex);
        }
    }
}
