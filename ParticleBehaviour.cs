using System.Runtime.InteropServices;
using UnityEditor;
using UnityEngine;

public class ParticleBehaviour : MonoBehaviour
{
    [SerializeField] ParticleSystem abilityParticles1;
    [SerializeField] ParticleSystem abilityParticles2;
    [SerializeField] ParticleSystem abilityParticles3;
    [SerializeField] ParticleSystem abilityParticles4;
    public void ChangeParticleEffectColor(Color color)
    {
        var main1 = abilityParticles1.main;
        var main2 = abilityParticles2.main;
        var main3 = abilityParticles3.main;
        var main4 = abilityParticles4.main;

        main1.startColor = color;
        main2.startColor = color;
        main3.startColor = color;
        main4.startColor = color;
    }

    public void PlayAbilityEffect(Color color)
    {
        ChangeParticleEffectColor(color);

        abilityParticles1.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        abilityParticles1.Play();
        abilityParticles2.Play();
        abilityParticles3.Play();
        abilityParticles4.Play();
    }
}
