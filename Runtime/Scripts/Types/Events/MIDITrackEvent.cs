using System.Collections.Generic;
using UnityEditor.Hardware;

namespace DAW2UNITY
{
    public class MIDITrackEvent
    {
        private MIDIEvent _event;
        private Dictionary<int, int> _trackCC;

        public MIDITrackEvent(MIDIEvent midiEvent, Dictionary<int, int> trackCC)
        {
            _event = midiEvent;
            _trackCC = trackCC;
        }

        public MIDIEventType GetEventType() => _event.type;

        public MIDIEvent GetMIDIEvent() => _event;

        public Dictionary<int, int> GetTrackCCData() => _trackCC;
    }
}
