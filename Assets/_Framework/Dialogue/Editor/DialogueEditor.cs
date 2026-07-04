using System.Linq;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEngine;

namespace Framework.Dialogue.Editor
{
    /// <summary>
    /// Classic IMGUI node-graph <see cref="EditorWindow"/> (deliberately GraphView-free) for authoring
    /// <see cref="Dialogue"/> assets: draggable node boxes with a text field and x/link/unlink/child/+
    /// buttons, bezier connections, and canvas panning. Ported from RPG-master's GameDev.tv
    /// <c>DialogueEditor</c>.
    /// <para>
    /// Modernized: lives in a dedicated editor-only assembly (<c>Framework.Dialogue.Editor</c>) so the
    /// runtime module stays player-safe; the menu path is <c>Window/Framework/Dialogue Editor</c>; and it
    /// no longer depends on shipped art — node backgrounds are generated solid-color textures and the
    /// canvas draws a plain fill via <see cref="EditorGUI.DrawRect"/> instead of loading a
    /// <c>Resources/background</c> texture. Reads/writes the runtime SO through its <c>#if UNITY_EDITOR</c>
    /// authoring API (<see cref="Dialogue.CreateNode"/>/<see cref="Dialogue.DeleteNode"/> and the
    /// <see cref="DialogueNode"/> setters), which already wrap every mutation in <c>Undo</c>.
    /// </para>
    /// </summary>
    public class DialogueEditor : EditorWindow
    {
        private Dialogue _selectedDialogue;

        private GUIStyle _nodeStyle;
        private GUIStyle _playerNodeStyle;
        private Texture2D _nodeBackground;
        private Texture2D _playerNodeBackground;

        private DialogueNode _draggingNode;
        private Vector2 _draggingOffset;
        private DialogueNode _creatingNode;
        private DialogueNode _deletingNode;
        private DialogueNode _linkingParentNode;

        private Vector2 _scrollPosition;
        private bool _draggingCanvas;
        private Vector2 _draggingCanvasOffset;

        private const float CanvasSize = 4000f;

        /// <summary>Open (or focus) the Dialogue Editor window from the Unity menu bar.</summary>
        [MenuItem("Window/Framework/Dialogue Editor")]
        public static void ShowEditorWindow()
        {
            GetWindow(typeof(DialogueEditor), false, "Dialogue Editor");
        }

        /// <summary>Double-click hook: open the editor when a <see cref="Dialogue"/> asset is opened.</summary>
        [OnOpenAsset(1)]
        public static bool OnOpenAsset(EntityId entityId, int line)
        {
            if (EditorUtility.EntityIdToObject(entityId) is Dialogue)
            {
                ShowEditorWindow();
                return true;
            }
            return false;
        }

        private void OnEnable()
        {
            Selection.selectionChanged += OnSelectionChanged;

            _nodeBackground = MakeBackgroundTexture(new Color(0.20f, 0.20f, 0.22f));
            _playerNodeBackground = MakeBackgroundTexture(new Color(0.16f, 0.24f, 0.34f));

            _nodeStyle = MakeNodeStyle(_nodeBackground);
            _playerNodeStyle = MakeNodeStyle(_playerNodeBackground);

            // Adopt the current selection so a double-click that changed selection before this window
            // existed still shows the asset without requiring a second click.
            if (Selection.activeObject is Dialogue dialogue) _selectedDialogue = dialogue;
        }

        private void OnDisable()
        {
            Selection.selectionChanged -= OnSelectionChanged;
            if (_nodeBackground != null) DestroyImmediate(_nodeBackground);
            if (_playerNodeBackground != null) DestroyImmediate(_playerNodeBackground);
        }

        private void OnSelectionChanged()
        {
            if (Selection.activeObject is Dialogue newDialogue)
            {
                _selectedDialogue = newDialogue;
                Repaint();
            }
        }

        private void OnGUI()
        {
            if (_selectedDialogue == null)
            {
                EditorGUILayout.LabelField("No Dialogue Selected.");
                return;
            }

            ProcessEvents();

            _scrollPosition = EditorGUILayout.BeginScrollView(_scrollPosition);

            Rect canvas = GUILayoutUtility.GetRect(CanvasSize, CanvasSize);
            EditorGUI.DrawRect(canvas, new Color(0.13f, 0.13f, 0.13f));

            foreach (DialogueNode node in _selectedDialogue.GetAllNodes())
            {
                DrawConnections(node);
            }
            foreach (DialogueNode node in _selectedDialogue.GetAllNodes())
            {
                DrawNode(node);
            }

            EditorGUILayout.EndScrollView();

            // Deferred so the collection is not mutated mid-enumeration in the draw loops above.
            if (_creatingNode != null)
            {
                _selectedDialogue.CreateNode(_creatingNode);
                _creatingNode = null;
            }
            if (_deletingNode != null)
            {
                _selectedDialogue.DeleteNode(_deletingNode);
                _deletingNode = null;
            }
        }

