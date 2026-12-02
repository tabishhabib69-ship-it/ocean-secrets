using System;
using System.Collections.Generic;
using UnityEngine;

namespace OceanSecrets.Gameplay
{
    public enum ObjectiveType
    {
        /// <summary>Completed by MissionManager.ReportFlag(flagId) (terminal used, zone reached, analysis done...).</summary>
        Flag,
        /// <summary>Completed when the inventory holds requiredCount items of itemCategory.</summary>
        CollectCategory,
        /// <summary>Completed by MissionManager.ReportCondition(conditionId) while it is the open objective. Not remembered (live game state, e.g. airlock flooded).</summary>
        Condition,
    }

    [Serializable]
    public class ObjectiveDefinition
    {
        [Tooltip("Stable unique id, e.g. 'exp1.collect_samples'. Never rename after release (save data).")]
        public string id;
        [TextArea] public string description;
        public ObjectiveType type = ObjectiveType.Flag;
        [Tooltip("Flag objectives: flag that completes it.")]
        public string flagId;
        [Tooltip("Condition objectives: predicate id evaluated by StoryProgressBridge (e.g. airlock.flooded).")]
        public string conditionId;
        [Tooltip("CollectCategory objectives.")]
        public ItemCategory itemCategory = ItemCategory.ResearchSample;
        [Min(1)] public int requiredCount = 1;
        [Tooltip("Navigation location ids (NavigationRegistry) shown as targets while this objective is active.")]
        public string[] markerIds = new string[0];
        [Tooltip("Optional objectives never block stage completion.")]
        public bool optional;
    }

    [Serializable]
    public class MissionStageDefinition
    {
        public string id;
        public string title;
        [Tooltip("Objectives must be completed in list order (only the first incomplete one can complete).")]
        public bool sequential;
        public List<ObjectiveDefinition> objectives = new List<ObjectiveDefinition>();
    }

    /// <summary>Ordered story stages. Data only - all runtime state lives in MissionManager.</summary>
    [CreateAssetMenu(menuName = "OceanSecrets/Mission Definition", fileName = "MissionDefinition")]
    public class MissionDefinition : ScriptableObject
    {
        public string missionId = "main_story";
        public List<MissionStageDefinition> stages = new List<MissionStageDefinition>();

        /// <summary>Returns a list of problems (duplicate ids, empty stages, bad counts). Empty list = valid.</summary>
        public List<string> Validate()
        {
            var problems = new List<string>();
            var stageIds = new HashSet<string>();
            var objIds = new HashSet<string>();
            if (stages == null || stages.Count == 0) { problems.Add("no stages"); return problems; }
            foreach (var s in stages)
            {
                if (s == null) { problems.Add("null stage"); continue; }
                if (string.IsNullOrEmpty(s.id)) problems.Add("stage without id");
                else if (!stageIds.Add(s.id)) problems.Add("duplicate stage id " + s.id);
                if (s.objectives == null || s.objectives.Count == 0) problems.Add("stage " + s.id + " has no objectives");
                else foreach (var o in s.objectives)
                {
                    if (o == null || string.IsNullOrEmpty(o.id)) { problems.Add("objective without id in " + s.id); continue; }
                    if (!objIds.Add(o.id)) problems.Add("duplicate objective id " + o.id);
                    if (o.type == ObjectiveType.Flag && string.IsNullOrEmpty(o.flagId)) problems.Add("flag objective " + o.id + " has no flagId");
                    if (o.type == ObjectiveType.Condition && string.IsNullOrEmpty(o.conditionId)) problems.Add("condition objective " + o.id + " has no conditionId");
                    if (o.requiredCount < 1) problems.Add("objective " + o.id + " requiredCount < 1");
                }
            }
            return problems;
        }
    }
}
