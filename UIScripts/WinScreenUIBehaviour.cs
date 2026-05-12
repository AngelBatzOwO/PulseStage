using System.Collections;
using UnityEngine;
using TMPro;

public class WinScreenUIBehaviour : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] GameObject winScreenPanel;
    [SerializeField] CanvasGroup canvasGroup;

    [SerializeField] TextMeshProUGUI OGScoreText;
    [SerializeField] TextMeshProUGUI OGAccText;
    [SerializeField] TextMeshProUGUI OGCombo;

    [Header("Text")]
    [SerializeField] TextMeshProUGUI scoreText;
    [SerializeField] TextMeshProUGUI accuracyText;
    [SerializeField] TextMeshProUGUI comboText;

    [Header("Animation")]
    [SerializeField] float fadeTime = 0.5f;
    [SerializeField] float countDuration = 1.5f;

    void Start()
    {
        winScreenPanel.SetActive(false);
        canvasGroup.alpha = 0f;
    }

    public void ShowResults(int finalScore, float accuracy, int maxCombo)
    {
        Time.timeScale = 0f;
       
        winScreenPanel.gameObject.SetActive(true);
        OGScoreText.gameObject.SetActive(false);
        OGAccText.gameObject.SetActive(false);
        OGCombo.gameObject.SetActive(false);
        StartCoroutine(Animate(finalScore, accuracy, maxCombo));
    }

    IEnumerator Animate(int finalScore, float accuracy, int maxCombo)
    {
        // Fade in
        float t = 0f;

        while (t < fadeTime)
        {
            t += Time.unscaledDeltaTime;
            canvasGroup.alpha = t / fadeTime;
            yield return null;
        }

        canvasGroup.alpha = 1f;

        float timer = 0f;

        int shownScore = 0;
        float shownAcc = 0f;
        int shownCombo = 0;

        while (timer < countDuration)
        {
            timer += Time.unscaledDeltaTime;
            float p = timer / countDuration;

            shownScore = Mathf.RoundToInt(Mathf.Lerp(0, finalScore, p));
            shownAcc = Mathf.Lerp(0f, accuracy, p);
            shownCombo = Mathf.RoundToInt(Mathf.Lerp(0, maxCombo, p));

            scoreText.text = "Score: " + shownScore;
            accuracyText.text = "Accuracy: " + shownAcc.ToString("F1") + "%";
            comboText.text = "Max Combo: " + shownCombo;

            yield return null;
        }

        scoreText.text = "Score: " + finalScore;
        accuracyText.text = "Accuracy: " + accuracy.ToString("F1") + "%";
        comboText.text = "Max Combo: " + maxCombo;
    }
}