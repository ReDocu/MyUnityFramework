using UnityEngine;

namespace Framework.Camera
{
    /// <summary>
    /// Tuning values for a pan/zoom/rotate camera rig, as a shareable asset. Promoted from urts'
    /// embedded serializable <c>CameraConfig</c> to a ScriptableObject and folded in the pan
    /// clamps from the RealTimeStrategy reference, so multiple rigs can share one tuned profile.
    /// </summary>
    [CreateAssetMenu(fileName = "CameraConfig", menuName = "Framework/Camera/Camera Config")]
    public sealed class CameraConfig : ScriptableObject
    {
        [Header("Pan")]
        [field: SerializeField] public bool EnableEdgePan { get; private set; } = true;
        [field: SerializeField] public float EdgePanSize { get; private set; } = 50f;
        [field: SerializeField] public float MousePanSpeed { get; private set; } = 5f;
        [field: SerializeField] public float KeyboardPanSpeed { get; private set; } = 5f;
        [field: SerializeField] public Vector2 PanLimitsX { get; private set; } = new(-50f, 50f);
        [field: SerializeField] public Vector2 PanLimitsZ { get; private set; } = new(-50f, 50f);

        [Header("Zoom")]
        [field: SerializeField] public float ZoomSpeed { get; private set; } = 1f;
        [field: SerializeField] public float MinZoomDistance { get; private set; } = 7.5f;
        [field: SerializeField] public float MaxZoomDistance { get; private set; } = 12f;

        [Header("Rotation")]
        [field: SerializeField] public float RotationSpeed { get; private set; } = 1f;
    }
}
