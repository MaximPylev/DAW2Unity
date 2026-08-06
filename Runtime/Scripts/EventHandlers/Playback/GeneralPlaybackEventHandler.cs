using UnityEngine;

namespace DAW2UNITY
{
    [AddComponentMenu("DAW2UNITY/EventHandlers/Playback/GeneralPlaybackEventHandler")]
    public class GeneralPlaybackEventHandler : PlaybackEventHandler<PlaybackEvent> 
    {
        protected override IPlaybackEventDataProjection ProjectEventData(PlaybackEvent eventData)
        {
            return eventData;
        }
    }
}
