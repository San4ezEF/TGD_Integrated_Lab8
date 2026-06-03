using System;
using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(PlayerStats))]
public class AbilityManager : MonoBehaviour
{
    [Header("Known Abilities")]
    public List<AbilityData> learnedAbilities = new List<AbilityData>();

    [Header("Input")]
    public KeyCode[] slotKeys = { KeyCode.Alpha1, KeyCode.Alpha2, KeyCode.Alpha3 };
    [SerializeField] private bool castSelectedOnLeftMouse = true;
    [SerializeField] private bool keepSelectionAfterCast = true;

    [Header("Casting")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private Transform castOrigin;
    [SerializeField] private float defaultCastHeight = 1f;

    private readonly Dictionary<AbilityData, float> cooldowns = new Dictionary<AbilityData, float>();
    private readonly List<AbilityData> cooldownKeys = new List<AbilityData>();
    private PlayerStats playerStats;
    private int selectedSlotIndex = -1;

    public event Action AbilitiesChanged;
    public event Action<int, AbilityData> SelectedAbilityChanged;

    public IReadOnlyList<AbilityData> LearnedAbilities => learnedAbilities;
    public int SelectedSlotIndex => selectedSlotIndex;
    public AbilityData SelectedAbility => GetAbilityAtSlot(selectedSlotIndex);
    public bool HasSelectedAbility => SelectedAbility != null;

    private void Awake()
    {
        Initialize(GetComponent<PlayerStats>(), playerCamera);
    }

    public void Initialize(PlayerStats stats, Camera cameraReference)
    {
        if (stats != null)
        {
            playerStats = stats;
        }

        if (cameraReference != null)
        {
            playerCamera = cameraReference;
        }

        if (playerStats == null)
        {
            playerStats = GetComponent<PlayerStats>();
        }

        if (playerCamera == null)
        {
            playerCamera = GetComponentInChildren<Camera>();
        }

        InitializeCooldowns();
        ValidateSelectedSlot();
        AbilitiesChanged?.Invoke();
    }

    private void Update()
    {
        UpdateCooldowns();

        if (Time.timeScale == 0f)
        {
            return;
        }

        for (int i = 0; i < slotKeys.Length; i++)
        {
            if (Input.GetKeyDown(slotKeys[i]))
            {
                SelectSlot(i);
            }
        }

        if (castSelectedOnLeftMouse && Input.GetMouseButtonDown(0))
        {
            CastSelectedAbility();
        }
    }

    public void InitializeCooldowns()
    {
        cooldowns.Clear();

        for (int i = 0; i < learnedAbilities.Count; i++)
        {
            AbilityData ability = learnedAbilities[i];
            if (ability != null && !cooldowns.ContainsKey(ability))
            {
                cooldowns.Add(ability, 0f);
            }
        }
    }

    public bool LearnAbility(AbilityData ability)
    {
        if (ability == null || learnedAbilities.Contains(ability))
        {
            return false;
        }

        learnedAbilities.Add(ability);
        cooldowns[ability] = 0f;
        AbilitiesChanged?.Invoke();
        return true;
    }

    public bool SelectSlot(int slotIndex)
    {
        AbilityData ability = GetAbilityAtSlot(slotIndex);
        if (ability == null)
        {
            return false;
        }

        SetSelectedSlot(slotIndex);
        return true;
    }

    public void ClearSelectedAbility()
    {
        SetSelectedSlot(-1);
    }

    public AbilityData GetAbilityAtSlot(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= learnedAbilities.Count)
        {
            return null;
        }

        return learnedAbilities[slotIndex];
    }

    public bool CanCast(AbilityData ability)
    {
        if (ability == null || !learnedAbilities.Contains(ability))
        {
            return false;
        }

        EnsureCooldownEntry(ability);

        if (GetCooldownRemaining(ability) > 0f)
        {
            return false;
        }

        return playerStats == null || playerStats.HasMana(ability.manaCost);
    }

    public bool CastSlot(int slotIndex)
    {
        AbilityData ability = GetAbilityAtSlot(slotIndex);
        return CastAbility(ability, GetTargetPoint(ability));
    }

    public bool CastSelectedAbility()
    {
        AbilityData ability = SelectedAbility;
        if (ability == null)
        {
            return false;
        }

        bool casted = CastAbility(ability, GetTargetPoint(ability));
        if (casted && !keepSelectionAfterCast)
        {
            ClearSelectedAbility();
        }

        return casted;
    }

