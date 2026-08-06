namespace DAW2UNITY
{
    public class PitchBendProjection : MIDIEventProjection
    {   
        public float Value => _value - 8191;
        public float ValueNormalized => Value / 8191;

        #region Private   
        private byte _LSB;
        private byte _MSB;
        private int _value;
        #endregion

        public PitchBendProjection(MIDITrackEvent trackEvent)
        {
            MIDIEvent midiEvent = trackEvent.GetMIDIEvent();

            if (midiEvent.type == MIDIEventType.PitchBend)
            {
                _LSB = midiEvent.data1;
                _MSB = midiEvent.data2;
                _value = ((_MSB & (0b01111111)) << 7) + (_LSB & (0b01111111));

                MarkValid(MIDIEventType.PitchBend);
            }
            else
            {
                _LSB = 1;
                _MSB = 1;
                _value = 0;

                MarkInvalid();
            }
                
        }
    }
}
