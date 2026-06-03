using System;
using UnityEngine;
using UnityEngine.UI;

public class PlayerWeaponInventory : MonoBehaviour
{
    [Header("Slots")]
    [SerializeField, Min(1)] private int slotCount = 2;
    [SerializeField] private Weapon[] startingWeapons;
    [SerializeField] private Transform weaponHolder;

    [Header("References")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private PlayerStats playerStats;
    [SerializeField] private bool parentWeaponHolderToCamera = true;
    [SerializeField] private Text ammoText;

    [Header("Input")]
    [SerializeField] private KeyCode pickupKey = KeyCode.F;
    [SerializeField] private KeyCode dropKey = KeyCode.G;
    [SerializeField] private KeyCode[] slotKeys = { KeyCode.Alpha4, KeyCode.Alpha5 };

    [Header("Pickup")]
    [SerializeField] private float pickupDistance = 3f;
    [SerializeField] private LayerMask pickupMask = ~0;

    [Header("Drop")]
    [SerializeField] private float dropForwardOffset = 1f;
    [SerializeField] private float dropUpOffset = -0.25f;
    [SerializeField] private float dropForce = 4f;
    [SerializeField] private float dropTorque = 8f;

    private Weapon[] slots;
    private int currentSlotIndex;
    private bool startingWeaponsEquipped;
    private bool weaponInputSuppressed;

    public event Action WeaponsChanged;
    public event Action<int, Weapon> ActiveWeaponChanged;

    public int SlotCount => slots != null ? slots.Length : Mathf.Max(1, slotCount);
    public int CurrentSlotIndex => currentSlotIndex;
    public Weapon CurrentWeapon => GetWeaponAtSlot(currentSlotIndex);
    public bool IsWeaponInputSuppressed => weaponInputSuppressed;

    private void Awake()
    {
        if (slots == null)
        {
            slots = new Weapon[Mathf.Max(1, slotCount)];
        }
    }

    private void Start()
    {
        Initialize(playerCamera, playerStats);
        EquipStartingWeapons();
        RefreshActiveSlot();
        NotifyWeaponsChanged();
    }

    public void Initialize(Camera cameraReference, PlayerStats stats)
    {
        if (cameraReference != null)
        {
            playerCamera = cameraReference;
        }

        if (stats != null)
        {
            playerStats = stats;
        }

        if (playerCamera == null)
        {
            playerCamera = GetComponentInChildren<Camera>();
        }

        if (playerStats == null)
        {
            playerStats = GetComponent<PlayerStats>();
        }

        if (weaponHolder != null && playerCamera != null && parentWeaponHolderToCamera && weaponHolder.parent != playerCamera.transform)
        {
            weaponHolder.SetParent(playerCamera.transform, false);
            weaponHolder.localPosition = Vector3.zero;
            weaponHolder.localRotation = Quaternion.identity;
            weaponHolder.localScale = Vector3.one;
        }
    }

    private void Update()
    {
        if (Time.timeScale == 0f)
        {
            return;
        }

        for (int i = 0; i < slotKeys.Length && i < slots.Length; i++)
        {
            if (Input.GetKeyDown(slotKeys[i]))
            {
                SelectSlot(i);
            }
        }

        if (Input.GetKeyDown(pickupKey))
        {
            TryPickupWeapon();
        }

        if (Input.GetKeyDown(dropKey))
        {
            DropCurrentWeapon();
        }
    }

    private void EquipStartingWeapons()
    {
        if (startingWeaponsEquipped || startingWeapons == null)
        {
            return;
        }

        startingWeaponsEquipped = true;
        int count = Mathf.Min(startingWeapons.Length, slots.Length);
        for (int i = 0; i < count; i++)
        {
            if (startingWeapons[i] != null)
            {
                EquipWeaponToSlot(startingWeapons[i], i);
            }
        }
    }

    private void TryPickupWeapon()
    {
        if (playerCamera == null)
        {
            return;
        }

        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        if (!Physics.Raycast(ray, out RaycastHit hit, pickupDistance, pickupMask, QueryTriggerInteraction.Collide))
        {
            return;
        }

        WeaponPickup pickup = hit.collider.GetComponentInParent<WeaponPickup>();
        if (pickup == null || pickup.Weapon == null)
        {
            return;
        }

        PickupWeapon(pickup);
    }

    public bool PickupWeapon(WeaponPickup pickup)
    {
        if (pickup == null || pickup.Weapon == null)
        {
            return false;
        }

        int targetSlotIndex = GetTargetSlotForPickup();

        if (slots[targetSlotIndex] != null)
        {
            DropWeaponFromSlot(targetSlotIndex);
        }

        if (!EquipWeaponToSlot(pickup.Weapon, targetSlotIndex))
        {
            return false;
        }

        currentSlotIndex = targetSlotIndex;
        RefreshActiveSlot();
        NotifyWeaponsChanged();
        return true;
    }

    private int GetTargetSlotForPickup()
    {
        if (slots[currentSlotIndex] == null)
        {
            return currentSlotIndex;
        }

        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] == null)
            {
                return i;
            }
        }

        return currentSlotIndex;
    }

    private bool EquipWeaponToSlot(Weapon weapon, int slotIndex)
    {
        if (weaponHolder == null || weapon == null)
        {
            return false;
        }

        WeaponPickup pickup = GetOrCreatePickup(weapon);
        pickup.EnterEquippedState(weaponHolder, playerCamera, ammoText, playerStats);
        slots[slotIndex] = weapon;
        return true;
    }

    public bool SelectSlot(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= slots.Length)
        {
            return false;
        }

        if (slotIndex != currentSlotIndex && slots[currentSlotIndex] != null && slots[currentSlotIndex].IsReloading)
        {
            return false;
        }

        currentSlotIndex = slotIndex;
        RefreshActiveSlot();
        NotifyActiveWeaponChanged();
        return true;
    }

    private void DropCurrentWeapon()
    {
        DropWeaponFromSlot(currentSlotIndex);
        RefreshActiveSlot();
        NotifyWeaponsChanged();
    }

    private void DropWeaponFromSlot(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= slots.Length || slots[slotIndex] == null || playerCamera == null)
        {
            return;
        }

        Weapon weapon = slots[slotIndex];
        slots[slotIndex] = null;
        weapon.gameObject.SetActive(true);
        weapon.transform.position = GetDropPosition();
        weapon.transform.rotation = Quaternion.LookRotation(playerCamera.transform.forward, Vector3.up);

        WeaponPickup pickup = GetOrCreatePickup(weapon);
        pickup.EnterWorldState(playerCamera.transform.forward * dropForce, dropTorque);

        if (slotIndex == currentSlotIndex)
        {
            currentSlotIndex = GetFirstOccupiedSlotOrCurrent();
        }
    }

    private void RefreshActiveSlot()
    {
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] == null)
            {
                continue;
            }

            bool isActive = i == currentSlotIndex && !weaponInputSuppressed;
            slots[i].gameObject.SetActive(isActive);

            if (isActive)
            {
                slots[i].SetOwner(playerCamera, ammoText, playerStats);
            }

            slots[i].SetInputSuppressed(weaponInputSuppressed);
        }
    }

    public Weapon GetWeaponAtSlot(int slotIndex)
    {
        if (slots == null || slotIndex < 0 || slotIndex >= slots.Length)
        {
            return null;
        }

        return slots[slotIndex];
    }

    public KeyCode GetSlotKey(int slotIndex)
    {
        if (slotKeys == null || slotIndex < 0 || slotIndex >= slotKeys.Length)
        {
            return KeyCode.None;
        }

        return slotKeys[slotIndex];
    }

    public void SetWeaponInputSuppressed(bool suppressed)
    {
        if (weaponInputSuppressed == suppressed)
        {
            return;
        }

        weaponInputSuppressed = suppressed;

        if (slots == null)
        {
            return;
        }

        RefreshActiveSlot();

        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] != null)
            {
                slots[i].SetInputSuppressed(weaponInputSuppressed);
            }
        }
    }

    private int GetFirstOccupiedSlotOrCurrent()
    {
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] != null)
            {
                return i;
            }
        }

        return currentSlotIndex;
    }

    private Vector3 GetDropPosition()
    {
        return playerCamera.transform.position
            + playerCamera.transform.forward * dropForwardOffset
            + Vector3.up * dropUpOffset;
    }

    private WeaponPickup GetOrCreatePickup(Weapon weapon)
    {
        WeaponPickup pickup = weapon.GetComponent<WeaponPickup>();
        if (pickup == null)
        {
            pickup = weapon.gameObject.AddComponent<WeaponPickup>();
        }

        pickup.Initialize(weapon);
        return pickup;
    }

    private void NotifyWeaponsChanged()
    {
        WeaponsChanged?.Invoke();
        NotifyActiveWeaponChanged();
    }

    private void NotifyActiveWeaponChanged()
    {
        ActiveWeaponChanged?.Invoke(currentSlotIndex, CurrentWeapon);
    }
}
