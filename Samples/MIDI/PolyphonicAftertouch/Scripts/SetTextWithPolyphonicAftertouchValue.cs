using UnityEngine;
using UnityEngine.UI;

namespace DAW2UNITY
{
    public class SetTextWithPolyphonicAftertouchValue : MonoBehaviour
    {
        public Text text;

        private void Awake()
        {
            if (text == null)
                text = GetComponent<Text>();
        }

        public void SetText(PolyphonicAftertouchProjection polyphonicAftertouchEvent)
        {
            if (text == null) return;
            string number = $"Number: {polyphonicAftertouchEvent.Number}"; 
            string pressure = $"Pressure: {polyphonicAftertouchEvent.Pressure}"; 
            string pressureNormalized = $"Pressure Normalized: {polyphonicAftertouchEvent.PressureNormalized}"; 
            text.text = $"Polyphonic Aftertouch\n{number}\n{pressure}\n{pressureNormalized}";
        }
    }
}
