using System;
using System.Collections.Generic;
using OceanSecrets.Environment;
using UnityEngine;

namespace OceanSecrets.Gameplay
{
    public enum AirlockState { DryReady, InnerDoorOpen, Sealed, Flooding, WetReady, OuterDoorOpen, Draining }

    /// <summary>
    /// Deterministic airlock state machine. Chamber = airlock + vestibule between the inner station door and the main (outer) gate.
    /// Invariants: the two doors are never open at the same time; doors are locked while sealed/flooding/draining;
    /// the inner door only opens when the chamber is dry, the outer door only when it is flooded.
    /// Reference validation: missing doors or an invalid chamber make the airlock inoperative (doors stay locked, requests refused,
    /// clear error logged). Missing water volume / zones / lamps only disable that visual feature (warning).
    /// </summary>
    public class AirlockController : MonoBehaviour
    {
        public AirlockDoor inner, outer;
        public Transform waterVolume;
        public Renderer waterRenderer;
        public Vector3 chamberCenter = new Vector3(0f, 2.37f, -13.5f);
        public Vector3 chamberSize = new Vector3(7.7f, 3.7f, 7.7f);
        public float floorY = 0.52f, ceilingY = 4.22f;
        public float floodSeconds = 7f, drainSeconds = 7f, sealSeconds = 0.8f;
        public EnvironmentZone[] chamberZones;

        public AirlockState State { get; private set; } = AirlockState.DryReady;
        public float Fill { get; private set; }
        public float WaterLevel => floorY + Fill * (ceilingY - floorY);
        public bool Busy => Operational && (inner.IsMoving || outer.IsMoving);
        public int InvariantViolations { get; private set; }
        /// <summary>False when a required reference is missing - the airlock then refuses everything and keeps the doors closed and locked.</summary>
        public bool Operational { get; private set; }
        public string OfflineReason { get; private set; } = "not validated";
        public bool WaterVisualAvailable { get; private set; }
        public bool ZoneSyncAvailable { get; private set; }
        public event Action<AirlockState, AirlockState> StateChanged;

        bool floodTarget;
        float sealTimer;
        bool subscribed;

        void Awake() { Validate(true); }

        void OnValidate()
        {
            if (!Application.isPlaying) Validate(false);
        }

        void OnEnable()
        {
            WaterEnvironment.Chamber = this;
            if (Operational) Subscribe();
        }

        void OnDisable()
        {
            if (WaterEnvironment.Chamber == this) WaterEnvironment.Chamber = null;
            Unsubscribe();
        }

        void Start()
        {
            if (!Operational) { ApplyLocks(); return; }
            Subscribe();
            ApplyLocks();
        }

        void Subscribe()
        {
            if (subscribed || !Operational) return;
            inner.Obstructed += OnObstructed;
            outer.Obstructed += OnObstructed;
            subscribed = true;
        }

        void Unsubscribe()
        {
            if (!subscribed) return;
            if (inner != null) inner.Obstructed -= OnObstructed;
            if (outer != null) outer.Obstructed -= OnObstructed;
            subscribed = false;
        }

        static void OnObstructed(AirlockDoor d) { GameplayEvents.ShowMessage("Door obstructed - reopening."); }

