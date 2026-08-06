using extOSC;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace DAW2UNITY
{
    [RequireComponent(typeof(OSCReceiver))]
    [RequireComponent(typeof(OSCTransmitter))]
    [AddComponentMenu("DAW2UNITY/Routers/PlaybackMessagesRouter")]
    public class PlaybackMessagesRouter : MonoBehaviour
    {
        #region Receiver

        [SerializeField] private string _receiverAddress = "/unity/playback/";

        private OSCReceiver _OSCReceiver;
        private OSCBind _receiverBind;

        #endregion

        #region Transmitter

        [SerializeField] private string _transmitterAddress = "/daw/playback/";

        private OSCTransmitter _OSCTransmitter;

        #endregion

        [SerializeField] private PlaybackEventsTable DAWPlaybackEventsTable;
        [SerializeField] private PlaybackEventsTable UnityPlaybackEventsTable;

        #region Events
        
        private Dictionary<PlaybackEventType, Action<PlaybackEvent>> playbackCommandsEvents = new Dictionary<PlaybackEventType, Action<PlaybackEvent>>();
        
        #endregion

        private void Awake()
        {
            _OSCReceiver = GetComponent<OSCReceiver>();
            _OSCTransmitter = GetComponent<OSCTransmitter>();    
        }

        private void OnEnable()
        {
            _receiverBind = _OSCReceiver.Bind(_receiverAddress, OSCReceiverCallback);
        }

        private void OnDisable()
        {
            _OSCReceiver.Unbind(_receiverBind);
        }

        private void OSCReceiverCallback(OSCMessage message)
        {
            List<OSCValue> values = message.Values;
            if (values.Count == 0)
                return;

            string nameOfEventToInvoke = values[0].StringValue;
            values.RemoveAt(0);

            if (nameOfEventToInvoke == null)
                return;

            PlaybackEventRecord unityPlaybackEvent = 
                UnityPlaybackEventsTable.PlaybackEvents.Where(e => e.Name == nameOfEventToInvoke).First();
            if (unityPlaybackEvent != null)
                InvokeEvent(new PlaybackEvent(this, values, unityPlaybackEvent.Type));
        }
        
        private void InvokeEvent(PlaybackEvent playbackEvent)
        {
            if (playbackCommandsEvents.TryGetValue(playbackEvent.Type, out var callback))
            {
                callback?.Invoke(playbackEvent);
                SendPlaybackEventToDAW(playbackEvent);
            }
        }

        public void Subscribe(PlaybackEventType eventType, Action<PlaybackEvent> callback)
        {
            if (playbackCommandsEvents.TryGetValue(eventType, out var playbackEvent))
                playbackCommandsEvents[eventType] = playbackEvent + callback;
            else
                playbackCommandsEvents[eventType] = callback;
        }

        public void Unsubscribe(PlaybackEventType eventType, Action<PlaybackEvent> callback)
        {
            if (playbackCommandsEvents.TryGetValue(eventType, out var playbackEvent))
            {
                var modified = playbackEvent - callback;
                if (modified != null)
                    playbackCommandsEvents[eventType] = modified;
                else
                    playbackCommandsEvents.Remove(eventType);
            }  
        }

        public void Play(object instigator)
        {
            PlaybackEvent playbackEvent = 
                new PlaybackEvent(instigator, new List<OSCValue>(), PlaybackEventType.Play);
            InvokeEvent(playbackEvent);
        }

        public void Stop(object instigator)
        {
            PlaybackEvent playbackEvent = 
                new PlaybackEvent(instigator, new List<OSCValue>(), PlaybackEventType.Stop);
            InvokeEvent(playbackEvent);
        }

        public void JumpToCue(object instigator, int cueNumber)
        {

        }

        public void Custom(PlaybackEvent command)
        {
            InvokeEvent(command);
        }

        private void SendPlaybackEventToDAW(PlaybackEvent playbackEvent)
        {
            if (!playbackEvent.Instigator.Equals(this)) // called by external game object
            {
                OSCMessage message = new OSCMessage(_transmitterAddress);

                PlaybackEventRecord dawPlaybackEvent = 
                    DAWPlaybackEventsTable.PlaybackEvents.Where(e => e.Type == playbackEvent.Type).First();

                if (dawPlaybackEvent != null)
                {
                    message.AddValue(OSCValue.String(dawPlaybackEvent.Name));
                    if (playbackEvent.Data.Count > 0)
                        message.AddRange(playbackEvent.Data);
                    _OSCTransmitter.Send(message);
                }
            }
        }
    }
}
