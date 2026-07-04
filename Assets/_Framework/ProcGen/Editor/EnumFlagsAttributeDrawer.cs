using System;
using UnityEditor;
using UnityEngine;

namespace Framework.ProcGen.Editor
{
    /// <summary>
    /// Renders fields marked with <see cref="EnumFlagsAttribute"/> as a multi-select mask.
    /// Replaces unity-procedural-level-generation's hand-rolled toggle-button grid with
    /// Unity's built-in <c>EnumFlagsField</c>.
    /// </summary>
    [CustomPropertyDrawer(typeof(EnumFlagsAttribute))]
    public class EnumFlagsAttributeDrawer : PropertyDrawer
    {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            EditorGUI.BeginProperty(position, label, property);
            var current = (Enum)Enum.ToObject(fieldInfo.FieldType, property.intValue);
            EditorGUI.BeginChangeCheck();
            Enum updated = EditorGUI.EnumFlagsField(position, label, current);
            if (EditorGUI.EndChangeCheck())
            {
                property.intValue = Convert.ToInt32(updated);
            }
            EditorGUI.EndProperty();
        }
    }
}
