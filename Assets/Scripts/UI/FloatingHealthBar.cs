
using UnityEngine;
using UnityEngine.UI;
using Simbott.Gameplay.Ballistics;

namespace Simbott.Gameplay.UI
{
    public class FloatingHealthBar : MonoBehaviour
    {
        [Header("References")]
        [SerializeField]
        private ProjectileDamageable target;

        [SerializeField]
        private Image healthFill;

        private void Awake()
        {
            if (target == null)
            {
                target = GetComponentInParent<
                    ProjectileDamageable>();
            }
        }

        private void OnEnable()
        {
            if (target == null || healthFill == null)
            {
                Debug.LogError(
                    "FloatingHealthBar: Missing references.",
                    this
                );
                return;
            }

            target.HealthChanged += OnHealthChanged;

            UpdateHealthBar(
                target.CurrentHealth,
                target.MaximumHealth
            );
        }

        private void OnDisable()
        {
            if (target != null)
            {
                target.HealthChanged -= OnHealthChanged;
            }
        }

        private void OnHealthChanged(
            ProjectileDamageable damageable,
            float currentHealth,
            float maximumHealth)
        {
            UpdateHealthBar(
                currentHealth,
                maximumHealth
            );
        }

        private void UpdateHealthBar(
            float currentHealth,
            float maximumHealth)
        {
            if (healthFill == null)
                return;

            healthFill.fillAmount =
                maximumHealth > 0f
                ? currentHealth / maximumHealth
                : 0f;
        }
    }
}
