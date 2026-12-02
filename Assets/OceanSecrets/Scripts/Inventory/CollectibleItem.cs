using UnityEngine;

namespace OceanSecrets.Gameplay
{
    /// <summary>
    /// Identity + collection logic for a world item (sample, repair part...). Not an Interactable by itself:
    /// Stage B adds the E-pickup interaction that calls <see cref="Collect"/>. Keeping it separate means existing
    /// interaction tests and prompts are unaffected until pickups are switched on.
    /// </summary>
    public class CollectibleItem : MonoBehaviour
    {
        [Tooltip("Stable unique id, e.g. 'sample.reef'. Never rename after release (save data).")]
        public string itemId;
        public ItemCategory category = ItemCategory.ResearchSample;
        public string displayName = "Item";
        [Tooltip("Navigation location id that marks this item (NavigationRegistry).")]
        public string navigationId;

        public bool IsCollected { get; private set; }

        /// <summary>Adds the item to the inventory once and hides it. Returns false if already collected.</summary>
        public bool Collect(InventoryManager inventory)
        {
            if (IsCollected || inventory == null) return false;
            if (!inventory.TryAdd(itemId, category)) { SyncFrom(inventory); return false; }
            IsCollected = true;
            gameObject.SetActive(false);
            GameplayEvents.Notify("Collected: " + displayName, 2.5f);
            return true;
        }

        /// <summary>Applies saved state (hides the object if its id is already in the inventory).</summary>
        public void SyncFrom(InventoryManager inventory)
        {
            if (inventory == null || !inventory.HasCollected(itemId)) return;
            IsCollected = true;
            gameObject.SetActive(false);
        }
    }
}
