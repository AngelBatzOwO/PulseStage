using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using System;

public class PulseBehaviour : MonoBehaviour
{
    [Header("Visuals")]
    public RectTransform pulseRect;
    public Image holdRing; 
    public float startScale = 0.2f;
    public float targetScale = 1f;

    [Header("Timing")]
    public float perfectWindow = 0.1f;
    public float goodWindow = 0.2f;

    public float perfectEnergyMultiplier = 1f;

    private bool active = false;
    private bool isHold = false;
    private bool isHolding = false;

    private float travelTime;
    private float holdDuration;
    private float spawnSongTime;

    private AudioSource musicSource;

    public event Action OnPerfect;
    public event Action OnGood;
    public event Action OnMiss;

    CrowdManager crowdManager;

    public void Initialize(
        float travelTime,
        bool holdType,
        float holdTime,
        float spawnTime,
        AudioSource source)
    {
        this.travelTime = travelTime;
        this.isHold = holdType;
        this.holdDuration = holdTime;
        this.spawnSongTime = spawnTime;
        this.musicSource = source;

        active = true;
        isHolding = false;

        transform.localScale = Vector3.one * startScale;

        if (holdRing != null)
        {
            holdRing.gameObject.SetActive(isHold);
            holdRing.fillAmount = 1f;
            Debug.Log("Set active is working");
        }

        gameObject.SetActive(true);
    }

    void Update()
    {
        if (!active || musicSource == null)
            return;

        float songTime = musicSource.time;
        float travelProgress = (songTime - spawnSongTime) / travelTime;
        travelProgress = Mathf.Clamp01(travelProgress);

   
        float scaleValue = Mathf.Lerp(startScale, targetScale, travelProgress);
        transform.localScale = Vector3.one * scaleValue;

        if (holdRing != null && isHold)
        {

            holdRing.rectTransform.localScale = Vector3.one * scaleValue;
        }

        if (isHold)
            UpdateHold(songTime);
        else
            UpdateTap(songTime);
    }

    void UpdateTap(float songTime)
    {
        if (songTime > spawnSongTime + travelTime + goodWindow)
            Miss();
    }

    void UpdateHold(float songTime)
    {
        float hitTime = spawnSongTime + travelTime;


        if (!isHolding && Mouse.current.leftButton.wasPressedThisFrame)
        {
            float error = Mathf.Abs(songTime - hitTime);
            if (error <= goodWindow)
            {
                isHolding = true;
            }
        }

        if (isHolding)
        {
            float holdProgress = (songTime - hitTime) / holdDuration;
            holdProgress = Mathf.Clamp01(holdProgress);

            if (holdRing != null)
            {
                holdRing.fillAmount = 1f - holdProgress;
            }
               

            if (holdProgress >= 1f)
            {
                Perfect();
                crowdManager.TriggerBounce();
                return;
            }

            if (!Mouse.current.leftButton.isPressed)
            {
                Miss();
                return;
            }
        }
        else
        {
            if (songTime > hitTime + goodWindow && !isHolding)
            {
                Miss();
                return;
            }
        }
    }

    public bool TryHit()
    {
        if (!active || musicSource == null)
            return false;

        float songTime = musicSource.time;
        float hitTime = spawnSongTime + travelTime;
        float error = Mathf.Abs(songTime - hitTime);

        if (isHold)
        {
            if (Mouse.current.leftButton.wasPressedThisFrame && error <= goodWindow)
            {
                isHolding = true;
                return true;
            }
            return false;
        }
        
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            if (error <= perfectWindow)
            {
                Perfect();
                return true;
            }
            if (error <= goodWindow)
            {
                Good();
                return true;
            }
        }

        return false;
    }

    public void SetCrowdManager(CrowdManager manager)
    {
        crowdManager = manager;
    }

    void Perfect()
    {
        EndPulse();
        OnPerfect?.Invoke();
    }

    void Good()
    {
        EndPulse();
        OnGood?.Invoke();
    }

    void Miss()
    {
        EndPulse();
        OnMiss?.Invoke();
    }

    void EndPulse()
    {
        active = false;
        gameObject.SetActive(false);
    }
}