using UnityEngine;

public class PulseChargeBehaviour : MonoBehaviour
{
    [SerializeField] AbilityManagerBehaviour abilityManager;
    [SerializeField] SegmentedBarBehaviour segmentedBar;
    [SerializeField] PulseChargeGlowUIBehaviour pulseChargeGlowUI;

    [Range(0, 100)]
    public int pulseCharge { get; set; }

    public int perfectGain = 10;
    public int goodGain = 5;

    public void OnPerfect()
    {
        ApplyChange(perfectGain);
    }

    public void OnGood()
    {
        ApplyChange(goodGain);
    }

    void ApplyChange(int amount)
    {
        pulseCharge += amount;
        if (pulseCharge > 100) pulseCharge = 100;
        if (pulseCharge < 0) pulseCharge = 0;
        segmentedBar.SetValue(pulseCharge / 100f);
        pulseChargeGlowUI.CheckCharge();
    }

    public bool UsePulseCharge(int cost)
    {
        if (pulseCharge < cost) return false;
        pulseCharge -= cost;
        segmentedBar.SetValue(pulseCharge / 100f);
        pulseChargeGlowUI.CheckCharge();
        return true;
    }
}