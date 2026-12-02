using UnityEngine;

namespace OceanSecrets.Gameplay
{
    /// <summary>
    /// Suit panel inside the airlock chamber. Only changes APPEARANCE (Scientist / Diver); movement mode is separate.
    /// The player must be INSIDE the chamber. Equipping needs a dry, sealed chamber; removing needs a dry chamber.
    /// </summary>
    public class AirlockSuitStation : Interactable
    {
        public AirlockController airlock;

        public override bool IsAccessible(PlayerController player) =>
            airlock != null && airlock.Contains(player.transform.position + Vector3.up);

        public override string GetPrompt(PlayerController player) =>
            player.Mode == PlayerMode.Lab ? "Press E - put on diving suit" : "Press E - remove diving suit";

        protected override void OnInteract(PlayerController player)
        {
            var target = player.Mode == PlayerMode.Lab ? PlayerMode.Diver : PlayerMode.Lab;
            if (airlock == null || !airlock.Operational) { GameplayEvents.ShowMessage("Airlock offline - suit panel unavailable."); return; }
            bool dry = airlock.State == AirlockState.DryReady || airlock.State == AirlockState.InnerDoorOpen;
            if (!dry) { GameplayEvents.ShowMessage("Drain the chamber before changing suits."); return; }
            if (target == PlayerMode.Diver && airlock.State != AirlockState.DryReady) { GameplayEvents.ShowMessage("Close the inner door before putting on the suit."); return; }
            if (player.TrySetAppearance(target, out string reason))
                GameplayEvents.ShowMessage(target == PlayerMode.Diver ? "Diving suit on (walk mode)." : "Suit removed - Scientist.");
            else
                GameplayEvents.ShowMessage(reason);
        }
    }
}
