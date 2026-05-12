using UnityEngine;
using UnityEngine.UI;

public class TutorialHoldVisual : MonoBehaviour
{
    [Header("Outer Ring (Approach Scale)")]
    [SerializeField] Transform outerRing;
    [SerializeField] float startScale = 0.2f;
    [SerializeField] float targetScale = 1f;
    [SerializeField] float approachDuration = 1f;

    [Header("Inner Ring (Hold Fill Indicator)")]
    [SerializeField] Image holdFill;
    [SerializeField] float holdDuration = 2f;

    [Header("Loop")]
    [SerializeField] bool loop = true;

    float timer = 0f;
    bool holdPhase = false;

    void OnEnable()
    {
        ResetVisual();
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (!holdPhase)
        {
            float t = timer / approachDuration;
            t = Mathf.Clamp01(t);

            float scale = Mathf.Lerp(startScale, targetScale, t);
            outerRing.localScale = Vector3.one * scale;

            if (t >= 1f)
            {
                holdPhase = true;
                timer = 0f;
            }
        }
        else
        {
            float t = timer / holdDuration;
            t = Mathf.Clamp01(t);

            if (holdFill != null)
            {
                holdFill.fillAmount = 1f - t;

                if (t >= 1f)
                {
                    holdFill.gameObject.SetActive(false);
                }
            }

            if (t >= 1f)
            {
                if (loop)
                {
                    ResetVisual();
                }
                else
                {
                    Destroy(gameObject);
                }
            }
        }
    }

    void ResetVisual()
    {
        timer = 0f;
        holdPhase = false;

        if (outerRing != null)
            outerRing.localScale = Vector3.one * startScale;

        if (holdFill != null)
        {
            holdFill.gameObject.SetActive(true);
            holdFill.fillAmount = 1f;
        }
    }
}