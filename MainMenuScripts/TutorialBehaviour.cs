using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class TutorialClickBehaviour : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] TextMeshProUGUI tutorialText;

    [Header("Messages")]
    [TextArea(2, 5)]
    [SerializeField] List<string> messages;

    [Header("Pulse")]
    [SerializeField] GameObject tutorialPulsePrefab;
    [SerializeField] Transform pulseSpawnParent;


    [Header("Next Scene")]
    [SerializeField] string nextSceneName = "GameScene";

    int currentIndex = 0;
    bool canClick = true;

    void Start()
    {
        ShowMessage();
    }

    void Update()
    {
        if (!canClick) return;

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            NextMessage();
        }
    }

    void ShowMessage()
    {
        tutorialText.text = messages[currentIndex];

        if (currentIndex == 4) 
        {
            tutorialPulsePrefab.SetActive(true);
            SpawnPulse();
        }
        else
        {
            tutorialPulsePrefab?.SetActive(false);
        }

        
    }

    void SpawnPulse()
    {
        if (tutorialPulsePrefab != null && pulseSpawnParent != null)
        {
            Instantiate(tutorialPulsePrefab, pulseSpawnParent);
        }
    }

    void NextMessage()
    {
        currentIndex++;

        if (currentIndex >= messages.Count)
        {
            EndTutorial();
            return;
        }

        ShowMessage();
    }

    void EndTutorial()
    {
        canClick = false;
        SceneManager.LoadScene(nextSceneName);
    }
}