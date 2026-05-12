using System.Collections;
using TMPro;
using UnityEngine;

public class ComboUIBehaviour : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI comboUI;
    [SerializeField] EventsControllerBehaviour eventsController;

    [Header("Sound")]
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip comboMilestoneSFX;

    [Header("Animation")]
    Color targetColor;
    Coroutine colorRoutine;
    [SerializeField] float popDuration = .2f;
    [SerializeField] float overshootScale = 1.2f;
    [SerializeField] AnimationCurve popCurve;
    [SerializeField] CanvasGroup canvasGroup;

    Vector3 originalScale;

    public int comboCount;
    private int maxCombo;

    private void Awake()
    {
        originalScale = comboUI.transform.localScale;
    }
    private void OnEnable()
    {
        eventsController.OnPerfectHit += IncreaseCombo;
        eventsController.OnGoodHit += IncreaseCombo;
        eventsController.OnMissHit += ResetCombo;
    }

    private void OnDisable()
    {
        eventsController.OnPerfectHit -= IncreaseCombo;
        eventsController.OnGoodHit -= IncreaseCombo;
        eventsController.OnMissHit -= ResetCombo;
    }

    public void IncreaseCombo()
    {
        comboCount++;

        StartCoroutine(PopAndHide());

        if (comboCount > maxCombo)
            maxCombo = comboCount;

        comboUI.text = comboCount.ToString();

        if (comboCount % 25 == 0)
        {
            PlayMilestoneSound();
        }

        UpdateComboColor();
    }

    void UpdateComboColor()
    {
        if (comboCount < 25)
            comboUI.color = Color.white;
        else if (comboCount < 50)
            comboUI.color = Color.yellow;
        else if (comboCount < 75)
            comboUI.color = Color.green;
        else if (comboCount >= 100)
            comboUI.color = Color.lightBlue;
    }

    public void ResetCombo()
    {
        comboCount = 0;
        comboUI.text = comboCount.ToString();
    }

    void PlayMilestoneSound()
    {
        if (audioSource != null && comboMilestoneSFX != null)
        {
            audioSource.PlayOneShot(comboMilestoneSFX);
        }
    }

    public int GetMaxCombo()
    {
        return maxCombo;
    }

    IEnumerator PopAndHide()
    {
        Transform t = comboUI.transform;


        float time = 0f;


        while (time < popDuration)
        {
            time += Time.deltaTime;
            float tNorm = time / popDuration;

            float scale = Mathf.Lerp(1f, overshootScale, popCurve.Evaluate(tNorm));
            t.localScale = originalScale * scale;

            yield return null;
        }
        t.localScale = originalScale;
    }

    IEnumerator LerpComboCount(Color newColor)
    {
        Color startColor = comboUI.color;
        float time = 0f;

        while (time < 1f)
        {
            time += Time.deltaTime * 8f;
            comboUI.color = Color.Lerp(startColor, newColor, time);
            yield return null;
        }
        comboUI.color = newColor;
    }

    void SetComboColor(Color newColor)
    {
        if (colorRoutine != null)
            StopCoroutine(colorRoutine);
        colorRoutine = StartCoroutine(LerpComboCount(newColor));
    }


}