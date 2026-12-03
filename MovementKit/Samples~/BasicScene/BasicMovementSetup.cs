using Nathnael.MovementKit;
using UnityEngine;

namespace MovementKit.Samples
{
    /// <summary>Adds the complete MovementKit setup to this GameObject when play starts.</summary>
    public sealed class BasicMovementSetup : MonoBehaviour
    {
        private void Start()
        {
            MovementKit.AddMovement(gameObject);
        }
    }
}
