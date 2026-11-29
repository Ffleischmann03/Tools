using UnityEngine;

public class PaletteColorAttribute : PropertyAttribute
{
    public string PaletteFieldName { get; }

    public PaletteColorAttribute(string paletteFieldName)
    {
        PaletteFieldName = paletteFieldName;
    }
}
