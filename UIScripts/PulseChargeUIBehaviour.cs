using UnityEngine;
using UnityEngine.UI;

public class PulseChargeUI : MonoBehaviour
{
    [SerializeField] PulseChargeBehaviour pulseChargeBehaviour;
    [SerializeField] Image pulseChargeUIBar;
    [SerializeField] Gradient pulseChargeUIGradient;
    [SerializeField] Gradient fullPulseChargeUIGradient;

    private void Update()
    {
        float normalized = (float)pulseChargeBehaviour.pulseCharge / 100f;
        pulseChargeUIBar.fillAmount = normalized;
        pulseChargeUIBar.color = pulseChargeUIGradient.Evaluate(normalized);

        ChangeFullPulseColor();
    }

    void ChangeFullPulseColor()
    {
        float normalized = (float)pulseChargeBehaviour.pulseCharge / 100f;
        if (pulseChargeBehaviour.pulseCharge >= 100f)
        {
            pulseChargeUIBar.color = fullPulseChargeUIGradient.Evaluate(normalized);
        }
    }
}