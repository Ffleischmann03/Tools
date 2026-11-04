using TMPro;
using UnityEngine;

[ExecuteAlways]
[DisallowMultipleComponent]
[RequireComponent(typeof(TMP_Text))]
public class TMP_Text_FollowPalette : MonoBehaviour
{
    [SerializeField] private TMP_Text text;
    [SerializeField] private ColorPalette palette;
    [SerializeField] private Color tint = Color.white;
    [SerializeField, HideInInspector] private string selectedColorId;

    public bool isActive = true;

    private void OnEnable()
    {

        if (isActive)
            ApplyColor();

#if UNITY_EDITOR
        // Editor Update is not guaranteed to run when another asset changes.
        // This keeps all enabled followers current while editing the palette.
        UnityEditor.EditorApplication.update -= EditorTick;
        UnityEditor.EditorApplication.update += EditorTick;
#endif
    }

    private void OnDisable()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.update -= EditorTick;
#endif
    }

    private void LateUpdate()
    {
        if (isActive)
            ApplyColor();
    }

    public void ApplyColor()
    {
        if (!isActiveAndEnabled)
            return;

        if (text == null)
            text = GetComponent<TMP_Text>();

        if (text == null || palette == null ||
            !palette.TryGetColor(selectedColorId, out Color color))
        {
            return;
        }

        Color tintedColor = color * tint;

        // Avoid updating the text geometry when the color has not changed.
        if (text.color != tintedColor)
            text.color = tintedColor;
    }

#if UNITY_EDITOR
    private void EditorTick()
    {
        if (!Application.isPlaying && isActive)
            ApplyColor();
    }
#endif
}
