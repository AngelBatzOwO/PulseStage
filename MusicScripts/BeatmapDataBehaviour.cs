using System;
using UnityEngine;

[Serializable]
public class BeatmapDataBehaviour
{
    public string songName;
    public PulseData[] pulses;
}

[Serializable]
public class PulseData
{
    public float time;
    public string type;
    public float duration;
}

