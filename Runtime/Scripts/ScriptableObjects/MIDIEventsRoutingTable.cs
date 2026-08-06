using System.Collections.Generic;
using UnityEngine;

namespace DAW2UNITY
{
    [CreateAssetMenu(fileName = "MIDIEventsRoutingTable", menuName = "Scriptable Objects/DAW2UNITY/MIDIEventsRoutingTable")]
    public class MIDIEventsRoutingTable : ScriptableObject
    {
        public List<MIDIEventRouting> routings;
    }
}
