using System;
using System.Collections.Generic;
using UnityEditor;

[CustomEditor(typeof(ColorPalette))]
public class ColorPaletteEditor : Editor
{
    private void OnEnable()
    {
        EnsureIDs((ColorPalette)target);
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();
        DrawPropertiesExcluding(serializedObject, "m_Script");
        AssignMissingIDs(serializedObject);
        serializedObject.ApplyModifiedProperties();
    }

    internal static void EnsureIDs(ColorPalette palette)
    {
        var serialized = new SerializedObject(palette);
        serialized.Update();

        if (AssignMissingIDs(serialized))
            serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static bool AssignMissingIDs(SerializedObject serialized)
    {
        SerializedProperty colors = serialized.FindProperty("colors");
        var usedIDs = new HashSet<string>(StringComparer.Ordinal);
        bool changed = false;

        for (int i = 0; i < colors.arraySize; i++)
        {
            SerializedProperty id = colors.GetArrayElementAtIndex(i).FindPropertyRelative("id");

            if (!string.IsNullOrEmpty(id.stringValue) && usedIDs.Add(id.stringValue))
                continue;

            string newID;
            do
            {
                newID = Guid.NewGuid().ToString("N");
            }
            while (!usedIDs.Add(newID));

            id.stringValue = newID;
            changed = true;
        }

        return changed;
    }
}
