using System;
using System.Collections;
using System.Text;
using UnityEngine;

namespace OceanSecrets.Gameplay
{
    [Serializable]
    public class GeneratorSaveState { public bool repaired; }

    /// <summary>
    /// Stage D2 generator repair (E at the generator). Lists the 3 components with collected status; START REPAIR only when all are
    /// held and the repair objective is open. Short progress, then: consume parts once, swap broken -> repaired visuals, restore power
    /// once (PowerFailureController.Restore), raise generator.repaired. Interacting afterwards only shows the ONLINE status.
    /// </summary>
    public class GeneratorRepair : Interactable
    {
        public const string ModalKey = "generator.repair";
        public const string RepairFlag = "generator.repaired";
        public const string ObjectiveId = "repair.generator";
        public MissionManager missions;
        public InventoryManager inventory;
        public ResearchPanelUI panel;
        public PowerFailureController power;
        public GameObject brokenVisual;
        public GameObject repairedVisual;
        public string[] partIds = { "part.industrial", "part.shipwreck", "part.cave" };
        public string[] partNames = { "Power Regulator", "Circuit Module", "Generator Coupling" };
        public float repairSeconds = 4f;

        public bool Repaired { get; private set; }
        public bool Repairing { get; private set; }
        public int RepairCount { get; private set; }
        public int RefusedCount { get; private set; }

        public override bool CanInteract(PlayerController player) => panel != null && !panel.IsOpen && !Repairing;

        public bool AllPartsHeld
        {
            get { foreach (var id in partIds) if (inventory == null || !inventory.Holds(id)) return false; return true; }
        }

        bool ObjectiveOpen { get { var o = missions != null ? missions.CurrentObjective : null; return o != null && o.id == ObjectiveId && missions.IsOpen(o); } }

        public override string GetPrompt(PlayerController player)
        {
            if (Repaired) return "Press E - generator status";
            return AllPartsHeld && ObjectiveOpen ? "Press E - repair generator" : "Press E - inspect generator";
        }

        string Components()
        {
            var sb = new StringBuilder();
            for (int i = 0; i < partIds.Length; i++)
            {
                bool have = inventory != null && (inventory.Holds(partIds[i]) || (Repaired && inventory.HasCollected(partIds[i])));
                sb.Append(have ? "<color=#6BE39A>✓</color>  " : "<color=#FF4D5E>✗</color>  ").Append(partNames[i]).Append(have ? "" : "  <color=#8FB3CC>(missing)</color>").Append('\n');
            }
            return sb.ToString();
        }

        protected override void OnInteract(PlayerController player)
        {
            if (Repaired)
            {
                panel.Show(ModalKey, "STATION POWER", "MAIN GENERATOR", "Status: <color=#6BE39A>ONLINE</color>\n\n" + Components());
                return;
            }
            string body = "Status: <color=#FF4D5E>OFFLINE</color>\n\nRequired components:\n" + Components();
            if (AllPartsHeld && ObjectiveOpen)
                panel.ShowWithAction(ModalKey, "STATION POWER", "GENERATOR REPAIR", body + "\nAll components available.", "START REPAIR  <color=#8FB3CC>[Enter]</color>", () => StartRepair());
            else
            {
                RefusedCount++;
                string why = !AllPartsHeld ? "Repair unavailable: components missing." : "Return to the station and remove your suit first.";
                panel.Show(ModalKey, "STATION POWER", "GENERATOR REPAIR", body + "\n<color=#FFB547>" + why + "</color>");
            }
        }

        /// <summary>Start Repair action (also callable by tests). Refuses when already repaired / repairing / parts missing.</summary>
        public bool StartRepair()
        {
            if (Repaired || Repairing || !AllPartsHeld || !ObjectiveOpen) { RefusedCount++; return false; }
            StartCoroutine(RepairRoutine());
            return true;
        }

        IEnumerator RepairRoutine()
        {
            Repairing = true;
            float t = 0f; int last = -1;
            while (t < repairSeconds)
            {
                t += Time.deltaTime;
                int pct = Mathf.Clamp(Mathf.FloorToInt(t / repairSeconds * 100f), 0, 100);
                if (pct != last)
                {
                    last = pct;
                    int filled = pct / 5; var sb = new StringBuilder("Installing components...\n\n<color=#3FE0FF>");
                    for (int i = 0; i < 20; i++) { if (i == filled) sb.Append("</color><color=#2A4A66>"); sb.Append('■'); }
                    sb.Append("</color>  ").Append(pct).Append(" %");
                    panel.SetBody(sb.ToString());
                }
                yield return null;
            }
            // success (exactly once)
            Repairing = false; Repaired = true; RepairCount++;
            if (inventory != null) inventory.Consume(ItemCategory.RepairPart, partIds.Length);
            if (brokenVisual != null) brokenVisual.SetActive(false);
            if (repairedVisual != null) repairedVisual.SetActive(true);
            if (power != null) power.Restore();
            panel.SetBody("Status: <color=#6BE39A>ONLINE</color>\n\nGenerator repaired. Main power restored.\n\n" + Components());
            GameplayEvents.Notify("POWER RESTORED — RESEARCH SYSTEMS ONLINE", 4f);
            if (missions != null) missions.ReportFlag(RepairFlag);
        }

        public GeneratorSaveState Capture() => new GeneratorSaveState { repaired = Repaired };
        public void Restore(GeneratorSaveState s)
        {
            if (s == null || !s.repaired) return;
            Repaired = true;
            if (brokenVisual != null) brokenVisual.SetActive(false);
            if (repairedVisual != null) repairedVisual.SetActive(true);
        }
    }
}
