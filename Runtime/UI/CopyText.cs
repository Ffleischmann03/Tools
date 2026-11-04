using UnityEngine;
using TMPro;

namespace ResidueEvil.UI
{
    [RequireComponent(typeof(TMP_Text))]
    public class CopyText : MonoBehaviour
    {
        [SerializeField] private TMP_Text textToCopy;
        private TMP_Text self;

        private void OnValidate()
        {
            Copy();
        }

        private void Awake()
        {
            Copy();
        }

        private void Copy()
        {
            if (!textToCopy)
            {
                Debug.LogWarning("No image to copy");
                return;
            }
            if (!self) self = GetComponent<TMP_Text>();

            self.text = textToCopy.text;
            self.font = textToCopy.font;
            
        }
    }
}