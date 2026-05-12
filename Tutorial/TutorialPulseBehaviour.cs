using UnityEngine;

public class TutorialPulseVisual : MonoBehaviour
{
    [Header("Scaling")]
    [SerializeField] float startScale = 0.2f;
    [SerializeField] float targetScale = 1f;
    [SerializeField] float duration = 1f;

    [Header("Loop")]
    [SerializeField] bool loop = true;

    float timer = 0f;

    void OnEnable()
    {
        timer = 0f;
        transform.localScale = Vector3.one * startScale;
    }

    void Update()
    {
        timer += Time.deltaTime;

        float t = timer / duration;
        float scale = Mathf.Lerp(startScale, targetScale, t);

        transform.localScale = Vector3.one * scale;

        if (t >= 1f)
        {
            if (loop)
            {
                timer = 0f;
                transform.localScale = Vector3.one * startScale;
            }
            else
            {
                Destroy(gameObject);
            }
        }
    }
}