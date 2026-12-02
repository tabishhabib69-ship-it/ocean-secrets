using System;
using UnityEngine;

namespace OceanSecrets.Gameplay
{
    /// <summary>
    /// Hinged airlock door. The door's own MeshCollider rotates with the mesh, so a closed door physically blocks the
    /// doorway and animation and collision are always the same object.
    /// Safety: the whole swing quadrant (hinge + open leaf + closed leaf) is checked for a player before the door starts moving
    /// (opening AND closing), motion pauses if a player steps into the sweep, and a closing door reopens if a player is in the doorway.
    /// </summary>
    public class AirlockDoor : MonoBehaviour
    {
        public enum DoorState { Closed, Opening, Open, Closing }

        public string doorName = "Door";
        public float openYaw = 270f;
        public float closedYaw = 180f;
        public float duration = 1.4f;
        [Tooltip("Leaf length along local -X (metres); the leaf is hinged at this transform's position.")]
        public float leafLength = 3f;
        public float swingMargin = 0.35f;
        public Vector3 doorwayCenter;
        public Vector3 doorwayHalfExtents = new Vector3(1.7f, 1.6f, 0.7f);
        public Renderer[] lamps;
        public Material greenMaterial, redMaterial;

        public DoorState State { get; private set; } = DoorState.Closed;
        public bool Locked { get; set; }
        public bool IsClosed => State == DoorState.Closed;
        public bool IsMoving => State == DoorState.Opening || State == DoorState.Closing;
        public bool IsOpenOrOpening => State == DoorState.Open || State == DoorState.Opening;
        public bool PausedBySweep { get; private set; }
        public event Action<AirlockDoor> Obstructed;

        float t;   // 0 = closed, 1 = open
        Quaternion openRot, closedRot;
        readonly Collider[] overlap = new Collider[16];

        void Awake()
        {
            openRot = Quaternion.Euler(0f, openYaw, 0f);
            closedRot = Quaternion.Euler(0f, closedYaw, 0f);
            t = 0f; State = DoorState.Closed;
            transform.rotation = closedRot;
        }

        void Update()
        {
            PausedBySweep = false;
            if (State == DoorState.Opening)
            {
                if (SwingAreaOccupied()) { PausedBySweep = true; return; }   // never sweep the leaf into a player
                t = Mathf.Min(1f, t + Time.deltaTime / duration);
                Apply();
                if (t >= 1f) State = DoorState.Open;
            }
            else if (State == DoorState.Closing)
            {
                if (PlayerInDoorway())
                {
                    State = DoorState.Opening;          // never close through the player
                    Obstructed?.Invoke(this);
                    return;
                }
                if (SwingAreaOccupied()) { PausedBySweep = true; return; }
                t = Mathf.Max(0f, t - Time.deltaTime / duration);
                Apply();
                if (t <= 0f) State = DoorState.Closed;
            }
        }

        void Apply() { transform.rotation = Quaternion.Slerp(closedRot, openRot, Mathf.SmoothStep(0f, 1f, t)); }

        /// <summary>World-space box covering the quadrant swept by the leaf between its open and closed poses.</summary>
        /// <summary>Recovery only: snaps the leaf closed (used when resetting the airlock after the player respawned elsewhere).</summary>
        public void ForceClosed()
        {
            t = 0f; State = DoorState.Closed; PausedBySweep = false;
            transform.rotation = closedRot;
        }

        public Bounds SwingBounds()
        {
            Vector3 h = Application.isPlaying ? transform.position : transform.position;
            Vector3 o = Quaternion.Euler(0f, openYaw, 0f) * Vector3.left;
            Vector3 c = Quaternion.Euler(0f, closedYaw, 0f) * Vector3.left;
            var b = new Bounds(h, Vector3.zero);
            b.Encapsulate(h + o * leafLength);
            b.Encapsulate(h + c * leafLength);
            b.Expand(new Vector3(swingMargin * 2f, 0f, swingMargin * 2f));
            b.center = new Vector3(b.center.x, h.y + 1.5f, b.center.z);
            b.size = new Vector3(b.size.x, 3.2f, b.size.z);
            return b;
        }

        static bool IsPlayer(Collider c) => c.GetComponentInParent<PlayerController>() != null;

        public bool SwingAreaOccupied()
        {
            var b = SwingBounds();
            int n = Physics.OverlapBoxNonAlloc(b.center, b.extents, overlap, Quaternion.identity, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++) if (IsPlayer(overlap[i])) return true;
            return false;
        }

        public bool PlayerInDoorway()
        {
            int n = Physics.OverlapBoxNonAlloc(doorwayCenter, doorwayHalfExtents, overlap, Quaternion.identity, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++) if (IsPlayer(overlap[i])) return true;
            return false;
        }

        public bool TryOpen(out string reason)
        {
            reason = null;
            if (Locked) { reason = "Door is locked."; return false; }
            if (State != DoorState.Closed) { reason = "Door is not closed."; return false; }
            if (SwingAreaOccupied()) { reason = "Door swing area is blocked - step clear of the door."; return false; }
            State = DoorState.Opening;
            return true;
        }

        public bool TryClose(out string reason)
        {
            reason = null;
            if (State != DoorState.Open) { reason = "Door is not fully open."; return false; }
            if (PlayerInDoorway()) { reason = "Doorway is blocked - step away from the door."; return false; }
            if (SwingAreaOccupied()) { reason = "Door swing area is blocked - step clear of the door."; return false; }
            State = DoorState.Closing;
            return true;
        }

        public void SetLamp(bool green)
        {
            if (lamps == null) return;
            foreach (var l in lamps) if (l != null) l.sharedMaterial = green ? greenMaterial : redMaterial;
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireCube(doorwayCenter, doorwayHalfExtents * 2f);
            Gizmos.color = Color.red;
            var b = SwingBounds();
            Gizmos.DrawWireCube(b.center, b.size);
        }
    }
}
