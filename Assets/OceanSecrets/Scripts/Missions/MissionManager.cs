using System;
using System.Collections.Generic;
using UnityEngine;

namespace OceanSecrets.Gameplay
{
    /// <summary>Serializable snapshot of mission progress (for the future SaveManager).</summary>
    [Serializable]
    public class MissionSaveState
    {
        public string missionId;
        public int stageIndex;
        public List<string> completedObjectives = new List<string>();
        public List<string> raisedFlags = new List<string>();
        public bool missionComplete;
    }

    /// <summary>
    /// Runs a MissionDefinition: one active stage at a time, objectives progress from flags, live conditions and inventory events,
    /// each objective completes exactly once, the stage advances exactly once when all required objectives are done.
    /// Sequential stages only let the first incomplete objective complete (enforces e.g. the airlock procedure order).
    /// No Update loop - purely event driven.
    /// </summary>
    [DefaultExecutionOrder(-50)]
    public class MissionManager : MonoBehaviour
    {
        public MissionDefinition definition;
        public InventoryManager inventory;
        [Tooltip("Start the first stage automatically when the game enters Playing.")]
        public bool autoStart = true;

        public int StageIndex { get; private set; } = -1;
        public bool Started => StageIndex >= 0;
        public bool MissionComplete { get; private set; }
        public MissionStageDefinition CurrentStage => definition != null && StageIndex >= 0 && StageIndex < definition.stages.Count ? definition.stages[StageIndex] : null;
        public string CurrentStageId => CurrentStage != null ? CurrentStage.id : "";

        readonly HashSet<string> completed = new HashSet<string>();
        readonly HashSet<string> flags = new HashSet<string>();
        /// <summary>Diagnostics for tests: how many times a completion was refused because it already happened.</summary>
        public int DuplicateCompletionsBlocked { get; private set; }
        /// <summary>Diagnostics: completions refused because a sequential stage expected an earlier objective first.</summary>
        public int OutOfOrderBlocked { get; private set; }
        public int StageAdvanceCount { get; private set; }

        void OnEnable()
        {
            GameplayEvents.InventoryChanged += OnInventoryChanged;
            GameplayEvents.GameStateChanged += OnGameStateChanged;
        }

        void OnDisable()
        {
            GameplayEvents.InventoryChanged -= OnInventoryChanged;
            GameplayEvents.GameStateChanged -= OnGameStateChanged;
        }

        void OnGameStateChanged(GameState from, GameState to)
        {
            if (to == GameState.Playing && autoStart && !Started) StartMission();
        }

        // ------------------------------------------------------------------ public API
        public bool StartMission()
        {
            if (definition == null) { Debug.LogError("[Mission] No MissionDefinition assigned.", this); return false; }
            var problems = definition.Validate();
            if (problems.Count > 0) { Debug.LogError("[Mission] Invalid definition: " + string.Join("; ", problems.ToArray()), this); return false; }
            if (Started) return false;
            EnterStage(0);
            return true;
        }

        /// <summary>Replaces the definition and clears all progress (new game / tests). Optionally starts stage 0.</summary>
        public void LoadDefinition(MissionDefinition def, bool start)
        {
            definition = def;
            completed.Clear(); flags.Clear();
            StageIndex = -1; MissionComplete = false;
            DuplicateCompletionsBlocked = 0; OutOfOrderBlocked = 0; StageAdvanceCount = 0;
            if (start) StartMission();
        }

        /// <summary>Raise a story flag (idempotent, remembered). Completes matching Flag objectives when they are open.</summary>
        public void ReportFlag(string flagId)
        {
            if (string.IsNullOrEmpty(flagId)) return;
            flags.Add(flagId);
            Evaluate();
        }

        /// <summary>Report that a live condition is true now. Completes the matching Condition objective only if it is open. Not remembered.</summary>
        public bool ReportCondition(string conditionId)
        {
            var s = CurrentStage;
            if (s == null || string.IsNullOrEmpty(conditionId)) return false;
            foreach (var o in s.objectives)
            {
                if (o.type != ObjectiveType.Condition || o.conditionId != conditionId || completed.Contains(o.id)) continue;
                if (!IsOpen(o)) { OutOfOrderBlocked++; return false; }
                bool done = TryComplete(o);
                if (done) Evaluate();
                return done;
            }
            return false;
        }

        public bool IsObjectiveComplete(string objectiveId) => completed.Contains(objectiveId);
        public bool HasFlag(string flagId) => flags.Contains(flagId);

        public int GetProgress(ObjectiveDefinition o)
        {
            if (o == null) return 0;
            if (completed.Contains(o.id)) return o.requiredCount;
            if (o.type == ObjectiveType.CollectCategory && inventory != null) return Mathf.Min(o.requiredCount, inventory.CountOf(o.itemCategory));
            return 0;
        }

        /// <summary>First incomplete required objective of the current stage (what the HUD shows).</summary>
        public ObjectiveDefinition CurrentObjective
        {
            get
            {
                var s = CurrentStage; if (s == null) return null;
                foreach (var o in s.objectives) if (!o.optional && !completed.Contains(o.id)) return o;
                return null;
            }
        }

