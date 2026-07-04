using UnityEngine;

namespace Framework.Selection
{
    /// <summary>
    /// Readonly payload for a command issued to the selection. Stripped-down, framework-neutral
    /// generalization of urts' <c>CommandContext</c> (dropped Owner/RaycastHit/MouseButton) exactly as
    /// <c>Framework.Commands.CommandContext&lt;TActor&gt;</c> did. Carries only engine-neutral data.
    /// <see cref="Target"/> is nullable — a command issued at empty ground has <c>Target == null</c>,
    /// so receivers branch on the move-to-point vs target-entity cases themselves.
    /// </summary>
    public readonly struct SelectionCommandContext
    {
        /// <summary>World-space point the command targets (e.g. a move destination).</summary>
        public readonly Vector3 WorldPoint;

        /// <summary>Optional target transform (null when the command hit empty ground).</summary>
        public readonly Transform Target;

        /// <summary>Which button/intent issued the command; e.g. 1 = right, generalized from MouseButton.</summary>
        public readonly int Button;

        /// <summary>Optional ordinal/formation index.</summary>
        public readonly int Index;

        public SelectionCommandContext(Vector3 worldPoint, Transform target = null, int button = 1, int index = 0)
        {
            WorldPoint = worldPoint;
            Target = target;
            Button = button;
            Index = index;
        }
    }
}
