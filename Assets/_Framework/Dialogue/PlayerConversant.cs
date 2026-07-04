using System;
using System.Collections.Generic;
using System.Linq;
using Framework.Conditions;
using UnityEngine;

namespace Framework.Dialogue
{
    /// <summary>
    /// Drives an active conversation for the player: tracks the current node, the choosing state, fires
    /// enter/exit action tokens, and filters child nodes by their <see cref="Condition"/> against the
    /// <see cref="IPredicateEvaluator"/>s on this GameObject. Ported from RPG-master's
    /// <c>PlayerConversant</c>.
    /// <para>
    /// Modernized: the update event is PascalCase <see cref="OnConversationUpdated"/> and every raise is
    /// null-safe (<c>?.Invoke()</c>) — the original raised <c>onConversationUpdated()</c> unguarded and
    /// threw a <see cref="NullReferenceException"/> whenever no UI was subscribed. Action dispatch guards
    /// against null/empty tokens.
    /// </para>
    /// </summary>
    public class PlayerConversant : MonoBehaviour
    {
        [Tooltip("Display name shown while the player is choosing a response.")]
        [SerializeField] private string _playerName;

        private Dialogue _currentDialogue;
        private DialogueNode _currentNode;
        private AIConversant _currentConversant;
        private bool _isChoosing;
        private System.Random _random;

        /// <summary>Raised whenever the conversation state changes (start, advance, choose, quit).</summary>
        public event Action OnConversationUpdated;

        /// <summary>Override the RNG that picks among multiple AI replies — inject a seeded instance for deterministic conversations.</summary>
        public void SetRandom(System.Random random) => _random = random;

        /// <summary>Begin a conversation sourced from <paramref name="newConversant"/> using its dialogue.</summary>
        public void StartDialogue(AIConversant newConversant, Dialogue newDialogue)
        {
            _currentConversant = newConversant;
            _currentDialogue = newDialogue;
            _currentNode = _currentDialogue.GetRootNode();
            TriggerEnterAction();
            OnConversationUpdated?.Invoke();
        }

        /// <summary>End the current conversation and reset all state.</summary>
        public void Quit()
        {
            _currentDialogue = null;
            TriggerExitAction();
            _currentNode = null;
            _isChoosing = false;
            _currentConversant = null;
            OnConversationUpdated?.Invoke();
        }

        /// <summary>True while a conversation is in progress.</summary>
        public bool IsActive() => _currentDialogue != null;

        /// <summary>True while the player is being offered choices.</summary>
        public bool IsChoosing() => _isChoosing;

        /// <summary>Text of the current node, or an empty string when there is none.</summary>
        public string GetText() => _currentNode == null ? "" : _currentNode.Text;

        /// <summary>Name to display for the current speaker (player while choosing, else the conversant).</summary>
        public string GetCurrentConversantName()
        {
            return _isChoosing ? _playerName : _currentConversant != null ? _currentConversant.GetName() : "";
        }

        /// <summary>The condition-passing player responses available from the current node.</summary>
        public IEnumerable<DialogueNode> GetChoices()
        {
            if (_currentDialogue == null) return Enumerable.Empty<DialogueNode>();
            return FilterOnCondition(_currentDialogue.GetPlayerChildren(_currentNode));
        }

        /// <summary>Commit to a chosen player response and advance the conversation.</summary>
        public void SelectChoice(DialogueNode chosenNode)
        {
            _currentNode = chosenNode;
            TriggerEnterAction();
            _isChoosing = false;
            Next();
        }

        /// <summary>Advance the conversation: enter the choosing state if the player has responses, else pick an AI reply.</summary>
        public void Next()
        {
            if (_currentDialogue == null) return;

            int numPlayerResponses = FilterOnCondition(_currentDialogue.GetPlayerChildren(_currentNode)).Count();
            if (numPlayerResponses > 0)
            {
                _isChoosing = true;
                TriggerExitAction();
                OnConversationUpdated?.Invoke();
                return;
            }

            DialogueNode[] children = FilterOnCondition(_currentDialogue.GetAIChildren(_currentNode)).ToArray();
            if (children.Length == 0)
            {
                OnConversationUpdated?.Invoke();
                return;
            }

            int randomIndex = (_random ??= new System.Random()).Next(children.Length);
            TriggerExitAction();
            _currentNode = children[randomIndex];
            TriggerEnterAction();
            OnConversationUpdated?.Invoke();
        }

        /// <summary>True when there is at least one condition-passing child to advance to.</summary>
        public bool HasNext()
        {
            if (_currentDialogue == null) return false;
            return FilterOnCondition(_currentDialogue.GetAllChildren(_currentNode)).Any();
        }

        private IEnumerable<DialogueNode> FilterOnCondition(IEnumerable<DialogueNode> inputNodes)
        {
            IEnumerable<IPredicateEvaluator> evaluators = GetEvaluators();
            foreach (DialogueNode node in inputNodes)
            {
                if (node.CheckCondition(evaluators)) yield return node;
            }
        }

        private IEnumerable<IPredicateEvaluator> GetEvaluators() => GetComponents<IPredicateEvaluator>();

        private void TriggerEnterAction()
        {
            if (_currentNode != null) TriggerAction(_currentNode.OnEnterAction);
        }

        private void TriggerExitAction()
        {
            if (_currentNode != null) TriggerAction(_currentNode.OnExitAction);
        }

        private void TriggerAction(string action)
        {
            if (string.IsNullOrEmpty(action) || _currentConversant == null) return;

            foreach (DialogueTrigger trigger in _currentConversant.GetComponents<DialogueTrigger>())
            {
                trigger.Trigger(action);
            }
        }
    }
}
