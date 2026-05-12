using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameStartBehaviour : MonoBehaviour
{
    [SerializeField] AudioSource songAudio;
    [SerializeField] PulseSpawnerBehaviour pulseSpawner;
    [SerializeField] GameObject startText;
    [SerializeField] GameObject comboText;
    [SerializeField] CrowdEnergyBehaviour energyBehaviour;
    [SerializeField] TextMeshProUGUI countdownText;
    [SerializeField] Animator countdownAnimation;

    private bool started = false;

    void Start()
    {
        songAudio.Pause();
        pulseSpawner.enabled = false;
        Time.timeScale = 0f;
        countdownText.gameObject.SetActive(false);
        Animation countdownAnimation = GetComponent<Animation>();
    }

    void Update()
    {
        if (started) return;

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            started = true;
            startText.gameObject.SetActive(false);
            StartCoroutine(StartCountdown());
        }
    }

    IEnumerator StartCountdown()
    {
        countdownText.gameObject.SetActive(true);

        yield return CountdownStep("3");
        yield return CountdownStep("2");
        yield return CountdownStep("1");
        countdownText.text = "GO!";
        countdownAnimation.SetTrigger("Play");

        StartGame();

        yield return new WaitForSecondsRealtime(0.5f);
        countdownText.gameObject.SetActive(false);
    }

    IEnumerator CountdownStep(string number)
    {
        countdownText.text = number;
        countdownAnimation.SetTrigger("Play");
        yield return new WaitForSecondsRealtime(1f);
    }

    void StartGame()
    {
        started = true;

        Time.timeScale = 1f;
        pulseSpawner.enabled = true;
        songAudio.Play();
        startText.SetActive(false);
        comboText.SetActive(true);
        this.gameObject.SetActive(false);
        energyBehaviour.crowdEnergy = 1f;
        Debug.Log("Game Started");
        countdownText.gameObject.SetActive(false);
    }
}