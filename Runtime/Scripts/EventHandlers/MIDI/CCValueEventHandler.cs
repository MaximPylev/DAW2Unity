using UnityEngine;

namespace DAW2UNITY
{
    [AddComponentMenu("DAW2UNITY/EventHandlers/MIDI/CCValueEventHandler")]
    public class CCValueEventHandler : MIDIEventHandler<CCValueProjection>
    {
        [Header("At"), Tooltip("CC channel at what value is stored")]
        [SerializeField] private int _cc = 22;

        protected override IMIDIEventDataProjection ProjectEventData(MIDITrackEvent trackEvent)
        {
            return new CCValueProjection(trackEvent, _cc);
        }
    }
}
