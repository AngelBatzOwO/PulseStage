using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BackgroundChangeBehaviour : MonoBehaviour
{
    [System.Serializable]
    public class BackgroundColorEvent
    {
        public float time;
        public Color color;
    }

    [Header("Song")]
    [SerializeField] private AudioSource songAudio;

    [Header("Background Sprite")]
    [SerializeField] private SpriteRenderer backgroundSprite;

    [Header("Color Timeline")]
    [SerializeField] private List<BackgroundColorEvent> colorEvents = new List<BackgroundColorEvent>();
    [SerializeField] private float transitionDuration = 1f;

    private int currentEventIndex = 0;
    private Coroutine currentRoutine;

    private void Awake()
    {
        if (backgroundSprite == null)
        {
            backgroundSprite = GetComponent<SpriteRenderer>();
        }

        colorEvents.Sort((a, b) => a.time.CompareTo(b.time));
    }

    private void Update()
    {
        if (songAudio == null || backgroundSprite == null)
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

        currentRoutine = StartCoroutine(LerpBackgroundColor(targetColor));
    }

    IEnumerator LerpBackgroundColor(Color targetColor)
    {
        float time = 0f;
        Color startColor = backgroundSprite.color;

        while (time < transitionDuration)
        {
            time += Time.deltaTime;
            float tNorm = time / transitionDuration;

            backgroundSprite.color = Color.Lerp(startColor, targetColor, tNorm);

            yield return null;
        }

        backgroundSprite.color = targetColor;
    }
}