using UnityEngine;

namespace OceanSecrets.Gameplay
{
    /// <summary>
    /// E-pickup for a CollectibleItem using the standard Interactable eligibility (range + line of sight).
    /// Only collectable while the mission currently asks for this category (no early pickups), and only once.
    /// Collection deactivates the object (keeps it for save restoration) which also unregisters this interactable.
    /// </summary>
    [RequireComponent(typeof(CollectibleItem))]
    public class CollectiblePickup : Interactable
    {
        public InventoryManager inventory;
        public MissionManager missions;
        [Tooltip("Validated diver approach position (written by the Stage B1 reachability tool).")]
        public Vector3 approachPosition;
        public bool approachValidated;

        CollectibleItem item;
        public CollectibleItem Item => item != null ? item : (item = GetComponent<CollectibleItem>());

        public override bool CanInteract(PlayerController player)
        {
            var it = Item;
            if (it == null || it.IsCollected || inventory == null || inventory.HasCollected(it.itemId)) return false;
            return missions == null || missions.IsCategoryRequested(it.category);
        }

        public override string GetPrompt(PlayerController player) => "Press E - collect " + (Item != null ? Item.displayName : "item");

        protected override void OnInteract(PlayerController player)
        {
            var it = Item;
            if (it == null) return;
            it.Collect(inventory);
        }
    }
}
