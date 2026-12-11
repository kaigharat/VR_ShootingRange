
using UnityEngine;

namespace Simbott.Gameplay.Ballistics
{
    [CreateAssetMenu(
        fileName = "NewBallisticsProfile",
        menuName = "Simbott/Ballistics/Profile"
    )]
    public class BallisticsProfile : ScriptableObject
    {
        [Header("Projectile Physics")]
        public float gravityScale = 1f;
        public float windInfluence = 1f;
        public float maximumLifetime = 5f;
        public float maximumDistance = 150f;

        [Header("Collision")]
        public float collisionRadius = 0.01f;
        public LayerMask collisionMask = ~0;

        [Header("Performance")]
        [Min(1)]
        public int maximumLiveProjectiles = 500;

        [Min(1)]
        public int minimumCommandsPerJob = 32;

        [Header("Wind")]
        public Vector3 windAcceleration = Vector3.zero;

        private void OnValidate()
        {
            gravityScale = Mathf.Max(0f, gravityScale);
            maximumLifetime = Mathf.Max(0.1f, maximumLifetime);
            maximumDistance = Mathf.Max(1f, maximumDistance);
            collisionRadius = Mathf.Max(0.001f, collisionRadius);
            maximumLiveProjectiles =
                Mathf.Max(1, maximumLiveProjectiles);

            minimumCommandsPerJob =
                Mathf.Max(1, minimumCommandsPerJob);
        }
    }
}
