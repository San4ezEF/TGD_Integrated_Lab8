using System;
using System.Collections;
using UnityEngine;

[Serializable]
public class ItemDrop
{
    public ItemData item;
    [Min(1)] public int amount = 1;
    [UnityEngine.RangeAttribute(0f, 1f)] public float chance = 1f;
    public GameObject pickupPrefab;
}

public class Enemy : MonoBehaviour, IInteractable
{
    public static event Action<string> OnEnemyKilled;

    [Header("Identity")]
    public string enemyType = "Goblin";
    [SerializeField] private string interactionPrompt = "Attack";
    [SerializeField] private bool allowDebugInteractKill;

    [Header("Stats")]
    [Min(1f)] public float maxHealth = 30f;
    [SerializeField] private float currentHealth;
    [Min(0)] public int experienceReward = 10;

    [Header("Contact Damage")]
    [Min(0f)] public float contactDamage = 10f;
    [Min(0.1f)] public float contactDamageCooldown = 1f;

    [Header("Respawn")]
    public bool respawnAfterDeath = true;
    [Min(0.1f)] public float respawnDelay = 8f;

    [Header("Loot")]
    [SerializeField] private ItemDrop[] dropItems = new ItemDrop[0];
    [SerializeField] private bool addLootDirectlyToPlayerInventory = true;
    [SerializeField] private Transform lootSpawnPoint;

    private bool isDead;
    private Renderer[] cachedRenderers;
    private Collider[] cachedColliders;
    private Vector3 spawnPosition;
    private Quaternion spawnRotation;
    private float nextContactDamageTime;

    public string InteractionPrompt => allowDebugInteractKill ? interactionPrompt : string.Empty;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStaticEvents()
    {
        OnEnemyKilled = null;
    }

    private void Awake()
    {
        cachedRenderers = GetComponentsInChildren<Renderer>(true);
        cachedColliders = GetComponentsInChildren<Collider>(true);
        spawnPosition = transform.position;
        spawnRotation = transform.rotation;
        currentHealth = currentHealth > 0f ? Mathf.Min(currentHealth, maxHealth) : maxHealth;
    }

    public void TakeDamage(float dmg)
    {
        if (isDead || dmg <= 0f)
        {
            return;
        }

        currentHealth -= dmg;

        if (currentHealth <= 0f)
        {
            Die();
        }
    }

    public void Interact(GameObject interactor)
    {
        if (!allowDebugInteractKill)
        {
            return;
        }

        TakeDamage(currentHealth);
    }

    private void Die()
    {
        if (isDead)
        {
            return;
        }

        isDead = true;
        DropLoot();

        if (OnEnemyKilled != null)
        {
            OnEnemyKilled.Invoke(enemyType);
        }
        else
        {
            // Fallback for test scenes without GameManager event wiring.
            QuestManager.Instance?.OnEnemyKilled(enemyType);
        }

        if (experienceReward > 0 && GameManager.Instance != null && GameManager.Instance.LevelSystem != null)
        {
            GameManager.Instance.LevelSystem.AddExperience(experienceReward);
        }

        if (respawnAfterDeath)
        {
            SetAliveVisualState(false);
            StartCoroutine(RespawnRoutine());
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private IEnumerator RespawnRoutine()
    {
        yield return new WaitForSeconds(respawnDelay);

        transform.SetPositionAndRotation(spawnPosition, spawnRotation);
        currentHealth = maxHealth;
        isDead = false;
        SetAliveVisualState(true);
    }

    private void OnCollisionStay(Collision collision)
    {
        TryDamagePlayer(collision.gameObject);
    }

    private void OnTriggerStay(Collider other)
    {
        TryDamagePlayer(other.gameObject);
    }

    private void TryDamagePlayer(GameObject target)
    {
        if (isDead || contactDamage <= 0f || target == null || Time.time < nextContactDamageTime)
        {
            return;
        }

        if (!target.CompareTag("Player") && target.GetComponentInParent<PlayerStats>() == null)
        {
            return;
        }

        PlayerStats stats = target.GetComponentInParent<PlayerStats>();
        if (stats == null)
        {
            return;
        }

        stats.TakeDamage(contactDamage);
        nextContactDamageTime = Time.time + contactDamageCooldown;
    }

    private void SetAliveVisualState(bool isAlive)
    {
        if (cachedRenderers != null)
        {
            for (int i = 0; i < cachedRenderers.Length; i++)
            {
                if (cachedRenderers[i] != null)
                {
                    cachedRenderers[i].enabled = isAlive;
                }
            }
        }

        if (cachedColliders != null)
        {
            for (int i = 0; i < cachedColliders.Length; i++)
            {
                if (cachedColliders[i] != null)
                {
                    cachedColliders[i].enabled = isAlive;
                }
            }
        }
    }

    private void DropLoot()
    {
        if (dropItems == null || dropItems.Length == 0)
        {
            return;
        }

        Inventory inventory = GameManager.Instance != null ? GameManager.Instance.PlayerInventory : null;
        Vector3 spawnPosition = lootSpawnPoint != null ? lootSpawnPoint.position : transform.position;

        for (int i = 0; i < dropItems.Length; i++)
        {
            ItemDrop drop = dropItems[i];
            if (drop == null || drop.item == null || UnityEngine.Random.value > drop.chance)
            {
                continue;
            }

            if (addLootDirectlyToPlayerInventory && inventory != null)
            {
                inventory.AddItem(drop.item, drop.amount);
                continue;
            }

            if (drop.pickupPrefab == null)
            {
                continue;
            }

            GameObject pickupObject = Instantiate(drop.pickupPrefab, spawnPosition, Quaternion.identity);
            ItemPickup pickup = pickupObject.GetComponent<ItemPickup>();
            if (pickup != null)
            {
                pickup.SetItem(drop.item, drop.amount);
            }
        }
    }

    private void OnValidate()
    {
        maxHealth = Mathf.Max(1f, maxHealth);
        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);
        contactDamage = Mathf.Max(0f, contactDamage);
        contactDamageCooldown = Mathf.Max(0.1f, contactDamageCooldown);
        respawnDelay = Mathf.Max(0.1f, respawnDelay);
    }
}
