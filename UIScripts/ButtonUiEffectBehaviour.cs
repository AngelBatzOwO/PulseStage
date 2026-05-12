using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ButtonUiEffectBehaviour : MonoBehaviour
{
    public float glowDuration = 0.15f;

    public void TriggerGlow(GameObject glowObj)
    {
        StartCoroutine(Glow(glowObj));
    }

    IEnumerator Glow(GameObject glowObj)
    {
        Image img = glowObj.GetComponent<Image>();
        glowObj.SetActive(true);

        // Fade in
        for (float t = 0; t < 1; t += Time.deltaTime / 0.05f)
        {
            img.color = new Color(img.color.r, img.color.g, img.color.b, t);
            yield return null;
        }

        // Fade out
        for (float t = 1; t > 0; t -= Time.deltaTime / 0.1f)
        {
            img.color = new Color(img.color.r, img.color.g, img.color.b, t);
            yield return null;
        }

        glowObj.SetActive(false);
    }
}