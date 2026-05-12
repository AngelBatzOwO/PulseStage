using UnityEngine;

public class MusicManagerBehaviour : MonoBehaviour
{
    [SerializeField]
    AudioSource musicSource;

    [Header("Debug")]
    [SerializeField]
    float startTime = 0f;

    private void Start()
    {
        if (startTime > 0f && musicSource != null)
        {
            musicSource.time = Mathf.Clamp(startTime, 0f, musicSource.clip.length);
            musicSource.Play();
        }
    }

    private void Update()
    {
        float songTime = musicSource.time;
    }

    public float StartTime => startTime;
}
