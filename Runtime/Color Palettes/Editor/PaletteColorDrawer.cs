using UnityEngine;
using UnityEditor;
using UnityEngine.UIElements;

[CustomPropertyDrawer(typeof(PaletteColorAttribute))]
public class PaletteColorDrawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        // Get the attribute attached to this field
        var settings = (PaletteColorAttribute)attribute;

        // Find the palette field on the same component.
        SerializedProperty paletteProperty = property.serializedObject.FindProperty(settings.PaletteFieldName);

        if (property.propertyType != SerializedPropertyType.String)
        {
            EditorGUI.LabelField(position, label.text, "Requires a string field");
            return;
        }

        if (paletteProperty == null || paletteProperty.propertyType != SerializedPropertyType.ObjectReference)
        {
            EditorGUI.LabelField(position, label.text, "Palette field not found");
            return;
        }

        if (paletteProperty.hasMultipleDifferentValues)
        {
            EditorGUI.LabelField(position, label.text, "Select a shared palette.");
            return;
        }

        ColorPalette palette = paletteProperty.objectReferenceValue as ColorPalette;

        if (palette == null)
        {
            EditorGUI.LabelField(position, label.text, "Assign a palette first.");
            return;
        }

        ColorPaletteEditor.EnsureIDs(palette);

        var colors = palette.Colors;

        string[] options = new string[colors.Count + 1];
        options[0] = "(None)";

        int selectedIndex = 0;

        for (int i = 0; i < colors.Count; i++)
        {
            options[i + 1] = colors[i].name;

            if (!string.IsNullOrEmpty(property.stringValue) &&
                colors[i].ID == property.stringValue)
            {
                selectedIndex = i + 1;
            }
        }

        if (selectedIndex == 0 && !string.IsNullOrEmpty(property.stringValue))
            options[0] = "(Missing Color)";

        EditorGUI.BeginProperty(position, label, property);
        bool previousMixedValue = EditorGUI.showMixedValue;
        EditorGUI.showMixedValue = property.hasMultipleDifferentValues;

        EditorGUI.BeginChangeCheck();

        int newIndex = EditorGUI.Popup(
            position, label.text, selectedIndex, options );

        if (EditorGUI.EndChangeCheck())
        {
            property.stringValue = newIndex == 0
                ? string.Empty
                : colors[newIndex - 1].ID;
        }

        EditorGUI.showMixedValue = previousMixedValue;
        EditorGUI.EndProperty();
    }

    public override VisualElement CreatePropertyGUI(SerializedProperty property)
    {
        SerializedObject serialized = property.serializedObject;
        string path = property.propertyPath;

        return new IMGUIContainer(() =>
        {
            if (serialized.targetObject == null) return;

            serialized.UpdateIfRequiredOrScript();

            SerializedProperty current = serialized.FindProperty(path);
            if (current == null) return;

            Rect position = EditorGUILayout.GetControlRect();
            OnGUI(position, current, new GUIContent(current.displayName));

            serialized.ApplyModifiedProperties();
        });
    }
}
