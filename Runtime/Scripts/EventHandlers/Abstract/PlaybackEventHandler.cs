using UnityEngine;

namespace DAW2UNITY
{
    public abstract class PlaybackEventHandler<CallbackEventType> : EventHandler<PlaybackEvent, IPlaybackEventDataProjection, CallbackEventType> where CallbackEventType : class, IEventDataProjection
    {
        [Header("From")]
        [SerializeField] private PlaybackEventType _playbackEventType;
        [SerializeField] private PlaybackMessagesRouter _playbackMessagesRouter;

        public PlaybackEventType Type => _playbackEventType;

        protected override void SubscribeToEventSource()
        {
            _playbackMessagesRouter.Subscribe(Type, EventSourceCallback);
        }

        protected override void UnsubscribeFromEventSource()
        {
            _playbackMessagesRouter.Unsubscribe(Type, EventSourceCallback);
        }
    }
}
