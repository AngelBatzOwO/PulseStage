using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("Audio")]
    [SerializeField] AudioSource songAudio;

    [Header("References")]
    [SerializeField] WinScreenUIBehaviour winScreen;
    [SerializeField] ScoreUIBehaviour scoreUI;
    [SerializeField] ComboUIBehaviour comboUI;

    [Header("Settings")]
    [SerializeField] float songLength = 296f;

    private bool resultsShown = false;

    void Update()
    {
        if (resultsShown) return;

        if (songAudio.time >= songLength)
        {
            resultsShown = true;
            TriggerResults();
        }
    }

    void TriggerResults()
    {
        songAudio.Pause();

        winScreen.ShowResults(
            scoreUI.GetScore(),
            scoreUI.GetFinalAccuracy(),
            comboUI.GetMaxCombo()
        );
    }
}