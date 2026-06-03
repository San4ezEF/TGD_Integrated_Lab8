using UnityEngine;

public enum ReloadType
{
    FullMagazine,
    OneByOne
}

public enum HitMarkerShape
{
    Cube,
    Sphere
}

[CreateAssetMenu(fileName = "NewWeaponData", menuName = "TGD/Weapons/Weapon Data")]
public class WeaponData : ScriptableObject
{
    [Header("Identity")]
    public string weaponName = "New Weapon";
    public Sprite icon;

    [Header("Damage")]
    [Min(0f)] public float damage = 10f;
    public bool addPlayerDamageStat = true;
    [Min(0.01f)] public float fireRate = 0.2f;
    [Min(0.01f)] public float range = 100f;

    [Header("Firing Mode")]
    public bool automaticFire;

    [Header("Ammo")]
    [Min(1)] public int magazineSize = 30;
    [Min(0)] public int totalReserveAmmo = 90;

    [Header("Reload")]
    public ReloadType reloadType = ReloadType.FullMagazine;
    [Min(0f)] public float reloadTime = 2f;

    [Header("Accuracy")]
    [Min(0f)] public float spread = 0.5f;
    [Min(0f)] public float recoilForce = 2f;
    [Min(0f)] public float recoilHorizontalForce = 0.5f;
    [Min(1)] public int pelletsPerShot = 1;

    [Header("Equipped View")]
    public Vector3 equippedLocalPosition = new Vector3(0.25f, -0.25f, 0.6f);
    public Vector3 equippedLocalEulerAngles = Vector3.zero;
    public Vector3 equippedLocalScale = Vector3.one;

    [Header("Audio")]
    public AudioClip shootSound;
    public AudioClip reloadSound;

    [Header("Visual")]
    public GameObject muzzleFlashPrefab;
    [Min(0f)] public float muzzleFlashLifetime = 1f;

    [Header("Hit Debug")]
    public bool showHitMarkers;
    public HitMarkerShape hitMarkerShape = HitMarkerShape.Sphere;
    public GameObject hitMarkerPrefab;
    [Min(0.01f)] public float hitMarkerSize = 0.08f;
    [Min(0f)] public float hitMarkerLifetime = 1f;
    public Color hitMarkerColor = Color.red;

    public string DisplayName => string.IsNullOrWhiteSpace(weaponName) ? name : weaponName;
}
