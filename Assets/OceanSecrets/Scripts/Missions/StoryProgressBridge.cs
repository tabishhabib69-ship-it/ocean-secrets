using UnityEngine;

namespace OceanSecrets.Gameplay
{
    /// <summary>
    /// Connects verified game state (airlock state machine, suit appearance, player environment) to Condition objectives.
    /// Only the CURRENT open Condition objective is evaluated, so the airlock procedure is completed in order and nothing
    /// that happened before the briefing counts. Evaluated on airlock/suit events plus a 5 Hz check for environment changes.
    /// </summary>
    public class StoryProgressBridge : MonoBehaviour
    {
        public MissionManager missions;
        public PlayerController player;
        public AirlockController airlock;
        [Tooltip("Seconds between environment checks (environment has no change event).")]
        public float interval = 0.2f;

        float timer;

        // Condition ids (referenced by the mission asset)
        public const string InAirlock = "airlock.player_inside";
        public const string InnerClosedInside = "airlock.inner_closed_inside";
        public const string SuitOn = "player.suit_on";
        public const string Flooded = "airlock.flooded";
        public const string OuterOpen = "airlock.outer_open";
        public const string InOcean = "player.in_ocean";
        public const string InStation = "player.in_station";
        public const string SuitOff = "player.suit_off";

        void OnEnable()
        {
            if (airlock != null) airlock.StateChanged += OnAirlock;
            if (player != null) player.ModeChanged += OnMode;
            GameplayEvents.MissionStageChanged += OnStage;
            GameplayEvents.ObjectiveCompleted += OnObjectiveCompleted;
        }

        void OnDisable()
        {
            if (airlock != null) airlock.StateChanged -= OnAirlock;
            if (player != null) player.ModeChanged -= OnMode;
            GameplayEvents.MissionStageChanged -= OnStage;
            GameplayEvents.ObjectiveCompleted -= OnObjectiveCompleted;
        }

        void OnAirlock(AirlockState a, AirlockState b) => EvaluateNow();
        void OnMode(PlayerMode m) => EvaluateNow();
        void OnStage(int i, string id) => EvaluateNow();
        void OnObjectiveCompleted(string id) => EvaluateNow();

        void Update()
        {
            timer -= Time.deltaTime;          // paused (timeScale 0) -> no progress
            if (timer > 0f) return;
            timer = interval;
            EvaluateNow();
        }

        bool evaluating;
        /// <summary>Checks the current open Condition objective and reports it if its predicate is true.</summary>
        public void EvaluateNow()
        {
            if (evaluating || missions == null || player == null) return;
            evaluating = true;
            try
            {
                for (int guard = 0; guard < 8; guard++)        // a satisfied objective may immediately open the next one
                {
                    var o = missions.CurrentObjective;
                    if (o == null || o.type != ObjectiveType.Condition || !missions.IsOpen(o)) return;
                    if (!Check(o.conditionId)) return;
                    if (!missions.ReportCondition(o.conditionId)) return;
                }
            }
            finally { evaluating = false; }
        }

        bool PlayerInChamber => airlock != null && airlock.Contains(player.transform.position + Vector3.up);

        /// <summary>Predicate table. Public for tests.</summary>
        public bool Check(string conditionId)
        {
            switch (conditionId)
            {
                case InAirlock: return PlayerInChamber;
                case InnerClosedInside: return PlayerInChamber && airlock != null && airlock.Operational && airlock.inner.IsClosed && airlock.State == AirlockState.DryReady;
                case SuitOn: return player.Mode == PlayerMode.Diver && PlayerInChamber;
                case Flooded: return airlock != null && (airlock.State == AirlockState.WetReady || airlock.State == AirlockState.OuterDoorOpen) && airlock.Fill >= 0.999f;
                case OuterOpen: return airlock != null && airlock.State == AirlockState.OuterDoorOpen;
                case InOcean: return player.Environment == PlayerEnvironment.OpenOcean;
                case InStation: return player.Environment == PlayerEnvironment.DryStation;
                case SuitOff: return player.Mode == PlayerMode.Lab;
                default: return false;
            }
        }
    }
}
