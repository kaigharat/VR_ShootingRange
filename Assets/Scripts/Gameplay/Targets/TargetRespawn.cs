
using System.Collections;
using UnityEngine;
using Simbott.Gameplay.Ballistics;

namespace Simbott.Gameplay.GameMode
{
    public class TargetRespawn : MonoBehaviour
    {
        [Header("Target Configuration")]
        [SerializeField] private ProjectileDamageable target;

        [Header("Respawn Settings")]
        [SerializeField, Min(0f)]
        private float respawnDelay = 3f;

        private Renderer[] targetRenderers;
        private Collider[] targetColliders;
        private Canvas[] targetCanvases;

        private Coroutine respawnRoutine;

        private void Awake()
        {
            if (target == null)
                target = GetComponent<ProjectileDamageable>();

            if (target == null)
            {
                Debug.LogError(
                    "TargetRespawn: ProjectileDamageable missing.",
                    this
                );

                enabled = false;
                return;
            }

            targetRenderers =
                GetComponentsInChildren<Renderer>(true);

            targetColliders =
                GetComponentsInChildren<Collider>(true);

            targetCanvases =
                GetComponentsInChildren<Canvas>(true);
        }

        private void OnEnable()
        {
            if (target != null)
                target.TargetDestroyed += HandleTargetDestroyed;
        }

        private void OnDisable()
        {
            if (target != null)
                target.TargetDestroyed -= HandleTargetDestroyed;

            if (respawnRoutine != null)
            {
                StopCoroutine(respawnRoutine);
                respawnRoutine = null;
            }
        }

        private void HandleTargetDestroyed(
            ProjectileDamageable destroyedTarget)
        {
            if (respawnRoutine != null)
                return;

            respawnRoutine = StartCoroutine(
                RespawnRoutine()
            );
        }

        private IEnumerator RespawnRoutine()
        {
            Debug.Log(
                "[RESPAWN] " + name +
                " destroyed. Respawning in " +
                respawnDelay + " seconds."
            );

            SetTargetVisible(false);

            yield return new WaitForSeconds(respawnDelay);

            target.ResetHealth();

            SetTargetVisible(true);

            Debug.Log(
                "[RESPAWN] " + name +
                " successfully respawned."
            );

            respawnRoutine = null;
        }

        private void SetTargetVisible(bool visible)
        {
            foreach (Renderer item in targetRenderers)
            {
                if (item != null)
                    item.enabled = visible;
            }

            foreach (Collider item in targetColliders)
            {
                if (item != null)
                    item.enabled = visible;
            }

            foreach (Canvas item in targetCanvases)
            {
                if (item != null)
                    item.enabled = visible;
            }
        }

        public void ResetForNewRound()
        {
            if (respawnRoutine != null)
            {
                StopCoroutine(respawnRoutine);
                respawnRoutine = null;
            }

            if (target != null)
                target.ResetHealth();

            SetTargetVisible(true);

            Debug.Log(
                "[RESPAWN] " + name + " reset for new round."
            );
        }
    }
}
