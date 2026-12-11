
using System;
using UnityEngine;
using Simbott.InputSystem;

namespace Simbott.Gameplay.Weapons
{
    public class WeaponController : MonoBehaviour
    {
        [Header("Configuration")]
        [SerializeField] private WeaponData weaponData;

        [Header("Input")]
        [SerializeField] private MonoBehaviour inputSource;

        [Header("Weapon Transform")]
        [SerializeField] private Transform muzzle;

        [Header("Camera Aiming")]
        [SerializeField] private Camera aimCamera;

        [SerializeField] private float aimDistance = 100f;

        [SerializeField] private LayerMask aimMask = ~0;

        private IPlayerInput playerInput;

        private int magazineRounds;
        private int reserveAmmo;
        private int shotNumber;

        private bool chamberedRound;
        private bool isJammed;
        private bool canFire = true;

        private int burstShotsRemaining;

        private double nextShotTime;

        private const int MaxCatchUpShotsPerFrame = 32;

        public event Action<WeaponShot> ShotFired;

        public int MagazineRounds => magazineRounds;
        public int ReserveAmmo => reserveAmmo;
        public int MagazineCapacity =>
            weaponData != null ? weaponData.magazineCapacity : 0;

        public bool HasChamberedRound => chamberedRound;
        public bool IsJammed => isJammed;

        private void Awake()
        {
            playerInput = inputSource as IPlayerInput;

            if (playerInput == null)
            {
                Debug.LogError(
                    "WeaponController: Input source is missing " +
                    "or does not implement IPlayerInput.",
                    this
                );

                enabled = false;
                return;
            }

            if (weaponData == null)
            {
                Debug.LogError(
                    "WeaponController: WeaponData is not assigned.",
                    this
                );

                enabled = false;
                return;
            }

            magazineRounds = weaponData.magazineCapacity;
            reserveAmmo = weaponData.startingReserveAmmo;

            chamberedRound = weaponData.startWithChamberedRound;

            if (chamberedRound)
                magazineRounds--;

            nextShotTime = Time.timeAsDouble;
        }

        private void Update()
        {
            if (playerInput == null || weaponData == null)
                return;

            if (playerInput.ReloadPressed)
                Reload();

            if (playerInput.ChamberPressed)
                ChamberRound();

            switch (weaponData.fireMode)
            {
                case FireMode.SemiAutomatic:
                    HandleSemiAutomatic();
                    break;

                case FireMode.Burst:
                    HandleBurst();
                    break;

                case FireMode.FullAutomatic:
                    HandleAutomatic();
                    break;
            }
        }

        private void HandleSemiAutomatic()
        {
            if (playerInput.PrimaryPressed)
                TryFire();
        }

        private void HandleBurst()
        {
            if (playerInput.PrimaryPressed &&
                burstShotsRemaining <= 0)
            {
                burstShotsRemaining = weaponData.burstCount;
                nextShotTime = Time.timeAsDouble;
            }

            ProcessBurst();
        }

        private void ProcessBurst()
        {
            int processed = 0;
            double now = Time.timeAsDouble;

            while (burstShotsRemaining > 0 &&
                   now >= nextShotTime &&
                   processed < MaxCatchUpShotsPerFrame)
            {
                if (!TryFire())
                {
                    burstShotsRemaining = 0;
                    break;
                }

                burstShotsRemaining--;

                nextShotTime += weaponData.FireInterval;
                processed++;
            }
        }

        private void HandleAutomatic()
        {
            if (!playerInput.PrimaryHeld)
                return;

            int processed = 0;
            double now = Time.timeAsDouble;

            if (now < nextShotTime)
                return;

            while (now >= nextShotTime &&
                   processed < MaxCatchUpShotsPerFrame)
            {
                if (!TryFire())
                    break;

                nextShotTime += weaponData.FireInterval;
                processed++;
            }
        }

