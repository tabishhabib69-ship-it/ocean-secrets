using UnityEngine;

namespace OceanSecrets.Gameplay
{
    /// <summary>
    /// E-refill using the standard Interactable eligibility (range + line of sight). Portable tanks have limited uses (state kept in
    /// OxygenManager for save/load); the station refill is reusable. Never refills beyond capacity and never spends a use when full.
    /// </summary>
    public class OxygenRefill : Interactable
    {
        public OxygenManager oxygen;
        [Tooltip("Stable id for save data, e.g. 'oxygen.tank1' or 'oxygen.station'.")]
        public string tankId = "oxygen.tank";
        [Tooltip("Seconds of oxygen added per use (0 = fill to capacity).")]
        public float refillSeconds = 300f;
        [Tooltip("Uses per tank; <= 0 = unlimited (station).")]
        public int uses = 1;

        public bool Unlimited => uses <= 0;
        public int UsesLeft => Unlimited ? int.MaxValue : (oxygen != null ? oxygen.UsesLeft(tankId, uses) : 0);

        public override bool CanInteract(PlayerController player) =>
            oxygen != null && !oxygen.Depleted && player != null && player.Mode == PlayerMode.Diver && UsesLeft > 0;

        public override string GetPrompt(PlayerController player) =>
            oxygen != null && oxygen.IsFull ? "Oxygen full" : "Press E - refill oxygen" + (Unlimited ? "" : " (" + UsesLeft + " left)");

        protected override void OnInteract(PlayerController player)
        {
            if (oxygen.IsFull) { GameplayEvents.ShowMessage("Oxygen already full."); return; }
            float added = oxygen.Refill(refillSeconds <= 0f ? oxygen.capacitySeconds : refillSeconds);
            if (added <= 0f) return;
            if (!Unlimited) oxygen.SetUsesLeft(tankId, UsesLeft - 1);
            GameplayEvents.ShowMessage("Oxygen +" + Mathf.RoundToInt(added / oxygen.capacitySeconds * 100f) + " %  (" + Mathf.RoundToInt(oxygen.Normalized * 100f) + " %)");
            if (!Unlimited && UsesLeft <= 0) GameplayEvents.Notify("Oxygen tank empty", 2.5f);
        }
    }
}
