using System.Linq;
using UnityEngine;

public class BeatmapLoaderBehaviour : MonoBehaviour
{
    [SerializeField]
    string beatMapFileName;
    [SerializeField]
    public BeatmapDataBehaviour beatMap;
    [SerializeField]
    PulseSpawnerBehaviour pulseSpawner;
    void Awake()
    {
        LoadBeatmap();
        if (pulseSpawner != null && beatMap != null)
        {
            pulseSpawner.LoadBeatmap(beatMap);
        }
    }

    void LoadBeatmap()
    {
        TextAsset json = Resources.Load<TextAsset>("Text/" + beatMapFileName);
        Debug.Log(json);
        if (json == null)
        {
            Debug.LogError("Beatmap not found");
            return;
        }
        beatMap = JsonUtility.FromJson<BeatmapDataBehaviour>(json.text);
        Debug.Log("Loaded Beatmap" + beatMap.songName);
    }
}
