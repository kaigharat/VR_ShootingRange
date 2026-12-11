
using System;
using UnityEngine;

namespace Simbott.Gameplay.GameMode
{
    public enum TargetMovementType
    {
        Static,
        Strafing,
        PopUp,
        ZigZag
    }

    [Serializable]
    public class TargetMovementEntry
    {
        public Transform target;

        public TargetMovementType movementType;

        [Header("Movement")]
        public Vector3 localAxis = Vector3.right;

        [Min(0f)]
        public float amplitude = 2f;

        [Min(0f)]
        public float speed = 1f;

        [Header("Variation")]
        public float phaseOffset;

        [NonSerialized]
        public Vector3 startingPosition;
    }

    public class TargetManager : MonoBehaviour
    {
        [Header("Target Configuration")]
        [SerializeField]
        private TargetMovementEntry[] targets;

        private float elapsedTime;

        private void Awake()
        {
            InitializeTargets();
        }

        private void InitializeTargets()
        {
            if (targets == null)
                return;

            foreach (TargetMovementEntry entry in targets)
            {
                if (entry == null || entry.target == null)
                    continue;

                entry.startingPosition =
                    entry.target.localPosition;
            }
        }

        private void Update()
        {
            if (targets == null)
                return;

            elapsedTime += Time.deltaTime;

            foreach (TargetMovementEntry entry in targets)
            {
                if (entry == null || entry.target == null)
                    continue;

                UpdateTarget(entry);
            }
        }

        private void UpdateTarget(TargetMovementEntry entry)
        {
            float time =
                elapsedTime * entry.speed +
                entry.phaseOffset;

            Vector3 axis = entry.localAxis.normalized;

            float movement = 0f;

            switch (entry.movementType)
            {
                case TargetMovementType.Static:
                    movement = 0f;
                    break;

                case TargetMovementType.Strafing:
                    movement =
                        Mathf.Sin(time) * entry.amplitude;
                    break;

                case TargetMovementType.PopUp:
                    movement =
                        Mathf.PingPong(time, entry.amplitude);
                    break;

                case TargetMovementType.ZigZag:
                    movement =
                        Mathf.PingPong(time, entry.amplitude * 2f)
                        - entry.amplitude;
                    break;
            }

            entry.target.localPosition =
                entry.startingPosition + axis * movement;
        }

        public void ResetAllTargets()
        {
            elapsedTime = 0f;

            if (targets == null)
                return;

            foreach (TargetMovementEntry entry in targets)
            {
                if (entry == null || entry.target == null)
                    continue;

                entry.target.localPosition =
                    entry.startingPosition;
            }
        }
    }
}
