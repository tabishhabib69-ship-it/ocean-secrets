using System;
using System.Collections.Generic;
using UnityEngine;

namespace OceanSecrets.Gameplay
{
    [Serializable]
    public class InventorySaveState
    {
        public List<string> itemIds = new List<string>();
        public List<int> categories = new List<int>();
    }

    /// <summary>
    /// Lightweight inventory keyed by stable item ids. An id can be added only once per game (collected ids are never forgotten,
    /// even if an item is later consumed), so nothing can be collected twice and the set maps 1:1 onto save data.
    /// </summary>
    [DefaultExecutionOrder(-60)]
    public class InventoryManager : MonoBehaviour
    {
        readonly Dictionary<string, ItemCategory> collected = new Dictionary<string, ItemCategory>();
        readonly HashSet<string> consumed = new HashSet<string>();
        readonly int[] countByCategory = new int[Enum.GetValues(typeof(ItemCategory)).Length];

        public int DuplicateAddsBlocked { get; private set; }
        public int TotalCollected => collected.Count;

        public bool HasCollected(string itemId) => !string.IsNullOrEmpty(itemId) && collected.ContainsKey(itemId);
        /// <summary>Collected and not consumed.</summary>
        public bool Holds(string itemId) => HasCollected(itemId) && !consumed.Contains(itemId);
        public int CountOf(ItemCategory c) => countByCategory[(int)c];
        public bool HasFlashlight => Holds(ItemIds.Flashlight);

        /// <summary>Adds a unique item. Returns false (and changes nothing) if the id is empty or was already collected.</summary>
        public bool TryAdd(string itemId, ItemCategory category)
        {
            if (string.IsNullOrEmpty(itemId)) return false;
            if (collected.ContainsKey(itemId)) { DuplicateAddsBlocked++; return false; }
            collected.Add(itemId, category);
            countByCategory[(int)category]++;
            GameplayEvents.RaiseItemCollected(itemId, category);
            GameplayEvents.RaiseInventoryChanged();
            return true;
        }

        /// <summary>Marks held items as used (e.g. repair parts installed). Ids stay "collected" forever.</summary>
        public int Consume(ItemCategory c, int amount)
        {
            int done = 0;
            foreach (var kv in collected)
            {
                if (done >= amount) break;
                if (kv.Value != c || consumed.Contains(kv.Key)) continue;
                consumed.Add(kv.Key); done++;
            }
            if (done > 0) { countByCategory[(int)c] -= done; GameplayEvents.RaiseInventoryChanged(); }
            return done;
        }

        public IEnumerable<string> CollectedIds => collected.Keys;

        public InventorySaveState Capture()
        {
            var s = new InventorySaveState();
            var ids = new List<string>(collected.Keys); ids.Sort(StringComparer.Ordinal);
            foreach (var id in ids) { s.itemIds.Add(id); s.categories.Add(consumed.Contains(id) ? -1 - (int)collected[id] : (int)collected[id]); }
            return s;
        }

        public void Restore(InventorySaveState s)
        {
            collected.Clear(); consumed.Clear(); Array.Clear(countByCategory, 0, countByCategory.Length);
            if (s == null) { GameplayEvents.RaiseInventoryChanged(); return; }
            for (int i = 0; i < s.itemIds.Count && i < s.categories.Count; i++)
            {
                int c = s.categories[i]; bool used = c < 0; var cat = (ItemCategory)(used ? -1 - c : c);
                collected[s.itemIds[i]] = cat;
                if (used) consumed.Add(s.itemIds[i]); else countByCategory[(int)cat]++;
            }
            GameplayEvents.RaiseInventoryChanged();
        }
    }

    /// <summary>Well-known item ids that are not scene collectibles.</summary>
    public static class ItemIds
    {
        public const string Flashlight = "tool.flashlight";
    }
}
