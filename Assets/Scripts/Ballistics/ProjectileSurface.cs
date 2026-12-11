
using UnityEngine;

namespace Simbott.Gameplay.Ballistics
{
    [RequireComponent(typeof(Collider))]
    public class ProjectileSurface : MonoBehaviour
    {
        [Header("Surface Configuration")]
        [SerializeField] private SurfaceResponse surfaceResponse;

        public SurfaceResponse Response => surfaceResponse;

        public void SetSurface(SurfaceResponse response)
        {
            surfaceResponse = response;
        }
    }
}
