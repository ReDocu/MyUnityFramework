using Framework.Selection;
using UnityEngine;

namespace Framework.Samples
{
    /// <summary>
    /// Demo unit for the RTS sample: receives move commands fanned out by
    /// <see cref="SelectionManager.IssueCommand"/> and walks toward the commanded ground point.
    /// Exposes the command state and a synchronous completion path for unfocused-editor verification.
    /// </summary>
    public sealed class RTSUnit : MonoBehaviour, ISelectionCommandReceiver
    {
        [SerializeField, Min(0f)] private float _moveSpeed = 6f;

        /// <summary>Pending move target (ground point at this unit's height), or <c>null</c> when idle.</summary>
        public Vector3? CommandTarget { get; private set; }

        /// <summary>Number of commands this unit received — a verification counter.</summary>
        public int CommandsReceived { get; private set; }

        public void ReceiveCommand(SelectionCommandContext context)
        {
            CommandTarget = new Vector3(context.WorldPoint.x, transform.position.y, context.WorldPoint.z);
            CommandsReceived++;
        }

        /// <summary>Finish the pending move instantly (synchronous verification path).</summary>
        public void CompleteMoveImmediately()
        {
            if (CommandTarget.HasValue) transform.position = CommandTarget.Value;
            CommandTarget = null;
        }

        private void Update()
        {
            if (!CommandTarget.HasValue) return;

            transform.position = Vector3.MoveTowards(transform.position, CommandTarget.Value, _moveSpeed * Time.deltaTime);
            if ((transform.position - CommandTarget.Value).sqrMagnitude < 0.0001f) CommandTarget = null;
        }
    }
}
