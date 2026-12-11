
using UnityEngine;

namespace Simbott.Gameplay.Ballistics
{
    public enum SurfaceInteraction
    {
        Stop,
        Penetrate,
        Ricochet
    }

    [CreateAssetMenu(
        fileName = "NewSurface",
        menuName = "Simbott/Ballistics/Surface Response"
    )]
    public class SurfaceResponse : ScriptableObject
    {
        [Header("Surface")]
        public string surfaceName;

        public SurfaceInteraction interaction =
            SurfaceInteraction.Stop;

        [Header("Penetration")]
        [Min(0f)]
        public float penetrationResistance = 100f;

        [Range(0f, 1f)]
        public float damageRetention = 0.7f;

        [Header("Ricochet")]
        [Range(0f, 90f)]
        public float ricochetMaximumAngle = 25f;

        [Range(0f, 1f)]
        public float ricochetEnergyRetention = 0.5f;

        [Header("Visual")]
        public GameObject impactEffect;
    }
}
