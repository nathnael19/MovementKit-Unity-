# Basic Scene Sample

1. Make sure the project has the Input System package and a project-wide Default Actions asset.
2. In that asset, add a `Player` map with `Move` (Vector2), `Jump`, `Sprint`, and `Crouch` actions.
3. Create a Plane, then a Capsule above it. Tag the camera `MainCamera` and frame the capsule.
4. Add `BasicMovementSetup` to the Capsule and press Play; the script adds the controller and modules.
5. Bind the actions in your asset (for example WASD, Space, Left Shift, and Left Ctrl).