        private bool TryFire()
        {
            if (!canFire || isJammed || !chamberedRound)
            {
                return false;
            }

            chamberedRound = false;

            if (magazineRounds > 0)
            {
                magazineRounds--;
                chamberedRound = true;
            }

            shotNumber++;

            Transform firingPoint =
                muzzle != null ? muzzle : transform;

            Vector3 aimDirection =
    CalculateAimDirection(firingPoint.position);

            WeaponShot shot = new WeaponShot(
                firingPoint.position,
                aimDirection,
                weaponData,
                shotNumber
            );

            Debug.DrawRay(
                firingPoint.position,
                aimDirection * 20f,
                Color.green,
                3f
            );

            Debug.Log(
                "[AIM DEBUG] Direction: " + aimDirection
            );

            ShotFired?.Invoke(shot);

            Debug.Log(
                weaponData.weaponName +
                " fired | Shot: " + shotNumber +
                " | Magazine: " + magazineRounds +
                " | Chambered: " + chamberedRound
            );

            return true;
        }

        public void ChamberRound()
        {
            if (chamberedRound || magazineRounds <= 0)
                return;

            magazineRounds--;
            chamberedRound = true;

            Debug.Log(weaponData.weaponName + " chambered.");
        }

        public void Reload()
        {
            if (weaponData == null || reserveAmmo <= 0)
                return;

            if (playerInput.ChamberPressed)
                ChamberRound();

            int requiredRounds = weaponData.magazineCapacity - magazineRounds - (chamberedRound ? 1 : 0);

            int roundsToLoad =
                Mathf.Min(requiredRounds, reserveAmmo);

            if (roundsToLoad <= 0)
                return;

            magazineRounds += roundsToLoad;
            reserveAmmo -= roundsToLoad;

            Debug.Log(
                weaponData.weaponName +
                " reloaded | Magazine: " + magazineRounds +
                " | Reserve: " + reserveAmmo
            );
        }

        public void SetJammed(bool jammed)
        {
            isJammed = jammed;

            if (jammed)
                Debug.Log(weaponData.weaponName + " is jammed!");
        }

        public void ClearJam()
        {
            isJammed = false;
            Debug.Log(weaponData.weaponName + " jam cleared.");
        }


        private Vector3 CalculateAimDirection(Vector3 muzzlePosition)
        {
            if (aimCamera == null)
            {
                Debug.LogError("WeaponController: Aim Camera is not assigned.");
                return muzzle.forward;
            }

            // Shoot a ray through the exact centre of the camera.
            Ray cameraRay = aimCamera.ViewportPointToRay(
                new Vector3(0.5f, 0.5f, 0f)
            );

            RaycastHit[] hits = Physics.RaycastAll(
                cameraRay,
                aimDistance,
                aimMask,
                QueryTriggerInteraction.Ignore
            );

            float closestDistance = float.MaxValue;

            Vector3 aimPoint =
                cameraRay.GetPoint(aimDistance);

            foreach (RaycastHit hit in hits)
            {
                if (hit.collider == null)
                    continue;

                // Ignore colliders belonging to the player's own hierarchy.
                if (hit.transform == transform.root ||
                    hit.transform.IsChildOf(transform.root))
                {
                    continue;
                }

                if (hit.distance < closestDistance)
                {
                    closestDistance = hit.distance;
                    aimPoint = hit.point;
                }
            }

            Vector3 direction = aimPoint - muzzlePosition;

            if (direction.sqrMagnitude < 0.0001f)
                return aimCamera.transform.forward;

            return direction.normalized;
        }

        public void ResetWeapon()
        {
            if (weaponData == null)
                return;

            magazineRounds = weaponData.magazineCapacity;
            reserveAmmo = weaponData.startingReserveAmmo;

            chamberedRound = weaponData.startWithChamberedRound;

            if (chamberedRound)
                magazineRounds--;

            shotNumber = 0;
            isJammed = false;

            burstShotsRemaining = 0;
            nextShotTime = Time.timeAsDouble;

            canFire = true;

            Debug.Log(
                weaponData.weaponName +
                " reset | Magazine: " + magazineRounds +
                " | Reserve: " + reserveAmmo +
                " | Chambered: " + chamberedRound
            );
        }

        public void SetCanFire(bool state)
        {
            canFire = state;

            if (!state)
                burstShotsRemaining = 0;
        }

    }
}
