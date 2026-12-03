using System;
using UnityEngine;

namespace Nathnael.MovementKit
{
    /// <summary>Creates a CharacterController and configures the MovementKit modules.</summary>
    public static class MovementKit
    {
        /// <summary>Adds a controller, shared speed state, and all movement modules to a GameObject.</summary>
        public static GameObject AddMovement(GameObject target, MovementSettings settings = null)
        {
            ValidateTarget(target);
            EnsureController(target);
            EnsureSpeed(target);

            AddMove(target, settings);
            AddJump(target, settings);
            AddSprint(target, settings);
            AddCrouch(target, settings);
            return target;
        }

        /// <summary>Adds or configures horizontal movement on a GameObject.</summary>
        public static MoveModule AddMove(GameObject target, MovementSettings settings = null)
        {
            ValidateTarget(target);
            EnsureController(target);
            EnsureSpeed(target);
            MoveModule module = GetOrAdd<MoveModule>(target);
            module.ApplySettings(settings);
            return module;
        }

        /// <summary>Adds or configures jumping and manual gravity on a GameObject.</summary>
        public static JumpModule AddJump(GameObject target, MovementSettings settings = null)
        {
            ValidateTarget(target);
            EnsureController(target);
            JumpModule module = GetOrAdd<JumpModule>(target);
            module.ApplySettings(settings);
            return module;
        }

        /// <summary>Adds or configures sprinting on a GameObject.</summary>
        public static SprintModule AddSprint(GameObject target, MovementSettings settings = null)
        {
            ValidateTarget(target);
            EnsureSpeed(target);
            SprintModule module = GetOrAdd<SprintModule>(target);
            module.ApplySettings(settings);
            return module;
        }

        /// <summary>Adds or configures crouching on a GameObject.</summary>
        public static CrouchModule AddCrouch(GameObject target, MovementSettings settings = null)
        {
            ValidateTarget(target);
            EnsureController(target);
            EnsureSpeed(target);
            CrouchModule module = GetOrAdd<CrouchModule>(target);
            module.ApplySettings(settings);
            return module;
        }

        private static T GetOrAdd<T>(GameObject target) where T : Component
        {
            T component = target.GetComponent<T>();
            return component != null ? component : target.AddComponent<T>();
        }

        private static void EnsureController(GameObject target)
        {
            GetOrAdd<CharacterController>(target);
        }

        private static void EnsureSpeed(GameObject target)
        {
            GetOrAdd<MovementSpeed>(target);
        }

        private static void ValidateTarget(GameObject target)
        {
            if (target == null)
            {
                throw new ArgumentNullException(nameof(target), "MovementKit needs a non-null GameObject.");
            }
        }
    }
}
