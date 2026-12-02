using UnityEngine;
using UnityEngine.InputSystem;

namespace OceanSecrets.Gameplay
{
    /// <summary>Smooth third-person orbit camera with mouse look, collision avoidance and cursor lock.</summary>
    public class ThirdPersonCamera : MonoBehaviour
    {
        public PlayerController target;
        public float distance = 3.6f;
        public float sensitivity = 0.12f;           // degrees per mouse pixel
        public bool invertY;
        public float labMinPitch = -35f;
        public float labMaxPitch = 65f;
        public float diverMinPitch = -80f;
        public float diverMaxPitch = 80f;
        public float pivotSmoothTime = 0.05f;
        public float collisionRadius = 0.25f;
        public float collisionPadding = 0.1f;
        public float minDistance = 0.5f;
        public bool lockCursorOnStart = true;

        float yaw, pitch = 15f, currentDistance;
        bool cursorLockPending;
        Vector3 smoothPivot, pivotVel;
        readonly RaycastHit[] hits = new RaycastHit[16];
        bool Locked => Cursor.lockState == CursorLockMode.Locked;
        public float Yaw { get => yaw; set => yaw = value; }
        public float Pitch { get => pitch; set => pitch = value; }
        public float CurrentDistance => currentDistance;
        public bool CursorLocked => Locked;

        void Start()
        {
            if (target == null) return;
            yaw = target.transform.eulerAngles.y;
            smoothPivot = target.transform.position + Vector3.up * target.CameraPivotHeight;
            currentDistance = distance;
            if (lockCursorOnStart) SetCursor(true);
            target.cameraTransform = transform;
        }

        void SetCursor(bool locked)
        {
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }

        void OnDisable() { SetCursor(false); }

        void LateUpdate()
        {
            if (target == null) return;
            if (target.cameraTransform != transform) target.cameraTransform = transform;

            var gm = GameManager.Instance;
            if (gm != null)
            {
                // GameManager owns the policy: Esc = pause (System map); cursor is free while paused / modal UI open.
                if (!gm.WantsCursorLocked) { if (Locked) SetCursor(false); }
                else if (!Locked && (cursorLockPending || (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame))) SetCursor(true);
                cursorLockPending = !gm.WantsCursorLocked;   // re-lock automatically when play resumes
            }
            else if (target.Input.ReleaseCursorPressed) SetCursor(false);     // legacy behaviour (scenes without GameManager)
            else if (!Locked && Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) SetCursor(true);

            bool diver = target.Movement == MovementMode.Swimming;
            if (Locked)
            {
                Vector2 look = target.Input.Look * sensitivity;
                yaw += look.x;
                pitch += invertY ? look.y : -look.y;
            }
            pitch = Mathf.Clamp(pitch, diver ? diverMinPitch : labMinPitch, diver ? diverMaxPitch : labMaxPitch);

            Vector3 rawPivot = target.transform.position + Vector3.up * target.CameraPivotHeight;
            smoothPivot = Vector3.SmoothDamp(smoothPivot, rawPivot, ref pivotVel, pivotSmoothTime);

            Quaternion rot = Quaternion.Euler(pitch, yaw, 0f);
            Vector3 dir = rot * Vector3.back;
            float desired = distance;
            int n = Physics.SphereCastNonAlloc(smoothPivot, collisionRadius, dir, hits, distance + collisionPadding, ~0, QueryTriggerInteraction.Ignore);
            float nearest = float.MaxValue;
            for (int i = 0; i < n; i++)
            {
                var h = hits[i];
                if (h.collider.transform.IsChildOf(target.transform)) continue;
                if (h.distance <= 0f) continue;
                if (h.distance < nearest) nearest = h.distance;
            }
            if (nearest < float.MaxValue) desired = Mathf.Max(minDistance, nearest - collisionPadding);

            currentDistance = desired < currentDistance ? desired : Mathf.MoveTowards(currentDistance, desired, 8f * Time.deltaTime);
            transform.SetPositionAndRotation(smoothPivot + dir * currentDistance, rot);
        }
    }
}
