using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Shared sensing & spatial query helpers for Lethal Company enemy AI:
/// unobstructed raycast LOS, camera frustum checks (Coil-Head / Bracken),
/// direct stare checks (Bracken), and NavMesh sampling.
/// </summary>
public static class EnemySensors
{
    private static readonly RaycastHit[] RayBuffer = new RaycastHit[16];

    public static bool HasLineOfSight(
        Vector3 from,
        Vector3 to,
        LayerMask obstacleMask,
        Transform ignoreRootA = null,
        Transform ignoreRootB = null)
    {
        Vector3 delta = to - from;
        float distance = delta.magnitude;
        if (distance <= 0.05f) return true;

        Vector3 dir = delta / distance;
        int hitCount = Physics.RaycastNonAlloc(from, dir, RayBuffer, distance, obstacleMask, QueryTriggerInteraction.Ignore);

        for (int i = 0; i < hitCount; i++)
        {
            Transform hitTransform = RayBuffer[i].transform;
            if (hitTransform == null) continue;
            if (ignoreRootA != null && (hitTransform == ignoreRootA || hitTransform.IsChildOf(ignoreRootA))) continue;
            if (ignoreRootB != null && (hitTransform == ignoreRootB || hitTransform.IsChildOf(ignoreRootB))) continue;

            // Blocked by solid world geometry (wall, pillar, crate, floor).
            return false;
        }

        return true;
    }

    public static bool CanSeeTarget(
        Vector3 eyePos,
        Vector3 forward,
        Vector3 targetPos,
        float maxDistance,
        float halfFovDegrees,
        LayerMask obstacleMask,
        Transform selfRoot,
        Transform targetRoot)
    {
        Vector3 toTarget = targetPos - eyePos;
        float dist = toTarget.magnitude;
        if (dist > maxDistance) return false;

        Vector3 flatForward = new Vector3(forward.x, 0f, forward.z);
        Vector3 flatToTarget = new Vector3(toTarget.x, 0f, toTarget.z);
        if (flatForward.sqrMagnitude > 0.001f && flatToTarget.sqrMagnitude > 0.001f)
        {
            float angle = Vector3.Angle(flatForward, flatToTarget);
            if (angle > halfFovDegrees) return false;
        }

        return HasLineOfSight(eyePos, targetPos, obstacleMask, selfRoot, targetRoot);
    }

    /// <summary>
    /// True if any part of the enemy's bounds is inside the player's camera viewport
    /// within maxDistance and has an unobstructed line of sight from the camera.
    /// Used by Coil-Head (instant freeze) and Bracken (spotted glance).
    /// </summary>
    public static bool IsInCameraViewWithLOS(
        Camera cam,
        Bounds targetBounds,
        float maxDistance,
        LayerMask obstacleMask,
        Transform selfRoot,
        Transform playerRoot)
    {
        if (cam == null) return false;

        Vector3 camPos = cam.transform.position;
        if (Vector3.Distance(camPos, targetBounds.center) > maxDistance) return false;

        Plane[] planes = GeometryUtility.CalculateFrustumPlanes(cam);
        if (!GeometryUtility.TestPlanesAABB(planes, targetBounds)) return false;

        Vector3 center = targetBounds.center;
        Vector3 ext = targetBounds.extents;

        // Check center, head/upper body, lower body, and shoulders so doorway peeks register reliably.
        Vector3[] samplePoints =
        {
            center,
            center + Vector3.up * (ext.y * 0.65f),
            center - Vector3.up * (ext.y * 0.45f),
            center + cam.transform.right * (ext.x * 0.4f),
            center - cam.transform.right * (ext.x * 0.4f)
        };

        for (int i = 0; i < samplePoints.Length; i++)
        {
            Vector3 vp = cam.WorldToViewportPoint(samplePoints[i]);
            if (vp.z > 0.05f && vp.x >= -0.02f && vp.x <= 1.02f && vp.y >= -0.02f && vp.y <= 1.02f)
            {
                if (HasLineOfSight(camPos, samplePoints[i], obstacleMask, selfRoot, playerRoot))
                {
                    return true;
                }
            }
        }

        return false;
    }

    /// <summary>
    /// True if the player's crosshair / view center is looking fairly directly at the enemy
    /// with unobstructed LOS (used for Bracken's stare provocation timer).
    /// </summary>
    public static bool IsPlayerStaringDirectlyAt(
        Camera cam,
        Vector3 targetPoint,
        float maxAngleDegrees,
        float maxDistance,
        LayerMask obstacleMask,
        Transform selfRoot,
        Transform playerRoot)
    {
        if (cam == null) return false;

        Vector3 camPos = cam.transform.position;
        Vector3 toTarget = targetPoint - camPos;
        float dist = toTarget.magnitude;
        if (dist > maxDistance || dist < 0.05f) return false;

        float angle = Vector3.Angle(cam.transform.forward, toTarget / dist);
        if (angle > maxAngleDegrees) return false;

        return HasLineOfSight(camPos, targetPoint, obstacleMask, selfRoot, playerRoot);
    }

    public static bool TryGetRandomNavMeshPoint(Vector3 center, float radius, out Vector3 result, int attempts = 8)
    {
        for (int i = 0; i < attempts; i++)
        {
            Vector2 rnd = Random.insideUnitCircle * radius;
            Vector3 candidate = center + new Vector3(rnd.x, 0f, rnd.y);
            if (NavMesh.SamplePosition(candidate, out NavMeshHit hit, 4f, NavMesh.AllAreas))
            {
                result = hit.position;
                return true;
            }
        }

        result = center;
        return false;
    }
}
