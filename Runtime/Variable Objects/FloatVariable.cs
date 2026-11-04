using UnityEngine;

namespace FoxTools
{
    [CreateAssetMenu(menuName = "Variable Objects/Float Variable", fileName = "New Float Variable")]
    public class FloatVariable : ScriptableObject
    {
        public float value;
    }
}