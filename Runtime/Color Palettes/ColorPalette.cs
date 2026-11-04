using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    fileName = "New Color Palette",
    menuName = "Residue Evil/UI/Color Palette")]
public class ColorPalette : ScriptableObject
{
    [Serializable]
    public struct ColorID
    {
        public Color color;
        public string name;

        [SerializeField, HideInInspector] private string id;

        public string ID => id;
    }

    // Keep these names and the ColorID struct compatible with existing palettes.
    [SerializeField] private List<ColorID> colors = new List<ColorID>();

    public List<ColorID> Colors => colors;

    public bool TryGetColor(string id, out Color color)
    {
        color = Color.white;

        if (string.IsNullOrEmpty(id) || colors == null)
            return false;

        for (int i = 0; i < colors.Count; i++)
        {
            if (colors[i].ID != id)
                continue;

            color = colors[i].color;
            return true;
        }

        return false;
    }
}
