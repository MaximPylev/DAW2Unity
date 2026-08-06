namespace DAW2UNITY
{
    public class PolyphonicAftertouchProjection : MIDIEventProjection
    {
        public int Number;
        public int Pressure;

        public float NumberNormalized => Number / 127f;
        public float PressureNormalized => Pressure / 127f;

        public PolyphonicAftertouchProjection(MIDITrackEvent trackEvent)
        {
            MIDIEvent midiEvent = trackEvent.GetMIDIEvent();
            
            if (midiEvent.type == MIDIEventType.PolyphonicAftertouch)
            {
                Number = midiEvent.data1;
                Pressure = midiEvent.data2;

                MarkValid(MIDIEventType.PolyphonicAftertouch);
            }
            else MarkInvalid();
        }
    }
}
