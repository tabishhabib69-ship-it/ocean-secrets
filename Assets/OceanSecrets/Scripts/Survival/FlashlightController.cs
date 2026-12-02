using System;
using TMPro;
using UnityEngine;

namespace OceanSecrets.Gameplay
{
    [Serializable]
    public class FlashlightSaveState { public bool on; }

    /// <summary>
    /// One spot light aimed where the player looks (child of the gameplay camera), no shadows, ForcePixel so the Forward per-object
    /// light limit never drops it. F toggles via GameplayEvents (GameManager only raises it during normal gameplay, never in modals).
    /// </summary>
    public class FlashlightController : MonoBehaviour
    {
        public InventoryManager inventory;
        public Light spot;
        public TMP_Text hudText;
        public bool IsOn { get; private set; }
        public int ToggleCount { get; private set; }
        public int RefusedCount { get; private set; }
        public event Action<bool> Changed;

        void Awake() { if (spot != null) spot.enabled = false; }
        void OnEnable() { GameplayEvents.FlashlightToggleRequested += Toggle; GameplayEvents.InventoryChanged += UpdateHud; UpdateHud(); }
        void OnDisable() { GameplayEvents.FlashlightToggleRequested -= Toggle; GameplayEvents.InventoryChanged -= UpdateHud; }

        void UpdateHud() { if (hudText != null) hudText.text = !Owned ? "LIGHT  --" : (IsOn ? "LIGHT  <color=#FFE04A>ON</color>  [F]" : "LIGHT  OFF  [F]"); }

        public bool Owned => inventory != null && inventory.HasFlashlight;

        public void Toggle()
        {
            if (!Owned) { RefusedCount++; GameplayEvents.ShowMessage("You have no flashlight."); return; }
            SetOn(!IsOn);
        }

        public void SetOn(bool on)
        {
            if (on && !Owned) return;
            IsOn = on; ToggleCount++;
            if (spot != null) spot.enabled = on;
            Changed?.Invoke(on);
            UpdateHud();
        }

        public FlashlightSaveState Capture() => new FlashlightSaveState { on = IsOn };
        public void Restore(FlashlightSaveState s) { SetOn(s != null && s.on && Owned); }
    }
}
