using UnityEngine;

public class CrowdAudioBehaviour : MonoBehaviour
{
   [SerializeField] AudioSource crowdLose;
   [SerializeField] AudioSource crowdShocked;
    public void PlayLoseSound()
    {
        crowdLose.Play();
    }

    public void PlayShockedSound()
    {
        crowdShocked.Play();
    }
}
