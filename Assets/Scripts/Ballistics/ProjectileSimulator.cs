
using UnityEngine;
using Unity.Collections;
using Unity.Jobs;
using Unity.Burst;
using Simbott.Gameplay.Weapons;
using Simbott.Gameplay.Interactions;
using Simbott.Gameplay.Scoring;

namespace Simbott.Gameplay.Ballistics
{
    public class ProjectileSimulator : MonoBehaviour
    {
        [Header("Configuration")]
        [SerializeField] private BallisticsProfile profile;
        [SerializeField] private GameObject projectilePrefab;

        [Header("Interaction Limits")]
        [SerializeField, Min(1)] private int maximumInteractions = 8;

        [Header("Visual Effects")]
        [SerializeField]
        private ImpactEffectManager impactEffectManager;

        [Header("Scoring")]
        [SerializeField]
        private ScoreManager scoreManager;

        private NativeArray<ProjectileState> states;
        private NativeArray<RaycastCommand> commands;
        private NativeArray<RaycastHit> results;

        private GameObject[] visuals;

        private int capacity;
        private bool initialized;

        private void Awake()
        {
            Initialize();
        }

        private void Initialize()
        {
            if (profile == null || projectilePrefab == null)
            {
                Debug.LogError(
                    "ProjectileSimulator: Assign profile and prefab.",
                    this
                );
                return;
            }

            capacity = profile.maximumLiveProjectiles;

            states = new NativeArray<ProjectileState>(
                capacity, Allocator.Persistent);

            commands = new NativeArray<RaycastCommand>(
                capacity, Allocator.Persistent);

            results = new NativeArray<RaycastHit>(
                capacity, Allocator.Persistent);

            visuals = new GameObject[capacity];

            for (int i = 0; i < capacity; i++)
            {
                visuals[i] = Instantiate(projectilePrefab, transform);
                visuals[i].name = "PooledProjectile_" + i;
                visuals[i].SetActive(false);
            }

            initialized = true;
        }

        public bool Spawn(WeaponShot shot)
        {
            if (!initialized)
                return false;

                Debug.DrawRay(
                shot.Origin,
                shot.Direction * 20f,
                Color.red,
                5f
                );

            Debug.Log(
                "[SHOT DEBUG] Origin: " + shot.Origin +
                " Direction: " + shot.Direction
            );

            for (int i = 0; i < capacity; i++)
            {
                if (states[i].Active != 0)
                    continue;

                float initialEnergy =
                    0.5f * shot.Mass * shot.Speed * shot.Speed;

                ProjectileState state = new ProjectileState
                {
                    Position = shot.Origin,
                    NextPosition = shot.Origin,

                    Velocity = shot.Direction * shot.Speed,

                    Damage = shot.Damage,
                    Energy = initialEnergy,

                    Age = 0f,
                    DistanceTravelled = 0f,

                    InteractionCount = 0,
                    Active = 1,
                    HasHitTarget = 0
                };

                states[i] = state;

                visuals[i].transform.position = shot.Origin;
                visuals[i].SetActive(true);

                if (scoreManager != null)
                {
                    scoreManager.RegisterShot();

                    Debug.Log("[SCORING DEBUG] Shot registered.");
                }
                else
                {
                    Debug.LogError(
                        "[SCORING DEBUG] ScoreManager reference is NULL!"
                    );
                }

                return true;
            }

            Debug.LogWarning("Projectile pool exhausted!");
            return false;
        }

        private void FixedUpdate()
        {
            if (!initialized)
                return;

            float dt = Time.fixedDeltaTime;

            Vector3 acceleration =
                Physics.gravity * profile.gravityScale +
                profile.windAcceleration * profile.windInfluence;

            ProjectileIntegrationJob integrationJob =
                new ProjectileIntegrationJob
                {
                    States = states,
                    DeltaTime = dt,
                    Acceleration = acceleration,
                    MaximumLifetime = profile.maximumLifetime,
                    MaximumDistance = profile.maximumDistance
                };

            JobHandle integrationHandle =
                integrationJob.Schedule(
                    capacity,
                    profile.minimumCommandsPerJob
                );

            integrationHandle.Complete();

            QueryParameters queryParameters =
                new QueryParameters(
                    profile.collisionMask,
                    false,
                    QueryTriggerInteraction.Ignore,
                    false
                );

            for (int i = 0; i < capacity; i++)
            {
                ProjectileState state = states[i];

                if (state.Active == 0 ||
                    state.StepDistance <= 0.0001f)
                {
                    commands[i] = new RaycastCommand(
                        Vector3.zero,
                        Vector3.forward,
                        queryParameters,
                        0f
                    );

                    continue;
                }

                commands[i] = new RaycastCommand(
                    state.Position,
                    state.StepDirection,
                    queryParameters,
                    state.StepDistance
                );
            }

            JobHandle raycastHandle =
                RaycastCommand.ScheduleBatch(
                    commands,
                    results,
                    profile.minimumCommandsPerJob,
                    1,
                    default
                );

            raycastHandle.Complete();

            ProcessResults();
        }

