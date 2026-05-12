using UnityEngine;
using UnityEngine.Events;
using System;

public class EventsControllerBehaviour : MonoBehaviour
{
    public static EventsControllerBehaviour Instance;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    public event Action OnPerfectHit;
    public event Action OnGoodHit;
    public event Action OnMissHit;
    public event Action<int> OnComboChanged;
    public event Action OnFlowEnter;
    public event Action OnFlowExit;
    public event Action<float> OnEnergyChanged; 

    public void Perfect()
    {
        OnPerfectHit?.Invoke();
    }

    public void Good()
    {
        OnGoodHit?.Invoke();
    }

    public void Miss()
    {
        OnMissHit?.Invoke();
    }

    public void ComboChanged(int combo)
    {
        OnComboChanged?.Invoke(combo);
    }

    public void EnterFlow()
    {
        OnFlowEnter?.Invoke();
    }

    public void ExitFlow()
    {
        OnFlowExit?.Invoke();
    }

    public void EnergyChanged(float energy)
    {
        OnEnergyChanged?.Invoke(energy); 
    }
}