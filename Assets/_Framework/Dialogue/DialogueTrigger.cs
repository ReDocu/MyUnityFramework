using UnityEngine;
using UnityEngine.Events;

namespace Framework.Dialogue
{
    /// <summary>
    /// Maps a string action token (referenced by a <see cref="DialogueNode"/>'s onEnter/onExit action)
    /// to a <see cref="UnityEvent"/>, so designers can wire quest, audio, or animation side-effects from
    /// the inspector without code. Ported from RPG-master's <c>DialogueTrigger</c> (already clean).
    /// <para>Modernized: the invoke is null-safe and the fields follow the <c>_camelCase</c> convention.</para>
    /// </summary>
    public class DialogueTrigger : MonoBehaviour
    {
        [Tooltip("The action token that fires this trigger, matched against a DialogueNode's onEnter/onExit action.")]
        [SerializeField] private string _action;

        [Tooltip("Invoked when a dialogue node whose action matches fires.")]
        [SerializeField] private UnityEvent _onTrigger;

        /// <summary>Fire the wired <see cref="UnityEvent"/> only when the token matches this trigger's action.</summary>
        public void Trigger(string actionToTrigger)
        {
            if (actionToTrigger == _action)
            {
                _onTrigger?.Invoke();
            }
        }
    }
}
