using UnityEngine;

namespace Nathnael.MovementKit
{
    /// <summary>Shared movement values that can be reused by one or more characters.</summary>
    [CreateAssetMenu(menuName = "MovementKit/Settings", fileName = "MovementSettings")]
    public sealed class MovementSettings : ScriptableObject
    {
        [Header("Locomotion")]
        [Tooltip("Character movement speed in world units per second.")]
        [Min(0f)]
        public float moveSpeed = 5f;

        [Tooltip("Movement speed multiplier while sprinting.")]
        [Min(1f)]
        public float sprintMultiplier = 1.5f;

        [Tooltip("How quickly the character turns toward its movement direction.")]
        [Min(0f)]
        public float turnSpeed = 10f;

        [Header("Jump")]
        [Tooltip("Approximate vertical height reached by a jump, in world units.")]
        [Min(0f)]
        public float jumpHeight = 2f;

        [Tooltip("Downward acceleration in world units per second squared. Keep this negative.")]
        [Range(-50f, -0.1f)]
        public float gravity = -9.81f;

        [Header("Crouch")]
        [Tooltip("CharacterController height while crouching, in world units.")]
        [Min(0.1f)]
        public float crouchHeight = 1.2f;

        [Tooltip("Movement speed multiplier while crouching.")]
        [Range(0.1f, 1f)]
        public float crouchSpeedMultiplier = 0.5f;
    }
}
