using UnityEngine;

namespace DAW2UNITY
{
    [AddComponentMenu("DAW2UNITY/EventHandlers/MIDI/NoteEventHandler")]
    public class NoteEventHandler : MIDIEventHandler<NoteProjection>
    {
        [Header("Settings")]
        [SerializeField] private bool NoteOn = true;
        [SerializeField] private bool NoteOff = false;

        protected override IMIDIEventDataProjection ProjectEventData(MIDITrackEvent trackEvent)
        {
            if (NoteOn)
                return new NoteOnProjection(trackEvent);
            else if (NoteOff)
                return new NoteOffProjection(trackEvent);

            return new InvalidProjection();
        }
    }
}
