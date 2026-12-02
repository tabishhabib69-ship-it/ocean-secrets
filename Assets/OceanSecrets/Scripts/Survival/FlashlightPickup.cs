using System;
using TMPro;
using UnityEngine;

namespace OceanSecrets.Gameplay
{
    /// <summary>E pickup for the emergency flashlight (inventory id tool.flashlight, once). Hidden after pickup.</summary>
    public class FlashlightPickup : Interactable
    {
        public InventoryManager inventory;
        public FlashlightController flashlight;

        public override bool CanInteract(PlayerController player) => inventory != null && !inventory.HasCollected(ItemIds.Flashlight);
        public override string GetPrompt(PlayerController player) => "Press E - take emergency flashlight";

        protected override void OnInteract(PlayerController player)
        {
            if (!inventory.TryAdd(ItemIds.Flashlight, ItemCategory.Tool)) return;
            GameplayEvents.Notify("Flashlight acquired - press F", 3f);
            gameObject.SetActive(false);
            if (flashlight != null) flashlight.SetOn(true);
        }

        /// <summary>Save restore: hide the pickup when already owned.</summary>
        public void SyncFrom(InventoryManager inv) { if (inv != null && inv.HasCollected(ItemIds.Flashlight)) gameObject.SetActive(false); }
    }

}
