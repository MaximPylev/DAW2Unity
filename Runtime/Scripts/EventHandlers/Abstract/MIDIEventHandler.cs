using System;
using UnityEngine;

namespace DAW2UNITY
{   
    [AddComponentMenu("DAW2UNITY/MIDIEventHandler")]
    public abstract class MIDIEventHandler<CallbackEventType> : 
        EventHandler<MIDITrackEvent, IMIDIEventDataProjection, CallbackEventType> where CallbackEventType : class, IEventDataProjection
    {
        [Header("From")]
        [SerializeField] private MIDIEventChannel _channel;

        protected override void SubscribeToEventSource()
        {
            _channel.Channel += EventSourceCallback;
        }

        protected override void UnsubscribeFromEventSource()
        {
            _channel.Channel -= EventSourceCallback;
        }
    }

}