        private void ProcessResults()
        {
            for (int i = 0; i < capacity; i++)
            {
                ProjectileState state = states[i];

                if (state.Active == 0)
                {
                    visuals[i].SetActive(false);
                    continue;
                }

                RaycastHit hit = results[i];

                if (hit.collider != null)
                {

                    Debug.Log(
                       "[COLLISION DEBUG] Hit Object: " +
                         hit.collider.name
                             );

                    Debug.Log(
                        "[COLLISION DEBUG] Layer: " +
                        LayerMask.LayerToName(hit.collider.gameObject.layer)
                    );

                    ProjectileDamageable debugTarget =
                        hit.collider.GetComponentInParent<ProjectileDamageable>();

                    Debug.Log(
                        debugTarget != null
                        ? "[DAMAGE DEBUG] ProjectileDamageable FOUND"
                        : "[DAMAGE DEBUG] ProjectileDamageable NOT FOUND"
                    );
                    state.InteractionCount++;

                    if (state.InteractionCount > maximumInteractions)
                    {
                        StopProjectile(i, state);
                        continue;
                    }


                    ProjectileDamageable target =
                        hit.collider.GetComponentInParent<ProjectileDamageable>();

                    if (target != null)
                    {
                        Debug.Log(
                            "[SCORING DEBUG] Damageable target found: " +
                            target.name
                        );

                        if (!target.IsDestroyed)
                        {
                            bool wasDestroyed = target.IsDestroyed;

                            // Apply actual projectile damage.
                            target.ApplyDamage(state.Damage);

                            if (scoreManager != null)
                            {
                                // Count the first successful target hit
                                // only once per projectile.
                                if (state.HasHitTarget == 0)
                                {
                                    scoreManager.RegisterHit();
                                    state.HasHitTarget = 1;
                                }
                                else
                                {
                                    scoreManager.AddTargetHitPoints();
                                }

                                // Award destruction bonus.
                                if (!wasDestroyed && target.IsDestroyed)
                                {
                                    scoreManager.RegisterDestruction();
                                }

                                Debug.Log(
                                    "[SCORING DEBUG] Hit registered. " +
                                    "Score: " + scoreManager.TotalScore +
                                    " | Hits: " + scoreManager.SuccessfulHits
                                );
                            }
                            else
                            {
                                Debug.LogError(
                                    "[SCORING DEBUG] ScoreManager is NULL!"
                                );
                            }

                            states[i] = state;
                        }
                    }
                    else
                    {
                        Debug.Log(
                            "[SCORING DEBUG] Collision was not a damageable target."
                        );
                    }


                    ProjectileSurface surface =
                        hit.collider.GetComponentInParent
                        <ProjectileSurface>();

                    if (surface != null &&
                        surface.Response != null)
                    {
                        if (impactEffectManager != null)
                        {
                            impactEffectManager.PlayImpact(
                                surface.Response.surfaceName,
                                hit.point,
                                hit.normal
                            );
                        }

                        ResolveSurfaceHit(
                            i,
                            state,
                            hit,
                            surface.Response
                        );

                        continue;
                    }

                    StopProjectile(i, state);
                    continue;
                }

                state.Position = state.NextPosition;
                states[i] = state;

                UpdateVisual(i, state);
            }
        }

        private void ResolveSurfaceHit(
            int index,
            ProjectileState state,
            RaycastHit hit,
            SurfaceResponse response)
        {
            Vector3 direction = state.Velocity.normalized;

            switch (response.interaction)
            {
                case SurfaceInteraction.Stop:
                    StopProjectile(index, state);
                    return;

                case SurfaceInteraction.Penetrate:
                    HandlePenetration(
                        index,
                        state,
                        hit,
                        response,
                        direction
                    );
                    return;

                case SurfaceInteraction.Ricochet:
                    HandleRicochet(
                        index,
                        state,
                        hit,
                        response,
                        direction
                    );
                    return;
            }
        }

