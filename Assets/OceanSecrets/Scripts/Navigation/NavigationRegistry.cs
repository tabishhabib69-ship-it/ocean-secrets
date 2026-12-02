using System;
using System.Collections.Generic;
using UnityEngine;

namespace OceanSecrets.Gameplay
{
    public enum NavCategory { Station, Landmark, Entrance, ResearchSample, RepairPart, OxygenTank, Mission, Hazard }

    [Serializable]
    public class NavLocation
    {
        [Tooltip("Stable id, e.g. 'loc.sample.reef'. Mission objectives reference these ids.")]
        public string id;
        public string displayName;
        public NavCategory category;
        [Tooltip("Existing scene object that defines the position (marker, prop or zone). Never a hand-typed coordinate.")]
        public Transform anchor;
        [Tooltip("Ordered outside -> inside waypoints (e.g. cave mouth, central chamber). Guidance follows them instead of a straight line.")]
        public Transform[] approachWaypoints = new Transform[0];
        [Tooltip("Inventory item id represented by this location (collected -> marker hidden/greyed).")]
        public string linkedItemId;
        public bool showOnMap = true;
    }

    /// <summary>Axis-aligned world rectangle (x/z) used to project world positions onto a static top-down map texture.</summary>
    [Serializable]
    public struct MapBounds
    {
        public Vector2 min;   // world x, z
        public Vector2 max;
        public bool IsValid => max.x > min.x && max.y > min.y;
        /// <summary>World -> normalized map coordinates (0..1, origin bottom-left = world min x/z).</summary>
        public Vector2 WorldToMap01(Vector3 w) => new Vector2(Mathf.InverseLerp(min.x, max.x, w.x), Mathf.InverseLerp(min.y, max.y, w.z));
        public Vector3 Map01ToWorld(Vector2 m, float y = 0f) => new Vector3(Mathf.Lerp(min.x, max.x, m.x), y, Mathf.Lerp(min.y, max.y, m.y));
        public bool Contains(Vector3 w) => w.x >= min.x && w.x <= max.x && w.z >= min.y && w.z <= max.y;
    }

    /// <summary>
    /// Navigation data for the Stage B minimap / full map / compass. Pure data + math: no cameras, no render textures, no Update.
    /// Locations reference existing scene transforms; map bounds come from Manifests/blender_world_bounds_unity_axes.json (Ocean_Terrain).
    /// </summary>
    public class NavigationRegistry : MonoBehaviour
    {
        public MapBounds bounds;
        [Tooltip("Source of the bounds (for documentation/validation).")]
        public string boundsSource;
        public List<NavLocation> locations = new List<NavLocation>();
        public InventoryManager inventory;
        [Tooltip("Distance at which a waypoint counts as reached.")]
        public float waypointReachRadius = 4f;

        Dictionary<string, NavLocation> byId;

        void Awake() { BuildIndex(); }

        void BuildIndex()
        {
            byId = new Dictionary<string, NavLocation>(StringComparer.Ordinal);
            foreach (var l in locations) if (l != null && !string.IsNullOrEmpty(l.id) && !byId.ContainsKey(l.id)) byId.Add(l.id, l);
        }

        public bool TryGet(string id, out NavLocation loc)
        {
            if (byId == null) BuildIndex();
            loc = null;
            return !string.IsNullOrEmpty(id) && byId.TryGetValue(id, out loc);
        }

        public Vector3 PositionOf(NavLocation l) => l != null && l.anchor != null ? l.anchor.position : Vector3.zero;

        /// <summary>Collected items are hidden (or drawn as 'done') by the map UI.</summary>
        public bool IsCollected(NavLocation l) => l != null && !string.IsNullOrEmpty(l.linkedItemId) && inventory != null && inventory.HasCollected(l.linkedItemId);

        public Vector2 ToMap01(Vector3 world) => bounds.WorldToMap01(world);

