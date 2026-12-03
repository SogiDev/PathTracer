using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace DS
{
    /// <summary>
    /// Draws an [AbilityScript] string as a script slot. Dragging an Ability script in saves its class name;
    /// clearing the slot saves an empty name (the asset is then run by the script named like the asset).
    /// Lives in an Editor folder, so it is left out of builds.
    /// </summary>
    [CustomPropertyDrawer(typeof(AbilityScriptAttribute))]
    public class AbilityScriptDrawer : PropertyDrawer
    {
        // Class name -> script asset, so the slot doesn't search the project on every repaint.
        // Adding, renaming or deleting a script recompiles, which clears it.
        private static readonly Dictionary<string, MonoScript> scripts = new();

        private static float HelpBoxHeight => EditorGUIUtility.singleLineHeight * 2f;

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            var height = EditorGUIUtility.singleLineHeight;
            if (IsMissing(property)) height += EditorGUIUtility.standardVerticalSpacing + HelpBoxHeight;
            return height;
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            var line = new Rect(position.x, position.y, position.width, EditorGUIUtility.singleLineHeight);
            if (property.propertyType != SerializedPropertyType.String)
            {
                EditorGUI.LabelField(line, label.text, "[AbilityScript] only works on a string field");
                return;
            }

            label = EditorGUI.BeginProperty(position, label, property);

            EditorGUI.showMixedValue = property.hasMultipleDifferentValues;
            EditorGUI.BeginChangeCheck();
            var current = property.hasMultipleDifferentValues ? null : FindScript(property.stringValue);
            var picked = (MonoScript)EditorGUI.ObjectField(line, label, current, typeof(MonoScript), false);
            if (EditorGUI.EndChangeCheck())
            {
                if (picked == null)
                {
                    property.stringValue = "";
                }
                else if (IsAbilityScript(picked, out var type))
                {
                    property.stringValue = type.FullName;
                }
                else
                {
                    Debug.LogWarning($"{picked.name} can't run an ability: drag in a script whose class derives from Ability.", picked);
                }
            }
            EditorGUI.showMixedValue = false;

            if (IsMissing(property))
            {
                var box = new Rect(position.x, line.yMax + EditorGUIUtility.standardVerticalSpacing, position.width, HelpBoxHeight);
                EditorGUI.HelpBox(EditorGUI.IndentedRect(box),
                    $"No Ability script named {property.stringValue}. If it was renamed, drag it in again.", MessageType.Warning);
            }

            EditorGUI.EndProperty();
        }

        // A name is saved but no Ability script has it any more (renamed or deleted)
        private static bool IsMissing(SerializedProperty property)
        {
            return property.propertyType == SerializedPropertyType.String
                && !property.hasMultipleDifferentValues
                && !string.IsNullOrEmpty(property.stringValue)
                && FindScript(property.stringValue) == null;
        }

        private static bool IsAbilityScript(MonoScript script, out System.Type type)
        {
            // GetClass is null when the file doesn't compile or its class isn't named like the file
            type = script.GetClass();
            return type != null && !type.IsAbstract && type.IsSubclassOf(typeof(Ability));
        }

        private static MonoScript FindScript(string className)
        {
            if (string.IsNullOrEmpty(className)) return null;
            if (scripts.TryGetValue(className, out var cached)) return cached;

            MonoScript found = null;
            foreach (var type in TypeCache.GetTypesDerivedFrom<Ability>())
            {
                if (type.FullName != className) continue;

                foreach (var guid in AssetDatabase.FindAssets($"t:MonoScript {type.Name}"))
                {
                    var script = AssetDatabase.LoadAssetAtPath<MonoScript>(AssetDatabase.GUIDToAssetPath(guid));
                    if (script != null && script.GetClass() == type)
                    {
                        found = script;
                        break;
                    }
                }
                break;
            }

            scripts[className] = found;
            return found;
        }
    }
}
