
using System;
using UnityEngine;

namespace Simbott.Gameplay.Ballistics
{
    public class ProjectileDamageable : MonoBehaviour
    {
        [Header("Health Configuration")]
        [SerializeField, Min(1f)]
        private float maximumHealth = 100f;

        private float currentHealth;
        private bool isDestroyed;

        public float CurrentHealth => currentHealth;
        public float MaximumHealth => maximumHealth;

        public float HealthPercentage =>
            maximumHealth > 0f
                ? currentHealth / maximumHealth
                : 0f;

        public bool IsDestroyed => isDestroyed;

        // Notify UI and gameplay systems.
        public event Action<ProjectileDamageable, float, float>
            HealthChanged;

        public event Action<ProjectileDamageable>
            TargetDestroyed;

        private void Awake()
        {
            maximumHealth = Mathf.Max(1f, maximumHealth);
            ResetHealth();
        }

        public void ApplyDamage(float damage)
        {
            if (isDestroyed ||
                damage <= 0f ||
                float.IsNaN(damage) ||
                float.IsInfinity(damage))
            {
                return;
            }

            float previousHealth = currentHealth;

            currentHealth = Mathf.Max(
                0f,
                currentHealth - damage
            );

            if (Mathf.Approximately(previousHealth, currentHealth))
                return;

            Debug.Log(
                $"[HEALTH] {name} | Damage: {damage:F2} | " +
                $"Health: {currentHealth:F2}/{maximumHealth:F2}",
                this
            );

            HealthChanged?.Invoke(
                this,
                currentHealth,
                maximumHealth
            );

            if (currentHealth <= 0f)
            {
                isDestroyed = true;

                Debug.Log(
                    $"[TARGET DESTROYED] {name}",
                    this
                );

                TargetDestroyed?.Invoke(this);
            }
        }

        public void ResetHealth()
        {
            currentHealth = maximumHealth;
            isDestroyed = false;

            HealthChanged?.Invoke(
                this,
                currentHealth,
                maximumHealth
            );
        }
    }
}
