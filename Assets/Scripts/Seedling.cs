using System;
using UnityEngine;

public class Seedling : MonoBehaviour, IHasHealth
{
    [SerializeField] private Animator animator;
    public event EventHandler OnParticleToggle;
    public event EventHandler OnSeedlingDead;
    public event EventHandler<OnWaterReducedEventArgs> OnWaterReduced;
    public event EventHandler<IHasHealth.OnHealthReducedEventArgs> OnHealthReduced;
    private const string flashRedAnim = "FlashRed";

    public class OnWaterReducedEventArgs : EventArgs
    {
        public float waterNormalized;
    }
    
    public class OnHealthReducedEventArgs : EventArgs
    {
        public float healthNormalized;
    }

    private float waterLevelMax = 20f;
    private float waterLevel = 20f;
    private float healthMax = 100f;
    private float currentHealth = 100f;

    private void Update()
    {
        waterLevel -= Time.deltaTime;
        OnWaterReduced?.Invoke(this, new OnWaterReducedEventArgs
        {
            waterNormalized = (float)waterLevel / waterLevelMax
        });
        if(waterLevel <= 0f) {
            OnSeedlingDead?.Invoke(this, EventArgs.Empty);
        }
    }

    public void Sprinkle()
    {
        FillWater();

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayMenyiram();
        }
    }

    private void FillWater()
    {
        waterLevel = waterLevelMax;
        OnParticleToggle?.Invoke(this, EventArgs.Empty);
    }

    public void TakeDamage(float damageAmount) {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayMemukul();
        }
        currentHealth -= damageAmount;

        OnHealthReduced?.Invoke(this, new IHasHealth.OnHealthReducedEventArgs {
            healthNormalized = (float)currentHealth / healthMax
        });
        animator.SetTrigger(flashRedAnim);
        // Supaya darah tidak tembus angka minus
        if (currentHealth <= 0f) {
            currentHealth = 0f;
            Debug.Log("Seedling mati!");
            OnSeedlingDead?.Invoke(this, EventArgs.Empty);
        }

        Debug.Log("Sisa darah Seedling: " + currentHealth);
    }
}
