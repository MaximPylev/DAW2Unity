using System;
using UnityEngine;

namespace DAW2UNITY
{
    [Serializable]
    public class MIDIEventID
    {
        [Header("Group")]
        [Range(0, 127)]
        public int cc20; // group number

        [Header("Index")]
        [Range(0, 127)]
        public int cc21; // index in group (group capacity: 128, 0-127)

        public MIDIEventID(int cc20, int cc21)
        {
            this.cc20 = cc20;
            this.cc21 = cc21;
        }

        public int GetID() { return cc20 * 128 + cc21; }
    }
}
