using System;
using UnityEngine;

public class EnemyHealth : MonoBehaviour, IHasHealth {
    public event EventHandler OnEnemyDied;
    public event EventHandler<IHasHealth.OnHealthReducedEventArgs> OnHealthReduced;
    public class OnHealthReducedEventArgs : EventArgs {
        public float healthNormalized;
    }


    [SerializeField] private float healthMax = 30f;
    [SerializeField] private float damageOnClick = 10f;
    [SerializeField] private bool isBoss = false;
    private float currentHealth;

    public bool IsBoss => isBoss;

    private void Start() {
        currentHealth = healthMax;
    }

    private void OnMouseDown() {
        if(Time.timeScale != 0) TakeDamage(damageOnClick);
    }

    public void TakeDamage(float amount)
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayMukul();
        }
        currentHealth -= amount;
        OnHealthReduced?.Invoke(this, new IHasHealth.OnHealthReducedEventArgs
        {
            healthNormalized = (float)currentHealth / healthMax
        });
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die() {
        OnEnemyDied?.Invoke(this, EventArgs.Empty);
        Destroy(gameObject);
    }
}