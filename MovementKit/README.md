# MovementKit

Reusable 3D character movement built on Unity's `CharacterController` and the Input System. Compatible with Unity 2022.3 LTS and Unity 6.

## Install

In Unity, open **Window > Package Manager**, select **+ > Add package from git URL...**, and enter the Git URL for the repository containing this package. If the package is kept in a `MovementKit` subfolder, append `?path=MovementKit` to that URL. Unity resolves the Input System dependency from `package.json`.

## Quick start

```csharp
using UnityEngine;
using Nathnael.MovementKit;
public class PlayerSetup : MonoBehaviour {
    void Start() => MovementKit.AddMovement(gameObject);
}
```

To use a settings asset, call `MovementKit.AddMovement(gameObject, settings)` instead. The helper adds a `CharacterController`, shared speed state, and any missing modules. To configure modules manually, add `MoveModule`, `JumpModule`, `SprintModule`, and `CrouchModule` in the Inspector; Unity adds their required components. Assign a `MovementSettings` asset to each module you want to configure. Create one with **Assets > Create > MovementKit > Settings**.

## Project-wide actions

Create or select an Input Actions asset, add a `Player` action map with `Move` (Vector2), `Jump`, `Sprint`, and `Crouch` actions, then assign it as the project's **Default Actions** in **Project Settings > Input System Package**. Bindings belong to this asset; MovementKit does not hardcode keys or ship an action asset.

| Module | Required action | Common example binding |
|---|---|---|
| MoveModule | `Player/Move` (Vector2) | WASD / left stick |
| JumpModule | `Player/Jump` | Space / gamepad south button |
| SprintModule | `Player/Sprint` | Left Shift / left-stick press |
| CrouchModule | `Player/Crouch` | Left Ctrl / right-stick press |

Movement is camera-relative by default when a camera tagged `MainCamera` exists. Disable **Camera Relative** on `MoveModule` to use world axes.

## Test in a fresh project

1. Install the Input System package, set **Active Input Handling** to **Input System Package (New)**, and restart the Editor if prompted.
2. Create and assign the project-wide actions described above. Bind Move to WASD, Jump to Space, Sprint to Left Shift, and Crouch to Left Ctrl.
3. Create a Plane and a Capsule above it; tag the scene camera `MainCamera` and point it toward the Capsule.
4. Add `BasicMovementSetup` from `Samples~/BasicScene` to the Capsule, then press Play.
5. Move, jump, hold sprint, and hold crouch to verify the four modules.

See `Samples~/BasicScene/README.md` for the short sample setup.

## Troubleshooting

- **MovementKit reports a missing project-wide action:** Assign the project Default Actions asset, and check that its map is named `Player` and that each action has the exact required name and type. Each module reports missing actions instead of dereferencing null.
- **`NullReferenceException` when no project-wide actions are assigned:** This package guards missing assets/actions and logs a fix hint. Assign the Default Actions asset as described above; if the exception remains, check the stack trace for another component accessing input without a null check.
- **`playerPrefab must be set in order to be able to join new players`:** A leftover `Player Input Manager` component is trying to join players. Remove that component if the scene does not use it; MovementKit does not require `PlayerInput` or `PlayerInputManager`.
- **No camera-relative movement:** Tag the active camera `MainCamera`, or turn off **Camera Relative** to move along world axes.
