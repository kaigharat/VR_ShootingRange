
using UnityEngine;
using Simbott.InputSystem;

namespace Simbott.InputSystem
{
    [RequireComponent(typeof(CharacterController))]
    public class DesktopPlayerMotor : MonoBehaviour
    {
        [Header("Input")]
        [SerializeField] private MonoBehaviour inputSource;

        [Header("Camera")]
        [SerializeField] private Transform playerCamera;

        [Header("Movement")]
        [SerializeField] private float moveSpeed = 4.5f;
        [SerializeField] private float gravity = -20f;

        [Header("Mouse Look")]
        [SerializeField] private float mouseSensitivity = 2f;
        [SerializeField] private float minimumPitch = -80f;
        [SerializeField] private float maximumPitch = 80f;

        private CharacterController controller;
        private IPlayerInput playerInput;

        private float verticalVelocity;
        private float cameraPitch;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            playerInput = inputSource as IPlayerInput;

            if (playerInput == null)
            {
                Debug.LogError(
                    "DesktopPlayerMotor: Invalid input source.",
                    this
                );
                enabled = false;
                return;
            }

            if (playerCamera == null)
            {
                Debug.LogError(
                    "DesktopPlayerMotor: Camera not assigned.",
                    this
                );
                enabled = false;
            }
        }

        private void Start()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private void Update()
        {
            if (playerInput == null || controller == null)
                return;

            HandleMouseLook();
            HandleMovement();

            if (playerInput.PausePressed)
            {
                Cursor.lockState =
                    Cursor.lockState == CursorLockMode.Locked
                    ? CursorLockMode.None
                    : CursorLockMode.Locked;

                Cursor.visible =
                    Cursor.lockState != CursorLockMode.Locked;
            }
        }

        private void HandleMouseLook()
        {
            if (Cursor.lockState != CursorLockMode.Locked)
                return;

            Vector2 look = playerInput.Look;

            float mouseX = look.x * mouseSensitivity;
            float mouseY = look.y * mouseSensitivity;

            transform.Rotate(
                Vector3.up * mouseX,
                Space.Self
            );

            cameraPitch -= mouseY;

            cameraPitch = Mathf.Clamp(
                cameraPitch,
                minimumPitch,
                maximumPitch
            );

            playerCamera.localRotation =
                Quaternion.Euler(cameraPitch, 0f, 0f);
        }

        private void HandleMovement()
        {
            Vector2 movement = Vector2.ClampMagnitude(
                playerInput.Move, 1f
            );

            Vector3 direction =
                transform.right * movement.x +
                transform.forward * movement.y;

            if (controller.isGrounded && verticalVelocity < 0f)
                verticalVelocity = -2f;

            verticalVelocity += gravity * Time.deltaTime;

            Vector3 velocity =
                direction * moveSpeed +
                Vector3.up * verticalVelocity;

            controller.Move(velocity * Time.deltaTime);
        }

        private void OnDisable()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}
