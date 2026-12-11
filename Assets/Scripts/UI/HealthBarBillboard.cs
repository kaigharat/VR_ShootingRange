
using UnityEngine;

namespace Simbott.Gameplay.UI
{
    public class HealthBarBillboard : MonoBehaviour
    {
        private Camera mainCamera;

        private void LateUpdate()
        {
            if (mainCamera == null)
                mainCamera = Camera.main;

            if (mainCamera == null)
                return;

            Vector3 direction =
                mainCamera.transform.position -
                transform.position;

            if (direction.sqrMagnitude > 0.001f)
            {
                transform.rotation =
                    Quaternion.LookRotation(
                        direction,
                        mainCamera.transform.up
                    );
            }
        }
    }
}