        /// <summary>Map rotation for a player/camera transform: 0 = facing world +Z (map up), clockwise degrees.</summary>
        public static float HeadingDegrees(Transform t) { var f = t.forward; return Mathf.Atan2(f.x, f.z) * Mathf.Rad2Deg; }

        /// <summary>Signed angle (-180..180) from the viewer's forward to the target on the horizontal plane (compass arrows).</summary>
        public static float RelativeBearing(Vector3 from, Vector3 forward, Vector3 to)
        {
            var d = to - from; d.y = 0f; forward.y = 0f;
            if (d.sqrMagnitude < 1e-4f || forward.sqrMagnitude < 1e-4f) return 0f;
            return Vector3.SignedAngle(forward, d, Vector3.up);
        }

        /// <summary>
        /// Point the player should head to next: approach waypoints are ordered outside -> inside, so the first route point that is
        /// closer to the target than the player is the next step (cave mouth before the hidden chamber, shipwreck entrance before the bridge).
        /// </summary>
        public Vector3 GuidancePoint(NavLocation l, Vector3 from)
        {
            var target = PositionOf(l);
            if (l == null || l.approachWaypoints == null || l.approachWaypoints.Length == 0) return target;
            float playerToTarget = Vector3.Distance(from, target);
            foreach (var w in l.approachWaypoints)
            {
                if (w == null) continue;
                float wpToTarget = Vector3.Distance(w.position, target);
                if (wpToTarget < playerToTarget && Vector3.Distance(from, w.position) > waypointReachRadius) return w.position;
            }
            return target;
        }

        /// <summary>Same rule as GuidancePoint but returns the waypoint transform (null when heading straight to the target).</summary>
        public Transform GuidanceWaypoint(NavLocation l, Vector3 from)
        {
            if (l == null || l.approachWaypoints == null) return null;
            var target = PositionOf(l);
            float playerToTarget = Vector3.Distance(from, target);
            foreach (var w in l.approachWaypoints)
            {
                if (w == null) continue;
                if (Vector3.Distance(w.position, target) < playerToTarget && Vector3.Distance(from, w.position) > waypointReachRadius) return w;
            }
            return null;
        }

        /// <summary>Display name of a waypoint transform (matching navigation entry if any, else a cleaned object name).</summary>
        public string WaypointName(Transform w)
        {
            if (w == null) return "";
            foreach (var l in locations) if (l != null && l.anchor == w) return l.displayName;
            return w.name.Replace("_Marker", "").Replace('_', ' ');
        }

        /// <summary>Route length via waypoints (shown as distance in the HUD instead of the misleading straight line).</summary>
        public float RouteDistance(NavLocation l, Vector3 from)
        {
            var target = PositionOf(l);
            float d = 0f; var p = from; float playerToTarget = Vector3.Distance(from, target);
            if (l != null && l.approachWaypoints != null)
                foreach (var w in l.approachWaypoints)
                    if (w != null && Vector3.Distance(w.position, target) < playerToTarget && Vector3.Distance(p, w.position) > waypointReachRadius) { d += Vector3.Distance(p, w.position); p = w.position; }
            return d + Vector3.Distance(p, target);
        }

        /// <summary>Data integrity problems (missing anchors, duplicate ids, anchors outside the map). Empty = valid.</summary>
        public List<string> Validate()
        {
            var problems = new List<string>();
            if (!bounds.IsValid) problems.Add("map bounds invalid");
            var ids = new HashSet<string>();
            foreach (var l in locations)
            {
                if (l == null || string.IsNullOrEmpty(l.id)) { problems.Add("location without id"); continue; }
                if (!ids.Add(l.id)) problems.Add("duplicate id " + l.id);
                if (l.anchor == null) problems.Add(l.id + ": anchor missing");
                else if (bounds.IsValid && !bounds.Contains(l.anchor.position)) problems.Add(l.id + ": anchor outside map bounds " + l.anchor.position);
                if (l.approachWaypoints != null) foreach (var w in l.approachWaypoints) if (w == null) problems.Add(l.id + ": null waypoint");
            }
            return problems;
        }
    }
}
