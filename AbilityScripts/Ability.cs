using UnityEngine;

[System.Serializable]
public class Ability
{
    public string abilityName;
    public float cooldown = 5f;
    public int pulseCost;

    private float lastUsedTime = -999f;

    public bool CanUse()
    {
        return Time.time >= lastUsedTime + cooldown;
    }

    public void Use(System.Action abilityEffect)
    {
        if (!CanUse()) return;

        lastUsedTime = Time.time;
        abilityEffect?.Invoke();
    }

    private float GetCooldown()
    {
        float remaining = (lastUsedTime + cooldown) - Time.time;  // FIX: typo 'remaning'
        return Mathf.Max(0, remaining);
    }

    public float GetCooldownPercent()
    {
        return GetCooldown() / cooldown;
    }
}