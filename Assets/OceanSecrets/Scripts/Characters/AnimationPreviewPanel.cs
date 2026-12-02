using UnityEngine;

namespace OceanSecrets.Characters
{
    /// <summary>
    /// Test-scene helper: lets you preview every animation state of a character with on-screen buttons.
    /// Not gameplay code - it only drives the Animator for inspection.
    /// </summary>
    public class AnimationPreviewPanel : MonoBehaviour
    {
        public Animator animator;
        public string title = "Character";
        public string[] states;
        public Rect panelRect = new Rect(10, 10, 220, 400);
        [Range(0f, 2f)] public float playbackSpeed = 1f;
        public bool useBlendTreeSliders = true;
        [Range(0f, 1f)] public float speedParam;
        [Range(-1f, 1f)] public float verticalParam;
        public bool autoCycle;
        public float autoCycleSeconds = 4f;

        int index;
        float timer;

        void Start()
        {
            if (animator == null) animator = GetComponentInChildren<Animator>();
            if (autoCycle && states != null && states.Length > 0) Play(0);
        }

        void Play(int i)
        {
            if (animator == null || states == null || i < 0 || i >= states.Length) return;
            index = i;
            animator.CrossFadeInFixedTime(states[i], 0.2f);
        }

        void Update()
        {
            if (animator == null) return;
            animator.speed = playbackSpeed;
            if (useBlendTreeSliders)
            {
                animator.SetFloat("Speed", speedParam);
                if (HasParam("Vertical")) animator.SetFloat("Vertical", verticalParam);
            }
            if (autoCycle && states != null && states.Length > 0)
            {
                timer += Time.deltaTime;
                if (timer > autoCycleSeconds) { timer = 0; Play((index + 1) % states.Length); }
            }
        }

        bool HasParam(string n)
        {
            foreach (var p in animator.parameters) if (p.name == n) return true;
            return false;
        }

        void OnGUI()
        {
            if (animator == null || states == null) return;
            GUILayout.BeginArea(panelRect, title, GUI.skin.window);
            for (int i = 0; i < states.Length; i++)
                if (GUILayout.Button((i == index ? "> " : "") + states[i])) { autoCycle = false; Play(i); }
            GUILayout.Label("Playback speed " + playbackSpeed.ToString("F2"));
            playbackSpeed = GUILayout.HorizontalSlider(playbackSpeed, 0f, 2f);
            autoCycle = GUILayout.Toggle(autoCycle, "Auto-cycle");
            GUILayout.EndArea();
        }
    }
}
