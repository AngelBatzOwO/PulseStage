using TMPro;
using UnityEngine;

public class ScoreUIBehaviour : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] TextMeshProUGUI scoreText;
    [SerializeField] TextMeshProUGUI accuracyText;

    [Header("References")]
    [SerializeField] PulseSpawnerBehaviour pulseSpawner;

    private int score = 0;
    private int totalNotes = 0;
    private int perfectHits = 0;
    private int goodHits = 0;
    private int missHits = 0;

    const int PERFECT_SCORE = 300;
    const int GOOD_SCORE = 100;

    void Start()
    {
        pulseSpawner.OnPerfectHit += HandlePerfect;
        pulseSpawner.OnGoodHit += HandleGood;
        pulseSpawner.OnMissHit += HandleMiss;

        UpdateUI();
    }

    void HandlePerfect()
    {
        score += PERFECT_SCORE;
        perfectHits++;
        totalNotes++;
        UpdateUI();
    }

    void HandleGood()
    {
        score += GOOD_SCORE;
        goodHits++;
        totalNotes++;
        UpdateUI();
    }

    void HandleMiss()
    {
        missHits++;
        totalNotes++;
        UpdateUI();
    }

    void UpdateUI()
    {
        scoreText.text = score.ToString("D6");
        accuracyText.text = GetAccuracy().ToString("F1") + "%";
    }

    float GetAccuracy()
    {
        if (totalNotes == 0) return 100f;
        float weighted = (perfectHits * 1f + goodHits * 0.5f) / totalNotes;
        return weighted * 100f;
    }

    public int GetScore() => score;
    public float GetFinalAccuracy() => GetAccuracy();
}