using UnityEngine;

namespace Framework.Abilities
{
    /// <summary>
    /// Input/camera-agnostic aim + confirm/cancel seam consumed by targeting strategies. Replaces
    /// RPG-master's hard dependency on <c>PlayerController.GetMouseRay</c> and legacy
    /// <c>Input.GetMouseButton</c> polling (DirectionalTargeting.cs:17, DelayedClickTargeting.cs:42,46),
    /// so a new-Input-System adapter or the game supplies aim without Framework.Abilities referencing
    /// Unity.InputSystem or any concrete camera.
    /// </summary>
    public interface IAbilityAimProvider
    {
        /// <summary>World-space ray to raycast for the targeted point (typically screen point -&gt; world).</summary>
        Ray AimRay { get; }

        /// <summary>True on the frame the player confirms a targeted point.</summary>
        bool ConfirmPressed { get; }

        /// <summary>True on the frame the player cancels targeting.</summary>
        bool CancelPressed { get; }
    }
}
