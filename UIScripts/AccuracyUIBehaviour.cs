using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;

public class AccuracyUIBehaviour : MonoBehaviour
{
    public enum HitResult { Perfect, Good, Miss }

    [Header("Text")]
    [SerializeField] TextMeshProUGUI accuracyText;

    [Header("Settings")]
    [SerializeField] private float displayDuration = 1.2f;

    [SerializeField] EventsControllerBehaviour eventsController;

    [Header("Animation")]
    [SerializeField] float popDuration = .2f;
    [SerializeField] float overshootScale = 1.2f;
    [SerializeField] AnimationCurve popCurve;
    [SerializeField] CanvasGroup canvasGroup;

    Vector3 originalScale;

    private void Awake()
    {
        accuracyText.gameObject.SetActive(false);
        originalScale = accuracyText.transform.localScale;

        if (canvasGroup == null)
        {
            canvasGroup = accuracyText.GetComponent<CanvasGroup>();
        }
    }

    public void ShowResult(HitResult result)
    {
        switch (result)
        {
            case HitResult.Perfect: accuracyText.text = "Perfect";
                accuracyText.color = Color.green;
                break;

            case HitResult.Good: accuracyText.text = "Great";
                accuracyText.color = Color.yellow;
                break;

            case HitResult.Miss: accuracyText.text = "Miss";
                accuracyText.color = Color.red;
                break;
        }

        accuracyText.gameObject.SetActive(true);

        StopAllCoroutines();                         
        StartCoroutine(PopAndHide());
    }

    IEnumerator PopAndHide()
    {
        Transform t = accuracyText.transform;

        t.localScale = Vector3.zero;
        canvasGroup.alpha = 0f;

        float time = 0f;

        
        while (time < popDuration)
        {
            time += Time.deltaTime;
            float tNorm = time / popDuration;

            float scale = Mathf.Lerp(0f, overshootScale, popCurve.Evaluate(tNorm));
            t.localScale = Vector3.one * scale;

            canvasGroup.alpha = tNorm;

            yield return null;
        }

     
        t.localScale = originalScale;

   
        yield return new WaitForSeconds(displayDuration);

       
        float fadeTime = 0.3f;
        time = 0f;

        while (time < fadeTime)
        {
            time += Time.deltaTime;
            canvasGroup.alpha = 1f - (time / fadeTime);
            yield return null;
        }

        Hide();
    }

    public void Hide()
    {
        accuracyText.gameObject.SetActive(false);
    }

    
    private IEnumerator HideAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        Hide();
    }

    private void OnEnable()
    {
        eventsController.OnPerfectHit += () => ShowResult(HitResult.Perfect);
        eventsController.OnGoodHit += () => ShowResult(HitResult.Good);
        eventsController.OnMissHit += () => ShowResult(HitResult.Miss);
    }

    private void OnDisable()
    {
        eventsController.OnPerfectHit -= () => ShowResult(HitResult.Perfect);
        eventsController.OnGoodHit -= () => ShowResult(HitResult.Good);
        eventsController.OnMissHit -= () => ShowResult(HitResult.Miss);
    }
}