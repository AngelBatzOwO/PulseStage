using UnityEngine;

public class PulseMovementBehaviour : MonoBehaviour
{
    RectTransform rect;

    Vector2 startPos;
    Vector2 hitPos;
    float hitTime;
    float travelTime;
    AudioSource musicSource;

    public void Initialize(Vector2 start, Vector2 hit, float pulseHitTime, float travel, AudioSource source)
    {
        rect = GetComponent<RectTransform>();
        startPos = start;
        hitPos = hit;
        hitTime = pulseHitTime;
        travelTime = travel;
        musicSource = source;

        rect.anchoredPosition = startPos;
    }

    void Update()
    {
        if (musicSource == null || rect == null) return;

        float songTime = musicSource.time;
        float spawnTime = hitTime - travelTime;

        float progress = (songTime - spawnTime) / travelTime;
        progress = Mathf.Clamp01(progress);

        rect.anchoredPosition = Vector2.Lerp(startPos, hitPos, progress);

        if (songTime > hitTime + 1f)
            Destroy(gameObject);
    }
}