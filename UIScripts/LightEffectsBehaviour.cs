using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LightEffectsBehaviour : MonoBehaviour
{
    [Header("Lights")]
    [SerializeField] private List<SpriteRenderer> lights = new List<SpriteRenderer>();

    [Header("Events")]
    [SerializeField] private EventsControllerBehaviour eventsController;

    [Header("Colors")]
    [SerializeField] private Color[] colorPalette;

    [Header("Movement")]
    [SerializeField] private float moveAmount = 0.2f;
    [SerializeField] private float moveSpeed = 2f;

    [Header("Flash")]
    [SerializeField] private float flashIntensity = 1f;
    [SerializeField] private float flashTime = 0.08f;

    private Vector3[] originalPositions;

    private void Awake()
    {
        lights = new List<SpriteRenderer>(GetComponentsInChildren<SpriteRenderer>());

        originalPositions = new Vector3[lights.Count];

        for (int i = 0; i < lights.Count; i++)
        {
            originalPositions[i] = lights[i].transform.localPosition;
        }

        SetAllLights(0f);
    }

    private void Update()
    {
        AnimateMovement();
    }

    private void OnEnable()
    {
        eventsController.OnPerfectHit += TriggerLights;
        eventsController.OnGoodHit += TriggerLights;
    }

    private void OnDisable()
    {
        eventsController.OnPerfectHit -= TriggerLights;
        eventsController.OnGoodHit -= TriggerLights;
    }

    void TriggerLights()
    {
        ApplyRandomColors();
        StartCoroutine(FlashEffect());
    }

    IEnumerator FlashEffect()
    {
        SetAllLights(flashIntensity);
        yield return new WaitForSeconds(flashTime);
        SetAllLights(0f);
    }

    void SetAllLights(float intensity)
    {
        for (int i = 0; i < lights.Count; i++)
        {
            Color c = lights[i].color;
            c.a = intensity;
            lights[i].color = c;
        }
    }

    void ApplyRandomColors()
    {
        if (colorPalette.Length == 0) return;

        for (int i = 0; i < lights.Count; i++)
        {
            Color c = colorPalette[Random.Range(0, colorPalette.Length)];
            c.a = lights[i].color.a;
            lights[i].color = c;
        }
    }

    void AnimateMovement()
    {
        for (int i = 0; i < lights.Count; i++)
        {
            float offsetX = Mathf.Sin(Time.time * moveSpeed + i) * moveAmount;
            float offsetY = Mathf.Cos(Time.time * moveSpeed + i * 0.5f) * moveAmount;

            lights[i].transform.localPosition =
                originalPositions[i] + new Vector3(offsetX, offsetY, 0f);
        }
    }
}
