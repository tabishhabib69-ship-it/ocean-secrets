using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace OceanSecrets.Gameplay
{
    /// <summary>
    /// Stage C1 station blackout. Trigger() runs once: brief flicker of the station lights -> lights off -> emergency mode, where
    /// a few EXISTING lights are re-used as dim red emergency lights (no new lights) and emergency fixture meshes switch to a red
    /// emissive material (one-time swap, no per-frame material work). Airlock lights stay on backup power; doors, collision and
    /// oxygen are untouched. Optional procedural alarm (no audio assets exist in the project). Restore() reverts everything.
    /// </summary>
    public class PowerFailureController : MonoBehaviour
    {
        [Tooltip("Station lights that lose main power.")]
        public Light[] stationLights;
        [Tooltip("Subset of stationLights re-used as red emergency lights.")]
        public Light[] emergencyLights;
        public Renderer[] emergencyFixtures;
        public Material emergencyMaterial;
        public Color emergencyColor = new Color(1f, 0.12f, 0.08f);
        public float emergencyIntensity = 0.9f;
        public float emergencyRange = 9f;
        public float flickerSeconds = 1.6f;
        public bool playAlarm = true;

        public bool Triggered { get; private set; }
        public int TriggerCount { get; private set; }
        public bool EmergencyActive { get; private set; }
        public bool Restored { get; private set; }
        public int RestoreCount { get; private set; }

        struct LightState { public Light l; public bool enabled; public Color color; public float intensity, range; }
        readonly List<LightState> saved = new List<LightState>();
        Material[] savedMats;
        AudioSource alarm;

        public bool Trigger()
        {
            if (Triggered) return false;
            Triggered = true; TriggerCount++;
            saved.Clear();
            foreach (var l in stationLights) if (l != null) saved.Add(new LightState { l = l, enabled = l.enabled, color = l.color, intensity = l.intensity, range = l.range });
            StartCoroutine(Sequence());
            return true;
        }

        IEnumerator Sequence()
        {
            var gm = GameManager.Instance;
            if (gm != null) gm.SetPowerState(PowerState.Flickering);
            GameplayEvents.Notify("WARNING: main power fluctuation", 2f);
            if (playAlarm) PlayAlarm();
            float t = 0f; bool on = true;
            while (t < flickerSeconds)          // ~10 toggles total, not per frame
            {
                on = !on;
                foreach (var s in saved) s.l.enabled = on && s.enabled;
                float wait = Random.Range(0.06f, 0.22f); t += wait;
                yield return new WaitForSeconds(wait);
            }
            foreach (var s in saved) s.l.enabled = false;
            if (gm != null) gm.SetPowerState(PowerState.Blackout);
            yield return new WaitForSeconds(0.6f);
            foreach (var l in emergencyLights)
            {
                if (l == null) continue;
                l.color = emergencyColor; l.intensity = emergencyIntensity; l.range = emergencyRange; l.shadows = LightShadows.None; l.enabled = true;
            }
            if (emergencyMaterial != null && emergencyFixtures != null)
            {
                savedMats = new Material[emergencyFixtures.Length];
                for (int i = 0; i < emergencyFixtures.Length; i++) if (emergencyFixtures[i] != null) { savedMats[i] = emergencyFixtures[i].sharedMaterial; emergencyFixtures[i].sharedMaterial = emergencyMaterial; }
            }
            EmergencyActive = true;
            if (gm != null) gm.SetPowerState(PowerState.Emergency);
            GameplayEvents.Notify("POWER FAILURE - emergency power active", 4f);
            StartCoroutine(Pulse());
        }

        /// <summary>Slow emergency pulse at 10 Hz on 2-3 existing lights (cheap; no material updates).</summary>
        IEnumerator Pulse()
        {
            var wait = new WaitForSeconds(0.1f);
            while (EmergencyActive)
            {
                float k = 0.75f + 0.25f * Mathf.Sin(Time.time * 2.4f);
                foreach (var l in emergencyLights) if (l != null) l.intensity = emergencyIntensity * k;
                yield return wait;
            }
        }

        void PlayAlarm()
        {
            if (alarm == null)
            {
                alarm = gameObject.AddComponent<AudioSource>();
                alarm.playOnAwake = false; alarm.spatialBlend = 0f; alarm.volume = 0.35f;
                const int rate = 22050; var data = new float[rate];
                for (int i = 0; i < data.Length; i++) { float f = i < rate / 2 ? 880f : 660f; data[i] = 0.4f * Mathf.Sign(Mathf.Sin(2f * Mathf.PI * f * i / rate)) * (1f - (i % (rate / 2)) / (float)(rate / 2) * 0.3f); }
                var clip = AudioClip.Create("ProceduralAlarm", data.Length, 1, rate, false); clip.SetData(data, 0);
                alarm.clip = clip;
            }
            alarm.loop = false;
            StartCoroutine(AlarmBursts());
        }

        IEnumerator AlarmBursts() { for (int i = 0; i < 3; i++) { alarm.Play(); yield return new WaitForSeconds(1.1f); } }

        /// <summary>Stage D: restores main power (lights, colours, fixture materials).</summary>
        public void Restore()
        {
            if (!Triggered || Restored) return;   // exactly once
            Restored = true; RestoreCount++;
            EmergencyActive = false; StopAllCoroutines();
            if (alarm != null) alarm.Stop();
            foreach (var s in saved) { s.l.enabled = s.enabled; s.l.color = s.color; s.l.intensity = s.intensity; s.l.range = s.range; }
            if (savedMats != null) for (int i = 0; i < emergencyFixtures.Length; i++) if (emergencyFixtures[i] != null && savedMats[i] != null) emergencyFixtures[i].sharedMaterial = savedMats[i];
            var gm = GameManager.Instance; if (gm != null) gm.SetPowerState(PowerState.Restored);
        }
    }
}
