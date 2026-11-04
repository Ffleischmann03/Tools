using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(TMP_Text_FollowPalette))]
public class TMP_Text_FollowPaletteEditor : Editor
{
    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        DrawPropertiesExcluding(serializedObject, "m_Script", "selectedColorId");

        SerializedProperty paletteProperty = serializedObject.FindProperty("palette");
        SerializedProperty idProperty = serializedObject.FindProperty("selectedColorId");
        ColorPalette palette = paletteProperty.objectReferenceValue as ColorPalette;

        if (palette == null)
        {
            EditorGUILayout.HelpBox("Assign a palette to select a color.", MessageType.Info);
        }
        else if (palette.Colors == null || palette.Colors.Count == 0)
        {
            EditorGUILayout.HelpBox("Add named colors to the palette first.", MessageType.Info);
        }
        else
        {
            ColorPaletteEditor.EnsureIDs(palette);
            DrawColorSelection(palette, idProperty);
        }

        serializedObject.ApplyModifiedProperties();
    }

    private static void DrawColorSelection(ColorPalette palette, SerializedProperty idProperty)
    {
        var entries = palette.Colors;
        string currentID = idProperty.stringValue;
        string[] options = new string[entries.Count + 1];
        options[0] = "(None)";
        int selectedIndex = 0;

        for (int i = 0; i < entries.Count; i++)
        {
            string name = string.IsNullOrWhiteSpace(entries[i].name)
                ? "Unnamed Color"
                : entries[i].name;

            // Index labels distinguish entries even if their names match.
            options[i + 1] = $"{i}: {name}";

            if (!string.IsNullOrEmpty(currentID) && entries[i].ID == currentID)
                selectedIndex = i + 1;
        }

        bool missingSelection = !string.IsNullOrEmpty(currentID) && selectedIndex == 0;
        if (missingSelection)
            options[0] = "(Missing color - choose another)";

        Rect rect = EditorGUILayout.GetControlRect();
        GUIContent label = new GUIContent("Selected Color");
        EditorGUI.BeginProperty(rect, label, idProperty);
        EditorGUI.BeginChangeCheck();
        int newIndex = EditorGUI.Popup(rect, label.text, selectedIndex, options);

        if (EditorGUI.EndChangeCheck())
        {
            idProperty.stringValue = newIndex == 0 ? string.Empty : entries[newIndex - 1].ID;
            selectedIndex = newIndex;
            missingSelection = false;
        }

        EditorGUI.EndProperty();

        if (missingSelection)
        {
            EditorGUILayout.HelpBox(
                "The selected color was removed or belongs to another palette. Select a replacement.",
                MessageType.Warning);
        }

        if (selectedIndex > 0)
        {
            using (new EditorGUI.DisabledScope(true))
                EditorGUILayout.ColorField("Preview", entries[selectedIndex - 1].color);
        }
    }

    public override bool RequiresConstantRepaint() => true;
}
