using System.Collections.Generic;
using UnityEngine;

public class BouncingTextController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private BouncingText prefab;
    [SerializeField] private Transform parent;

    [Header("Pool Size")]
    [SerializeField, Min(1)] private int initialPoolSize = 128;
    [SerializeField, Min(1)] private int expansionSize = 64;

    private readonly List<BouncingText> bouncingTexts = new List<BouncingText>();
    private readonly List<BouncingText> inactiveTexts = new List<BouncingText>();
    private bool initialized;
    private bool reportedMissingPrefab;
    private Transform cachedCoordinateParent;
    private Canvas cachedCanvas;
    private RectTransform cachedCanvasRect;

    public Transform TextParent => parent != null ? parent : transform;

    /// <summary>
    /// Converts an actor's world position into the world-space UI position that
    /// BouncingText.Initialize expects. Existing UI callers remain unchanged.
    /// </summary>
    public bool TryGetPopupPosition(Vector3 worldPosition, Camera worldCamera, out Vector3 popupPosition)
    {
        popupPosition = worldPosition;
        Transform coordinateParent = TextParent;
        if (cachedCoordinateParent != coordinateParent || cachedCanvas == null)
        {
            cachedCoordinateParent = coordinateParent;
            cachedCanvas = coordinateParent.GetComponentInParent<Canvas>();
            if (cachedCanvas != null) cachedCanvas = cachedCanvas.rootCanvas;
            cachedCanvasRect = coordinateParent as RectTransform;
            if (cachedCanvasRect == null && cachedCanvas != null)
                cachedCanvasRect = cachedCanvas.transform as RectTransform;
        }

        // World-space text stays at its actor's world position. Its Canvas
        // or prefab supplies the desired facing/orientation.
        if (cachedCanvas == null || cachedCanvas.renderMode == RenderMode.WorldSpace)
            return true;
        if (worldCamera == null || cachedCanvasRect == null)
            return false;

        Vector3 screenPosition = worldCamera.WorldToScreenPoint(worldPosition);
        if (screenPosition.z <= 0f)
            return false;

        Camera canvasCamera = cachedCanvas.renderMode == RenderMode.ScreenSpaceOverlay
            ? null : cachedCanvas.worldCamera;
        return RectTransformUtility.ScreenPointToWorldPointInRectangle(
            cachedCanvasRect, screenPosition, canvasCamera, out popupPosition);
    }

    private void Awake() => EnsureInitialized();

    private bool EnsureInitialized()
    {
        if (initialized)
            return true;

        if (prefab == null)
        {
            if (!reportedMissingPrefab)
            {
                Debug.LogError("BouncingTextController needs a BouncingText prefab.", this);
                reportedMissingPrefab = true;
            }

            return false;
        }

        if (parent == null)
            parent = transform;

        AddToPool(initialPoolSize);
        initialized = true;
        return true;
    }

    private void AddToPool(int size)
    {
        for (int i = 0; i < Mathf.Max(1, size); i++)
        {
            BouncingText text = Instantiate(prefab, parent);
            text.gameObject.SetActive(true);
            text.ResetForSimulation();
            bouncingTexts.Add(text);
            inactiveTexts.Add(text);
        }
    }

    public void RequestBouncingText(BouncingText.BouncingTextDefinition request)
    {
        if (!EnsureInitialized())
            return;

        if (inactiveTexts.Count == 0)
            AddToPool(expansionSize);

        int lastIndex = inactiveTexts.Count - 1;
        BouncingText text = inactiveTexts[lastIndex];
        inactiveTexts.RemoveAt(lastIndex);
        text.Initialize(request);

        // Invalid requests must not consume a pooled item permanently.
        if (!text.IsActive)
        {
            text.ResetForSimulation();
            inactiveTexts.Add(text);
        }
    }

    public void TickSimulation(float deltaTime)
    {
        for (int i = 0; i < bouncingTexts.Count; i++)
        {
            BouncingText text = bouncingTexts[i];
            if (!text.IsActive)
                continue;

            text.TickSimulation(deltaTime);

            if (!text.IsActive)
            {
                text.ResetForSimulation();
                inactiveTexts.Add(text);
            }
        }
    }

    private void OnDestroy()
    {
        for (int i = 0; i < bouncingTexts.Count; i++)
        {
            if (bouncingTexts[i] != null)
                Destroy(bouncingTexts[i].gameObject);
        }
    }
}
