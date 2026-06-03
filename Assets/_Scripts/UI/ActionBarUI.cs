using System.Collections.Generic;
using UnityEngine;

public class ActionBarUI : MonoBehaviour
{
    [SerializeField] private AbilityManager abilityManager;
    [SerializeField] private PlayerWeaponInventory weaponInventory;
    [SerializeField] private ActionBarSlotUI slotPrefab;
    [SerializeField] private Transform slotContainer;
    [SerializeField] private bool showEmptyAbilitySlots = true;
    [SerializeField] private bool showEmptyWeaponSlots = true;

    private readonly List<ActionBarSlotUI> slots = new List<ActionBarSlotUI>();
    private bool subscribedToAbilities;
    private bool subscribedToWeapons;

    private void OnEnable()
    {
        ResolveReferences();
        Subscribe();
        BuildSlots();
    }

    private void Start()
    {
        ResolveReferences();
        Subscribe();
        BuildSlots();
    }

    private void OnDisable()
    {
        Unsubscribe();
    }

    public void BuildSlots()
    {
        if (slotPrefab == null || slotContainer == null)
        {
            return;
        }

        ClearCreatedSlots();

        if (abilityManager != null)
        {
            for (int i = 0; i < abilityManager.slotKeys.Length; i++)
            {
                if (!showEmptyAbilitySlots && abilityManager.GetAbilityAtSlot(i) == null)
                {
                    continue;
                }

                ActionBarSlotUI slot = Instantiate(slotPrefab, slotContainer);
                slot.InitializeAbility(abilityManager, i, abilityManager.slotKeys[i]);
                slots.Add(slot);
            }
        }

        if (weaponInventory != null)
        {
            for (int i = 0; i < weaponInventory.SlotCount; i++)
            {
                if (!showEmptyWeaponSlots && weaponInventory.GetWeaponAtSlot(i) == null)
                {
                    continue;
                }

                ActionBarSlotUI slot = Instantiate(slotPrefab, slotContainer);
                slot.InitializeWeapon(weaponInventory, i, weaponInventory.GetSlotKey(i));
                slots.Add(slot);
            }
        }
    }

    public void RefreshSlots()
    {
        for (int i = 0; i < slots.Count; i++)
        {
            if (slots[i] != null)
            {
                slots[i].Refresh();
            }
        }
    }

    private void ResolveReferences()
    {
        if (GameManager.Instance != null)
        {
            if (abilityManager == null)
            {
                abilityManager = GameManager.Instance.AbilityManager;
            }

            if (weaponInventory == null)
            {
                weaponInventory = GameManager.Instance.WeaponInventory;
            }
        }

        if (slotContainer == null)
        {
            slotContainer = transform;
        }
    }

    private void Subscribe()
    {
        if (abilityManager != null && !subscribedToAbilities)
        {
            abilityManager.AbilitiesChanged += BuildSlots;
            abilityManager.SelectedAbilityChanged += HandleSelectedAbilityChanged;
            subscribedToAbilities = true;
        }

        if (weaponInventory != null && !subscribedToWeapons)
        {
            weaponInventory.WeaponsChanged += BuildSlots;
            weaponInventory.ActiveWeaponChanged += HandleActiveWeaponChanged;
            subscribedToWeapons = true;
        }
    }

    private void Unsubscribe()
    {
        if (abilityManager != null && subscribedToAbilities)
        {
            abilityManager.AbilitiesChanged -= BuildSlots;
            abilityManager.SelectedAbilityChanged -= HandleSelectedAbilityChanged;
            subscribedToAbilities = false;
        }

        if (weaponInventory != null && subscribedToWeapons)
        {
            weaponInventory.WeaponsChanged -= BuildSlots;
            weaponInventory.ActiveWeaponChanged -= HandleActiveWeaponChanged;
            subscribedToWeapons = false;
        }
    }

    private void HandleSelectedAbilityChanged(int slotIndex, AbilityData ability)
    {
        RefreshSlots();
    }

    private void HandleActiveWeaponChanged(int slotIndex, Weapon weapon)
    {
        RefreshSlots();
    }

    private void ClearCreatedSlots()
    {
        for (int i = slots.Count - 1; i >= 0; i--)
        {
            if (slots[i] != null)
            {
                Destroy(slots[i].gameObject);
            }
        }

        slots.Clear();
    }
}