        /// <summary>Checks all references. Logs actionable errors/warnings. Returns Operational.</summary>
        public bool Validate(bool logAtRuntime)
        {
            var errors = new List<string>();
            if (inner == null) errors.Add("'inner' door is not assigned");
            if (outer == null) errors.Add("'outer' door is not assigned");
            if (inner != null && inner == outer) errors.Add("'inner' and 'outer' are the same door");
            if (chamberSize.x < 1f || chamberSize.y < 1f || chamberSize.z < 1f) errors.Add("chamberSize is invalid " + chamberSize);
            if (ceilingY <= floorY + 0.5f) errors.Add("ceilingY (" + ceilingY + ") must be above floorY (" + floorY + ")");
            if (floodSeconds <= 0f || drainSeconds <= 0f) errors.Add("floodSeconds/drainSeconds must be > 0");

            WaterVisualAvailable = waterVolume != null && waterRenderer != null;
            int zones = 0;
            if (chamberZones != null) foreach (var z in chamberZones) if (z != null) zones++;
            ZoneSyncAvailable = zones > 0;

            bool wasOperational = Operational;
            Operational = errors.Count == 0;
            OfflineReason = Operational ? "" : string.Join("; ", errors.ToArray());

            if (!Operational)
            {
                Debug.LogError("[Airlock] OFFLINE - " + OfflineReason + ". Assign the missing reference(s) on AirlockController '" + name + "'. Doors stay closed/locked.", this);
                if (inner != null) inner.Locked = true;
                if (outer != null) outer.Locked = true;
            }
            else if (logAtRuntime || wasOperational != Operational)
            {
                if (!WaterVisualAvailable) Debug.LogWarning("[Airlock] No water volume/renderer assigned: flooding works but the water is invisible.", this);
                if (!ZoneSyncAvailable) Debug.LogWarning("[Airlock] No chamberZones assigned: the underwater tint will not follow the water level.", this);
                if (inner.lamps == null || inner.lamps.Length == 0 || outer.lamps == null || outer.lamps.Length == 0)
                    Debug.LogWarning("[Airlock] A door has no status lamps assigned: door indicators will not show.", this);
                if (inner.greenMaterial == null || inner.redMaterial == null || outer.greenMaterial == null || outer.redMaterial == null)
                    Debug.LogWarning("[Airlock] Lamp materials (green/red) missing on a door.", this);
            }
            return Operational;
        }

        /// <summary>
        /// Recovery only (oxygen-depletion respawn): returns the airlock to a dry, sealed, safe state. Refused while the player is inside
        /// the chamber or the airlock is offline.
        /// </summary>
        public bool ForceResetDry(Vector3 playerPosition)
        {
            if (!Operational || Contains(playerPosition + Vector3.up)) return false;
            Fill = 0f;
            inner.ForceClosed(); outer.ForceClosed();
            if (State != AirlockState.DryReady) SetState(AirlockState.DryReady); else ApplyLocks();
            UpdateWater(); SyncZones(); UpdateLamps();
            return true;
        }

        public bool Contains(Vector3 p)
        {
            var b = new Bounds(chamberCenter, chamberSize + new Vector3(0f, 0.4f, 0f));
            return b.Contains(p);
        }

        /// <summary>True when p is on the station-hub side of the inner door (north of the chamber).</summary>
        public bool IsHubSide(Vector3 p) => p.z > chamberCenter.z + chamberSize.z * 0.5f && Mathf.Abs(p.x - chamberCenter.x) < 18f;

        /// <summary>True when p is outside the outer gate (south of the chamber).</summary>
        public bool IsOceanSide(Vector3 p) => p.z < chamberCenter.z - chamberSize.z * 0.5f - 0.1f && Mathf.Abs(p.x - chamberCenter.x) < 18f;

        bool Offline(out string message)
        {
            message = Operational ? null : "Airlock offline: " + OfflineReason;
            return !Operational;
        }

        // ------------------------------------------------------------------ requests (return false + message when refused)
        public bool RequestInner(out string message)
        {
            if (Offline(out message)) return false;
            if (Busy) { message = "Door is moving."; return false; }
            if (State == AirlockState.DryReady)
            {
                if (!outer.IsClosed || Fill > 0.001f) { message = "Inner door locked: chamber not dry."; return false; }
                if (!inner.TryOpen(out message)) return false;
                SetState(AirlockState.InnerDoorOpen);
                message = "Inner door opening."; return true;
            }
            if (State == AirlockState.InnerDoorOpen)
            {
                if (!inner.TryClose(out message)) return false;
                message = "Inner door closing."; return true;
            }
            message = "Inner door locked (" + State + ")."; return false;
        }

        public bool RequestOuter(out string message)
        {
            if (Offline(out message)) return false;
            if (Busy) { message = "Door is moving."; return false; }
            if (State == AirlockState.WetReady)
            {
                if (!inner.IsClosed || Fill < 0.999f) { message = "Outer door locked: chamber not flooded."; return false; }
                if (!outer.TryOpen(out message)) return false;
                SetState(AirlockState.OuterDoorOpen);
                message = "Outer door opening."; return true;
            }
            if (State == AirlockState.OuterDoorOpen)
            {
                if (!outer.TryClose(out message)) return false;
                message = "Outer door closing."; return true;
            }
            message = State == AirlockState.DryReady || State == AirlockState.InnerDoorOpen ? "Outer door locked: flood the chamber first." : "Outer door locked (" + State + ").";
            return false;
        }

