using UnityEngine;

namespace DAW2UNITY
{
    public class PlaybackImageRotator : MonoBehaviour
    {
        public PlaybackMessagesRouter playbackMessagesRouter;
        public float rotationSpeed = 90;

        private bool _isPlaying = false;

        void Start()
        {
            if (playbackMessagesRouter == null)
                playbackMessagesRouter = FindAnyObjectByType<PlaybackMessagesRouter>();

            if (playbackMessagesRouter != null)
            {
                playbackMessagesRouter.Subscribe(PlaybackEventType.Play, Play);
                playbackMessagesRouter.Subscribe(PlaybackEventType.Stop, Stop);
            }
        }

        // Update is called once per frame
        void Update()
        {
            if (_isPlaying)
                transform.Rotate(Vector3.forward * rotationSpeed * -1 * Time.deltaTime);
        }

        private void Play(PlaybackEvent playbackEvent)
        {
            Debug.Log($"Play method is invoked in {gameObject.name}");

            _isPlaying = true;
        }

        private void Stop(PlaybackEvent playbackEvent)
        {
            Debug.Log($"Stop method is invoked in {gameObject.name}");

            _isPlaying = false;
        }
    }
}