        /// <summary>True while the current stage contains an open, incomplete CollectCategory objective for this category.</summary>
        public bool IsCategoryRequested(ItemCategory c)
        {
            var s = CurrentStage; if (s == null) return false;
            foreach (var o in s.objectives) if (o.type == ObjectiveType.CollectCategory && o.itemCategory == c && !completed.Contains(o.id) && IsOpen(o)) return true;
            return false;
        }

        /// <summary>True if the objective can complete now (non-sequential stage, or first incomplete objective of a sequential stage).</summary>
        public bool IsOpen(ObjectiveDefinition o)
        {
            var s = CurrentStage;
            if (s == null || o == null || !s.objectives.Contains(o) || completed.Contains(o.id)) return false;
            if (!s.sequential) return true;
            foreach (var x in s.objectives) { if (completed.Contains(x.id)) continue; return x == o; }
            return false;
        }

        public MissionSaveState Capture()
        {
            var st = new MissionSaveState { missionId = definition != null ? definition.missionId : "", stageIndex = StageIndex, missionComplete = MissionComplete };
            st.completedObjectives.AddRange(completed); st.raisedFlags.AddRange(flags);
            st.completedObjectives.Sort(StringComparer.Ordinal); st.raisedFlags.Sort(StringComparer.Ordinal);
            return st;
        }

        /// <summary>Restores progress without re-firing completion events for already completed objectives.</summary>
        public void Restore(MissionSaveState st)
        {
            if (st == null || definition == null) return;
            completed.Clear(); flags.Clear();
            foreach (var id in st.completedObjectives) completed.Add(id);
            foreach (var f in st.raisedFlags) flags.Add(f);
            MissionComplete = st.missionComplete;
            StageIndex = Mathf.Clamp(st.stageIndex, 0, definition.stages.Count - 1);
            GameplayEvents.RaiseMissionStageChanged(StageIndex, CurrentStage.id);
            foreach (var o in CurrentStage.objectives) GameplayEvents.RaiseObjectiveChanged(o.id);
        }

        // ------------------------------------------------------------------ internals
        void EnterStage(int index)
        {
            StageIndex = index;
            var s = CurrentStage;
            GameplayEvents.RaiseMissionStageChanged(index, s.id);
            GameplayEvents.Notify("New objective: " + s.title, 4f);
            foreach (var o in s.objectives) GameplayEvents.RaiseObjectiveChanged(o.id);
            Evaluate();
        }

        void OnInventoryChanged()
        {
            var s = CurrentStage; if (s == null) return;
            foreach (var o in s.objectives) if (o.type == ObjectiveType.CollectCategory && !completed.Contains(o.id)) GameplayEvents.RaiseObjectiveChanged(o.id);
            Evaluate();
        }

        /// <summary>Completes every open objective whose remembered flag / inventory count is already satisfied, then advances stages (bounded loop).</summary>
        bool evaluating;
        void Evaluate()
        {
            if (evaluating) return;
            evaluating = true;
            try
            {
                for (int guard = 0; guard < 64 && !MissionComplete; guard++)
                {
                    var s = CurrentStage; if (s == null) return;
                    bool progressed = false;
                    foreach (var o in s.objectives)
                    {
                        if (completed.Contains(o.id) || !IsOpen(o)) continue;
                        bool satisfied = (o.type == ObjectiveType.Flag && flags.Contains(o.flagId)) ||
                                         (o.type == ObjectiveType.CollectCategory && GetProgress(o) >= o.requiredCount);
                        if (satisfied && TryComplete(o)) { progressed = true; break; }   // re-scan: next sequential objective may now be open
                    }
                    if (progressed) continue;
                    if (!StageDone(s)) return;
                    StageAdvanceCount++;
                    if (StageIndex + 1 < definition.stages.Count) EnterStageNoEval(StageIndex + 1);
                    else { MissionComplete = true; GameplayEvents.Notify("Mission complete", 4f); }
                }
            }
            finally { evaluating = false; }
        }

        void EnterStageNoEval(int index)
        {
            StageIndex = index;
            var s = CurrentStage;
            GameplayEvents.RaiseMissionStageChanged(index, s.id);
            GameplayEvents.Notify("New objective: " + s.title, 4f);
            foreach (var o in s.objectives) GameplayEvents.RaiseObjectiveChanged(o.id);
        }

        bool StageDone(MissionStageDefinition s)
        {
            foreach (var o in s.objectives) if (!o.optional && !completed.Contains(o.id)) return false;
            return true;
        }

        bool TryComplete(ObjectiveDefinition o)
        {
            if (!completed.Add(o.id)) { DuplicateCompletionsBlocked++; return false; }
            GameplayEvents.RaiseObjectiveCompleted(o.id);
            GameplayEvents.RaiseObjectiveChanged(o.id);
            return true;
        }
    }
}