    public bool CastAbility(AbilityData ability, Vector3 targetPosition)
    {
        if (!CanCast(ability))
        {
            return false;
        }

        if (playerStats != null && !playerStats.SpendMana(ability.manaCost))
        {
            return false;
        }

        float damage = GetEffectiveDamage(ability);
        cooldowns[ability] = Mathf.Max(0f, ability.cooldown);
        SpawnAbilityEffect(ability, targetPosition, damage);
        PlayCastSound(ability);
        return true;
    }

    public float GetCooldownRemaining(AbilityData ability)
    {
        if (ability == null)
        {
            return 0f;
        }

        EnsureCooldownEntry(ability);
        return cooldowns.TryGetValue(ability, out float remaining) ? Mathf.Max(0f, remaining) : 0f;
    }

    public float GetCooldownNormalized(AbilityData ability)
    {
        if (ability == null || ability.cooldown <= 0f)
        {
            return 0f;
        }

        return Mathf.Clamp01(GetCooldownRemaining(ability) / ability.cooldown);
    }

    public Vector3 GetCastOriginPosition()
    {
        if (castOrigin != null)
        {
            return castOrigin.position;
        }

        return transform.position + Vector3.up * Mathf.Max(0f, defaultCastHeight);
    }

    private Vector3 GetTargetPoint(AbilityData ability)
    {
        float range = ability != null ? ability.range : 10f;

        if (playerCamera == null)
        {
            return GetCastOriginPosition() + transform.forward * range;
        }

        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, range, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
        {
            return hit.point;
        }

        return ray.origin + ray.direction * range;
    }

    private float GetEffectiveDamage(AbilityData ability)
    {
        if (ability == null)
        {
            return 0f;
        }

        float bonus = ability.addPlayerDamageStat && playerStats != null ? playerStats.damage : 0f;
        return ability.damage + bonus;
    }

    private void UpdateCooldowns()
    {
        if (cooldowns.Count == 0)
        {
            return;
        }

        cooldownKeys.Clear();
        cooldownKeys.AddRange(cooldowns.Keys);

        for (int i = 0; i < cooldownKeys.Count; i++)
        {
            AbilityData ability = cooldownKeys[i];
            float remaining = cooldowns[ability];

            if (remaining > 0f)
            {
                cooldowns[ability] = Mathf.Max(0f, remaining - Time.deltaTime);
            }
        }
    }

    private void EnsureCooldownEntry(AbilityData ability)
    {
        if (ability != null && learnedAbilities.Contains(ability) && !cooldowns.ContainsKey(ability))
        {
            cooldowns.Add(ability, 0f);
        }
    }

    private void ValidateSelectedSlot()
    {
        if (selectedSlotIndex >= 0 && GetAbilityAtSlot(selectedSlotIndex) == null)
        {
            SetSelectedSlot(-1);
        }
    }

    private void SetSelectedSlot(int slotIndex)
    {
        if (selectedSlotIndex == slotIndex)
        {
            SelectedAbilityChanged?.Invoke(selectedSlotIndex, SelectedAbility);
            return;
        }

        selectedSlotIndex = slotIndex;
        SelectedAbilityChanged?.Invoke(selectedSlotIndex, SelectedAbility);
    }

    private void SpawnAbilityEffect(AbilityData ability, Vector3 targetPosition, float damage)
    {
        if (ability.effectPrefab == null)
        {
            ApplyDirectDamage(ability, targetPosition, damage);
            return;
        }

        GameObject effect = Instantiate(ability.effectPrefab, GetCastOriginPosition(), Quaternion.identity);
        AbilityEffect effectScript = effect.GetComponent<AbilityEffect>();

        if (effectScript != null)
        {
            effectScript.Initialize(ability, targetPosition, gameObject, damage);
        }
        else
        {
            Debug.LogWarning("Ability prefab has no AbilityEffect component: " + ability.effectPrefab.name, effect);
        }
    }

    private void ApplyDirectDamage(AbilityData ability, Vector3 targetPosition, float damage)
    {
        Vector3 origin = GetCastOriginPosition();
        Vector3 direction = targetPosition - origin;

        if (direction.sqrMagnitude <= 0.001f)
        {
            direction = transform.forward;
        }

        if (!Physics.Raycast(origin, direction.normalized, out RaycastHit hit, ability.range, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
        {
            return;
        }

        Enemy enemy = hit.collider.GetComponentInParent<Enemy>();
        if (enemy != null)
        {
            enemy.TakeDamage(damage);
        }
    }

    private void PlayCastSound(AbilityData ability)
    {
        if (ability.castSound == null)
        {
            return;
        }

        AudioSource audioSource = GetComponent<AudioSource>();
        if (audioSource != null)
        {
            audioSource.PlayOneShot(ability.castSound);
        }
        else
        {
            AudioSource.PlayClipAtPoint(ability.castSound, GetCastOriginPosition());
        }
    }
}
