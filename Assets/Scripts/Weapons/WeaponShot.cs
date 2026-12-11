
using UnityEngine;

namespace Simbott.Gameplay.Weapons
{
    public struct WeaponShot
    {
        public Vector3 Origin;
        public Vector3 Direction;

        public float Speed;
        public float Mass;
        public float Damage;

        public int ShotNumber;

        public WeaponShot(
            Vector3 origin,
            Vector3 direction,
            WeaponData data,
            int shotNumber)
        {
            Origin = origin;
            Direction = direction.normalized;

            Speed = data.projectileSpeed;
            Mass = data.projectileMass;
            Damage = data.baseDamage;

            ShotNumber = shotNumber;
        }
    }
}
