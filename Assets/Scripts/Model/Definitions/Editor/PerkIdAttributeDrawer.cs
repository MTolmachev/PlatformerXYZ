using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Model.Definitions.Editor
{
    [CustomPropertyDrawer(typeof(PerkIdAttribute))]
    public class PerkIdAttributeDrawer : PropertyDrawer
    {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            // Used хранит ID внутри StringProperty, элементы Unlocked — обычные строки.
            var value = property.propertyType == SerializedPropertyType.String
                ? property
                : property.FindPropertyRelative("_value");

            var ids = new List<string> { string.Empty };
            var defs = DefsFacade.I;
            if (defs != null && defs.Perks != null)
            {
                foreach (var perk in defs.Perks.All)
                {
                    if (!string.IsNullOrEmpty(perk.Id) && !ids.Contains(perk.Id))
                        ids.Add(perk.Id);
                }
            }

            var index = ids.IndexOf(value.stringValue);
            if (index < 0)
            {
                index = ids.Count;
                ids.Add("Неизвестный ID: " + value.stringValue);
            }

            ids[0] = "Нет";
            label = EditorGUI.BeginProperty(position, label, property);
            EditorGUI.BeginChangeCheck();
            var selected = EditorGUI.Popup(position, label.text, index, ids.ToArray());
            if (EditorGUI.EndChangeCheck() && selected != index)
                value.stringValue = selected == 0 ? string.Empty : ids[selected];
            EditorGUI.EndProperty();
        }
    }
}
