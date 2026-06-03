using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class FPSController : MonoBehaviour
{
    [Header("Movement")]
    public float walkSpeed = 5f;
    public float sprintMultiplier = 1.5f;
    public float crouchMultiplier = 0.5f;
    public float jumpHeight = 1.2f;
    public float gravity = -20f;
    public bool usePlayerStatsSpeed = true;
    public bool usePlayerStatsJumpForce = true;

    [Header("Look")]
    public Transform cameraRoot;
    public float mouseSensitivity = 2f;
    public float minPitch = -80f;
    public float maxPitch = 80f;

    [Header("Recoil")]
    public float recoilSnappiness = 14f;
    public float recoilReturnSpeed = 8f;
    public float maxRecoilPitch = 12f;
    public float maxRecoilYaw = 6f;

    private CharacterController characterController;
    private PlayerStats playerStats;
    private Vector2 currentRecoil;
    private Vector2 targetRecoil;
    private float verticalVelocity;
    private float pitch;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
        playerStats = GetComponent<PlayerStats>();

        if (cameraRoot == null)
        {
            Camera cameraInChildren = GetComponentInChildren<Camera>();
            cameraRoot = cameraInChildren != null ? cameraInChildren.transform : null;
        }
    }

    private void Update()
    {
        if (Time.timeScale == 0f)
        {
            return;
        }

        HandleLook();
        HandleMovement();
    }

    public void AddRecoil(float verticalKick, float horizontalKick)
    {
        targetRecoil.x = Mathf.Clamp(targetRecoil.x - verticalKick, -maxRecoilPitch, maxRecoilPitch);
        targetRecoil.y = Mathf.Clamp(targetRecoil.y + horizontalKick, -maxRecoilYaw, maxRecoilYaw);
    }

    private void HandleLook()
    {
        if (cameraRoot == null || Cursor.lockState != CursorLockMode.Locked)
        {
            return;
        }

        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        transform.Rotate(Vector3.up * mouseX);
        pitch = Mathf.Clamp(pitch - mouseY, minPitch, maxPitch);

        targetRecoil = Vector2.Lerp(targetRecoil, Vector2.zero, recoilReturnSpeed * Time.deltaTime);
        currentRecoil = Vector2.Lerp(currentRecoil, targetRecoil, recoilSnappiness * Time.deltaTime);
        cameraRoot.localRotation = Quaternion.Euler(pitch + currentRecoil.x, currentRecoil.y, 0f);
    }

    private void HandleMovement()
    {
        bool isGrounded = characterController.isGrounded;
        if (isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }

        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");
        Vector3 move = transform.right * horizontal + transform.forward * vertical;
        move = Vector3.ClampMagnitude(move, 1f);

        float currentSpeed = GetMovementSpeed();
        if (Input.GetKey(KeyCode.LeftShift))
        {
            currentSpeed *= sprintMultiplier;
        }

        if (Input.GetKey(KeyCode.LeftControl))
        {
            currentSpeed *= crouchMultiplier;
        }

        characterController.Move(move * currentSpeed * Time.deltaTime);

        if (isGrounded && Input.GetButtonDown("Jump"))
        {
            verticalVelocity = Mathf.Sqrt(GetJumpForce() * -2f * gravity);
        }

        verticalVelocity += gravity * Time.deltaTime;
        characterController.Move(Vector3.up * verticalVelocity * Time.deltaTime);
    }

    private float GetMovementSpeed()
    {
        return usePlayerStatsSpeed && playerStats != null ? playerStats.speed : walkSpeed;
    }

    private float GetJumpForce()
    {
        return usePlayerStatsJumpForce && playerStats != null ? playerStats.jumpForce : jumpHeight;
    }
}
