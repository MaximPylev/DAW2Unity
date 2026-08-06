namespace DAW2UNITY
{
    public class InvalidProjection : IMIDIEventDataProjection
    {
        public bool isValid => false;
        public MIDIEventType Type => MIDIEventType.Invalid;
    }
}
