using UnityEngine;
using UnityEngine.UI;

namespace ResidueEvil.UI
{
    [RequireComponent(typeof(Image))]
    public class FillFollow : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Image self;
        [SerializeField] private Image target;
        [SerializeField] private float offset;



        private void LateUpdate()
        {
            if (target == null) return;
            ValidateDependencies();

            self.fillAmount = target.fillAmount + offset;
        }


        private void Awake()
        {
            ValidateDependencies();
        }

        private void OnValidate()
        {
            ValidateDependencies();
        }

        private void ValidateDependencies()
        {
            if(self == null)
                self = GetComponent<Image>();
            self.type = Image.Type.Filled;

            if (target == null) return;
            target.type = Image.Type.Filled;

            self.fillAmount = target.fillAmount + offset;
        }
    }
}