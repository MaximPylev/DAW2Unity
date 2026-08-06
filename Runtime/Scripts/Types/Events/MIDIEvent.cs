namespace DAW2UNITY
{
    public enum MIDIEventType
    {
        NoteOn = 0x90,
        NoteOff = 0x80,
        CC = 0xB0,
        PolyphonicAftertouch = 0xA0,
        PitchBend = 0xE0,
        Invalid
    }

    public class MIDIEvent
    {
        public MIDIEventType type;
        public byte data1;
        public byte data2;
        public int track;

        public MIDIEvent(int track, byte status, byte data1, byte data2)
        {
            // Get only high nibble (as we don't need channel information) and cast it to MIDIEventType
            type = (MIDIEventType)(status & 0xF0);

            this.data1 = data1;
            this.data2 = data2;

            this.track = track;
        }
    }

}
