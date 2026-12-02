using UnityEngine;

namespace OceanSecrets.Gameplay
{
    /// <summary>
    /// Stage C1 power diagnostics (PowerActivationConsole). After the blackout it shows the generator report; closing the report
    /// while the "investigate" objective is open raises diagnosis.complete (once) -> mission "Prepare for Generator Repair".
    /// </summary>
    public class DiagnosticTerminal : Interactable
    {
        public const string ModalKey = "power.diagnostics";
        public const string DiagnosisFlag = "diagnosis.complete";
        public const string ObjectiveId = "pf.diagnose";
        public MissionManager missions;
        public ResearchPanelUI panel;
        public ResearchAnalysis analysis;
        public int missingComponents = 3;

        public override bool CanInteract(PlayerController player) => panel != null && !panel.IsOpen;
        public override string GetPrompt(PlayerController player) => "Press E - power diagnostics";

        bool ObjectiveOpen { get { var o = missions != null ? missions.CurrentObjective : null; return o != null && o.id == ObjectiveId && missions.IsOpen(o); } }

        protected override void OnInteract(PlayerController player)
        {
            var gm = GameManager.Instance;
            bool failure = gm != null && gm.Power != PowerState.Normal && gm.Power != PowerState.Restored;
            if (!failure)
            {
                panel.Show(ModalKey, "STATION POWER", "POWER DIAGNOSTICS", "Main generator: <color=#6BE39A>ONLINE</color>\nAll systems nominal.");
                return;
            }
            int pct = analysis != null ? Mathf.RoundToInt(analysis.Progress * 100f) : 65;
            string body =
                "Main generator: <color=#FF4D5E>OFFLINE</color>\n" +
                "Research analysis: <color=#FFB547>PAUSED AT " + pct + "%</color>\n" +
                "Emergency power: <color=#6BE39A>ACTIVE</color>\n\n" +
                "<color=#3FE0FF>Generator repair required.</color>\n" +
                "Missing components: <color=#FF9A3C>" + missingComponents + "</color>";
            if (!ObjectiveOpen && missions != null && !missions.HasFlag(DiagnosisFlag))
                body += "\n\n<size=85%><color=#8FB3CC>Find the emergency flashlight before working in the dark.</color></size>";
            panel.Show(ModalKey, "STATION POWER", "POWER DIAGNOSTICS", body, OnClosed);
        }

        void OnClosed()
        {
            if (ObjectiveOpen) missions.ReportFlag(DiagnosisFlag);   // idempotent; only when it is the open objective
        }
    }
}
