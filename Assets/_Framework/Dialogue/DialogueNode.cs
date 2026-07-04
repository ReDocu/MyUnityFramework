using System.Collections.Generic;
using Framework.Conditions;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Framework.Dialogue
{
    /// <summary>
    /// A single line or choice in a <see cref="Dialogue"/>: a speaker flag, the spoken text, the ids of
    /// its child nodes, the editor canvas rect, optional onEnter/onExit action tokens, and a
    /// <see cref="Condition"/> that gates whether this node is offered. Ported from RPG-master's
    /// <c>DialogueNode</c> (a sub-asset <see cref="ScriptableObject"/>).
    /// <para>
    /// Modernized: read-only display state is exposed via <c>[field: SerializeField]</c> auto-properties
    /// (<see cref="IsPlayerSpeaking"/>, <see cref="Text"/>, <see cref="OnEnterAction"/>,
    /// <see cref="OnExitAction"/>); the gating <see cref="Condition"/> now comes from the shared
    /// <c>Framework.Conditions</c> module. Undo-based authoring setters are retained under
    /// <c>#if UNITY_EDITOR</c>, and the file-top <c>using UnityEditor</c> is guarded so the runtime
    /// assembly compiles for a player.
    /// </para>
    /// </summary>
    public class DialogueNode : ScriptableObject
    {
        /// <summary>True when this node is a player choice; false when spoken by the AI/NPC.</summary>
        [field: SerializeField] public bool IsPlayerSpeaking { get; private set; }

        /// <summary>The line of dialogue shown for this node.</summary>
        [field: SerializeField, TextArea] public string Text { get; private set; }

        [Tooltip("Ids (node names) of the child nodes this node links to.")]
        [SerializeField] private List<string> _children = new();

        [SerializeField] private Rect _rect = new(0f, 0f, 200f, 100f);

        /// <summary>Action token raised through <see cref="DialogueTrigger"/> when this node is entered.</summary>
        [field: SerializeField] public string OnEnterAction { get; private set; }

        /// <summary>Action token raised through <see cref="DialogueTrigger"/> when this node is exited.</summary>
        [field: SerializeField] public string OnExitAction { get; private set; }

        [Tooltip("When set, this node is only offered while the condition passes.")]
        [SerializeField] private Condition _condition;

        /// <summary>Ids of this node's child nodes (read-only view of the serialized list).</summary>
        public IReadOnlyList<string> Children => _children;

        /// <summary>The node's rectangle on the editor authoring canvas.</summary>
        public Rect GetRect() => _rect;

        /// <summary>
        /// True when this node passes its gating <see cref="Condition"/> against the supplied
        /// evaluators. An unset condition is vacuously true.
        /// </summary>
        public bool CheckCondition(IEnumerable<IPredicateEvaluator> evaluators)
        {
            return _condition == null || _condition.Check(evaluators);
        }

#if UNITY_EDITOR
        /// <summary>Editor authoring: move the node on the canvas (Undo-aware).</summary>
        public void SetPosition(Vector2 newPosition)
        {
            Undo.RecordObject(this, "Move Dialogue Node");
            _rect.position = newPosition;
            EditorUtility.SetDirty(this);
        }

        /// <summary>Editor authoring: set the node's spoken text (Undo-aware).</summary>
        public void SetText(string newText)
        {
            if (newText != Text)
            {
                Undo.RecordObject(this, "Update Dialogue Text");
                Text = newText;
                EditorUtility.SetDirty(this);
            }
        }

        /// <summary>Editor authoring: link a child node by id (Undo-aware).</summary>
        public void AddChild(string childID)
        {
            Undo.RecordObject(this, "Add Dialogue Link");
            _children.Add(childID);
            EditorUtility.SetDirty(this);
        }

        /// <summary>Editor authoring: unlink a child node by id (Undo-aware).</summary>
        public void RemoveChild(string childID)
        {
            Undo.RecordObject(this, "Remove Dialogue Link");
            _children.Remove(childID);
            EditorUtility.SetDirty(this);
        }

        /// <summary>Editor authoring: toggle whether the player or the AI speaks this node (Undo-aware).</summary>
        public void SetPlayerSpeaking(bool newIsPlayerSpeaking)
        {
            Undo.RecordObject(this, "Change Dialogue Speaker");
            IsPlayerSpeaking = newIsPlayerSpeaking;
            EditorUtility.SetDirty(this);
        }
#endif
    }
}
