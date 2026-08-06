using System.Collections.Generic;
using UnityEngine;

namespace DAW2UNITY
{
    [CreateAssetMenu(fileName= "PlaybackEventsTable", menuName= "Scriptable Objects/DAW2UNITY/PlaybackEventsTable")]
    public class PlaybackEventsTable : ScriptableObject
    {
        public List<PlaybackEventRecord> PlaybackEvents = new List<PlaybackEventRecord>()
        { 
            new PlaybackEventRecord(PlaybackEventType.Play, "start"),
            new PlaybackEventRecord(PlaybackEventType.Stop, "stop")
        };
    }
}
