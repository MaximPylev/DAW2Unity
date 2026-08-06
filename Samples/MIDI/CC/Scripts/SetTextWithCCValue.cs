using UnityEngine;
using UnityEngine.UI;

namespace DAW2UNITY
{
    public class SetTextWithCCValue : MonoBehaviour
    {
        public Text text;

        private void Awake()
        {
            if (text == null)
                text = GetComponent<Text>();
        }

        public void SetText(CCValueProjection ccValueEvent)
        {
            if (text == null) return;

            int channel = ccValueEvent.Channel;
            float value = ccValueEvent.Value;
            float normalizedValue = ccValueEvent.NormalizedValue;
            text.text = $"CC{channel}\n------\nValue: {value}\nNormalized Value: {normalizedValue}";
        }
    }
}
