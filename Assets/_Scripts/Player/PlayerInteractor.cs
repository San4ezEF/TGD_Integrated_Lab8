using UnityEngine;
using UnityEngine.UI;

public class PlayerInteractor : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] private KeyCode interactKey = KeyCode.E;

    [Header("Raycast")]
    [SerializeField] private Camera playerCamera;
    [SerializeField, Min(0.1f)] private float interactDistance = 3f;
    [SerializeField] private LayerMask interactableLayers = ~0;

    [Header("Optional UI")]
    [SerializeField] private Text promptText;

    private IInteractable currentInteractable;

    private void Awake()
    {
        if (playerCamera == null)
        {
            playerCamera = GetComponentInChildren<Camera>();
        }
    }

    private void Update()
    {
        if (Time.timeScale == 0f)
        {
            SetPrompt(string.Empty);
            return;
        }

        FindInteractable();
        SetPrompt(currentInteractable != null ? "E - " + currentInteractable.InteractionPrompt : string.Empty);

        if (currentInteractable != null && Input.GetKeyDown(interactKey))
        {
            currentInteractable.Interact(gameObject);
        }
    }

    private void FindInteractable()
    {
        currentInteractable = null;

        if (playerCamera == null)
        {
            return;
        }

        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        if (!Physics.Raycast(ray, out RaycastHit hit, interactDistance, interactableLayers, QueryTriggerInteraction.Collide))
        {
            return;
        }

        IInteractable interactable = hit.collider.GetComponentInParent<IInteractable>();
        if (interactable != null && !string.IsNullOrWhiteSpace(interactable.InteractionPrompt))
        {
            currentInteractable = interactable;
        }
    }

    private void SetPrompt(string message)
    {
        if (promptText == null)
        {
            return;
        }

        promptText.text = message;
        promptText.gameObject.SetActive(!string.IsNullOrEmpty(message));
    }
}
