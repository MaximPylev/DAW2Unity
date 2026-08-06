using extOSC;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace DAW2UNITY
{
    [RequireComponent(typeof(OSCReceiver))]
    [AddComponentMenu("DAW2UNITY/Routers/MIDIMessagesRouter")]
    public class MIDIMessagesRouter : MonoBehaviour
    {
        #region Receiver
        
        [SerializeField] private string _receiverAddress = "/unity/midi/";

        private OSCReceiver _OSCReceiver;
        private OSCBind _receiverBind;

        #endregion

        [SerializeField] private MIDIEventsRoutingTable _MIDIRoutingTable;
        [SerializeField] private string OSCMessagesSignature = "d2u";

        private Dictionary<int, CCData> _tracksCCData = new Dictionary<int, CCData>();

        private void Awake() 
        {
            _OSCReceiver = GetComponent<OSCReceiver>();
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
            if (_MIDIRoutingTable == null)
            {
                Debug.LogWarning("MIDI Routing Table is not set");
                return;
            }

            List<OSCValue> values = message.Values;

             if (values.Count != 5)
                return;
            
            string signature = values[0].StringValue;
            if (signature == null) 
                return;

            if (signature != OSCMessagesSignature)
                return;

            int trackIndex = values[1].IntValue;
            byte statusByte = (byte)values[2].IntValue;
            byte data1Byte = (byte)values[3].IntValue;
            byte data2Byte = (byte)values[4].IntValue;

            // We construct a MIDIEvent from retrieved data
            MIDIEvent midiEvent = new MIDIEvent(trackIndex, statusByte, data1Byte, data2Byte);

            RouteMIDIEvent(midiEvent);
        }

        private void RouteMIDIEvent(MIDIEvent midiEvent)
        {
            Dictionary<int, int> midiTrackCCData;

            if (!_tracksCCData.ContainsKey(midiEvent.track))
                _tracksCCData.Add(midiEvent.track, new CCData());
            
            midiTrackCCData = _tracksCCData[midiEvent.track].data;

            if (midiEvent.type == MIDIEventType.CC)
            {
                // We need to store this data for given track, not send it immediately 
                // Update data for CC Channels in a track
                // data1 is a Controller Number, data2 is a value
                midiTrackCCData[midiEvent.data1] = midiEvent.data2;
            }
            
            if (TryGetRoutingID(midiTrackCCData, out int routingID))
            {
                var routings = _MIDIRoutingTable.routings.Where(r => r.ID.GetID() == routingID);
                foreach (var routing in routings)
                {
                    routing.channel.Invoke(new MIDITrackEvent(midiEvent, midiTrackCCData));
                }
            }
        }

        private bool TryGetRoutingID(Dictionary<int, int> midiTrackCCData, out int ID)
        {
            int cc20;
            int cc21;

            if (midiTrackCCData.TryGetValue(20, out cc20))
            {
                if (midiTrackCCData.TryGetValue(21, out cc21))
                {
                    ID = new MIDIEventID(cc20, cc21).GetID();
                    return true;
                }
            }

            ID = -1;
            return false;
        }
    }
}
