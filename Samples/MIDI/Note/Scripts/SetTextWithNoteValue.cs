using UnityEngine;
using UnityEngine.UI;

namespace DAW2UNITY
{
    public class SetTextWithNoteValue : MonoBehaviour
    {
        public Text text;
        public bool UseNoteNumber = true;

        private void Awake()
        {
            if (text == null)
                text = GetComponent<Text>();
        }

        public void SetText(NoteProjection noteEvent)
        {
            if (text == null) return;

            int number = noteEvent.Number;
            float velocity = noteEvent.Velocity;
            float velocityNormalized = noteEvent.VelocityNormalized;
            string noteNumberText = $"Note Number: {number}";
            string velocityText = $"Velocity: {velocity}\nNormalized Velocity: {velocityNormalized}";
            text.text = UseNoteNumber ? noteNumberText : velocityText;
        }
    }
}
