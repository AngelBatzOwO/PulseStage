using System.Collections;
using UnityEngine;

public class CrowdMemberBehaviour : MonoBehaviour
{
    private RectTransform rect;
    private Vector3 basePos;

    [Header("Sway (optional per member)")]
    [SerializeField] float swayAmount = 10f;
    [SerializeField] float swaySpeed = 6f;

    float swayTime;

    void Awake()
    {
        rect = GetComponent<RectTransform>();
        basePos = rect.localPosition;
    }

    void Update()
    {
        swayTime += Time.deltaTime * swaySpeed;
        float sway = Mathf.Sin(swayTime) * swayAmount;

        rect.localPosition = basePos + new Vector3(sway, 0, 0);
    }

    public void Bounce()
    {
        StartCoroutine(BounceRoutine());
    }

    IEnumerator BounceRoutine()
    {
        float bounceAmount = Random.Range(0.1f, 1f);
        float speed = Random.Range(0.5f, 2f);

        float t = 0;

        while (t < 1f)
        {
            t += Time.deltaTime * speed;

            float y = Mathf.Sin(t * Mathf.PI) * bounceAmount;
            rect.localPosition = basePos + new Vector3(0, y, 0);

            yield return null;
        }

        rect.localPosition = basePos;
    }
}