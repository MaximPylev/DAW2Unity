namespace DAW2UNITY
{
    public abstract class MIDIEventProjection : IMIDIEventDataProjection
    {
        protected bool _isValid;
        protected MIDIEventType _type;

        public bool isValid => _isValid;

        public MIDIEventType Type => _type;

        protected void MarkInvalid()
        {
            _isValid = false;
            _type = MIDIEventType.Invalid;
        }

        protected void MarkValid(MIDIEventType type)
        {
            _isValid = true;
            _type = type;
        }
    }
}
