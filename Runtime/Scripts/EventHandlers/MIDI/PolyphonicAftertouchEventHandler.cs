using UnityEngine;

namespace DAW2UNITY
{
    [AddComponentMenu("DAW2UNITY/EventHandlers/MIDI/PolyphonicAftertouchEventHandler")]
    public class PolyphonicAftertouchEventHandler : MIDIEventHandler<PolyphonicAftertouchProjection>
    {
        protected override IMIDIEventDataProjection ProjectEventData(MIDITrackEvent trackEvent)
        {
            return new PolyphonicAftertouchProjection(trackEvent);
        }
    }
}
