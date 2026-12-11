
using UnityEngine;

namespace Simbott.Gameplay.Interactions
{
    public class ImpactEffectManager : MonoBehaviour
    {
        [Header("Impact Prefabs")]
        [SerializeField] private GameObject woodImpact;
        [SerializeField] private GameObject metalImpact;
        [SerializeField] private GameObject glassImpact;

        [Header("Settings")]
        [SerializeField] private float effectLifetime = 3f;
        [SerializeField] private float surfaceOffset = 0.01f;

        public void PlayImpact(
            string surfaceName,
            Vector3 position,
            Vector3 normal)
        {
            GameObject prefab = GetImpactPrefab(surfaceName);

            if (prefab == null)
                return;

            Quaternion rotation =
                Quaternion.LookRotation(normal);

            Vector3 spawnPosition =
                position + normal * surfaceOffset;

            GameObject effect = Instantiate(
                prefab,
                spawnPosition,
                rotation
            );

            Destroy(effect, effectLifetime);

            Debug.Log(
                "[IMPACT] Played effect for: " + surfaceName
            );
        }

        private GameObject GetImpactPrefab(string surfaceName)
        {
            if (string.IsNullOrEmpty(surfaceName))
                return null;

            string name = surfaceName.ToLowerInvariant();

            if (name.Contains("wood"))
                return woodImpact;

            if (name.Contains("metal"))
                return metalImpact;

            if (name.Contains("glass"))
                return glassImpact;

            return null;
        }
    }
}
