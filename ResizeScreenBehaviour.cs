using UnityEngine;

public class ResizeScreenBehaviour : MonoBehaviour
{

    void Start()
    {
        Screen.SetResolution(1920, 1080, FullScreenMode.FullScreenWindow);
    }

}
