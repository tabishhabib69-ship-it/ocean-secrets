using TMPro;
using UnityEngine;

namespace OceanSecrets.Gameplay
{
    /// <summary>HUD view for ObjectiveGuidance: "TARGET: NAME" / "DISTANCE: n m (via entrance)" + rotating arrow. Text only rebuilt when values change.</summary>
    public class GuidanceIndicatorUI : MonoBehaviour
    {
        public ObjectiveGuidance guidance;
        public GameObject root;
        public TMP_Text labelText;
        public TMP_Text targetText;
        public RectTransform arrow;

        NavLocation lastTarget; Transform lastWaypoint; int lastMeters = -1; bool lastVisible = true, lastManual;

        void LateUpdate()
        {
            bool visible = guidance != null && guidance.HasTarget && (GameManager.Instance == null || GameManager.Instance.State == GameState.Playing);
            if (visible != lastVisible) { lastVisible = visible; if (root != null) root.SetActive(visible); }
            if (!visible) { lastTarget = null; return; }
            if (arrow != null && Mathf.Abs(Mathf.DeltaAngle(arrow.localEulerAngles.z, -guidance.Bearing)) > 0.5f) arrow.localRotation = Quaternion.Euler(0f, 0f, -guidance.Bearing);   // avoid per-frame canvas dirtying
            int meters = Mathf.RoundToInt(guidance.RouteDistance);
            if (guidance.Target == lastTarget && guidance.Waypoint == lastWaypoint && meters == lastMeters && guidance.IsManual == lastManual) return;
            lastTarget = guidance.Target; lastWaypoint = guidance.Waypoint; lastMeters = meters; lastManual = guidance.IsManual;
            if (labelText != null) labelText.text = (guidance.IsManual ? "WAYPOINT: " : "TARGET: ") + guidance.Target.displayName.ToUpperInvariant();
            if (targetText != null)
                targetText.text = "DISTANCE: " + meters + " m" + (guidance.Waypoint != null ? "  <color=#8FB3CC>via " + guidance.WaypointName + "</color>" : "");
        }
    }
}
