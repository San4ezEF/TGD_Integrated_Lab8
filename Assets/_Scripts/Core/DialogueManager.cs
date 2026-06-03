using UnityEngine;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance { get; private set; }

    [Header("UI")]
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private Text npcText;
    [SerializeField] private Transform responseContainer;
    [SerializeField] private Button responseButtonPrefab;
    [SerializeField] private string closeButtonText = "Close";

    [Header("Rules")]
    [SerializeField] private Inventory playerInventory;
    [SerializeField] private bool hideUnavailableResponses = true;
    [SerializeField] private bool controlCursorDuringDialogue = true;
    [SerializeField] private bool pauseGameDuringDialogue = true;

    private DialogueNode currentNode;
    private CursorLockMode previousCursorLockMode;
    private bool previousCursorVisible;
    private float previousTimeScale = 1f;

    public bool IsDialogueActive => currentNode != null;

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

        if (dialoguePanel != null)
        {
            dialoguePanel.SetActive(false);
        }
    }

    private void Start()
    {
        if (playerInventory == null && GameManager.Instance != null)
        {
            playerInventory = GameManager.Instance.PlayerInventory;
        }
    }

    public void StartDialogue(DialogueNode startNode)
    {
        if (startNode == null)
        {
            Debug.LogWarning("Dialogue start node is not assigned.", this);
            return;
        }

        if (!ValidateUiReferences())
        {
            return;
        }

        if (!IsDialogueActive)
        {
            EnterDialogueMode();
        }

        currentNode = startNode;
        dialoguePanel.SetActive(true);
        ShowNode(currentNode);
    }

    public void EndDialogue()
    {
        bool wasActive = IsDialogueActive;

        ClearResponseButtons();

        if (dialoguePanel != null)
        {
            dialoguePanel.SetActive(false);
        }

        currentNode = null;

        if (wasActive)
        {
            ExitDialogueMode();
        }
    }

    private void ShowNode(DialogueNode node)
    {
        if (node == null)
        {
            EndDialogue();
            return;
        }

        if (!ValidateUiReferences())
        {
            return;
        }

        npcText.text = node.NpcLine;
        ClearResponseButtons();

        int visibleResponses = 0;

        foreach (DialogueResponse response in node.Responses)
        {
            bool isAvailable = response.IsAvailable(playerInventory);

            if (!isAvailable && hideUnavailableResponses)
            {
                continue;
            }

            CreateResponseButton(response, isAvailable);
            visibleResponses++;
        }

        if (visibleResponses == 0)
        {
            CreateCloseButton();
        }
    }

    private void CreateResponseButton(DialogueResponse response, bool isAvailable)
    {
        Button button = Instantiate(responseButtonPrefab, responseContainer);
        button.gameObject.SetActive(true);
        button.interactable = isAvailable;

        Text label = button.GetComponentInChildren<Text>(true);
        if (label != null)
        {
            label.text = string.IsNullOrWhiteSpace(response.ResponseText) ? "..." : response.ResponseText;
        }

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() => OnResponseSelected(response));
    }

    private void CreateCloseButton()
    {
        Button button = Instantiate(responseButtonPrefab, responseContainer);
        button.gameObject.SetActive(true);

        Text label = button.GetComponentInChildren<Text>(true);
        if (label != null)
        {
            label.text = closeButtonText;
        }

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(EndDialogue);
    }

    private void OnResponseSelected(DialogueResponse response)
    {
        if (response == null)
        {
            EndDialogue();
            return;
        }

        response.ApplyActions(playerInventory);

        DialogueNode nextNode = response.NextNode;

        if (response.CloseDialogueOnSelect || nextNode == null)
        {
            EndDialogue();
            return;
        }

        currentNode = nextNode;
        ShowNode(currentNode);
    }

    private bool ValidateUiReferences()
    {
        bool isValid = dialoguePanel != null
            && npcText != null
            && responseContainer != null
            && responseButtonPrefab != null;

        if (!isValid)
        {
            Debug.LogError("DialogueManager UI references are not fully assigned.", this);
        }

        return isValid;
    }

    private void CaptureCursorState()
    {
        if (!controlCursorDuringDialogue)
        {
            return;
        }

        previousCursorLockMode = Cursor.lockState;
        previousCursorVisible = Cursor.visible;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void RestoreCursorState()
    {
        if (!controlCursorDuringDialogue)
        {
            return;
        }

        Cursor.lockState = previousCursorLockMode;
        Cursor.visible = previousCursorVisible;
    }

    private void EnterDialogueMode()
    {
        previousTimeScale = Time.timeScale;

        if (pauseGameDuringDialogue)
        {
            Time.timeScale = 0f;
        }

        CaptureCursorState();
    }

    private void ExitDialogueMode()
    {
        if (pauseGameDuringDialogue)
        {
            Time.timeScale = previousTimeScale;
        }

        RestoreCursorState();
    }

    private void ClearResponseButtons()
    {
        if (responseContainer == null)
        {
            return;
        }

        for (int i = responseContainer.childCount - 1; i >= 0; i--)
        {
            Destroy(responseContainer.GetChild(i).gameObject);
        }
    }
}
