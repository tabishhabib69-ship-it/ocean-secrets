using UnityEngine;

namespace OceanSecrets.Gameplay
{
    /// <summary>
    /// Laboratory specimen analyzer (Specimen_Tank_01). Accepts the five research samples exactly once, only while the
    /// "deposit" objective is open. Deposit consumes the held samples (their ids stay collected for save data) and raises
    /// analyzer.samples_deposited. Does NOT start the analysis / power failure (Stage C).
    /// </summary>
    public class ResearchAnalyzer : Interactable
    {
        public const string ModalKey = "research.analyzer";
        public const string DepositFlag = "analyzer.samples_deposited";
        public const string DepositObjectiveId = "ret.deposit";
        public MissionManager missions;
        public InventoryManager inventory;
        public ResearchPanelUI panel;
        public int requiredSamples = 5;
        public ResearchAnalysis analysis;

        public bool Deposited => missions != null && missions.HasFlag(DepositFlag);
        public int DepositCount { get; private set; }
        public int RejectedCount { get; private set; }

        int Held => inventory != null ? inventory.CountOf(ItemCategory.ResearchSample) : 0;

        bool DepositObjectiveOpen
        {
            get
            {
                var o = missions != null ? missions.CurrentObjective : null;
                return o != null && o.id == DepositObjectiveId && missions.IsOpen(o);
            }
        }

        public override bool CanInteract(PlayerController player) => panel != null && !panel.IsOpen;

        public override string GetPrompt(PlayerController player)
        {
            if (Deposited && analysis != null && analysis.CanStart) return "Press E - start analysis";
            if (Deposited && analysis != null && analysis.CanResume) return "Press E - resume analysis";
            if (Deposited) return "Press E - analyzer status";
            if (DepositObjectiveOpen && Held >= requiredSamples) return "Press E - deposit " + requiredSamples + " samples";
            return "Press E - specimen analyzer";
        }

        protected override void OnInteract(PlayerController player)
        {
            if (panel == null) return;
            if (Deposited && analysis != null && (analysis.CanStart || analysis.State != AnalysisState.Idle))
            {
                if (analysis.CanStart) analysis.Begin();
                else if (analysis.CanResume) analysis.Resume();
                else panel.Show(ModalKey, "SPECIMEN ANALYZER", "RESEARCH ANALYSIS", analysis.Body());
                return;
            }
            if (Deposited)
            {
                panel.Show(ModalKey, "SPECIMEN ANALYZER", "SPECIMENS RECEIVED: " + requiredSamples + "/" + requiredSamples, "<color=#3FE0FF>ANALYSIS READY</color>\nAwaiting analysis start.");
                return;
            }
            if (!DepositObjectiveOpen || Held < requiredSamples)
            {
                RejectedCount++;
                string why = Held < requiredSamples
                    ? "Insufficient specimens: " + Held + " / " + requiredSamples + " held."
                    : "Complete your current objective first.";
                GameplayEvents.ShowMessage("Analyzer: " + why);
                return;
            }
            Deposit();
        }

        /// <summary>Single deposit path (also used by tests). Returns false if not allowed or already done.</summary>
        public bool Deposit()
        {
            if (Deposited || !DepositObjectiveOpen || Held < requiredSamples || inventory == null) { RejectedCount++; return false; }
            inventory.Consume(ItemCategory.ResearchSample, requiredSamples);
            DepositCount++;
            missions.ReportFlag(DepositFlag);
            GameplayEvents.Notify("Specimens received: " + requiredSamples + "/" + requiredSamples, 3f);
            if (panel != null)
                panel.Show(ModalKey, "SPECIMEN ANALYZER", "SPECIMENS RECEIVED: " + requiredSamples + "/" + requiredSamples,
                    "<color=#3FE0FF>ANALYSIS READY</color>\nAll specimens are sealed in the analyzer.\nThe sample analysis can now begin.");
            return true;
        }
    }
}
