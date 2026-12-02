using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace OceanSecrets.Gameplay
{
    /// <summary>Oxygen bar + percentage in the vitals panel. Updates only when the integer percentage changes.</summary>
    public class OxygenHUD : MonoBehaviour
    {
        public OxygenManager oxygen;
        public TMP_Text label;
        public RectTransform fill;      // anchorMax.x = fraction
        public Image fillImage;
        public Color normal = new Color32(0x3F, 0xE0, 0xFF, 0xFF);
        public Color low = new Color32(0xFF, 0xB5, 0x47, 0xFF);
        public Color critical = new Color32(0xFF, 0x4D, 0x5E, 0xFF);

        int lastPct = -1; bool lastDrain;

        void LateUpdate()
        {
            if (oxygen == null) return;
            int pct = Mathf.CeilToInt(oxygen.Normalized * 100f);
            if (pct == lastPct && oxygen.IsDraining == lastDrain) return;
            lastPct = pct; lastDrain = oxygen.IsDraining;
            float n = oxygen.Normalized;
            if (fill != null) { var a = fill.anchorMax; a.x = n; fill.anchorMax = a; }
            var c = n <= oxygen.criticalThreshold ? critical : (n <= oxygen.lowThreshold ? low : normal);
            if (fillImage != null) fillImage.color = c;
            if (label != null) label.text = "O<sub>2</sub>  " + pct + " %" + (oxygen.IsDraining ? "" : "  <color=#8FB3CC><size=70%>SAFE</size></color>");
        }

        public string Text => label != null ? label.text : "";
    }
}
