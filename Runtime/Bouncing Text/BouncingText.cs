using System;
using DG.Tweening;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class BouncingText : MonoBehaviour
{
    [Serializable]
    public struct BouncingTextDefinition
    {
        public Vector3 initialPosition;
        // Keep the original spelling so existing field-based callers still work.
        public Vector2 intialVelocity;
        public float gravity;
        public float maxVelocity;
        public float lifetime;
        public string text;
        public TMP_FontAsset font;
        public Color color;
        public float scale;
        public float fadeDuration;
        public Ease fadeEase;

        public BouncingTextDefinition(
            Vector3 initialPosition,
            Vector2 initialVelocity,
            float gravity,
            float maxVelocity,
            float lifetime,
            string text,
            TMP_FontAsset font,
            Color color,
            float scale = 1f,
            float fadeDuration = 0.3f,
            Ease fadeEase = Ease.OutQuad)
        {
            this.initialPosition = initialPosition;
            this.intialVelocity = initialVelocity;
            this.gravity = gravity;
            this.maxVelocity = maxVelocity;
            this.lifetime = lifetime;
            this.text = text;
            this.font = font;
            this.color = color;
            this.scale = scale;
            this.fadeDuration = fadeDuration;
            this.fadeEase = fadeEase;
        }
    }

    [SerializeField] private TMP_Text textObject;
    [SerializeField] private CanvasGroup canvasGroup;

    private Vector2 velocity;
    private float gravity;
    private float maxVelocity;
    private float remainingLifetime;
    private float totalLifetime;
    private float fadeDuration;
    private float fadeStartTime;
    private bool isActive;
    private Tween fadeTween;
    private TMP_FontAsset defaultFont;
    private bool capturedDefaultFont;

    public float RemainingLifetime => remainingLifetime;
    public bool TimerComplete => remainingLifetime <= 0f;
    public bool IsActive => isActive;

    private void Awake() => CacheReferences();

    private void CacheReferences()
    {
        if (textObject == null)
            textObject = GetComponentInChildren<TMP_Text>(true);

        if (canvasGroup == null)
            canvasGroup = GetComponent<CanvasGroup>();

        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();

        if (!capturedDefaultFont && textObject != null)
        {
            defaultFont = textObject.font;
            capturedDefaultFont = true;
        }
    }

    public void Initialize(BouncingTextDefinition definition)
    {
        ResetForSimulation();

        if (textObject == null || definition.lifetime <= 0f)
            return;

        transform.position = definition.initialPosition;
        transform.localScale = Vector3.one * Mathf.Max(0f, definition.scale);
        velocity = definition.intialVelocity;
        gravity = Mathf.Max(0f, definition.gravity);
        maxVelocity = Mathf.Max(0f, definition.maxVelocity);
        totalLifetime = remainingLifetime = definition.lifetime;
        fadeDuration = Mathf.Clamp(definition.fadeDuration, 0f, totalLifetime);
        fadeStartTime = totalLifetime - fadeDuration;

        textObject.text = definition.text ?? string.Empty;
        textObject.font = definition.font != null ? definition.font : defaultFont;
        textObject.color = definition.color;
        textObject.raycastTarget = false;

        canvasGroup.alpha = 1f;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
        isActive = true;

        if (fadeDuration > 0f)
        {
            fadeTween = DOTween.To(
                    () => canvasGroup.alpha,
                    value => canvasGroup.alpha = value,
                    0f,
                    fadeDuration)
                .SetEase(definition.fadeEase)
                .SetAutoKill(false)
                .Pause();

            // Capture alpha=1 now. Simulation time advances this paused tween.
            fadeTween.ForceInit();
        }
    }

    public void TickSimulation(float deltaTime)
    {
        if (!isActive || deltaTime <= 0f)
            return;

        float step = Mathf.Min(deltaTime, remainingLifetime);
        velocity.y -= gravity * step;

        if (maxVelocity > 0f)
            velocity.y = Mathf.Max(velocity.y, -maxVelocity);

        // Local XY movement gives consistent UI units under a scaled Canvas.
        transform.localPosition += new Vector3(velocity.x, velocity.y, 0f) * step;
        remainingLifetime = Mathf.Max(0f, remainingLifetime - step);

        if (fadeTween != null)
        {
            float elapsed = totalLifetime - remainingLifetime;
            fadeTween.Goto(Mathf.Clamp(elapsed - fadeStartTime, 0f, fadeDuration), false);
        }

        if (TimerComplete)
        {
            canvasGroup.alpha = 0f;
            isActive = false;
        }
    }

    public void ResetForSimulation()
    {
        KillFade();
        CacheReferences();
        isActive = false;
        velocity = Vector2.zero;
        gravity = maxVelocity = remainingLifetime = totalLifetime = 0f;
        fadeDuration = fadeStartTime = 0f;
        canvasGroup.alpha = 0f;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
    }

    private void KillFade()
    {
        if (fadeTween == null)
            return;

        fadeTween.Kill(false);
        fadeTween = null;
    }

    private void OnDestroy() => KillFade();
}
