using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("Panels")]
    public GameObject inventoryPanel;
    public GameObject craftingPanel;
    public GameObject questPanel;
    public GameObject talentPanel;
    public GameObject pausePanel;
    public GameObject deathPanel;

    [Header("Input")]
    public KeyCode inventoryKey = KeyCode.I;
    public KeyCode craftingKey = KeyCode.C;
    public KeyCode questKey = KeyCode.J;
    public KeyCode talentKey = KeyCode.K;
    public KeyCode closeKey = KeyCode.Escape;

    [Header("Cursor")]
    public bool lockCursorWhenGameplayStarts = true;

    private GameObject currentOpen;
    private bool deathScreenOpen;

    public GameObject CurrentOpen => currentOpen;
    public bool IsAnyPanelOpen => currentOpen != null;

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
        CloseAllPanelsWithoutResuming();
    }

    private void Start()
    {
        ResumeGameplayCursor();
    }

    private void Update()
    {
        if (Input.GetKeyDown(inventoryKey))
        {
            TogglePanel(inventoryPanel);
        }

        if (Input.GetKeyDown(craftingKey))
        {
            TogglePanel(craftingPanel);
        }

        if (Input.GetKeyDown(questKey))
        {
            TogglePanel(questPanel);
        }

        if (Input.GetKeyDown(talentKey))
        {
            TogglePanel(talentPanel);
        }

        if (deathScreenOpen)
        {
            return;
        }

        if (Input.GetKeyDown(closeKey))
        {
            if (currentOpen != null)
            {
                CloseCurrent();
            }
            else
            {
                OpenPausePanel();
            }
        }
    }

    public void TogglePanel(GameObject panel)
    {
        if (panel == null)
        {
            return;
        }

        if (currentOpen == panel)
        {
            CloseCurrent();
        }
        else
        {
            OpenPanel(panel);
        }
    }

    public void OpenPanel(GameObject panel)
    {
        if (panel == null)
        {
            return;
        }

        CloseAllPanelsWithoutResuming();
        panel.SetActive(true);
        currentOpen = panel;
        PauseGameplayCursor();
    }

    public void OpenPausePanel()
    {
        OpenPanel(pausePanel);
    }

    public void CloseCurrent()
    {
        if (deathScreenOpen)
        {
            return;
        }

        if (currentOpen != null)
        {
            currentOpen.SetActive(false);
            currentOpen = null;
        }

        ResumeGameplayCursor();
    }

    public void ShowDeathScreen()
    {
        CloseAllPanelsWithoutResuming();
        deathScreenOpen = true;

        if (deathPanel != null)
        {
            deathPanel.SetActive(true);
            currentOpen = deathPanel;
        }

        PauseGameplayCursor();
    }

    public void RestartCurrentScene()
    {
        Time.timeScale = 1f;
        deathScreenOpen = false;
        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.buildIndex);
    }

    public void ExitGame()
    {
        Time.timeScale = 1f;

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void CloseAllPanelsWithoutResuming()
    {
        SetPanelActive(inventoryPanel, false);
        SetPanelActive(craftingPanel, false);
        SetPanelActive(questPanel, false);
        SetPanelActive(talentPanel, false);
        SetPanelActive(pausePanel, false);
        SetPanelActive(deathPanel, false);
        currentOpen = null;
        deathScreenOpen = false;
    }

    private static void SetPanelActive(GameObject panel, bool active)
    {
        if (panel != null)
        {
            panel.SetActive(active);
        }
    }

    private static void PauseGameplayCursor()
    {
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void ResumeGameplayCursor()
    {
        Time.timeScale = 1f;

        if (lockCursorWhenGameplayStarts)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }
}
