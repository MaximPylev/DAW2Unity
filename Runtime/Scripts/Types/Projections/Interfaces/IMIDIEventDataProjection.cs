namespace DAW2UNITY
{

    public interface IMIDIEventDataProjection : IEventDataProjection
    {
        public MIDIEventType Type { get; }
    }
}
