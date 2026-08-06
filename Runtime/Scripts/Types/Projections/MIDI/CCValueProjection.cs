namespace DAW2UNITY
{
    public class CCValueProjection : MIDIEventProjection
    {
        public float Value;
        
        public float NormalizedValue => Value/127f;

        public int Channel;

        public CCValueProjection(MIDITrackEvent trackEvent, int cc)
        {
            MIDIEvent midiEvent = trackEvent.GetMIDIEvent();

            if (midiEvent.type == MIDIEventType.CC)
            {
                if (trackEvent.GetTrackCCData().TryGetValue(cc, out int _value))
                {
                    Value = _value;
                    Channel = cc;

                    MarkValid(MIDIEventType.CC);
                }
                else
                    MarkInvalid();
            }
            else 
                MarkInvalid();
        }

    }
}
