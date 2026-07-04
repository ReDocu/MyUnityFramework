using System;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Framework.Dialogue
{
    /// <summary>
    /// A conversation authored as a node graph: a container <see cref="ScriptableObject"/> whose
    /// <see cref="DialogueNode"/>s are stored as sub-assets and traversed by id through a lookup
    /// dictionary. Generalized from RPG-master's GameDev.tv <c>Dialogue</c>.
    /// <para>
    /// Modernized: the menu path is <c>Framework/Dialogue/Dialogue</c>; the node lookup is rebuilt in
    /// <see cref="OnAfterDeserialize"/> (not only in the editor-only <c>OnValidate</c>) so runtime
    /// traversal such as <see cref="GetAllChildren"/> works in a built player — the original left
    /// <c>OnAfterDeserialize</c> empty and would find no children outside the editor. Every
    /// <c>UnityEditor</c> usage (sub-asset storage / node CRUD) is guarded with <c>#if UNITY_EDITOR</c>
    /// so the dedicated runtime assembly compiles for a player, which cannot reference UnityEditor.
    /// </para>
    /// </summary>
    [CreateAssetMenu(fileName = "Dialogue", menuName = "Framework/Dialogue/Dialogue")]
    public class Dialogue : ScriptableObject, ISerializationCallbackReceiver
    {
        [Tooltip("All nodes in this conversation. The first entry is the root the conversation opens on.")]
        [SerializeField] private List<DialogueNode> _nodes = new();

        [Tooltip("Canvas offset applied to a freshly created child node relative to its parent (editor authoring).")]
        [SerializeField] private Vector2 _newNodeOffset = new(250f, 0f);

        // Lazy so that serialization paths that skip the managed constructor (Unity object rehydration)
        // never hit a null dictionary; rebuilt from _nodes in OnAfterDeserialize.
        private Dictionary<string, DialogueNode> _nodeLookup;
        private Dictionary<string, DialogueNode> NodeLookup => _nodeLookup ??= new Dictionary<string, DialogueNode>();

        /// <summary>Every node in the conversation, in author order.</summary>
        public IEnumerable<DialogueNode> GetAllNodes() => _nodes;

        /// <summary>The node the conversation starts on (the first authored node), or null if empty.</summary>
        public DialogueNode GetRootNode() => _nodes.Count > 0 ? _nodes[0] : null;

        /// <summary>The child nodes reachable from <paramref name="parentNode"/> via its child ids.</summary>
        public IEnumerable<DialogueNode> GetAllChildren(DialogueNode parentNode)
        {
            if (parentNode == null) yield break;
            foreach (string childId in parentNode.Children)
            {
                if (NodeLookup.TryGetValue(childId, out DialogueNode child))
                {
                    yield return child;
                }
            }
        }

        /// <summary>Children of <paramref name="currentNode"/> spoken by the player (choice responses).</summary>
        public IEnumerable<DialogueNode> GetPlayerChildren(DialogueNode currentNode)
        {
            foreach (DialogueNode node in GetAllChildren(currentNode))
            {
                if (node.IsPlayerSpeaking) yield return node;
            }
        }

        /// <summary>Children of <paramref name="currentNode"/> spoken by the AI/NPC.</summary>
        public IEnumerable<DialogueNode> GetAIChildren(DialogueNode currentNode)
        {
            foreach (DialogueNode node in GetAllChildren(currentNode))
            {
                if (!node.IsPlayerSpeaking) yield return node;
            }
        }

        private void BuildLookup()
        {
            NodeLookup.Clear();
            foreach (DialogueNode node in _nodes)
            {
                if (node != null) NodeLookup[node.name] = node;
            }
        }

#if UNITY_EDITOR
        private void OnValidate() => BuildLookup();

        /// <summary>Editor authoring: create a child node under <paramref name="parent"/> (Undo-aware).</summary>
        public void CreateNode(DialogueNode parent)
        {
            DialogueNode newNode = MakeNode(parent);
            Undo.RegisterCreatedObjectUndo(newNode, "Created Dialogue Node");
            Undo.RecordObject(this, "Added Dialogue Node");
            AddNode(newNode);
        }

        /// <summary>Editor authoring: remove <paramref name="nodeToDelete"/> and unlink it from all parents.</summary>
        public void DeleteNode(DialogueNode nodeToDelete)
        {
            Undo.RecordObject(this, "Deleted Dialogue Node");
            _nodes.Remove(nodeToDelete);
            BuildLookup();
            CleanDanglingChildren(nodeToDelete);
            Undo.DestroyObjectImmediate(nodeToDelete);
        }

        private DialogueNode MakeNode(DialogueNode parent)
        {
            DialogueNode newNode = CreateInstance<DialogueNode>();
            newNode.name = Guid.NewGuid().ToString();
            if (parent != null)
            {
                parent.AddChild(newNode.name);
                newNode.SetPlayerSpeaking(!parent.IsPlayerSpeaking);
                newNode.SetPosition(parent.GetRect().position + _newNodeOffset);
            }
            return newNode;
        }

        private void AddNode(DialogueNode newNode)
        {
            _nodes.Add(newNode);
            BuildLookup();
        }

        private void CleanDanglingChildren(DialogueNode nodeToDelete)
        {
            foreach (DialogueNode node in _nodes)
            {
                node.RemoveChild(nodeToDelete.name);
            }
        }
#endif

        public void OnBeforeSerialize()
        {
#if UNITY_EDITOR
            if (_nodes.Count == 0)
            {
                AddNode(MakeNode(null));
            }

            if (AssetDatabase.GetAssetPath(this) != "")
            {
                foreach (DialogueNode node in _nodes)
                {
                    if (node != null && AssetDatabase.GetAssetPath(node) == "")
                    {
                        AssetDatabase.AddObjectToAsset(node, this);
                    }
                }
            }
#endif
        }

        // Rebuilt at runtime (and in a built player) so id-based traversal works outside the editor.
        public void OnAfterDeserialize() => BuildLookup();
    }
}
