using UnityEngine;
using UnityEngine.InputSystem;

namespace Nathnael.MovementKit
{
    /// <summary>Reads Player/Move, moves the controller horizontally, and turns toward travel.</summary>
    [RequireComponent(typeof(CharacterController), typeof(MovementSpeed))]
    [DisallowMultipleComponent]
    public sealed class MoveModule : MonoBehaviour
    {
        private const float DefaultSpeed = 5f;
        private const float DefaultTurnSpeed = 10f;

        [Header("Movement")]
        [Tooltip("Optional shared values. Leave empty to use this module's built-in defaults.")]
        [SerializeField] private MovementSettings settings;

        [Tooltip("Use the main camera's horizontal forward and right directions for movement.")]
        [SerializeField] private bool cameraRelative = true;

        private CharacterController controller;
        private MovementSpeed movementSpeed;
        private InputAction moveAction;
        private Camera mainCamera;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            movementSpeed = GetComponent<MovementSpeed>();
            mainCamera = Camera.main;
            moveAction = InputActionLookup.Find("Player/Move", this);
        }

        private void Update()
        {
            if (moveAction == null)
            {
                return;
            }

            Vector2 input = moveAction.ReadValue<Vector2>();
            Vector3 direction = new Vector3(input.x, 0f, input.y);
            if (cameraRelative && mainCamera != null)
            {
                Vector3 forward = mainCamera.transform.forward;
                Vector3 right = mainCamera.transform.right;
                forward.y = 0f;
                right.y = 0f;
                direction = forward.normalized * input.y + right.normalized * input.x;
            }

            direction = Vector3.ClampMagnitude(direction, 1f);
            if (direction.sqrMagnitude > 0.0001f)
            {
                float turnSpeed = settings != null ? settings.turnSpeed : DefaultTurnSpeed;
                Quaternion targetRotation = Quaternion.LookRotation(direction, Vector3.up);
                transform.rotation = Quaternion.Slerp(
                    transform.rotation, targetRotation, turnSpeed * Time.deltaTime);
            }

            float speed = settings != null ? settings.moveSpeed : DefaultSpeed;
            controller.Move(direction * (speed * movementSpeed.Multiplier * Time.deltaTime));
        }

        /// <summary>Assigns shared values to this module.</summary>
        public void ApplySettings(MovementSettings value)
        {
            settings = value;
        }
    }
}
