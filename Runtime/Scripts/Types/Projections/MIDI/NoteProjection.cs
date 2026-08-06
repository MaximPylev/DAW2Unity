namespace DAW2UNITY
{
    public class NoteProjection : MIDIEventProjection
    {
        public int Number;

        public int Velocity;
        
        public float VelocityNormalized => Velocity/127f;
        
        public float NumberNormalized => Number/127f;

        public NoteProjection(MIDITrackEvent trackEvent)
        {
            MIDIEvent midiEvent = trackEvent.GetMIDIEvent();

            if (midiEvent.type == MIDIEventType.NoteOn || midiEvent.type == MIDIEventType.NoteOff)
            {
                Number = midiEvent.data1;
                Velocity = midiEvent.data2;
                
                MarkValid(midiEvent.type);
            }
            else MarkInvalid();
        }
    }

    public class NoteOnProjection : NoteProjection
    {
        public NoteOnProjection(MIDITrackEvent trackEvent) : base(trackEvent)
        {
            if (_isValid)
            {
                if (Type == MIDIEventType.NoteOff) 
                    MarkInvalid();     
            }
        }
    }

    public class NoteOffProjection : NoteProjection
    {
        public NoteOffProjection(MIDITrackEvent trackEvent) : base(trackEvent)
        {
            if (_isValid)
            {
                if (Type == MIDIEventType.NoteOn) 
                    MarkInvalid();
            }
        }
    }
}
