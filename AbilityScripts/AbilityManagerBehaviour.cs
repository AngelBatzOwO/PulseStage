using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class AbilityManagerBehaviour : MonoBehaviour
{
    [SerializeField] PulseChargeBehaviour pulseCharge;
    [SerializeField] CrowdEnergyBehaviour crowdEnergy;
    [SerializeField] GameObject hitPulse;
    [SerializeField] ParticleBehaviour particles;

    [Header("Glow Images")]
    [SerializeField] GameObject glow1;
    [SerializeField] GameObject glow2;

    public float glowDuration = 0.15f;

    public Ability ability1;
    public Ability ability2;

    float ability1Duration = 5f;
    float ability2Duration = 5f;

    public Color ability1Color = Color.green;
    public Color ability2Color = Color.cyan;

    float pendingEnergyMultiplier = 1f;
    float pendingPerfectWindowBonus = 0f;
    float pendingGoodWindowBonus = 0f;

    void Update()
    {
        HandleAbilityInput();
    }

    private void HandleAbilityInput()
    {
        if (Keyboard.current.digit1Key.wasPressedThisFrame) TryActivateAbility(0);
        if (Keyboard.current.digit2Key.wasPressedThisFrame) TryActivateAbility(1);  
    }

    void TryActivateAbility(int index)
    {
        Ability ability = GetAbility(index);
        if (ability == null) return;
        if (!pulseCharge.UsePulseCharge(ability.pulseCost))
        {
            Debug.Log("Not enough PulseCharge!");
            return;
        }
        ActivateAbility(index);
    }

    void ActivateAbility(int index)
    {
        GameObject glow = GetGlow(index);
        if (glow != null) StartCoroutine(GlowEffect(glow));

        switch (index)
        {
            case 0: StartCoroutine(FlowStateRoutine()); break;
            case 1: StartCoroutine(WideWindowRoutine()); break;
        }
    }

    public void ApplyActiveMods(PulseBehaviour pulse)
    {
        pulse.perfectEnergyMultiplier = pendingEnergyMultiplier;
        pulse.perfectWindow += pendingPerfectWindowBonus;
        pulse.goodWindow += pendingGoodWindowBonus;
    }

    GameObject GetGlow(int index)
    {
        switch (index)
        {
            case 0: return glow1;
            case 1: return glow2;
        }
        return null;
    }

    IEnumerator GlowEffect(GameObject glowObj)
    {
        Image img = glowObj.GetComponent<Image>();
        glowObj.SetActive(true);

        for (float t = 0; t < 1; t += Time.deltaTime / 0.05f)
        {
            img.color = new Color(img.color.r, img.color.g, img.color.b, t);
            yield return null;
        }

        for (float t = 1; t > 0; t -= Time.deltaTime / 0.1f)
        {
            img.color = new Color(img.color.r, img.color.g, img.color.b, t);
            yield return null;
        }

        glowObj.SetActive(false);
    }

    IEnumerator FlowStateRoutine()
    {
        particles.PlayAbilityEffect(ability1Color);
        pendingEnergyMultiplier = 2f;
        yield return new WaitForSeconds(ability1Duration);
        pendingEnergyMultiplier = 1f;
    }

    IEnumerator WideWindowRoutine()
    {
        Color originalColor = hitPulse.GetComponent<Image>().color;
        particles.PlayAbilityEffect(ability2Color);

        pendingPerfectWindowBonus = 0.10f;
        pendingGoodWindowBonus = 0.10f;

        Image hitPulseImage = hitPulse.GetComponent<Image>();
        if (hitPulseImage != null)
            hitPulseImage.color = ability2Color;

        yield return new WaitForSeconds(ability2Duration);

        pendingPerfectWindowBonus = 0f;
        pendingGoodWindowBonus = 0f;

        if (hitPulseImage != null)
            hitPulseImage.color = originalColor;
        hitPulseImage.color = originalColor;
    }

    public Ability GetAbility(int index)
    {
        switch (index)
        {
            case 0: return ability1;
            case 1: return ability2;
        }
        return null;
    }
}