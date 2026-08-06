using UnityEngine;
using UnityEngine.UI;

namespace DAW2UNITY
{
    public class InvokePlaybackEvent : MonoBehaviour
    {
        public Button button;
        public PlaybackEventType eventType;
        public PlaybackMessagesRouter playbackMessagesRouter;

        private void OnEnable()
        {
            button.onClick.AddListener(Invoke);
        }

        private void OnDisable()
        {
            button.onClick.RemoveListener(Invoke);
        }

        private void Invoke()
        {
            switch (eventType)
            {
                default:
                case PlaybackEventType.Play:
                    playbackMessagesRouter.Play(this);
                    break;
                case PlaybackEventType.Stop:
                    playbackMessagesRouter.Stop(this);
                    break;
            }
        }
    }
}
