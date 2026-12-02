using UnityEngine;

namespace OceanSecrets.Gameplay
{
    /// <summary>Test interaction: toggles a light on a station console and shows a HUD message.</summary>
    public class ConsoleInteractable : Interactable
    {
        public Light indicatorLight;
        public string consoleName = "Main console";
        bool on;

        public override string GetPrompt(PlayerController player) =>
            on ? "Press E - power down " + consoleName : "Press E - power up " + consoleName;

        protected override void OnInteract(PlayerController player)
        {
            on = !on;
            if (indicatorLight != null) indicatorLight.enabled = on;
            GameplayEvents.ShowMessage(consoleName + (on ? " powered up." : " powered down."));
        }
    }
}
