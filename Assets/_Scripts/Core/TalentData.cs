using UnityEngine;

public enum StatType
{
    Health,
    Mana,
    Damage,
    Speed,
    JumpForce,
    ManaRegeneration,
    HealthRegeneration
}

public enum TalentModifierType
{
    Flat,
    PercentAdd,
    PercentMultiply
}

[System.Serializable]
public class TalentModifier
{
    public StatType stat = StatType.Health;
    public TalentModifierType modifierType = TalentModifierType.Flat;
    public float value;
}

[CreateAssetMenu(fileName = "NewTalent", menuName = "TGD/Talents/Talent Data")]
public class TalentData : ScriptableObject
{
    [Header("Identity")]
    public string talentId;
    public string talentName = "New Talent";
    public Sprite icon;
    [TextArea(2, 5)] public string description;

    [Header("Gameplay")]
    public TalentModifier[] modifiers = new TalentModifier[0];
    public TalentData[] prerequisites = new TalentData[0];
    [Min(1)] public int talentPointCost = 1;

    [Header("UI")]
    public Vector2 uiPosition;

    public string TalentId => string.IsNullOrWhiteSpace(talentId) ? name : talentId;
    public string DisplayName => string.IsNullOrWhiteSpace(talentName) ? name : talentName;

    private void OnValidate()
    {
        if (string.IsNullOrWhiteSpace(talentId))
        {
            talentId = name;
        }

        if (string.IsNullOrWhiteSpace(talentName))
        {
            talentName = name;
        }

        talentPointCost = Mathf.Max(1, talentPointCost);
    }
}
