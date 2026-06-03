using UnityEngine;
using UnityEngine.UI;

public class WeaponPickup : MonoBehaviour, IInteractable
{
    [SerializeField] private Weapon weapon;
    [SerializeField] private Rigidbody weaponRigidbody;
    [SerializeField] private Collider[] pickupColliders;
    [SerializeField] private bool disableWeaponLogicInWorld = true;
    [SerializeField] private string interactionPrompt = "Pick up";
    [SerializeField] private bool includeWeaponNameInPrompt = true;

    public Weapon Weapon => weapon;
    public string InteractionPrompt
    {
        get
        {
            if (!includeWeaponNameInPrompt || weapon == null || weapon.Data == null)
            {
                return interactionPrompt;
            }

            return interactionPrompt + " " + weapon.Data.DisplayName;
        }
    }

    private void Reset()
    {
        CacheReferences();
    }

    private void Awake()
    {
        CacheReferences();
        EnterWorldState(Vector3.zero, 0f);
    }

    public void Initialize(Weapon weaponInstance)
    {
        weapon = weaponInstance;
        CacheReferences();
    }

    public void Interact(GameObject interactor)
    {
        PlayerWeaponInventory inventory = interactor != null
            ? interactor.GetComponentInParent<PlayerWeaponInventory>()
            : null;

        if (inventory != null)
        {
            inventory.PickupWeapon(this);
        }
    }

    public void EnterEquippedState(Transform weaponHolder, Camera ownerCamera, Text ammoText, PlayerStats ownerStats)
    {
        CacheReferences();

        if (weaponRigidbody != null)
        {
            weaponRigidbody.velocity = Vector3.zero;
            weaponRigidbody.angularVelocity = Vector3.zero;
            weaponRigidbody.isKinematic = true;
            weaponRigidbody.detectCollisions = false;
        }

        SetPickupCollidersEnabled(false);
        transform.SetParent(weaponHolder, false);

        WeaponData data = weapon != null ? weapon.Data : null;
        transform.localPosition = data != null ? data.equippedLocalPosition : Vector3.zero;
        transform.localRotation = Quaternion.Euler(data != null ? data.equippedLocalEulerAngles : Vector3.zero);
        transform.localScale = data != null ? data.equippedLocalScale : Vector3.one;

        if (weapon != null)
        {
            weapon.SetOwner(ownerCamera, ammoText, ownerStats);
            weapon.enabled = true;
        }

        enabled = false;
    }

    public void EnterWorldState(Vector3 velocity, float angularVelocity)
    {
        CacheReferences();

        transform.SetParent(null, true);
        gameObject.SetActive(true);
        enabled = true;

        if (disableWeaponLogicInWorld && weapon != null)
        {
            weapon.ClearOwner();
            weapon.enabled = false;
        }

        SetPickupCollidersEnabled(true);

        if (weaponRigidbody != null)
        {
            weaponRigidbody.isKinematic = false;
            weaponRigidbody.detectCollisions = true;
            weaponRigidbody.velocity = velocity;
            weaponRigidbody.angularVelocity = Random.insideUnitSphere * angularVelocity;
        }
    }

    private void CacheReferences()
    {
        if (weapon == null)
        {
            weapon = GetComponent<Weapon>();
        }

        if (weapon == null)
        {
            weapon = GetComponentInChildren<Weapon>(true);
        }

        if (weaponRigidbody == null)
        {
            weaponRigidbody = GetComponent<Rigidbody>();
        }

        if (pickupColliders == null || pickupColliders.Length == 0)
        {
            pickupColliders = GetComponentsInChildren<Collider>(true);
        }
    }

    private void SetPickupCollidersEnabled(bool isEnabled)
    {
        if (pickupColliders == null)
        {
            return;
        }

        for (int i = 0; i < pickupColliders.Length; i++)
        {
            if (pickupColliders[i] != null)
            {
                pickupColliders[i].enabled = isEnabled;
            }
        }
    }
}