        public bool RequestFloodOrDrain(out string message)
        {
            if (Offline(out message)) return false;
            if (Busy) { message = "Door is moving."; return false; }
            if (State == AirlockState.DryReady && inner.IsClosed && outer.IsClosed)
            {
                floodTarget = true; sealTimer = sealSeconds; SetState(AirlockState.Sealed);
                message = "Sealing chamber - flooding."; return true;
            }
            if (State == AirlockState.WetReady && inner.IsClosed && outer.IsClosed)
            {
                floodTarget = false; sealTimer = sealSeconds; SetState(AirlockState.Sealed);
                message = "Sealing chamber - draining."; return true;
            }
            message = State == AirlockState.InnerDoorOpen || State == AirlockState.OuterDoorOpen ? "Close both doors first." : "Cannot start now (" + State + ").";
            return false;
        }

        // ------------------------------------------------------------------ state machine
        void SetState(AirlockState s)
        {
            var old = State;
            State = s;
            ApplyLocks();
            StateChanged?.Invoke(old, s);
        }

        void ApplyLocks()
        {
            if (!Operational) return;
            inner.Locked = !(State == AirlockState.DryReady || State == AirlockState.InnerDoorOpen);
            outer.Locked = !(State == AirlockState.WetReady || State == AirlockState.OuterDoorOpen);
        }

        void Update()
        {
            if (!Operational) return;
            float dt = Time.deltaTime;
            switch (State)
            {
                case AirlockState.InnerDoorOpen: if (inner.IsClosed) SetState(AirlockState.DryReady); break;
                case AirlockState.OuterDoorOpen: if (outer.IsClosed) SetState(AirlockState.WetReady); break;
                case AirlockState.Sealed:
                    sealTimer -= dt;
                    if (sealTimer <= 0f) SetState(floodTarget ? AirlockState.Flooding : AirlockState.Draining);
                    break;
                case AirlockState.Flooding:
                    Fill = Mathf.Min(1f, Fill + dt / floodSeconds);
                    if (Fill >= 1f) SetState(AirlockState.WetReady);
                    break;
                case AirlockState.Draining:
                    Fill = Mathf.Max(0f, Fill - dt / drainSeconds);
                    if (Fill <= 0f) SetState(AirlockState.DryReady);
                    break;
            }
            if (inner.State != AirlockDoor.DoorState.Closed && outer.State != AirlockDoor.DoorState.Closed) InvariantViolations++;   // must never happen
            UpdateWater();
            SyncZones();
            UpdateLamps();
        }

        void UpdateWater()
        {
            if (!WaterVisualAvailable) return;
            float depth = Fill * (ceilingY - floorY);
            bool show = depth > 0.01f;
            waterRenderer.enabled = show;
            if (!show) return;
            waterVolume.position = new Vector3(chamberCenter.x, floorY + depth * 0.5f, chamberCenter.z);
            waterVolume.localScale = new Vector3(chamberSize.x - 0.1f, depth, chamberSize.z - 0.1f);
        }

        void SyncZones()
        {
            if (!ZoneSyncAvailable) return;
            var cam = Camera.main;
            bool under = Fill > 0.01f && cam != null && cam.transform.position.y < WaterLevel && Contains(cam.transform.position);
            var s = under ? EnvironmentState.Underwater : EnvironmentState.Airlock;
            foreach (var z in chamberZones) if (z != null) z.zoneState = s;
        }

        void UpdateLamps()
        {
            bool idle = !Busy;
            inner.SetLamp(idle && (State == AirlockState.DryReady || State == AirlockState.InnerDoorOpen));
            outer.SetLamp(idle && (State == AirlockState.WetReady || State == AirlockState.OuterDoorOpen));
        }

        public string Describe()
        {
            if (!Operational) return "OFFLINE (" + OfflineReason + ")";
            return State + "  water " + Mathf.RoundToInt(Fill * 100f) + "%  inner:" + inner.State + " outer:" + outer.State;
        }
    }
}
