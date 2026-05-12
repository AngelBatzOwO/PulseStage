using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using System;

public class PulseSpawnerBehaviour : MonoBehaviour
{
    [Header("Prefabs")]
    public PulseBehaviour tapPrefab;
    public PulseBehaviour holdPrefab;

    [Header("References")]
    public Transform spawnParent;
    public AudioSource musicSource;
    public MusicManagerBehaviour musicManager;

    [Header("Settings")]
    public float pulseTravelDistance = 1f;
    public float pulseSpeed = 2f;

    [Header("Game Systems")]
    public PulseChargeBehaviour pulseCharge;
    public EventsControllerBehaviour eventsController;
    public CrowdEnergyBehaviour crowdEnergy;
    public AbilityManagerBehaviour abilityManager;

    private BeatmapDataBehaviour beatmap;
    private int currentPulseIndex = 0;
    private List<PulseBehaviour> activePulses = new List<PulseBehaviour>();

    public event Action OnPerfectHit;
    public event Action OnGoodHit;
    public event Action OnMissHit;

    [SerializeField]
    CrowdManager crowdManager;

    void Start()
    {
        if (musicManager != null && musicManager.StartTime > 0f)
            SkipToTime(musicManager.StartTime);
    }

    // FOR TESTING 
    void SkipToTime(float time)
    {
        if (beatmap == null) return;

        float travelTime = pulseTravelDistance / pulseSpeed;

        while (currentPulseIndex < beatmap.pulses.Length)
        {
            float spawnTime = beatmap.pulses[currentPulseIndex].time - travelTime;
            if (spawnTime < time)
                currentPulseIndex++;
            else
                break;
        }

        Debug.Log($"[PulseSpawner] Skipped to pulse index {currentPulseIndex} for start time {time}s");
    }

    void Update()
    {
        if (beatmap == null || musicSource == null)
            return;
        if (currentPulseIndex >= beatmap.pulses.Length)
            return;

        float songTime = musicSource.time;

        while (currentPulseIndex < beatmap.pulses.Length)
        {
            var data = beatmap.pulses[currentPulseIndex];
            float travelTime = pulseTravelDistance / pulseSpeed;
            float spawnTime = data.time - travelTime;

            if (songTime >= spawnTime)
            {
                SpawnPulse(data, travelTime, spawnTime);
                currentPulseIndex++;
            }
            else
                break;
        }

        HandleInput();
        activePulses.RemoveAll(p => !p.gameObject.activeSelf);
    }

    void SpawnPulse(PulseData data, float travelTime, float spawnTime)
    {
        PulseBehaviour prefab = data.type == "hold" ? holdPrefab : tapPrefab;
        PulseBehaviour pulse = Instantiate(prefab, spawnParent);

        pulse.SetCrowdManager(crowdManager);
        pulse.Initialize(
            travelTime,
            data.type == "hold",
            data.duration,
            spawnTime,
            musicSource);

        if (abilityManager != null)
            abilityManager.ApplyActiveMods(pulse);

        pulse.OnPerfect += () => HandleHit(true, pulse.perfectEnergyMultiplier);
        pulse.OnGood += () => HandleHit(false, 1f);
        pulse.OnMiss += () => HandleMiss();

        activePulses.Add(pulse);
    }

    void HandleInput()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame ||
            Mouse.current.leftButton.isPressed)
        {
            foreach (var pulse in activePulses)
            {
                if (pulse.TryHit())
                    break;
            }
        }
    }

    void HandleHit(bool perfect, float energyMultiplier = 1f)
    {
        if (perfect)
        {
            eventsController.Perfect();
            pulseCharge.OnPerfect();
            crowdEnergy.HandlePerfect(energyMultiplier);
            OnPerfectHit?.Invoke();
        }
        else
        {
            eventsController.Good();
            pulseCharge.OnGood();
            crowdEnergy.HandleGood();
            OnGoodHit?.Invoke();
        }
    }

    void HandleMiss()
    {
        eventsController.Miss();
        crowdEnergy.HandleMiss();
        OnMissHit?.Invoke();
    }

    public void LoadBeatmap(BeatmapDataBehaviour data)
    {
        beatmap = data;
        currentPulseIndex = 0;
    }
}