using UnityEngine;
using UnityEngine.Events;

namespace DAW2UNITY
{
    [CreateAssetMenu(fileName = "MIDIEventChannel", menuName = "Scriptable Objects/DAW2UNITY/MIDIEventChannel")]
    public class MIDIEventChannel : ScriptableObject
    {
        public UnityAction<MIDITrackEvent> Channel;

        public void Invoke(MIDITrackEvent midiEvent) => Channel?.Invoke(midiEvent);
    }
}
