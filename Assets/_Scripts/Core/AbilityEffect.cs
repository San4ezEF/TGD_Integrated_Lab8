using UnityEngine;

public abstract class AbilityEffect : MonoBehaviour
{
    protected AbilityData data;
    protected Vector3 targetPosition;
    protected GameObject caster;
    protected float runtimeDamage;

    public bool IsInitialized { get; private set; }

    public void Initialize(AbilityData abilityData, Vector3 target, GameObject source, float damage)
    {
        data = abilityData;
        targetPosition = target;
        caster = source;
        runtimeDamage = Mathf.Max(0f, damage);
        IsInitialized = true;

        Execute();
    }

    protected abstract void Execute();
}
