using UnityEngine;
using UnityEngine.InputSystem;

namespace Nathnael.MovementKit
{
    /// <summary>Looks up project-wide actions and reports setup problems before modules use them.</summary>
    internal static class InputActionLookup
    {
        private const string SetupHint =
            "Assign an Input Actions asset under Project Settings > Input System Package > Default Actions. " +
            "It must contain the Player action map and the requested action.";

        internal static InputAction Find(string actionPath, Object context)
        {
            InputActionAsset actions = InputSystem.actions;
            if (actions == null)
            {
                Debug.LogError(
                    $"MovementKit: Cannot find '{actionPath}' because no project-wide Input Actions asset is assigned. {SetupHint}",
                    context);
                return null;
            }

            InputAction action = actions.FindAction(actionPath, throwIfNotFound: false);
            if (action == null)
            {
                Debug.LogError(
                    $"MovementKit: The project-wide Input Actions asset has no '{actionPath}' action. {SetupHint}",
                    context);
                return null;
            }

            action.Enable();
            return action;
        }
    }
}
