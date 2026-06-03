using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    [Header("Base Stats")]
    public float baseHealth = 100f;
    public float baseMana = 100f;
    public float baseDamage = 10f;
    public float baseSpeed = 5f;
    public float baseJumpForce = 1.2f;
    public float baseManaRegeneration = 2f;
    public float baseHealthRegeneration = 0f;

    [Header("Runtime Stats")]
    public float maxHealth;
    public float maxMana;
    public float damage;
    public float speed;
    public float jumpForce;
    public float manaRegeneration;
    public float healthRegeneration;
    public float currentHealth;
    public float currentMana;

    private readonly List<TalentModifier> activeModifiers = new List<TalentModifier>();
    private bool initialized;
    private bool isDead;

    public event Action<float, float> HealthChanged;
    public event Action<float, float> ManaChanged;
    public event Action StatsChanged;
    public event Action Died;

    public bool IsDead => isDead;

    private void Awake()
    {
        Initialize();
    }

    private void Update()
    {
        RegenerateResources();
    }

    public void Initialize()
    {
        if (initialized)
        {
            return;
        }

        RecalculateStats();
        currentHealth = maxHealth;
        currentMana = maxMana;
        isDead = false;
        initialized = true;
        PublishResourceState();
    }

    public void AddModifier(TalentModifier modifier)
    {
        if (modifier == null)
        {
            return;
        }

        activeModifiers.Add(new TalentModifier
        {
            stat = modifier.stat,
            modifierType = modifier.modifierType,
            value = modifier.value
        });

        RecalculateStats();
    }

    public void ClearModifiers()
    {
        activeModifiers.Clear();
        RecalculateStats();
    }

    public void TakeDamage(float amount)
    {
        if (isDead || amount <= 0f)
        {
            return;
        }

        currentHealth = Mathf.Clamp(currentHealth - amount, 0f, maxHealth);
        HealthChanged?.Invoke(currentHealth, maxHealth);

        if (currentHealth <= 0f)
        {
            Die();
        }
    }

    public void Heal(float amount)
    {
        if (isDead || amount <= 0f)
        {
            return;
        }

        currentHealth = Mathf.Clamp(currentHealth + amount, 0f, maxHealth);
        HealthChanged?.Invoke(currentHealth, maxHealth);
    }

    public bool HasMana(float amount)
    {
        return currentMana >= Mathf.Max(0f, amount);
    }

    public bool SpendMana(float amount)
    {
        amount = Mathf.Max(0f, amount);

        if (!HasMana(amount))
        {
            return false;
        }

        currentMana = Mathf.Clamp(currentMana - amount, 0f, maxMana);
        ManaChanged?.Invoke(currentMana, maxMana);
        return true;
    }

    public void RestoreMana(float amount)
    {
        if (amount <= 0f)
        {
            return;
        }

        currentMana = Mathf.Clamp(currentMana + amount, 0f, maxMana);
        ManaChanged?.Invoke(currentMana, maxMana);
    }

    public void RecalculateStats()
    {
        float previousMaxHealth = maxHealth;
        float previousMaxMana = maxMana;

        maxHealth = CalculateStat(baseHealth, StatType.Health);
        maxMana = CalculateStat(baseMana, StatType.Mana);
        damage = CalculateStat(baseDamage, StatType.Damage);
        speed = CalculateStat(baseSpeed, StatType.Speed);
        jumpForce = CalculateStat(baseJumpForce, StatType.JumpForce);
        manaRegeneration = CalculateStat(baseManaRegeneration, StatType.ManaRegeneration);
        healthRegeneration = CalculateStat(baseHealthRegeneration, StatType.HealthRegeneration);

        currentHealth = previousMaxHealth <= 0f
            ? maxHealth
            : Mathf.Clamp(currentHealth + (maxHealth - previousMaxHealth), 0f, maxHealth);

        currentMana = previousMaxMana <= 0f
            ? maxMana
            : Mathf.Clamp(currentMana + (maxMana - previousMaxMana), 0f, maxMana);

        PublishResourceState();
        StatsChanged?.Invoke();
    }

    private float CalculateStat(float baseValue, StatType stat)
    {
        float flatBonus = 0f;
        float additivePercent = 0f;
        float multiplicativePercent = 1f;

        for (int i = 0; i < activeModifiers.Count; i++)
        {
            TalentModifier modifier = activeModifiers[i];
            if (modifier.stat != stat)
            {
                continue;
            }

            switch (modifier.modifierType)
            {
                case TalentModifierType.Flat:
                    flatBonus += modifier.value;
                    break;
                case TalentModifierType.PercentAdd:
                    additivePercent += modifier.value;
                    break;
                case TalentModifierType.PercentMultiply:
                    multiplicativePercent *= 1f + modifier.value / 100f;
                    break;
            }
        }

        return Mathf.Max(0f, (baseValue + flatBonus) * (1f + additivePercent / 100f) * multiplicativePercent);
    }

    private void PublishResourceState()
    {
        HealthChanged?.Invoke(currentHealth, maxHealth);
        ManaChanged?.Invoke(currentMana, maxMana);
    }

    private void RegenerateResources()
    {
        if (!initialized || isDead || Time.timeScale == 0f)
        {
            return;
        }

        if (manaRegeneration > 0f && currentMana < maxMana)
        {
            currentMana = Mathf.Clamp(currentMana + manaRegeneration * Time.deltaTime, 0f, maxMana);
            ManaChanged?.Invoke(currentMana, maxMana);
        }

        if (healthRegeneration > 0f && currentHealth > 0f && currentHealth < maxHealth)
        {
            currentHealth = Mathf.Clamp(currentHealth + healthRegeneration * Time.deltaTime, 0f, maxHealth);
            HealthChanged?.Invoke(currentHealth, maxHealth);
        }
    }

    private void Die()
    {
        if (isDead)
        {
            return;
        }

        isDead = true;
        currentHealth = 0f;
        HealthChanged?.Invoke(currentHealth, maxHealth);
        Died?.Invoke();
    }
}
