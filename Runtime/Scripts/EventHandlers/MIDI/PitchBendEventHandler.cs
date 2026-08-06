using UnityEngine;

namespace DAW2UNITY
{
    [AddComponentMenu("DAW2UNITY/EventHandlers/MIDI/PitchBendEventHandler")]
    public class PitchBendEventHandler : MIDIEventHandler<PitchBendProjection>
    {
        protected override IMIDIEventDataProjection ProjectEventData(MIDITrackEvent trackEvent)
        {
            return new PitchBendProjection(trackEvent);
        }
    }
}
