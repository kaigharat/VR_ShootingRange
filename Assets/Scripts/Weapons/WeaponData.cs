
using UnityEngine;

namespace Simbott.Gameplay.Weapons
{
    public enum FireMode
    {
        SemiAutomatic,
        Burst,
        FullAutomatic
    }

    [CreateAssetMenu(
        fileName = "NewWeapon",
        menuName = "Simbott/Weapons/Weapon Data"
    )]
    public class WeaponData : ScriptableObject
    {
        [Header("Identity")]
        public string weaponName = "New Weapon";

        [Header("Firing")]
        public FireMode fireMode = FireMode.SemiAutomatic;

        [Min(1f)]
        public float roundsPerMinute = 400f;

        [Min(1)]
        public int burstCount = 3;

        [Header("Ammunition")]
        [Min(1)]
        public int magazineCapacity = 15;

        [Min(0)]
        public int startingReserveAmmo = 90;

        public bool startWithChamberedRound = true;

        [Header("Ballistics")]
        [Min(0f)]
        public float projectileSpeed = 60f;

        [Min(0.001f)]
        public float projectileMass = 0.008f;

        [Min(0f)]
        public float baseDamage = 25f;

        [Header("Recoil")]
        [Min(0f)]
        public float recoilForce = 1f;

        [Min(0f)]
        public float weaponWeight = 1f;

        [Min(0f)]
        public float twoHandedRecoilMultiplier = 0.65f;

        public float FireInterval =>
            60f / Mathf.Max(1f, roundsPerMinute);

        private void OnValidate()
        {
            roundsPerMinute = Mathf.Max(1f, roundsPerMinute);
            burstCount = Mathf.Max(1, burstCount);
            magazineCapacity = Mathf.Max(1, magazineCapacity);
            startingReserveAmmo = Mathf.Max(0, startingReserveAmmo);
            projectileSpeed = Mathf.Max(0f, projectileSpeed);
            projectileMass = Mathf.Max(0.001f, projectileMass);
            baseDamage = Mathf.Max(0f, baseDamage);
            weaponWeight = Mathf.Max(0f, weaponWeight);
        }
    }
}
