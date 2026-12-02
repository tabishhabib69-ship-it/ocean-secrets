using UnityEngine;

namespace OceanSecrets.Gameplay
{
    public enum PanelRole { InnerDoor, OuterDoor, FloodDrain }

    /// <summary>Which side of the airlock the player must be on to use this panel.</summary>
    public enum PanelSide { Chamber, Hub, Ocean }

    /// <summary>Wall panel that talks to the AirlockController. The controller decides whether the request is allowed; the side decides who may touch the panel.</summary>
    public class AirlockPanel : Interactable
    {
        public AirlockController airlock;
        public PanelRole role;
        public PanelSide side = PanelSide.Chamber;

        public override bool IsAccessible(PlayerController player)
        {
            if (airlock == null) return false;
            Vector3 p = player.transform.position + Vector3.up;
            switch (side)
            {
                case PanelSide.Hub: return airlock.IsHubSide(p);
                case PanelSide.Ocean: return airlock.IsOceanSide(p);
                default: return airlock.Contains(p);
            }
        }

        public override string GetPrompt(PlayerController player)
        {
            if (airlock == null || !airlock.Operational) return "Airlock offline";
            var s = airlock.State;
            switch (role)
            {
                case PanelRole.InnerDoor:
                    return s == AirlockState.DryReady ? "Press E - open inner door" : s == AirlockState.InnerDoorOpen ? "Press E - close inner door" : "Inner door locked";
                case PanelRole.OuterDoor:
                    return s == AirlockState.WetReady ? "Press E - open outer gate" : s == AirlockState.OuterDoorOpen ? "Press E - close outer gate" : "Outer gate locked";
                default:
                    return s == AirlockState.DryReady ? "Press E - flood chamber" : s == AirlockState.WetReady ? "Press E - drain chamber" : "Chamber: " + s;
            }
        }

        protected override void OnInteract(PlayerController player)
        {
            if (airlock == null) { GameplayEvents.ShowMessage("Panel is not connected to an airlock."); return; }
            string msg;
            switch (role)
            {
                case PanelRole.InnerDoor: airlock.RequestInner(out msg); break;
                case PanelRole.OuterDoor: airlock.RequestOuter(out msg); break;
                default: airlock.RequestFloodOrDrain(out msg); break;
            }
            if (!string.IsNullOrEmpty(msg)) GameplayEvents.ShowMessage(msg);
        }
    }
}
