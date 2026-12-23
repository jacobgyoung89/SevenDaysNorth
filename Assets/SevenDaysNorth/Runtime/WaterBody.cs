using UnityEngine;

namespace SevenDaysNorth
{
    // One flat water patch. The bed, not the visual surface, supplies collision.
    [RequireComponent(typeof(MeshFilter))]
    public sealed class WaterBody : MonoBehaviour
    {
        public Collider bed;
        MeshFilter surface;

        public float SurfaceHeight => transform.position.y;

        // NorthLake shades a flat plane with this same travelling swell.
        public float Swell(Vector3 p,float time)=>.014f*Mathf.Sin(1.6f*p.x+.8f*p.z+.62f*time);

        // Horizontal query, independent of the caller's elevation or movement mode.
        // A missing bed inside a water patch is treated as unsafe, never dry.
        public float DepthAt(Vector3 point)
        {
            if (!isActiveAndEnabled) return 0;
            if (!surface) surface = GetComponent<MeshFilter>();
            Vector3 local = transform.InverseTransformPoint(point);
            Bounds bounds = surface.sharedMesh.bounds;
            if (local.x < bounds.min.x || local.x > bounds.max.x ||
                local.z < bounds.min.z || local.z > bounds.max.z) return 0;

            if (!bed || !bed.enabled) return float.PositiveInfinity;
            Bounds floor = bed.bounds;
            point.y = floor.max.y + 1;
            if (!bed.Raycast(new Ray(point, Vector3.down), out var hit, floor.size.y + 2))
                return float.PositiveInfinity;
            return Mathf.Max(0, SurfaceHeight - hit.point.y);
        }
    }
}
