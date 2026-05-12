using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CrowdColorChangeBehaviour : MonoBehaviour
{
    [System.Serializable]
    public class CrowdColorEvent
    {
        public float time;
        public Color color;
    }

    [Header("Song")]
    [SerializeField] private AudioSource songAudio;

    [Header("Crowd Sprites")]
    [SerializeField] private List<SpriteRenderer> crowdSprites = new List<SpriteRenderer>();

    [Header("Color Timeline")]
    [SerializeField] private List<CrowdColorEvent> colorEvents = new List<CrowdColorEvent>();
    [SerializeField] private float transitionDuration = 1f;

    private int currentEventIndex = 0;
    private Coroutine currentRoutine;

    private void Awake()
    {
        if (crowdSprites.Count == 0)
        {
            crowdSprites = new List<SpriteRenderer>(GetComponentsInChildren<SpriteRenderer>());
        }

        colorEvents.Sort((a, b) => a.time.CompareTo(b.time));
    }

    private void Start()
    {
        foreach (var sr in crowdSprites)
        {
            Color c = sr.color;

            if (c.a <= 0.01f)
                c.a = 1f;

            if (c.r <= 0.01f && c.g <= 0.01f && c.b <= 0.01f)
                c = new Color(0.7f, 0.7f, 0.7f, 1f); 

            sr.color = c;
        }
    }

    private void Update()
    {
        if (songAudio == null || crowdSprites.Count == 0)
            return;

        if (currentEventIndex >= colorEvents.Count)
            return;

        if (songAudio.time >= colorEvents[currentEventIndex].time)
        {
            TriggerColorChange(colorEvents[currentEventIndex].color);
            currentEventIndex++;
        }
    }

    void TriggerColorChange(Color targetColor)
    {
        if (currentRoutine != null)
            StopCoroutine(currentRoutine);

        currentRoutine = StartCoroutine(LerpColorCrowd(targetColor));
    }

    IEnumerator LerpColorCrowd(Color targetColor)
    {
        float time = 0f;

        List<Color> startColors = new List<Color>();
        foreach (var sr in crowdSprites)
        {
            startColors.Add(sr.color);
        }

        while (time < transitionDuration)
        {
            time += Time.deltaTime;
            float tNorm = time / transitionDuration;

            for (int i = 0; i < crowdSprites.Count; i++)
            {
                crowdSprites[i].color = Color.Lerp(startColors[i], targetColor, tNorm);
            }

            yield return null;
        }

        foreach (var sr in crowdSprites)
        {
            sr.color = targetColor;
        }
    }
}