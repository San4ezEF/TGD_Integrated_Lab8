using UnityEngine;
using UnityEngine.UI;

public class HUDUI : MonoBehaviour
{
    [Header("Text")]
    [SerializeField] private Text healthText;
    [SerializeField] private Text manaText;
    [SerializeField] private Text experienceText;
    [SerializeField] private Text levelText;

    [Header("Fills")]
    [SerializeField] private Image healthFill;
    [SerializeField] private Image manaFill;
    [SerializeField] private Image experienceFill;

    private PlayerStats playerStats;
    private LevelSystem levelSystem;

    private void Start()
    {
        if (GameManager.Instance != null)
        {
            playerStats = GameManager.Instance.PlayerStats;
            levelSystem = GameManager.Instance.LevelSystem;
        }

        Subscribe();
        RefreshAll();
    }

    private void OnDestroy()
    {
        Unsubscribe();
    }

    private void Subscribe()
    {
        if (playerStats != null)
        {
            playerStats.HealthChanged += UpdateHealth;
            playerStats.ManaChanged += UpdateMana;
        }

        if (levelSystem != null)
        {
            levelSystem.ExperienceChanged += UpdateExperience;
            levelSystem.LevelChanged += UpdateLevel;
        }
    }

    private void Unsubscribe()
    {
        if (playerStats != null)
        {
            playerStats.HealthChanged -= UpdateHealth;
            playerStats.ManaChanged -= UpdateMana;
        }

        if (levelSystem != null)
        {
            levelSystem.ExperienceChanged -= UpdateExperience;
            levelSystem.LevelChanged -= UpdateLevel;
        }
    }

    private void RefreshAll()
    {
        if (playerStats != null)
        {
            UpdateHealth(playerStats.currentHealth, playerStats.maxHealth);
            UpdateMana(playerStats.currentMana, playerStats.maxMana);
        }

        if (levelSystem != null)
        {
            UpdateExperience(levelSystem.level, levelSystem.currentExperience, levelSystem.experienceToNextLevel);
            UpdateLevel(levelSystem.level);
        }
    }

    private void UpdateHealth(float current, float max)
    {
        if (healthText != null)
        {
            healthText.text = "HP: " + current.ToString("F0") + "/" + max.ToString("F0");
        }

        if (healthFill != null)
        {
            healthFill.fillAmount = max > 0f ? current / max : 0f;
        }
    }

    private void UpdateMana(float current, float max)
    {
        if (manaText != null)
        {
            manaText.text = "Mana: " + current.ToString("F0") + "/" + max.ToString("F0");
        }

        if (manaFill != null)
        {
            manaFill.fillAmount = max > 0f ? current / max : 0f;
        }
    }

    private void UpdateExperience(int level, int current, int next)
    {
        if (experienceText != null)
        {
            experienceText.text = "XP: " + current + "/" + next;
        }

        if (experienceFill != null)
        {
            experienceFill.fillAmount = next > 0 ? (float)current / next : 0f;
        }
    }

    private void UpdateLevel(int level)
    {
        if (levelText != null)
        {
            levelText.text = "Level: " + level;
        }
    }
}
