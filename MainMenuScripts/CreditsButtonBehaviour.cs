using UnityEngine;
using UnityEngine.SceneManagement;

public class CreditsButtonBehaviour : MonoBehaviour
{
    public void LoadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
}
