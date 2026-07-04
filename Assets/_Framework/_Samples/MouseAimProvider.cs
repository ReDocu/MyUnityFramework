using Framework.Abilities;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Framework.Samples
{
    /// <summary>
    /// Mouse-driven <see cref="IAbilityAimProvider"/> for aimed targeting strategies
    /// (PointTargeting / DirectionalTargeting): aims a ray from the main camera through the
    /// cursor, confirms with left click and cancels with right click or Escape.
    /// </summary>
    public sealed class MouseAimProvider : MonoBehaviour, IAbilityAimProvider
    {
        public Ray AimRay
        {
            get
            {
                UnityEngine.Camera cam = UnityEngine.Camera.main;
                Mouse mouse = Mouse.current;
                if (cam == null || mouse == null) return new Ray(transform.position, transform.forward);

                return cam.ScreenPointToRay(mouse.position.ReadValue());
            }
        }

        public bool ConfirmPressed => Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;

        public bool CancelPressed =>
            (Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame)
            || (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame);
    }
}
