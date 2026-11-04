using UnityEngine;
using UnityEngine.UI;

namespace ResidueEvil.UI
{

    [RequireComponent(typeof(Image))]
    public class CopyImage : MonoBehaviour
    {
        [SerializeField] private Image imageToCopy;
        private Image self;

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
            if (!imageToCopy)
            {
                Debug.LogWarning("No image to copy");
                return;
            }
            if (!self) self = GetComponent<Image>();

            self.sprite = imageToCopy.sprite;
        }

    }
}