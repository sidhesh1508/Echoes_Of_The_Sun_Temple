using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float lookSensitivity = 0.1f;
    [SerializeField] private float jumpHeight = 1.5f;
    [SerializeField] private float gravity = -20f;

    private CharacterController characterController;
    private InputSystem_Actions controls;
    private Transform playerCamera;

    private float cameraPitch;
    private float cameraYaw;
    private float verticalSpeed;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();

        Camera cameraComponent = GetComponentInChildren<Camera>();
        if (cameraComponent == null)
        {
            Debug.LogError("Player needs a child Camera.");
            enabled = false;
            return;
        }

        playerCamera = cameraComponent.transform;
        cameraYaw = playerCamera.localEulerAngles.y;
        controls = new InputSystem_Actions();
    }

    private void OnEnable()
    {
        if (controls != null)
            controls.Player.Enable();
    }

    private void OnDisable()
    {
        if (controls != null)
            controls.Player.Disable();
    }

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        Vector2 lookInput = controls.Player.Look.ReadValue<Vector2>();

        transform.Rotate(Vector3.up * lookInput.x * lookSensitivity);

        cameraPitch = Mathf.Clamp(
            cameraPitch - lookInput.y * lookSensitivity,
            -80f,
            80f
        );

        playerCamera.localRotation =
            Quaternion.Euler(cameraPitch, cameraYaw, 0f);

        Vector2 moveInput = controls.Player.Move.ReadValue<Vector2>();

        Vector3 forward = playerCamera.forward;
        forward.y = 0f;
        forward.Normalize();

        Vector3 right = playerCamera.right;
        right.y = 0f;
        right.Normalize();

        Vector3 horizontalMovement =
            (forward * moveInput.y + right * moveInput.x) * moveSpeed;

        if (characterController.isGrounded && verticalSpeed < 0f)
            verticalSpeed = -2f;

        if (controls.Player.Jump.WasPressedThisFrame()
            && characterController.isGrounded)
        {
            verticalSpeed = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        verticalSpeed += gravity * Time.deltaTime;

        Vector3 velocity = horizontalMovement;
        velocity.y = verticalSpeed;

        characterController.Move(velocity * Time.deltaTime);
    }
}