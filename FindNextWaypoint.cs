using UnityEngine;

/// <summary>
/// Finds the nearest patrol waypoint (NextDirection) in the scene and returns it.
/// Used to snap a teleporting enemy back into the patrol loop at the closest valid point.
/// Waypoints are cached on Start to avoid expensive per-frame scene searches.
/// </summary>
public class FindClosestWaypoint : MonoBehaviour
{
    private NextDirection[] allWaypoints;

    private void Start()
    {
        // Cache all waypoints once instead of searching every frame
        allWaypoints = FindObjectsOfType<NextDirection>();

        if (allWaypoints.Length == 0)
        {
            Debug.LogWarning($"FindClosestWaypoint on {gameObject.name}: No NextDirection waypoints found in scene.");
        }
    }

    /// <summary>
    /// Returns the closest waypoint to this object's current position.
    /// Call this after a teleport to re-enter the patrol route.
    /// </summary>
    public NextDirection GetClosestWaypoint()
    {
        NextDirection closest = null;
        float closestDistanceSqr = Mathf.Infinity;

        foreach (NextDirection waypoint in allWaypoints)
        {
            if (waypoint == null) continue;

            float distanceSqr = (waypoint.transform.position - transform.position).sqrMagnitude;
            if (distanceSqr < closestDistanceSqr)
            {
                closestDistanceSqr = distanceSqr;
                closest = waypoint;
            }
        }

        return closest;
    }

    /// <summary>
    /// Refreshes the waypoint cache. Call this if waypoints are added or removed at runtime.
    /// </summary>
    public void RefreshCache()
    {
        allWaypoints = FindObjectsOfType<NextDirection>();
    }
}