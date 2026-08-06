using UnityEngine;
using UnityEngine.UI;

namespace DAW2UNITY
{
    public class SetTextWithPlaybackStatus : MonoBehaviour
    {
        public Text text;

        private void Start()
        {
            if (text == null) 
                text = GetComponent<Text>();
        }

        public void Play(PlaybackEvent playbackEvent)
        {
            if (text == null)
                return;

            text.text = "Playback Status: Playing";
        }

        public void Stop(PlaybackEvent playbackEvent)
        {
            if (text == null)
                return;

            text.text = "Playback Status: Stopped";
        }
    }
}
