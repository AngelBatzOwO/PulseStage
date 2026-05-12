using UnityEngine;
using UnityEngine.InputSystem;
using System;

public class PulseControllerBehaviour : MonoBehaviour
{
    [Header("Timing")]
    public float perfectWindow = 0.1f;
    public float goodWindow = 0.2f;

    [Header("Ring")]
    public RectTransform pulseRing;
    public float startScale = 0.2f;
    public float targetScale = 1f;

    [Header("Multipliers")]
    public float perfectEnergyMultiplier = 1f;

    [Header("References")]
    [SerializeField] PulseChargeBehaviour pulseCharge;
    [SerializeField] EventsControllerBehaviour eventsController;
    [SerializeField] CrowdEnergyBehaviour crowdEnergy;

    public event Action OnPerfectHit;
    public event Action OnGoodHit;
    public event Action OnMissHit;

    float pulseStartTime;
    float pulseDuration = 1f;
    bool pulseActive = false;

    void Start()
    {
        pulseRing.gameObject.SetActive(false);
    }

    void Update()
    {
        if (!pulseActive) return;
        UpdatePulseVisual();
        HandleInput();
        CheckMiss();
    }

    public void SpawnPulse(float duration)
    {
        pulseDuration = duration;
        pulseStartTime = Time.time;
        pulseActive = true;
        pulseRing.localScale = Vector3.one * startScale;
        pulseRing.gameObject.SetActive(true);
    }

    void UpdatePulseVisual()
    {
        float progress = (Time.time - pulseStartTime) / pulseDuration;
        float scale = Mathf.Lerp(startScale, targetScale, progress);
        pulseRing.localScale = Vector3.one * scale;
    }

    void HandleInput()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            float progress = (Time.time - pulseStartTime) / pulseDuration;
            float error = Mathf.Abs(progress - 1f);

            if (error <= perfectWindow)
                Perfect();
            else if (error <= goodWindow)
                Good();
            else
                Miss();
        }
    }

    void CheckMiss()
    {
        float progress = (Time.time - pulseStartTime) / pulseDuration;
        if (progress > 1f + goodWindow)
            Miss();
    }

    void Perfect()
    {
        EndPulse();
        eventsController.Perfect();
        pulseCharge.OnPerfect();
        crowdEnergy.HandlePerfect(perfectEnergyMultiplier);
        OnPerfectHit?.Invoke();
    }

    void Good()
    {
        EndPulse();
        eventsController.Good();
        pulseCharge.OnGood();
        crowdEnergy.HandleGood();
        OnGoodHit?.Invoke();
    }

    void Miss()
    {
        EndPulse();
        eventsController.Miss();
        crowdEnergy.HandleMiss();
        OnMissHit?.Invoke();
    }

    void EndPulse()
    {
        pulseActive = false;
        pulseRing.gameObject.SetActive(false);
    }
}