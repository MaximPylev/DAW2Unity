using System;

namespace DAW2UNITY
{
    public enum PlaybackEventType
    {
        Play = 0,
        Stop = 1
    }

    [Serializable]
    public class PlaybackEventRecord
    {
        public PlaybackEventType Type = PlaybackEventType.Play;
        public string Name = "start";

        public PlaybackEventRecord(PlaybackEventType type, string command)
        {
            Type = type;
            Name = command;
        }
    }
}
