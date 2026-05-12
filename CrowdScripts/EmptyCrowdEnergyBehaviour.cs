using UnityEngine;
using UnityEngine.SceneManagement;

public class EmptyCrowdEnergyBehaviour : MonoBehaviour
{
    [SerializeField] CrowdEnergyBehaviour crowdEnergy;
    [SerializeField] GameObject loseScreenUI;
    [SerializeField] AudioSource musicSource;

    private void OnEnable()
    {
        crowdEnergy.OnCrowdDepleted += ShowLoseScreen;
    }

    private void OnDisable()
    {
        crowdEnergy.OnCrowdDepleted -= ShowLoseScreen;
    }

    void ShowLoseScreen()
    {
        Debug.Log("Lose Screen Activated");

        loseScreenUI.SetActive(true);

        Time.timeScale = 0f;

        if (musicSource != null)
            musicSource.Stop();
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
