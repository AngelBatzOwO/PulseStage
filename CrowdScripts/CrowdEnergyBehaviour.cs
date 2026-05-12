using UnityEngine;
using System;
using UnityEngine.Rendering;

public class CrowdEnergyBehaviour : MonoBehaviour
{
    [SerializeField] private ComboUIBehaviour comboUIBehaviour;
    [SerializeField] private SegmentedBarBehaviour segmentedBar;
    [SerializeField] CrowdAudioBehaviour crowdAudio;

    bool reachedThreshold = false;
    bool playedRecoverySound = false; 

    [Range(0f, 1f)]
    public float crowdEnergy = 1f;

    float rawEnergy = 1f;

    [Header("Tuning")]
    public float drainRate = 0.1f;
    public float perfectGain = 0.12f;
    public float goodGain = 0.07f;
    public float missPenalty = 0.1f;

    public float comboScaling = 0.02f;
    public float maxComboMultiplier = 2f;

    public event Action OnCrowdDepleted;

    private bool hasLost = false;
    public bool hypeActive = false;
    public float hypeMultiplayer = 2f;

    private void Update()
    {
        DrainEnergy();
        CheckLoseCondition();
    }

    void DrainEnergy()
    {
        rawEnergy -= drainRate * Time.deltaTime;
        crowdEnergy = Mathf.Clamp01(rawEnergy);
        segmentedBar.SetValue(crowdEnergy);
    }

    // LOSE CONDITION PLAYS ADUIO AND ACTIVATES LOSE SCREEN
    void CheckLoseCondition()
    {
        if (crowdEnergy <= 0 && !hasLost)
        {
            hasLost = true;
            Debug.Log("Crowd left! You lose.");
            OnCrowdDepleted?.Invoke();
            crowdAudio.PlayLoseSound();
        }
    }

    public void HandlePerfect(float perfectEnergyMultiplier = 1f)
    {
        float comboMultiplier = GetComboMultiplier(comboUIBehaviour.comboCount);
        if (hypeActive)
        {
            AddEnergy(perfectGain * comboMultiplier * hypeMultiplayer * perfectEnergyMultiplier);
        }
        else
        {
            AddEnergy(perfectGain * comboMultiplier);
        }
    }

    public void HandleGood()
    {
        float comboMultiplier = GetComboMultiplier(comboUIBehaviour.comboCount * 0.75f);
        AddEnergy(goodGain * comboMultiplier);
    }

    public void HandleMiss()
    {
        AddEnergy(-missPenalty);
    }

    float GetComboMultiplier(float combo)
    {
        float multiplier = 1f + (combo * comboScaling);
        return Mathf.Min(multiplier, maxComboMultiplier);
    }

    public void AddEnergy(float amount)
    {
        rawEnergy += amount;

        if (rawEnergy >= 1f)
        {
            rawEnergy = 1f;
            segmentedBar.FlashFull();
        }

        crowdEnergy = Mathf.Clamp01(rawEnergy);
        segmentedBar.SetValue(crowdEnergy);

        CheckThresholdSequence();

    }

    private void CheckThresholdSequence()
    {
        if (crowdEnergy <= .3f)
        {
            reachedThreshold = true;
        }

        if (reachedThreshold && crowdEnergy >= .8f && !playedRecoverySound)
        {
            crowdAudio.PlayShockedSound();
            playedRecoverySound = true;
        }
    }
}