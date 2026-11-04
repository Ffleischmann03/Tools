using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;
using System;

namespace ResidueEvil.UI
{
    [RequireComponent(typeof(Image))]
    public class HoverPopup : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        private bool isHovered;
        [SerializeField] private CanvasGroup group;
        [SerializeField] private TMP_Text textBox;
        [SerializeField] private string content;

        [Header("Values")]
        [SerializeField] private float delay = 0.5f;
        [SerializeField] private float fadeTime = 0.2f;

        private float fader;

        public Action<string> OnContentUpdated;

        private void Awake()
        {
            UpdateContent(content);
        }

        private void Update()
        {
            if (isHovered)
            {
                fader += Time.deltaTime;
                group.alpha = Mathf.Max(0f, fader - delay) / fadeTime;
            }
            else
            {
                group.alpha = 0f;
                fader = 0f;
            }
                
        }

        public void UpdateContent(string text)
        {
            textBox.text = text;
            OnContentUpdated?.Invoke(text);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            Debug.Log("Pointer Entered");
            isHovered = true;
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            isHovered = false;
        }

        private void OnDisable()
        {
            isHovered = false;
            group.alpha = 0f;
        }
    }
}