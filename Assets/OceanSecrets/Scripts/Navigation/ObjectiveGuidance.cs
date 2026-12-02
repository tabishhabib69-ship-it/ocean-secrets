using UnityEngine;

namespace OceanSecrets.Gameplay
{
    /// <summary>
    /// Temporary objective guidance (Stage B1), reusable by the Stage B3 minimap/compass.
    /// Every 'interval' seconds: takes the current objective's marker ids, ignores collected items, picks the nearest target by
    /// route distance, and resolves the next guidance point (cave/shipwreck entrances before interior targets).
    /// Pure logic - the HUD view reads the public properties. No allocations in the refresh path.
    /// </summary>
    public class ObjectiveGuidance : MonoBehaviour
    {
        public NavigationRegistry navigation;
        public MissionManager missions;
        public Transform player;
        public Transform viewer;           // camera (bearing is relative to where the player looks)
        public float interval = 0.25f;

        public bool HasTarget { get; private set; }
        public NavLocation Target { get; private set; }
        public Transform Waypoint { get; private set; }        // non-null while guiding to an entrance first
        public string WaypointName { get; private set; } = "";
        public Vector3 GuidancePosition { get; private set; }
        public float RouteDistance { get; private set; }
        public float Bearing { get; private set; }              // -180..180, 0 = straight ahead
        public float VerticalDelta { get; private set; }
        public int RefreshCount { get; private set; }

        float timer;

        void OnEnable() { GameplayEvents.ObjectiveChanged += OnObjective; GameplayEvents.MissionStageChanged += OnStage; GameplayEvents.ItemCollected += OnItem; }
        void OnDisable() { GameplayEvents.ObjectiveChanged -= OnObjective; GameplayEvents.MissionStageChanged -= OnStage; GameplayEvents.ItemCollected -= OnItem; }

        // ------------------------------------------------------------------ player-selected waypoint (Stage B3)
        [Tooltip("A manual waypoint is cleared when the player gets this close (locations without an item).")]
        public float waypointReachedRadius = 6f;
        public NavLocation ManualTarget { get; private set; }
        public bool IsManual => ManualTarget != null;
        public event System.Action WaypointChanged;

        public bool SetManualTarget(NavLocation loc)
        {
            if (loc == null || loc.anchor == null || (navigation != null && navigation.IsCollected(loc))) return false;
            ManualTarget = loc; timer = 0f; Refresh(); WaypointChanged?.Invoke();
            return true;
        }

        public void ClearManualTarget() { if (ManualTarget == null) return; ManualTarget = null; timer = 0f; Refresh(); WaypointChanged?.Invoke(); }

        void OnItem(string id, ItemCategory c) { if (ManualTarget != null && ManualTarget.linkedItemId == id) ClearManualTarget(); else timer = 0f; }
        void OnObjective(string id) => timer = 0f;           // re-target on the next frame
        void OnStage(int i, string id) => timer = 0f;

        void Update()
        {
            timer -= Time.unscaledDeltaTime;
            if (timer > 0f) return;
            timer = interval;
            Refresh();
        }

        public void Refresh()
        {
            RefreshCount++;
            HasTarget = false; Target = null; Waypoint = null;
            if (navigation == null || missions == null || player == null) return;
            Vector3 from = player.position;
            float best = float.MaxValue;
            if (ManualTarget != null)
            {
                bool gone = navigation.IsCollected(ManualTarget) || ManualTarget.anchor == null ||
                            (!ManualTarget.anchor.gameObject.activeInHierarchy && !string.IsNullOrEmpty(ManualTarget.linkedItemId));
                bool reached = string.IsNullOrEmpty(ManualTarget.linkedItemId) && Vector3.Distance(from, navigation.PositionOf(ManualTarget)) < waypointReachedRadius;
                if (gone || reached)
                {
                    if (reached) GameplayEvents.Notify("Waypoint reached: " + ManualTarget.displayName, 2.5f);
                    ManualTarget = null; WaypointChanged?.Invoke();
                }
                else { Target = ManualTarget; best = navigation.RouteDistance(Target, from); }
            }
            var o = missions.CurrentObjective;
            if (Target == null && (o == null || o.markerIds == null || o.markerIds.Length == 0)) return;
            bool auto = Target == null;
            for (int i = 0; auto && i < o.markerIds.Length; i++)
            {
                if (!navigation.TryGet(o.markerIds[i], out var loc) || loc.anchor == null || navigation.IsCollected(loc)) continue;
                if (!loc.anchor.gameObject.activeInHierarchy && !string.IsNullOrEmpty(loc.linkedItemId)) continue;
                float d = navigation.RouteDistance(loc, from);
                if (d < best) { best = d; Target = loc; }
            }
            if (Target == null) return;
            HasTarget = true;
            RouteDistance = best;
            Waypoint = navigation.GuidanceWaypoint(Target, from);
            WaypointName = Waypoint != null ? navigation.WaypointName(Waypoint) : "";
            GuidancePosition = Waypoint != null ? Waypoint.position : navigation.PositionOf(Target);
            var fwd = viewer != null ? viewer.forward : player.forward;
            Bearing = NavigationRegistry.RelativeBearing(from, fwd, GuidancePosition);
            VerticalDelta = GuidancePosition.y - from.y;
        }
    }
}
