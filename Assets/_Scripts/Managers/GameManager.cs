using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Player References")]
    [SerializeField] private GameObject player;
    [SerializeField] private Camera playerCamera;
    [SerializeField] private Inventory playerInventory;
    [SerializeField] private PlayerStats playerStats;
    [SerializeField] private FPSController fpsController;
    [SerializeField] private AbilityManager abilityManager;
    [SerializeField] private TalentManager talentManager;
    [SerializeField] private PlayerWeaponInventory weaponInventory;

    [Header("World Managers")]
    [SerializeField] private QuestManager questManager;
    [SerializeField] private LevelSystem levelSystem;
    [SerializeField] private UIManager uiManager;
    [SerializeField] private CraftingSystem craftingSystem;

    [Header("Lifetime")]
    [SerializeField] private bool dontDestroyOnLoad;

    public GameObject Player => player;
    public Camera PlayerCamera => playerCamera;
    public Inventory PlayerInventory => playerInventory;
    public PlayerStats PlayerStats => playerStats;
    public FPSController FPSController => fpsController;
    public AbilityManager AbilityManager => abilityManager;
    public TalentManager TalentManager => talentManager;
    public PlayerWeaponInventory WeaponInventory => weaponInventory;
    public QuestManager QuestManager => questManager;
    public LevelSystem LevelSystem => levelSystem;
    public UIManager UIManager => uiManager;
    public CraftingSystem CraftingSystem => craftingSystem;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetSingleton()
    {
        Instance = null;
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (dontDestroyOnLoad)
        {
            DontDestroyOnLoad(gameObject);
        }

        CachePlayerReferences();
        CacheManagerReferences();
    }

    private void Start()
    {
        InitializeSystemsInOrder();
        SubscribeQuestEvents();
        SubscribePlayerStateEvents();
    }

    private void OnDestroy()
    {
        if (Instance != this)
        {
            return;
        }

        UnsubscribeQuestEvents();
        UnsubscribePlayerStateEvents();
        Instance = null;
    }

    private void CachePlayerReferences()
    {
        if (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player");
        }

        if (player == null)
        {
            Debug.LogError("GameManager could not find a Player object. Assign it or set the Player tag.", this);
            return;
        }

        if (playerInventory == null)
        {
            playerInventory = player.GetComponent<Inventory>();
        }

        if (playerStats == null)
        {
            playerStats = player.GetComponent<PlayerStats>();
        }

        if (fpsController == null)
        {
            fpsController = player.GetComponent<FPSController>();
        }

        if (abilityManager == null)
        {
            abilityManager = player.GetComponent<AbilityManager>();
        }

        if (talentManager == null)
        {
            talentManager = player.GetComponent<TalentManager>();
        }

        if (weaponInventory == null)
        {
            weaponInventory = player.GetComponent<PlayerWeaponInventory>();
        }

        if (playerCamera == null)
        {
            playerCamera = player.GetComponentInChildren<Camera>();
        }
    }

    private void CacheManagerReferences()
    {
        if (questManager == null)
        {
            questManager = FindObjectOfType<QuestManager>();
        }

        if (levelSystem == null)
        {
            levelSystem = FindObjectOfType<LevelSystem>();
        }

        if (uiManager == null)
        {
            uiManager = FindObjectOfType<UIManager>();
        }

        if (craftingSystem == null)
        {
            craftingSystem = FindObjectOfType<CraftingSystem>();
        }
    }

    private void InitializeSystemsInOrder()
    {
        // Required order from the lab: inventory -> stats -> abilities -> talents -> quests.
        if (playerInventory != null)
        {
            playerInventory.Initialize();
        }

        if (playerStats != null)
        {
            playerStats.Initialize();
        }

        if (abilityManager != null)
        {
            abilityManager.Initialize(playerStats, playerCamera);
        }

        if (talentManager != null)
        {
            talentManager.Initialize(playerStats);
        }

        if (levelSystem != null)
        {
            levelSystem.Initialize(talentManager);
        }

        if (questManager != null)
        {
            questManager.Initialize(playerInventory, levelSystem, talentManager);
        }

        if (craftingSystem != null)
        {
            craftingSystem.Initialize(playerInventory);
        }

        if (weaponInventory != null)
        {
            weaponInventory.Initialize(playerCamera, playerStats);
        }
    }

    private void SubscribeQuestEvents()
    {
        if (questManager == null)
        {
            return;
        }

        if (playerInventory != null)
        {
            playerInventory.OnItemAdded -= questManager.OnItemCollected;
            playerInventory.OnItemAdded += questManager.OnItemCollected;
        }

        Enemy.OnEnemyKilled -= questManager.OnEnemyKilled;
        Enemy.OnEnemyKilled += questManager.OnEnemyKilled;

        GameEvents.NpcTalkedTo -= questManager.OnTalkToNPC;
        GameEvents.NpcTalkedTo += questManager.OnTalkToNPC;
    }

    private void UnsubscribeQuestEvents()
    {
        if (questManager == null)
        {
            return;
        }

        if (playerInventory != null)
        {
            playerInventory.OnItemAdded -= questManager.OnItemCollected;
        }

        Enemy.OnEnemyKilled -= questManager.OnEnemyKilled;
        GameEvents.NpcTalkedTo -= questManager.OnTalkToNPC;
    }

    private void SubscribePlayerStateEvents()
    {
        if (playerStats != null)
        {
            playerStats.Died -= HandlePlayerDied;
            playerStats.Died += HandlePlayerDied;
        }

        if (abilityManager != null)
        {
            abilityManager.SelectedAbilityChanged -= HandleSelectedAbilityChanged;
            abilityManager.SelectedAbilityChanged += HandleSelectedAbilityChanged;
        }

        if (weaponInventory != null)
        {
            weaponInventory.ActiveWeaponChanged -= HandleActiveWeaponChanged;
            weaponInventory.ActiveWeaponChanged += HandleActiveWeaponChanged;
        }
    }

    private void UnsubscribePlayerStateEvents()
    {
        if (playerStats != null)
        {
            playerStats.Died -= HandlePlayerDied;
        }

        if (abilityManager != null)
        {
            abilityManager.SelectedAbilityChanged -= HandleSelectedAbilityChanged;
        }

        if (weaponInventory != null)
        {
            weaponInventory.ActiveWeaponChanged -= HandleActiveWeaponChanged;
        }
    }

    private void HandlePlayerDied()
    {
        if (uiManager != null)
        {
            uiManager.ShowDeathScreen();
        }
    }

    private void HandleSelectedAbilityChanged(int slotIndex, AbilityData ability)
    {
        if (weaponInventory != null)
        {
            weaponInventory.SetWeaponInputSuppressed(ability != null);
        }
    }

    private void HandleActiveWeaponChanged(int slotIndex, Weapon weapon)
    {
        if (abilityManager != null && abilityManager.HasSelectedAbility)
        {
            abilityManager.ClearSelectedAbility();
        }
        else if (weaponInventory != null)
        {
            weaponInventory.SetWeaponInputSuppressed(false);
        }
    }
}
