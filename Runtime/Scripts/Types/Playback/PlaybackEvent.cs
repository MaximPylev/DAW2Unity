using extOSC;
using System.Collections.Generic;
using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;

namespace DAW2UNITY
{
    public class PlaybackEvent : IPlaybackEventDataProjection
    {
        public object Instigator;
        public PlaybackEventType Type;
        public List<OSCValue> Data;

        public bool isValid => true;

        public PlaybackEvent(object instigator)
        {
            Instigator = instigator;
            Data = new List<OSCValue>();
            Type = PlaybackEventType.Play;
        }

        public PlaybackEvent(object instigator, List<OSCValue> data) : this(instigator)
        {
            Data = data;
        }

        public PlaybackEvent(object instigator, List<OSCValue> data, PlaybackEventType type) : this(instigator, data)
        {
            Type = type;
        }

        public PlaybackEvent(PlaybackEvent @event, PlaybackEventType newType) : this(@event.Instigator, @event.Data, newType)
        {
        }
    }
}
