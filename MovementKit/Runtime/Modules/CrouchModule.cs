using UnityEngine;
using UnityEngine.InputSystem;

namespace Nathnael.MovementKit
{
    /// <summary>Reads Player/Crouch, adjusts controller height, and contributes a speed reduction.</summary>
    [RequireComponent(typeof(CharacterController), typeof(MovementSpeed))]
    [DisallowMultipleComponent]
    public sealed class CrouchModule : MonoBehaviour
    {
        private const float DefaultCrouchHeight = 1.2f;
        private const float DefaultSpeedMultiplier = 0.5f;

        [Header("Crouch")]
        [Tooltip("Optional shared values. Leave empty to use this module's built-in defaults.")]
        [SerializeField] private MovementSettings settings;

        private CharacterController controller;
        private MovementSpeed movementSpeed;
        private InputAction crouchAction;
        private float standingHeight;
        private Vector3 standingCenter;
        private bool crouching;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            movementSpeed = GetComponent<MovementSpeed>();
            standingHeight = controller.height;
            standingCenter = controller.center;
            crouchAction = InputActionLookup.Find("Player/Crouch", this);
            ConfigureMultiplier();
        }

        private void Update()
        {
            bool shouldCrouch = crouchAction != null && crouchAction.IsPressed();
            if (shouldCrouch != crouching)
            {
                SetCrouching(shouldCrouch);
            }
        }

        private void OnDisable()
        {
            if (controller != null && crouching)
            {
                controller.height = standingHeight;
                controller.center = standingCenter;
            }

            if (movementSpeed != null)
            {
                movementSpeed.SetCrouching(false);
            }

            crouching = false;
        }

        /// <summary>Assigns shared values to this module.</summary>
        public void ApplySettings(MovementSettings value)
        {
            settings = value;
            ConfigureMultiplier();
        }

        private void SetCrouching(bool value)
        {
            crouching = value;
            movementSpeed.SetCrouching(value);

            if (value)
            {
                float requestedHeight = settings != null ? settings.crouchHeight : DefaultCrouchHeight;
                controller.height = Mathf.Clamp(requestedHeight, controller.radius * 2f, standingHeight);
                controller.center = standingCenter + Vector3.up * ((controller.height - standingHeight) * 0.5f);
            }
            else
            {
                controller.height = standingHeight;
                controller.center = standingCenter;
            }
        }

        private void ConfigureMultiplier()
        {
            if (movementSpeed != null)
            {
                float multiplier = settings != null
                    ? settings.crouchSpeedMultiplier
                    : DefaultSpeedMultiplier;
                movementSpeed.ConfigureCrouch(multiplier);
            }
        }
    }
}
