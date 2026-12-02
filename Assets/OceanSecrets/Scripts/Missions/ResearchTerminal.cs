using System.Text;
using UnityEngine;

namespace OceanSecrets.Gameplay
{
    /// <summary>
    /// Laboratory research terminal (Terminal_Lab_Wall). E opens the Marine Research System panel.
    /// Closing the panel the first time completes the briefing (flag terminal.research_checked). Can be re-opened any time.
    /// </summary>
    public class ResearchTerminal : Interactable
    {
        public const string ModalKey = "research.terminal";
        public const string BriefingFlag = "terminal.research_checked";
        public MissionManager missions;
        public InventoryManager inventory;
        public ResearchPanelUI panel;
        public int requiredSamples = 5;
        public ResearchAnalysis analysis;

        public int OpenCount { get; private set; }

        public override bool CanInteract(PlayerController player) => panel != null && !panel.IsOpen;
        public override string GetPrompt(PlayerController player) => "Press E - use research terminal";

        protected override void OnInteract(PlayerController player)
        {
            if (panel == null) return;
            int have = inventory != null ? inventory.CountOf(ItemCategory.ResearchSample) : 0;
            bool deposited = missions != null && missions.HasFlag(ResearchAnalyzer.DepositFlag);
            bool interrupted = analysis != null && analysis.State == AnalysisState.Interrupted;
            bool powerBack = GameManager.Instance != null && GameManager.Instance.Power == PowerState.Restored;
            bool complete = analysis != null && analysis.State == AnalysisState.Complete;
            string status = complete ? "<color=#6BE39A>Research Analysis Complete</color>" : interrupted && powerBack ? "<color=#3FE0FF>Power Restored - Resume Analysis</color>" : interrupted ? "<color=#FF4D5E>POWER FAILURE — ANALYSIS INTERRUPTED AT " + Mathf.RoundToInt(analysis.Progress * 100f) + "%</color>" : deposited ? "Analysis Ready" : (have >= requiredSamples ? "Samples Collected - Return to Analyzer" : "Awaiting Samples");
            int shown = deposited ? requiredSamples : Mathf.Min(have, requiredSamples);
            var sb = new StringBuilder();
            sb.Append("<color=#8FB3CC>Research Status:</color>  ").Append(status).Append('\n');
            sb.Append("<color=#8FB3CC>Required Specimens:</color>  ").Append(requiredSamples).Append('\n');
            sb.Append("<color=#8FB3CC>Collected Specimens:</color>  ").Append(shown).Append(" / ").Append(requiredSamples).Append("\n\n");
            sb.Append("<color=#3FE0FF>Primary Objective:</color>\n");
            sb.Append(deposited ? "Specimens are loaded in the analyzer. Begin the analysis."
                                : "Collect five research samples from the surrounding underwater environment.");
            if (panel.Show(ModalKey, "OCEAN SECRETS", "MARINE RESEARCH SYSTEM", sb.ToString(), OnClosed)) OpenCount++;
        }

        void OnClosed()
        {
            if (missions != null) missions.ReportFlag(BriefingFlag);   // idempotent; completes the briefing the first time
        }
    }
}
