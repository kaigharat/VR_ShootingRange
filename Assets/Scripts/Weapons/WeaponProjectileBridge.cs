
using UnityEngine;
using Simbott.Gameplay.Ballistics;

namespace Simbott.Gameplay.Weapons
{
    public class WeaponProjectileBridge : MonoBehaviour
    {
        [SerializeField] private WeaponController weapon;
        [SerializeField] private ProjectileSimulator simulator;

        private void OnEnable()
        {
            if (weapon != null)
                weapon.ShotFired += HandleShot;
        }

        private void OnDisable()
        {
            if (weapon != null)
                weapon.ShotFired -= HandleShot;
        }

        private void HandleShot(WeaponShot shot)
        {
            if (simulator == null)
            {
                Debug.LogError("Simulator is not assigned!");
                return;
            }

            bool spawned = simulator.Spawn(shot);

            Debug.Log(
                spawned
                ? "PROJECTILE SPAWNED SUCCESSFULLY"
                : "PROJECTILE SPAWN FAILED"
            );
        }
    }
}
