using UnityEngine;

namespace Nathnael.MovementKit
{
    /// <summary>Combines independent speed changes without coupling movement modules to one another.</summary>
    [DisallowMultipleComponent]
    public sealed class MovementSpeed : MonoBehaviour
    {
        private float sprintMultiplier = 1.5f;
        private float crouchMultiplier = 0.5f;
        private bool sprinting;
        private bool crouching;

        internal float Multiplier =>
            (sprinting ? sprintMultiplier : 1f) * (crouching ? crouchMultiplier : 1f);

        internal void ConfigureSprint(float multiplier)
        {
            sprintMultiplier = Mathf.Max(1f, multiplier);
        }

        internal void ConfigureCrouch(float multiplier)
        {
            crouchMultiplier = Mathf.Clamp(multiplier, 0.1f, 1f);
        }

        internal void SetSprinting(bool value)
        {
            sprinting = value;
        }

        internal void SetCrouching(bool value)
        {
            crouching = value;
        }
    }
}
