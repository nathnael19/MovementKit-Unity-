using UnityEngine;
using UnityEngine.InputSystem;

namespace Nathnael.MovementKit
{
    /// <summary>Reads Player/Sprint and contributes a speed multiplier while held.</summary>
    [RequireComponent(typeof(MovementSpeed))]
    [DisallowMultipleComponent]
    public sealed class SprintModule : MonoBehaviour
    {
        private const float DefaultMultiplier = 1.5f;

        [Header("Sprint")]
        [Tooltip("Optional shared values. Leave empty to use this module's built-in default.")]
        [SerializeField] private MovementSettings settings;

        private MovementSpeed movementSpeed;
        private InputAction sprintAction;

        private void Awake()
        {
            movementSpeed = GetComponent<MovementSpeed>();
            sprintAction = InputActionLookup.Find("Player/Sprint", this);
            ConfigureMultiplier();
        }

        private void Update()
        {
            movementSpeed.SetSprinting(sprintAction != null && sprintAction.IsPressed());
        }

        private void OnDisable()
        {
            if (movementSpeed != null)
            {
                movementSpeed.SetSprinting(false);
            }
        }

        /// <summary>Assigns shared values to this module.</summary>
        public void ApplySettings(MovementSettings value)
        {
            settings = value;
            ConfigureMultiplier();
        }

        private void ConfigureMultiplier()
        {
            if (movementSpeed != null)
            {
                float multiplier = settings != null ? settings.sprintMultiplier : DefaultMultiplier;
                movementSpeed.ConfigureSprint(multiplier);
            }
        }
    }
}
