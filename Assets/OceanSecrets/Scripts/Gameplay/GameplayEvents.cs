using System;
using UnityEngine;

namespace OceanSecrets.Gameplay
{
    public enum GameState { Boot, Menu, Intro, Playing, Paused, Ending }
    public enum PowerState { Normal, Flickering, Blackout, Emergency, Restored }
    public enum ItemCategory { ResearchSample, RepairPart, Tool, OxygenTank, Misc }

    /// <summary>
    /// Static event hub. Everything is reset at SubsystemRegistration so no listener survives a Play session
    /// (safe whether or not domain reload is enabled). Listeners must subscribe in OnEnable and unsubscribe in OnDisable.
    /// </summary>
    public static class GameplayEvents
    {
        // ------------------------------------------------------------------ HUD message (original API, unchanged)
        public static event Action<string> Message;
        public static void ShowMessage(string text) => Message?.Invoke(text);
        public static int MessageSubscriberCount => Message == null ? 0 : Message.GetInvocationList().Length;

        // ------------------------------------------------------------------ Stage A events
        /// <summary>(old, new)</summary>
        public static event Action<GameState, GameState> GameStateChanged;
        /// <summary>(stageIndex, stageId) - fired once per stage activation.</summary>
        public static event Action<int, string> MissionStageChanged;
        /// <summary>(objectiveId) - progress or completion changed.</summary>
        public static event Action<string> ObjectiveChanged;
        /// <summary>(objectiveId) - fired exactly once per objective.</summary>
        public static event Action<string> ObjectiveCompleted;
        /// <summary>(itemId, category) - fired exactly once per unique item.</summary>
        public static event Action<string, ItemCategory> ItemCollected;
        public static event Action InventoryChanged;
        public static event Action<PowerState, PowerState> PowerStateChanged;
        public static event Action<PlayerMode, MovementMode> PlayerModeChanged;
        public static event Action MapToggleRequested;
        public static event Action FlashlightToggleRequested;
        /// <summary>(text, seconds) - queued notification (top-right toast).</summary>
        public static event Action<string, float> Notification;
        /// <summary>(key, open) - a modal UI was opened or closed (Esc can close modals from GameManager).</summary>
        public static event Action<string, bool> ModalChanged;

        public static void RaiseGameStateChanged(GameState a, GameState b) => GameStateChanged?.Invoke(a, b);
        public static void RaiseMissionStageChanged(int index, string id) => MissionStageChanged?.Invoke(index, id);
        public static void RaiseObjectiveChanged(string id) => ObjectiveChanged?.Invoke(id);
        public static void RaiseObjectiveCompleted(string id) => ObjectiveCompleted?.Invoke(id);
        public static void RaiseItemCollected(string id, ItemCategory c) => ItemCollected?.Invoke(id, c);
        public static void RaiseInventoryChanged() => InventoryChanged?.Invoke();
        public static void RaisePowerStateChanged(PowerState a, PowerState b) => PowerStateChanged?.Invoke(a, b);
        public static void RaisePlayerModeChanged(PlayerMode m, MovementMode mv) => PlayerModeChanged?.Invoke(m, mv);
        public static void RaiseMapToggleRequested() => MapToggleRequested?.Invoke();
        public static void RaiseFlashlightToggleRequested() => FlashlightToggleRequested?.Invoke();
        public static void Notify(string text, float seconds = 3f) => Notification?.Invoke(text, seconds);
        public static void RaiseModalChanged(string key, bool open) => ModalChanged?.Invoke(key, open);

        static int Count(Delegate d) => d == null ? 0 : d.GetInvocationList().Length;

        /// <summary>Total listeners on all Stage A events (used by lifecycle tests to detect leaks).</summary>
        public static int StageASubscriberCount =>
            Count(GameStateChanged) + Count(MissionStageChanged) + Count(ObjectiveChanged) + Count(ObjectiveCompleted) +
            Count(ItemCollected) + Count(InventoryChanged) + Count(PowerStateChanged) + Count(PlayerModeChanged) +
            Count(MapToggleRequested) + Count(FlashlightToggleRequested) + Count(Notification) + Count(ModalChanged);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            Message = null;
            GameStateChanged = null; MissionStageChanged = null; ObjectiveChanged = null; ObjectiveCompleted = null;
            ItemCollected = null; InventoryChanged = null; PowerStateChanged = null; PlayerModeChanged = null;
            MapToggleRequested = null; FlashlightToggleRequested = null; Notification = null; ModalChanged = null;
        }
    }
}
