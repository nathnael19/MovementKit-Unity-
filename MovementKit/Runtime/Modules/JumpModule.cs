using UnityEngine;
using UnityEngine.InputSystem;

namespace Nathnael.MovementKit
{
    /// <summary>Reads Player/Jump and applies jump velocity and manual gravity.</summary>
    [RequireComponent(typeof(CharacterController))]
    [DisallowMultipleComponent]
    public sealed class JumpModule : MonoBehaviour
    {
        private const float DefaultJumpHeight = 2f;
        private const float DefaultGravity = -9.81f;
        private const float GroundedVelocity = -2f;

        [Header("Jump")]
        [Tooltip("Optional shared values. Leave empty to use this module's built-in defaults.")]
        [SerializeField] private MovementSettings settings;

        private CharacterController controller;
        private InputAction jumpAction;
        private float verticalVelocity;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            jumpAction = InputActionLookup.Find("Player/Jump", this);
        }

        private void Update()
        {
            float gravity = settings != null ? settings.gravity : DefaultGravity;
            float jumpHeight = settings != null ? settings.jumpHeight : DefaultJumpHeight;

            if (controller.isGrounded && verticalVelocity < 0f)
            {
                verticalVelocity = GroundedVelocity;
            }

            if (jumpAction != null && jumpAction.WasPressedThisFrame() && controller.isGrounded)
            {
                verticalVelocity = Mathf.Sqrt(Mathf.Max(0f, jumpHeight) * -2f * gravity);
            }

            verticalVelocity += gravity * Time.deltaTime;
            controller.Move(Vector3.up * (verticalVelocity * Time.deltaTime));
        }

        /// <summary>Assigns shared values to this module.</summary>
        public void ApplySettings(MovementSettings value)
        {
            settings = value;
        }
    }
}