        private void ProcessEvents()
        {
            if (Event.current.type == EventType.MouseDown && _draggingNode == null)
            {
                _draggingNode = GetNodeAtPoint(Event.current.mousePosition + _scrollPosition);
                if (_draggingNode != null)
                {
                    _draggingOffset = _draggingNode.GetRect().position - Event.current.mousePosition;
                    Selection.activeObject = _draggingNode;
                }
                else
                {
                    _draggingCanvas = true;
                    _draggingCanvasOffset = Event.current.mousePosition + _scrollPosition;
                    Selection.activeObject = _selectedDialogue;
                }
            }
            else if (Event.current.type == EventType.MouseDrag && _draggingNode != null)
            {
                // SetPosition is Undo-aware in the runtime SO, so no extra Undo bookkeeping here.
                _draggingNode.SetPosition(Event.current.mousePosition + _draggingOffset);
                GUI.changed = true;
            }
            else if (Event.current.type == EventType.MouseDrag && _draggingCanvas)
            {
                _scrollPosition = _draggingCanvasOffset - Event.current.mousePosition;
                GUI.changed = true;
            }
            else if (Event.current.type == EventType.MouseUp && _draggingNode != null)
            {
                _draggingNode = null;
            }
            else if (Event.current.type == EventType.MouseUp && _draggingCanvas)
            {
                _draggingCanvas = false;
            }
        }

        private void DrawNode(DialogueNode node)
        {
            GUIStyle style = node.IsPlayerSpeaking ? _playerNodeStyle : _nodeStyle;

            GUILayout.BeginArea(node.GetRect(), style);

            // SetText only records Undo / dirties when the text actually changes (runtime setter).
            node.SetText(EditorGUILayout.TextField(node.Text));

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("x"))
            {
                _deletingNode = node;
            }
            DrawLinkButtons(node);
            if (GUILayout.Button("+"))
            {
                _creatingNode = node;
            }
            GUILayout.EndHorizontal();

            GUILayout.EndArea();
        }

        private void DrawLinkButtons(DialogueNode node)
        {
            if (_linkingParentNode == null)
            {
                if (GUILayout.Button("link"))
                {
                    _linkingParentNode = node;
                }
            }
            else if (_linkingParentNode == node)
            {
                if (GUILayout.Button("cancel"))
                {
                    _linkingParentNode = null;
                }
            }
            else if (_linkingParentNode.Children.Contains(node.name))
            {
                if (GUILayout.Button("unlink"))
                {
                    // RemoveChild is Undo-aware on the parent node.
                    _linkingParentNode.RemoveChild(node.name);
                    _linkingParentNode = null;
                }
            }
            else
            {
                if (GUILayout.Button("child"))
                {
                    // AddChild is Undo-aware on the parent node.
                    _linkingParentNode.AddChild(node.name);
                    _linkingParentNode = null;
                }
            }
        }

        private void DrawConnections(DialogueNode node)
        {
            Vector3 startPosition = new Vector2(node.GetRect().xMax, node.GetRect().center.y);
            foreach (DialogueNode childNode in _selectedDialogue.GetAllChildren(node))
            {
                Vector3 endPosition = new Vector2(childNode.GetRect().xMin, childNode.GetRect().center.y);
                Vector3 controlPointOffset = endPosition - startPosition;
                controlPointOffset.y = 0f;
                controlPointOffset.x *= 0.8f;
                Handles.DrawBezier(
                    startPosition, endPosition,
                    startPosition + controlPointOffset,
                    endPosition - controlPointOffset,
                    Color.white, null, 4f);
            }
        }

        private DialogueNode GetNodeAtPoint(Vector2 point)
        {
            DialogueNode foundNode = null;
            foreach (DialogueNode node in _selectedDialogue.GetAllNodes())
            {
                if (node.GetRect().Contains(point))
                {
                    foundNode = node;
                }
            }
            return foundNode;
        }

        private static GUIStyle MakeNodeStyle(Texture2D background)
        {
            // No 9-slice border: the background is a solid 1x1 texture that stretches cleanly.
            return new GUIStyle
            {
                normal = { background = background, textColor = Color.white },
                padding = new RectOffset(20, 20, 20, 20)
            };
        }

        // Generated in code so the editor renders without shipping any 'background'/'node' art.
        private static Texture2D MakeBackgroundTexture(Color color)
        {
            var texture = new Texture2D(1, 1) { hideFlags = HideFlags.HideAndDontSave };
            texture.SetPixel(0, 0, color);
            texture.Apply();
            return texture;
        }
    }
}
