using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PulseChargeGlowUIBehaviour : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private List<GameObject> glowObjects = new List<GameObject>();
    [SerializeField] private PulseChargeBehaviour pulseCharge;

    [Header("Pulse Settings")]
    [SerializeField] private float pulseSpeed = 4f;
    [SerializeField] private float pulseAmount = 0.1f;

    private Coroutine glowRoutine;
    private bool isMaxed = false;

    private List<Vector3> originalScales = new List<Vector3>();

    private void Start()
    {
        originalScales.Clear();

        foreach (var obj in glowObjects)
        {
            obj.SetActive(false);
            originalScales.Add(obj.transform.localScale);
        }
    }

    private void Update()
    {
        CheckCharge();
    }

    public void CheckCharge()
    {
        if (pulseCharge.pulseCharge >= 100f && !isMaxed)
        {
            isMaxed = true;
            EnableGlow();
        }
        else if (pulseCharge.pulseCharge < 100f && isMaxed)
        {
            isMaxed = false;
            DisableGlow();
        }
    }

    void EnableGlow()
    {
        foreach (var obj in glowObjects)
        {
            obj.SetActive(true);
        }

        if (glowRoutine == null)
            glowRoutine = StartCoroutine(GlowPulse());
    }

    void DisableGlow()
    {
        if (glowRoutine != null)
        {
            StopCoroutine(glowRoutine);
            glowRoutine = null;
        }

        for (int i = 0; i < glowObjects.Count; i++)
        {
            glowObjects[i].transform.localScale = originalScales[i];
            glowObjects[i].SetActive(false);
        }
    }

    IEnumerator GlowPulse()
    {
        float time = 0f;

        while (true)
        {
            time += Time.deltaTime;

            for (int i = 0; i < glowObjects.Count; i++)
            {
                float offset = i * 0.2f; 
                float scaleMultiplier = 1f + Mathf.Sin((time + offset) * pulseSpeed) * pulseAmount;

                glowObjects[i].transform.localScale = originalScales[i] * scaleMultiplier;
            }

            yield return null;
        }
    }
}