using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class SegmentedBarBehaviour : MonoBehaviour
{
    [Header("Segments")]
    public Image[] segments;         

    [Header("Colors")]
    public Color litColor;           
    public Color dimColor;
    public Color partialColor;

    [Range(0f, 1f)]
    public float value = 1f;         

    void Update()
    {
        UpdateSegments();
    }

    public void SetValue(float newValue)
    {
        value = Mathf.Clamp01(newValue);
    }

    void UpdateSegments()
    {
        float exactLit = value * segments.Length; 

        for (int i = 0; i < segments.Length; i++)
        {
            if (i < Mathf.FloorToInt(exactLit))
            {
                // fully lit
                segments[i].color = litColor;
                SetFill(segments[i], 1f);
            }
            else if (i == Mathf.FloorToInt(exactLit))
            {
                // partial segment
                float partial = exactLit - Mathf.Floor(exactLit);
                segments[i].color = partialColor;
                SetFill(segments[i], partial);
            }
            else
            {
                // fully dim
                segments[i].color = dimColor;
                SetFill(segments[i], 1f);
            }
        }
    }

    void SetFill(Image seg, float fillAmount)
    {
        seg.type = Image.Type.Filled;
        seg.fillMethod = Image.FillMethod.Horizontal;
        seg.fillOrigin = (int)Image.OriginHorizontal.Left;
        seg.fillAmount = fillAmount;
    }

    public void FlashFull()
    {
        StartCoroutine(FlashAllSegements());
    }

    IEnumerator FlashAllSegements()
    {
        Color bright = litColor * 1.5f;
        foreach (var seg in segments)
            seg.color = bright;

        yield return new WaitForSeconds(0.2f);
        UpdateSegments();
    }
}