        private void HandlePenetration(
            int index,
            ProjectileState state,
            RaycastHit hit,
            SurfaceResponse response,
            Vector3 direction)
        {
            // Estimate collider thickness along the projectile path.
            // This is an AABB-based approximation.
            Bounds bounds = hit.collider.bounds;

            Vector3 extents = bounds.extents;

            float thickness =
                2f * (
                    Mathf.Abs(direction.x) * extents.x +
                    Mathf.Abs(direction.y) * extents.y +
                    Mathf.Abs(direction.z) * extents.z
                );

            thickness = Mathf.Max(thickness, 0.001f);

            float energyCost =
                response.penetrationResistance * thickness;

            if (state.Energy <= energyCost ||
                state.Energy <= 0f)
            {
                StopProjectile(index, state);
                return;
            }

            float previousEnergy = state.Energy;

            state.Energy -= energyCost;

            // Retained energy determines the new velocity.
            float velocityScale = Mathf.Sqrt(
                state.Energy / previousEnergy
            );

            state.Velocity *= velocityScale;

            // Apply material damage retention.
            state.Damage *= response.damageRetention;

            // Move beyond the estimated collider thickness.
            state.Position =
                hit.point +
                direction * (thickness + 0.02f);

            state.DistanceTravelled += thickness;

            states[index] = state;

            UpdateVisual(index, state);

            Debug.Log(
                response.surfaceName +
                " penetrated | Remaining energy: " +
                state.Energy.ToString("F3") +
                " | Damage: " +
                state.Damage.ToString("F2")
            );

            if (state.Energy <= 0.001f ||
                state.DistanceTravelled >= profile.maximumDistance)
            {
                StopProjectile(index, state);
            }
        }

        private void HandleRicochet(
            int index,
            ProjectileState state,
            RaycastHit hit,
            SurfaceResponse response,
            Vector3 direction)
        {
            Vector3 normal = hit.normal.normalized;

            // Angle measured relative to the surface plane.
            float angleFromSurface = Mathf.Asin(
                Mathf.Clamp01(
                    Mathf.Abs(Vector3.Dot(direction, normal))
                )
            ) * Mathf.Rad2Deg;

            if (angleFromSurface >
                response.ricochetMaximumAngle)
            {
                StopProjectile(index, state);
                return;
            }

            float previousEnergy = state.Energy;

            state.Energy *= response.ricochetEnergyRetention;

            if (state.Energy <= 0.001f)
            {
                StopProjectile(index, state);
                return;
            }

            float velocityScale = Mathf.Sqrt(
                state.Energy / previousEnergy
            );

            state.Velocity = Vector3.Reflect(
                state.Velocity,
                normal
            ) * velocityScale;

            state.Damage *= response.damageRetention;

            // Offset slightly away from the surface.
            state.Position = hit.point + normal * 0.025f;

            states[index] = state;

            UpdateVisual(index, state);

            Debug.Log(
                response.surfaceName +
                " ricochet | Angle: " +
                angleFromSurface.ToString("F1") +
                " degrees | Remaining energy: " +
                state.Energy.ToString("F3")
            );
        }

        private void StopProjectile(
            int index,
            ProjectileState state)
        {
            state.Active = 0;
            states[index] = state;

            visuals[index].SetActive(false);
        }

        private void UpdateVisual(
            int index,
            ProjectileState state)
        {
            Transform visual = visuals[index].transform;

            visual.position = state.Position;

            if (state.Velocity.sqrMagnitude > 0.0001f)
            {
                visual.rotation =
                    Quaternion.LookRotation(state.Velocity);
            }
        }

        public void ClearAllProjectiles()
        {
            if (!initialized)
                return;

            for (int i = 0; i < capacity; i++)
            {
                ProjectileState state = states[i];

                state.Active = 0;
                state.StepDistance = 0f;
                state.HasHitTarget = 0;

                states[i] = state;

                if (visuals[i] != null)
                    visuals[i].SetActive(false);
            }

            Debug.Log("[PROJECTILES] All active projectiles cleared.");
        }

        private void OnDestroy()
        {
            if (states.IsCreated) states.Dispose();
            if (commands.IsCreated) commands.Dispose();
            if (results.IsCreated) results.Dispose();
        }
    }


    public struct ProjectileState
    {
        public Vector3 Position;
        public Vector3 NextPosition;
        public Vector3 Velocity;

        public Vector3 StepDirection;
        public float StepDistance;

        public float Damage;
        public float Energy;

        public float Age;
        public float DistanceTravelled;

        public int InteractionCount;

        public byte Active;
        public byte HasHitTarget;
    }


    [BurstCompile]
    public struct ProjectileIntegrationJob : IJobParallelFor
    {
        public NativeArray<ProjectileState> States;

        public float DeltaTime;
        public Vector3 Acceleration;

        public float MaximumLifetime;
        public float MaximumDistance;

        public void Execute(int index)
        {
            ProjectileState state = States[index];

            state.StepDistance = 0f;

            if (state.Active == 0)
                return;

            state.Age += DeltaTime;

            if (state.Age >= MaximumLifetime ||
                state.DistanceTravelled >= MaximumDistance)
            {
                state.Active = 0;
                States[index] = state;
                return;
            }

            state.Velocity += Acceleration * DeltaTime;

            state.NextPosition =
                state.Position + state.Velocity * DeltaTime;

            Vector3 displacement =
                state.NextPosition - state.Position;

            state.StepDistance = displacement.magnitude;

            if (state.StepDistance > 0.0001f)
                state.StepDirection = displacement.normalized;

            state.DistanceTravelled += state.StepDistance;

            States[index] = state;
        }
    }
}
