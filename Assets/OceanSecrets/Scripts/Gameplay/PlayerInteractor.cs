using System;
using UnityEngine;

namespace OceanSecrets.Gameplay
{
    /// <summary>Finds the nearest ELIGIBLE Interactable (range + access side + line of sight), publishes a prompt, and triggers it on E.</summary>
    [RequireComponent(typeof(PlayerController))]
    public class PlayerInteractor : MonoBehaviour
    {
        public float heightOffset = 1.0f;
        public Interactable Current { get; private set; }
        public string CurrentPrompt { get; private set; }
        public event Action<string> PromptChanged;   // null/empty = hide

        PlayerController player;

        void Awake() { player = GetComponent<PlayerController>(); }

        void OnDisable() { Current = null; CurrentPrompt = null; }

        void Update()
        {
            Vector3 origin = transform.position + Vector3.up * heightOffset;
            Interactable best = null;
            float bestDist = float.MaxValue;
            foreach (var i in Interactable.Active)
            {
                if (i == null || !i.IsEligible(player, origin)) continue;     // same rule for prompt and interaction
                float d = Vector3.Distance(origin, i.Point);
                if (d < bestDist) { best = i; bestDist = d; }
            }
            Current = best;
            string text = best != null ? best.GetPrompt(player) : null;
            if (text != CurrentPrompt) { CurrentPrompt = text; PromptChanged?.Invoke(text); }

            if (best != null && player.Input.InteractPressed) best.Interact(player);
        }
    }
}
