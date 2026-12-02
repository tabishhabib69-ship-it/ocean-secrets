using UnityEngine;

namespace OceanSecrets.CameraTour
{
    /// <summary>
    /// One stop on the automatic showcase tour. Waypoints are visited in hierarchy order
    /// (depth-first) under the "TourWaypoints" object.
    /// </summary>
    public class TourWaypoint : MonoBehaviour
    {
        [Tooltip("Optional point the camera should look at while near this waypoint. Empty = look along the path.")]
        public Transform lookAt;

        [Tooltip("Speed multiplier around this waypoint (1 = normal, 0.5 = half speed).")]
        [Range(0.1f, 3f)] public float speedMultiplier = 1f;

        [Tooltip("Seconds to hold still here (camera slows down to a stop, rotation keeps easing).")]
        [Min(0f)] public float pauseSeconds = 0f;

        [Tooltip("Field of view at this waypoint. 0 = use the tour default.")]
        public float fieldOfView = 0f;

        [Tooltip("Underwater fog density multiplier at this waypoint (lower = clearer water for wide shots).")]
        [Range(0.05f, 2f)] public float fogScale = 1f;

        [Tooltip("Free text, shown in the Console / debug overlay when the camera arrives.")]
        public string label;
    }
}
