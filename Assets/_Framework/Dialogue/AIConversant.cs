using UnityEngine;

namespace Framework.Dialogue
{
    /// <summary>
    /// Marks an NPC as a dialogue source: it holds the <see cref="Dialogue"/> asset to play and the
    /// conversant's display name. Ported from RPG-master's <c>AIConversant</c>.
    /// <para>
    /// Modernized: decoupled from the RPG interaction stack (<c>IRaycastable</c>, <c>CursorType</c>,
    /// <c>Health</c>, legacy <c>Input.GetMouseButtonDown</c>). The framework version exposes a plain
    /// <see cref="StartDialogue"/> entry point that a game-specific raycast/cursor/click component drives,
    /// keeping the module free of any interaction dependency.
    /// </para>
    /// </summary>
    public class AIConversant : MonoBehaviour
    {
        /// <summary>The conversation this NPC offers.</summary>
        [field: SerializeField] public Dialogue Dialogue { get; private set; }

        /// <summary>The display name of this conversant.</summary>
        [field: SerializeField] public string ConversantName { get; private set; }

        /// <summary>The conversant's display name (convenience accessor used by the UI/player).</summary>
        public string GetName() => ConversantName;

        /// <summary>
        /// Interaction seam: a game's raycast/click component calls this to begin the conversation on the
        /// supplied <paramref name="player"/>. No-op when this conversant has no dialogue assigned.
        /// </summary>
        public void StartDialogue(PlayerConversant player)
        {
            if (player == null || Dialogue == null) return;
            player.StartDialogue(this, Dialogue);
        }
    }
}
