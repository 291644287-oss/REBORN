using System.Globalization;
using UnityEngine;

namespace Reborn
{
    public class RebornMovementPanel : MonoBehaviour
    {
        public static RebornMovementPanel Instance { get; private set; }

        private bool show;
        private Font font;
        private GUIStyle labelStyle;
        private GUIStyle buttonStyle;
        private GUIStyle boxStyle;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(this);
                return;
            }
            Instance = this;
            font = Font.CreateDynamicFontFromOSFont(new[] { "Microsoft YaHei", "SimHei", "Arial" }, 16);
        }

        public void Toggle()
        {
            show = !show;
        }

        public void Hide()
        {
            show = false;
        }

        private void OnGUI()
        {
            if (!show) return;
            EnsureStyles();

            RebornGameManager mgr = RebornGameManager.Instance;
            if (mgr == null) return;
            RebornSettings s = mgr.Settings;
            if (s == null) return;

            float w = 640f;
            float h = 520f;
            Rect area = new Rect((Screen.width - w) * 0.5f, 60f, w, h);
            GUI.Box(area, "移动参数调整（游戏内）", boxStyle);

            GUILayout.BeginArea(new Rect(area.x + 20f, area.y + 20f, area.width - 40f, area.height - 40f));
            GUILayout.Label("调整走速、冲刺、跳跃和鼠标灵敏度，保存后写入本地存档。", labelStyle);
            GUILayout.Space(12f);

            DrawFloat("行走速度", ref s.walkSpeed, 1f, 20f);
            DrawFloat("冲刺速度", ref s.runSpeed, 1f, 30f);
            DrawFloat("开镜速度", ref s.aimSpeed, 0.5f, 15f);
            DrawFloat("跳跃力度", ref s.jumpSpeed, 1f, 20f);
            DrawFloat("鼠标灵敏度", ref s.mouseSensitivity, 0.1f, 15f);

            GUILayout.Space(18f);
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("保存并应用", buttonStyle, GUILayout.Height(40f)))
            {
                ApplyLive(mgr, s);
                mgr.SaveSettings();
                Debug.Log("REBORN movement config saved and applied.");
            }
            if (GUILayout.Button("关闭", buttonStyle, GUILayout.Height(40f)))
            {
                show = false;
            }
            GUILayout.EndHorizontal();
            GUILayout.EndArea();

            if (GUI.changed)
            {
                ApplyLive(mgr, s);
            }
        }

        private void DrawFloat(string label, ref float value, float min, float max)
        {
            GUILayout.BeginHorizontal();
            GUILayout.Label(label, labelStyle, GUILayout.Width(150f));
            value = GUILayout.HorizontalSlider(value, min, max);
            string text = GUILayout.TextField(value.ToString("0.0", CultureInfo.InvariantCulture), GUILayout.Width(80f));
            float parsed;
            if (float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out parsed))
            {
                value = Mathf.Clamp(parsed, min, max);
            }
            GUILayout.EndHorizontal();
        }

        private static void ApplyLive(RebornGameManager mgr, RebornSettings settings)
        {
            if (mgr.Player != null)
            {
                mgr.Player.ApplyMovementSettings(settings);
            }
        }

        private void EnsureStyles()
        {
            if (labelStyle != null) return;
            labelStyle = new GUIStyle(GUI.skin.label);
            labelStyle.font = font;
            labelStyle.fontSize = 15;
            labelStyle.normal.textColor = Color.white;

            buttonStyle = new GUIStyle(GUI.skin.button);
            buttonStyle.font = font;
            buttonStyle.fontSize = 15;

            boxStyle = new GUIStyle(GUI.skin.box);
            boxStyle.font = font;
            boxStyle.fontSize = 17;
            boxStyle.normal.textColor = Color.white;
        }
    }
}
