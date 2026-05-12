using UnityEngine;
using UnityEngine.UI;

public class CrowdEnergyUIBehaviour : MonoBehaviour
{
    [SerializeField] private Gradient crowdEnergyGradient;
    [SerializeField] private Image crowdEnergyBar;
    [SerializeField] private CrowdEnergyBehaviour crowdEnergyBehaviour;

    void Update()
    {
        float energy = crowdEnergyBehaviour.crowdEnergy;

        // Display ONLY (no modifying values here)
        crowdEnergyBar.fillAmount = energy;
        crowdEnergyBar.color = crowdEnergyGradient.Evaluate(energy);
    }
}