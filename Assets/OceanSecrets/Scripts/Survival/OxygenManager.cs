using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace OceanSecrets.Gameplay
{
    [Serializable]
    public class OxygenSaveState
    {
        public float seconds;
        public List<string> tankIds = new List<string>();
        public List<int> tankUsesLeft = new List<int>();
    }

    /// <summary>
    /// Diver oxygen (Stage B2). Drains only while the player wears the suit in water (flooded airlock / open ocean) and gameplay is
    /// running (pause, terminals and the map stop it). Warnings at 30 % / 15 % / 0 % fire once per crossing.
    /// At 0: locked modal "oxygen.depleted" with a Retry button; Retry respawns at the station checkpoint with full oxygen,
    /// keeps inventory and mission progress, and resets the airlock to a safe dry state.
    /// </summary>
    [DefaultExecutionOrder(-40)]
    public class OxygenManager : MonoBehaviour
    {
        public const string DepletedModal = "oxygen.depleted";
        public PlayerController player;
        public AirlockController airlock;
        [Tooltip("Full tank in seconds (12 minutes).")]
        public float capacitySeconds = 720f;
        [Tooltip("Drain multiplier (1 = one second of oxygen per second).")]
        public float drainRate = 1f;
        [Range(0, 1)] public float lowThreshold = 0.30f;
        [Range(0, 1)] public float criticalThreshold = 0.15f;

        [Header("Depletion UI")]
        public GameObject depletedRoot;
        public Button retryButton;

        public float Seconds { get; private set; }
        public float Normalized => capacitySeconds > 0f ? Seconds / capacitySeconds : 0f;
        public bool IsDraining { get; private set; }
        public bool Depleted { get; private set; }
        public int LowWarnings { get; private set; }
        public int CriticalWarnings { get; private set; }
        public int DepletionCount { get; private set; }
        public int RecoveryCount { get; private set; }
        public event Action<float> Changed;   // normalized

        bool lowArmed = true, criticalArmed = true;
        readonly Dictionary<string, int> tankUses = new Dictionary<string, int>();

        void Awake()
        {
            Seconds = capacitySeconds;
            if (retryButton != null) retryButton.onClick.AddListener(Retry);
            if (depletedRoot != null) depletedRoot.SetActive(false);
        }

        void OnDestroy() { if (retryButton != null) retryButton.onClick.RemoveListener(Retry); }

        bool InWaterWithSuit => player != null && player.Mode == PlayerMode.Diver &&
                                (player.Environment == PlayerEnvironment.OpenOcean || player.Environment == PlayerEnvironment.FloodedAirlock);

        void Update()
        {
            var gm = GameManager.Instance;
            bool running = gm == null || gm.GameplayInputAllowed;
            IsDraining = !Depleted && running && InWaterWithSuit;
            if (!IsDraining) return;
            Set(Seconds - Time.deltaTime * drainRate);
        }

        void Set(float s)
        {
            float before = Seconds;
            Seconds = Mathf.Clamp(s, 0f, capacitySeconds);
            if (!Mathf.Approximately(before, Seconds)) Changed?.Invoke(Normalized);
            float n = Normalized;
            // re-arm warnings once comfortably above the threshold (no spam when hovering around it)
            if (n > lowThreshold + 0.05f) lowArmed = true;
            if (n > criticalThreshold + 0.05f) criticalArmed = true;
            if (lowArmed && n <= lowThreshold && n > criticalThreshold) { lowArmed = false; LowWarnings++; GameplayEvents.Notify("Oxygen low: 30 %", 3f); }
            if (criticalArmed && n <= criticalThreshold && Seconds > 0f) { criticalArmed = false; lowArmed = false; CriticalWarnings++; GameplayEvents.Notify("OXYGEN CRITICAL: 15 %", 4f); }
            if (Seconds <= 0f && !Depleted) Deplete();
        }

        // ------------------------------------------------------------------ refills
        /// <summary>Adds oxygen (clamped). Returns the seconds actually added.</summary>
        public float Refill(float seconds)
        {
            if (Depleted || seconds <= 0f) return 0f;
            float before = Seconds;
            Set(Seconds + seconds);
            return Seconds - before;
        }

        public bool IsFull => Seconds >= capacitySeconds - 0.01f;
        public int UsesLeft(string tankId, int initial) => tankUses.TryGetValue(tankId, out var n) ? n : initial;
        public void SetUsesLeft(string tankId, int n) { tankUses[tankId] = Mathf.Max(0, n); }

        /// <summary>Test / balancing helper.</summary>
        public void SetNormalized(float n) { Set(Mathf.Clamp01(n) * capacitySeconds); }

        // ------------------------------------------------------------------ depletion + recovery
        void Deplete()
        {
            Depleted = true; IsDraining = false; DepletionCount++;
            var gm = GameManager.Instance;
            if (gm != null) gm.OpenLockedModal(DepletedModal);
            if (depletedRoot != null) depletedRoot.SetActive(true);
            if (retryButton != null && UnityEngine.EventSystems.EventSystem.current != null) UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(retryButton.gameObject);
        }

        /// <summary>Retry: respawn at the safe station checkpoint (lab spawn), Scientist, full oxygen, airlock dry; progress kept.</summary>
        public void Retry()
        {
            if (!Depleted) return;
            var gm = GameManager.Instance;
            if (player != null)
            {
                player.ForceWalkingForRespawn();
                player.TrySetAppearance(PlayerMode.Lab, out _);
                if (gm != null) gm.SpawnPlayer();
            }
            if (airlock != null) airlock.ForceResetDry(player != null ? player.transform.position : Vector3.zero);
            Depleted = false;
            Seconds = capacitySeconds; lowArmed = criticalArmed = true;
            Changed?.Invoke(Normalized);
            if (depletedRoot != null) depletedRoot.SetActive(false);
            if (gm != null) gm.CloseModal(DepletedModal);
            RecoveryCount++;
            GameplayEvents.Notify("Recovered at the research station. Progress kept.", 4f);
        }

        // ------------------------------------------------------------------ save state
        public OxygenSaveState Capture()
        {
            var s = new OxygenSaveState { seconds = Seconds };
            var ids = new List<string>(tankUses.Keys); ids.Sort(StringComparer.Ordinal);
            foreach (var id in ids) { s.tankIds.Add(id); s.tankUsesLeft.Add(tankUses[id]); }
            return s;
        }

        public void Restore(OxygenSaveState s)
        {
            if (s == null) return;
            tankUses.Clear();
            for (int i = 0; i < s.tankIds.Count && i < s.tankUsesLeft.Count; i++) tankUses[s.tankIds[i]] = s.tankUsesLeft[i];
            Depleted = false; Seconds = Mathf.Clamp(s.seconds, 0f, capacitySeconds); lowArmed = criticalArmed = true;
            Changed?.Invoke(Normalized);
        }
    }
}
