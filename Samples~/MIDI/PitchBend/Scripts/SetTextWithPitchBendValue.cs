using UnityEngine;
using UnityEngine.UI;

namespace DAW2UNITY
{
    public class SetTextWithPitchBendValue : MonoBehaviour
    {
        public Text text;

        private void Awake()
        {
            if (text == null)
                text = GetComponent<Text>();
        }

        public void SetText(PitchBendProjection pitchBendEvent)
        {
            if (text == null) return;

            text.text = $"Pitch Bend: {pitchBendEvent.Value}\nPitch Bend Normalized: {pitchBendEvent.ValueNormalized}";
        }
    }
}
