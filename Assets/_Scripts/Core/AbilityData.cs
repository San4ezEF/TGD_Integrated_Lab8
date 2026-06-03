using UnityEngine;

[CreateAssetMenu(fileName = "NewAbility", menuName = "TGD/Abilities/Ability Data")]
public class AbilityData : ScriptableObject
{
    [Header("Identity")]
    public string abilityName = "New Ability";
    public Sprite icon;

    [Header("Stats")]
    [Min(0f)] public float cooldown = 3f;
    [Min(0f)] public float manaCost = 10f;
    [Min(0f)] public float damage = 20f;
    [Min(0.1f)] public float range = 10f;
    public bool addPlayerDamageStat = true;

    [Header("Visual And Audio")]
    public GameObject effectPrefab;
    public AudioClip castSound;

    public string DisplayName => string.IsNullOrWhiteSpace(abilityName) ? name : abilityName;

    private void OnValidate()
    {
        if (string.IsNullOrWhiteSpace(abilityName))
        {
            abilityName = name;
        }

        cooldown = Mathf.Max(0f, cooldown);
        manaCost = Mathf.Max(0f, manaCost);
        damage = Mathf.Max(0f, damage);
        range = Mathf.Max(0.1f, range);
    }
}
