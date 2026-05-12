using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.IO;

public class BeatmapEditorWindow : EditorWindow
{
    AudioClip song;
    float songTime = 0f;
    bool isPlaying = false;

    List<EditorPulseData> pulses = new List<EditorPulseData>();

    Vector2 scroll;
    double lastEditorTime;

    AudioSource previewSource;

    [MenuItem("Tools/Beatmap Editor")]
    public static void ShowWindow()
    {
        GetWindow<BeatmapEditorWindow>("Beatmap Editor");
    }

    void OnEnable()
    {
        EditorApplication.update += EditorUpdate;

        if (previewSource == null)
        {
            GameObject go = new GameObject("PreviewAudioSource");
            go.hideFlags = HideFlags.HideAndDontSave;
            previewSource = go.AddComponent<AudioSource>();
        }
    }

    void OnDisable()
    {
        EditorApplication.update -= EditorUpdate;

        if (previewSource != null)
            DestroyImmediate(previewSource.gameObject);
    }

    void EditorUpdate()
    {
        if (isPlaying && song != null)
        {
            double delta = EditorApplication.timeSinceStartup - lastEditorTime;
            songTime += (float)delta;

            if (songTime > song.length)
            {
                songTime = song.length;
                isPlaying = false;
                previewSource.Pause();
            }

            if (previewSource != null && previewSource.clip == song)
                previewSource.time = songTime;

            Repaint();
        }

        lastEditorTime = EditorApplication.timeSinceStartup;
    }

    void OnGUI()
    {
        GUILayout.Label("Beatmap Editor with Audio Preview", EditorStyles.boldLabel);

        song = (AudioClip)EditorGUILayout.ObjectField("Song", song, typeof(AudioClip), false);
        if (song == null) return;

        GUILayout.Space(10);

        GUILayout.BeginHorizontal();

        if (GUILayout.Button(isPlaying ? "Pause" : "Play"))
        {
            isPlaying = !isPlaying;

            if (isPlaying)
            {
                previewSource.clip = song;
                previewSource.time = songTime;
                previewSource.Play();
            }
            else
            {
                previewSource.Pause();
            }
        }

        if (GUILayout.Button("Stop"))
        {
            isPlaying = false;
            songTime = 0f;
            previewSource.Stop();
        }

        GUILayout.EndHorizontal();

        songTime = EditorGUILayout.Slider("Song Time", songTime, 0, song.length);

        if (previewSource.clip == song)
            previewSource.time = songTime;

        GUILayout.Space(10);

        GUILayout.BeginHorizontal();

        if (GUILayout.Button("Add Tap Pulse"))
        {
            pulses.Add(new EditorPulseData
            {
                time = songTime,
                type = "tap",
                duration = 0f
            });

            SortPulses();
        }

        if (GUILayout.Button("Add Hold Pulse"))
        {
            pulses.Add(new EditorPulseData
            {
                time = songTime,
                type = "hold",
                duration = 1f
            });

            SortPulses();
        }

        GUILayout.EndHorizontal();

        GUILayout.Space(10);
        GUILayout.Label("Pulses", EditorStyles.boldLabel);

        scroll = GUILayout.BeginScrollView(scroll, GUILayout.Height(200));

        for (int i = 0; i < pulses.Count; i++)
        {
            GUILayout.BeginHorizontal();

            pulses[i].time = EditorGUILayout.FloatField("Time", pulses[i].time);

            GUILayout.Label(pulses[i].type, GUILayout.Width(50));

            if (pulses[i].type == "hold")
            {
                pulses[i].duration =
                    EditorGUILayout.FloatField("Duration", pulses[i].duration);
            }

            if (GUILayout.Button("Delete"))
            {
                pulses.RemoveAt(i);
                break;
            }

            GUILayout.EndHorizontal();
        }

        GUILayout.EndScrollView();

        GUILayout.Space(10);
        GUILayout.Label("Preview Timeline", EditorStyles.boldLabel);

        Rect previewRect = GUILayoutUtility.GetRect(0, 50, GUILayout.ExpandWidth(true));
        DrawPreview(previewRect);

        GUILayout.Space(10);

        GUILayout.BeginHorizontal();

        if (GUILayout.Button("Export JSON"))
        {
            ExportJSON();
        }

        if (GUILayout.Button("Load JSON"))
        {
            LoadJSON();
        }

        GUILayout.EndHorizontal();
    }

    void DrawPreview(Rect rect)
    {
        if (song == null) return;

        EditorGUI.DrawRect(rect, Color.black);

        foreach (var pulse in pulses)
        {
            float normalizedPos = pulse.time / song.length;
            float x = rect.x + normalizedPos * rect.width;

            Color c = pulse.type == "tap" ? Color.cyan : Color.magenta;

            EditorGUI.DrawRect(
                new Rect(x - 2, rect.y, 4, rect.height),
                c);
        }

        float currentX = rect.x + (songTime / song.length) * rect.width;

        EditorGUI.DrawRect(
            new Rect(currentX, rect.y, 2, rect.height),
            Color.yellow);
    }

    void ExportJSON()
    {
        if (song == null) return;

        SortPulses();

        BeatmapData beatmapData = new BeatmapData
        {
            songName = song.name,
            pulses = new List<PulseData>()
        };

        foreach (var p in pulses)
        {
            beatmapData.pulses.Add(new PulseData
            {
                time = p.time,
                type = p.type,
                duration = p.duration
            });
        }

        string json = JsonUtility.ToJson(beatmapData, true);

        string path = EditorUtility.SaveFilePanel(
            "Save Beatmap JSON",
            "Assets/Resources/Text",
            song.name + "_beatmap.json",
            "json");

        if (!string.IsNullOrEmpty(path))
        {
            File.WriteAllText(path, json);
            AssetDatabase.Refresh();
            Debug.Log("Beatmap exported to " + path);
        }
    }

    void LoadJSON()
    {
        string path = EditorUtility.OpenFilePanel(
            "Load Beatmap JSON",
            "Assets/Resources/Text",
            "json");

        if (string.IsNullOrEmpty(path))
            return;

        string json = File.ReadAllText(path);

        BeatmapData beatmapData =
            JsonUtility.FromJson<BeatmapData>(json);

        if (beatmapData == null)
        {
            Debug.LogError("Failed to load beatmap.");
            return;
        }

        pulses.Clear();

        foreach (var p in beatmapData.pulses)
        {
            pulses.Add(new EditorPulseData
            {
                time = p.time,
                type = p.type,
                duration = p.duration
            });
        }

        SortPulses();

        song = Resources.Load<AudioClip>(
            "Songs/" + beatmapData.songName);

        if (song == null)
            Debug.LogWarning("Song not found in Resources/Songs/");

        songTime = 0f;
        isPlaying = false;

        if (previewSource != null)
            previewSource.Stop();

        Debug.Log("Beatmap loaded successfully");
    }

    void SortPulses()
    {
        pulses.Sort((a, b) => a.time.CompareTo(b.time));
    }

    [System.Serializable]
    class EditorPulseData
    {
        public float time;
        public string type;
        public float duration;
    }

    [System.Serializable]
    class BeatmapData
    {
        public string songName;
        public List<PulseData> pulses;
    }

    [System.Serializable]
    public class PulseData
    {
        public float time;
        public string type;
        public float duration;
    }
}
