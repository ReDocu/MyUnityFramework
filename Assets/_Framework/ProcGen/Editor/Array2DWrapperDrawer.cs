using Framework.ProcGen.Dungeon;
using UnityEditor;
using UnityEngine;

namespace Framework.ProcGen.Editor
{
    /// <summary>
    /// Inspector grid editor for <c>Array2DWrapper&lt;TileType&gt;</c> pattern fields
    /// (decorator rule placement/fill). Ported from unity-procedural-level-generation's
    /// <c>Array2DWrapperPropertyDrawer</c>; resize preserves the overlapping region and new
    /// cells default to <see cref="TileType.Empty"/>.
    /// </summary>
    [CustomPropertyDrawer(typeof(Array2DWrapper<TileType>))]
    public class TileTypeArray2DDrawer : PropertyDrawer
    {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            SerializedProperty arrayProperty = property.FindPropertyRelative("array");
            SerializedProperty widthProperty = property.FindPropertyRelative("width");
            SerializedProperty heightProperty = property.FindPropertyRelative("height");

            Object target = property.serializedObject.targetObject;
            int oldWidth = widthProperty.intValue;
            int oldHeight = heightProperty.intValue;

            EditorGUI.BeginChangeCheck();
            EditorGUILayout.LabelField(label);
            EditorGUILayout.PropertyField(widthProperty);
            EditorGUILayout.PropertyField(heightProperty);
            if (EditorGUI.EndChangeCheck())
            {
                int width = Mathf.Max(0, widthProperty.intValue);
                int height = Mathf.Max(0, heightProperty.intValue);
                widthProperty.intValue = width;
                heightProperty.intValue = height;
                Undo.RegisterCompleteObjectUndo(target, "Change Pattern Size");
                ResizeArray(arrayProperty, width, height, oldWidth, oldHeight);
                EditorUtility.SetDirty(target);
            }

            DrawGrid(arrayProperty, target, widthProperty.intValue, heightProperty.intValue);
            property.serializedObject.ApplyModifiedProperties();
        }

        private static void DrawGrid(SerializedProperty arrayProperty, Object target, int width, int height)
        {
            for (int y = 0; y < height; y++)
            {
                EditorGUILayout.BeginHorizontal();
                for (int x = 0; x < width; x++)
                {
                    int index = x + y * width;
                    if (index >= arrayProperty.arraySize) break;
                    EditorGUI.BeginChangeCheck();
                    EditorGUILayout.PropertyField(arrayProperty.GetArrayElementAtIndex(index), GUIContent.none);
                    if (EditorGUI.EndChangeCheck())
                    {
                        Undo.RecordObject(target, "Change Tile Type");
                        EditorUtility.SetDirty(target);
                    }
                }
                EditorGUILayout.EndHorizontal();
            }
        }

        private static void ResizeArray(SerializedProperty arrayProperty, int newWidth, int newHeight,
            int oldWidth, int oldHeight)
        {
            int newSize = newWidth * newHeight;

            for (int i = 0; i < newSize; i++)
            {
                arrayProperty.InsertArrayElementAtIndex(0);
                arrayProperty.GetArrayElementAtIndex(0).enumValueIndex = (int)TileType.Empty;
            }

            for (int y = 0; y < Mathf.Min(newHeight, oldHeight); y++)
            {
                for (int x = 0; x < Mathf.Min(newWidth, oldWidth); x++)
                {
                    int newIndex = x + y * newWidth;
                    int oldIndex = x + y * oldWidth + newSize;
                    arrayProperty.MoveArrayElement(oldIndex, newIndex);
                }
            }
            arrayProperty.arraySize = newSize;
        }
    }
}
