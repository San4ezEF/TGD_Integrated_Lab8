using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Weapon : MonoBehaviour
{
    [Header("Data")]
    [SerializeField] private WeaponData data;

    [Header("Scene References")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private Transform firePoint;
    [SerializeField] private Text ammoText;

    [Header("Hit Detection")]
    [SerializeField] private LayerMask hitMask = ~0;
    [SerializeField] private QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Collide;

    private int currentAmmo;
    private int currentReserveAmmo;
    private float nextFireTime;
    private bool isReloading;
    private bool isInitialized;
    private bool inputSuppressed;
    private Coroutine reloadCoroutine;
    private FPSController recoilController;
    private PlayerStats playerStats;

    public WeaponData Data => data;
    public bool IsReloading => isReloading;

    private void Start()
    {
        if (data == null)
        {
            Debug.LogError("WeaponData is not assigned on " + name + ".", this);
            enabled = false;
            return;
        }

        currentAmmo = data.magazineSize;
        currentReserveAmmo = data.totalReserveAmmo;
        isInitialized = true;
        UpdateUI();
    }

    private void OnDisable()
    {
        StopReloading();
    }

    private void Update()
    {
        if (!isInitialized || data == null || inputSuppressed || Time.timeScale == 0f)
        {
            return;
        }

        bool wantsToShoot = data.automaticFire ? Input.GetMouseButton(0) : Input.GetMouseButtonDown(0);

        if (wantsToShoot && isReloading && data.reloadType == ReloadType.OneByOne && currentAmmo > 0)
        {
            StopReloading();
        }

        if (!isReloading && wantsToShoot && Time.time >= nextFireTime && currentAmmo > 0)
        {
            Shoot();
            nextFireTime = Time.time + data.fireRate;
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            TryReload();
        }
    }

    public void SetOwner(Camera ownerCamera, Text ownerAmmoText, PlayerStats ownerStats)
    {
        playerCamera = ownerCamera;
        ammoText = ownerAmmoText;
        playerStats = ownerStats;
        recoilController = ownerCamera != null ? ownerCamera.GetComponentInParent<FPSController>() : null;
        UpdateUI();
    }

    public void SetInputSuppressed(bool suppressed)
    {
        inputSuppressed = suppressed;
    }

    public void ClearOwner()
    {
        playerCamera = null;
        ammoText = null;
        playerStats = null;
        recoilController = null;
        inputSuppressed = false;
    }

    private void Shoot()
    {
        currentAmmo--;
        UpdateUI();

        PlayClip(data.shootSound);
        SpawnMuzzleFlash();

        int pellets = Mathf.Max(1, data.pelletsPerShot);
        Vector3 origin = playerCamera != null ? playerCamera.transform.position : transform.position;

        for (int i = 0; i < pellets; i++)
        {
            ShootRay(origin, GetShotDirection(), GetEffectiveDamage());
        }

        ApplyRecoil();
    }

    private void ShootRay(Vector3 origin, Vector3 direction, float damage)
    {
        if (!Physics.Raycast(origin, direction, out RaycastHit hit, data.range, hitMask, triggerInteraction))
        {
            return;
        }

        SpawnHitMarker(hit.point);

        Enemy enemy = hit.collider.GetComponentInParent<Enemy>();
        if (enemy != null)
        {
            enemy.TakeDamage(damage);
        }
    }

    private Vector3 GetShotDirection()
    {
        Transform aimTransform = playerCamera != null ? playerCamera.transform : transform;

        if (data.spread <= 0f)
        {
            return aimTransform.forward;
        }

        float coneRadius = Mathf.Tan(data.spread * Mathf.Deg2Rad);
        Vector2 randomPoint = Random.insideUnitCircle * coneRadius;

        Vector3 direction = aimTransform.forward;
        direction += aimTransform.right * randomPoint.x;
        direction += aimTransform.up * randomPoint.y;
        return direction.normalized;
    }

    private float GetEffectiveDamage()
    {
        float bonus = data.addPlayerDamageStat && playerStats != null ? playerStats.damage : 0f;
        return data.damage + bonus;
    }

    private void ApplyRecoil()
    {
        float horizontalKick = Random.Range(-data.recoilHorizontalForce, data.recoilHorizontalForce);

        if (recoilController != null)
        {
            recoilController.AddRecoil(data.recoilForce, horizontalKick);
            return;
        }

        if (playerCamera != null)
        {
            playerCamera.transform.Rotate(-data.recoilForce * 0.25f, horizontalKick * 0.25f, 0f, Space.Self);
        }
    }

    private void TryReload()
    {
        if (currentAmmo >= data.magazineSize || currentReserveAmmo <= 0 || reloadCoroutine != null)
        {
            return;
        }

        reloadCoroutine = data.reloadType == ReloadType.OneByOne
            ? StartCoroutine(ReloadOneByOneRoutine())
            : StartCoroutine(ReloadFullMagazineRoutine());
    }

    private IEnumerator ReloadFullMagazineRoutine()
    {
        isReloading = true;
        PlayClip(data.reloadSound);

        yield return new WaitForSeconds(data.reloadTime);

        int neededAmmo = data.magazineSize - currentAmmo;
        int ammoToLoad = Mathf.Min(neededAmmo, currentReserveAmmo);
        currentAmmo += ammoToLoad;
        currentReserveAmmo -= ammoToLoad;

        isReloading = false;
        reloadCoroutine = null;
        UpdateUI();
    }

    private IEnumerator ReloadOneByOneRoutine()
    {
        isReloading = true;

        while (currentAmmo < data.magazineSize && currentReserveAmmo > 0)
        {
            PlayClip(data.reloadSound);
            yield return new WaitForSeconds(data.reloadTime);
            currentAmmo++;
            currentReserveAmmo--;
            UpdateUI();
        }

        isReloading = false;
        reloadCoroutine = null;
    }

    private void StopReloading()
    {
        if (reloadCoroutine == null)
        {
            return;
        }

        StopCoroutine(reloadCoroutine);
        reloadCoroutine = null;
        isReloading = false;
        UpdateUI();
    }

    private void SpawnMuzzleFlash()
    {
        if (data.muzzleFlashPrefab == null)
        {
            return;
        }

        Transform spawnPoint = firePoint != null ? firePoint : transform;
        GameObject muzzleFlash = Instantiate(data.muzzleFlashPrefab, spawnPoint.position, spawnPoint.rotation);

        if (data.muzzleFlashLifetime > 0f)
        {
            Destroy(muzzleFlash, data.muzzleFlashLifetime);
        }
    }

    private void SpawnHitMarker(Vector3 position)
    {
        if (!data.showHitMarkers)
        {
            return;
        }

        GameObject marker = data.hitMarkerPrefab != null
            ? Instantiate(data.hitMarkerPrefab, position, Quaternion.identity)
            : CreateDefaultHitMarker(position);

        marker.transform.localScale = Vector3.one * data.hitMarkerSize;
        Destroy(marker, data.hitMarkerLifetime);
    }

    private GameObject CreateDefaultHitMarker(Vector3 position)
    {
        PrimitiveType primitiveType = data.hitMarkerShape == HitMarkerShape.Cube ? PrimitiveType.Cube : PrimitiveType.Sphere;
        GameObject marker = GameObject.CreatePrimitive(primitiveType);
        marker.transform.position = position;

        Collider markerCollider = marker.GetComponent<Collider>();
        if (markerCollider != null)
        {
            Destroy(markerCollider);
        }

        Renderer markerRenderer = marker.GetComponent<Renderer>();
        if (markerRenderer != null)
        {
            markerRenderer.material.color = data.hitMarkerColor;
        }

        return marker;
    }

    private void PlayClip(AudioClip clip)
    {
        if (clip != null)
        {
            AudioSource.PlayClipAtPoint(clip, transform.position);
        }
    }

    private void UpdateUI()
    {
        if (ammoText != null)
        {
            ammoText.text = currentAmmo + " / " + currentReserveAmmo;
        }
    }
}
