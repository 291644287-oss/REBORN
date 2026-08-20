using UnityEngine;

namespace Reborn
{
    public class RebornCrosshairPanel : MonoBehaviour
    {
        public static RebornCrosshairPanel Instance { get; private set; }

        private RebornCrosshairConfig config;
        private bool show;
        private Font font;
        private GUIStyle labelStyle;
        private GUIStyle buttonStyle;
        private GUIStyle boxStyle;
        private string[] colorNames = { "绿色", "黄色", "红色", "白色", "青色", "粉色" };

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(this);
                return;
            }
            Instance = this;
            config = RebornCrosshairSave.Load();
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

            float w = 660f;
            float h = 600f;
            Rect area = new Rect((Screen.width - w) * 0.5f, 40f, w, h);
            GUI.Box(area, "准心设置（游戏内）", boxStyle);

            GUILayout.BeginArea(new Rect(area.x + 20f, area.y + 20f, area.width - 40f, area.height - 40f));
            GUILayout.Label("参考 Valorant 准心参数：颜色、粗细、长度、间距、中心点、黑色描边、透明度、扩散缩放。", labelStyle);
            GUILayout.Space(10f);

            config.followWeaponColor = GUILayout.Toggle(config.followWeaponColor, "跟随武器颜色（步枪绿 / 手枪黄 / 狙击红）", buttonStyle);
            if (!config.followWeaponColor)
            {
                GUILayout.Label("自定义颜色", labelStyle);
                GUILayout.BeginHorizontal();
                for (int i = 0; i < colorNames.Length; i++)
                {
                    bool selected = GUILayout.Toggle(config.colorIndex == i, colorNames[i], buttonStyle);
                    if (selected) config.colorIndex = i;
                }
                GUILayout.EndHorizontal();
            }
            GUILayout.Space(8f);

            DrawSlider("粗细", ref config.thickness, 1f, 8f);
            DrawSlider("长度", ref config.length, 2f, 24f);
            DrawSlider("间距", ref config.gap, 0f, 20f);
            config.dotEnabled = GUILayout.Toggle(config.dotEnabled, "中心点", buttonStyle);
            if (config.dotEnabled)
            {
                DrawSlider("中心点大小", ref config.dotSize, 1f, 10f);
            }
            config.outlineEnabled = GUILayout.Toggle(config.outlineEnabled, "黑色描边", buttonStyle);
            DrawSlider("透明度", ref config.opacity, 0.3f, 1f);
            DrawSlider("扩散缩放", ref config.spreadScale, 0.5f, 2f);

            GUILayout.Space(14f);
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("保存并立即应用", buttonStyle, GUILayout.Height(38f)))
            {
                RebornCrosshairSave.Save(config);
                ApplyLive();
                Debug.Log("REBORN crosshair config saved and applied.");
            }
            if (GUILayout.Button("关闭", buttonStyle, GUILayout.Height(38f)))
            {
                show = false;
            }
            GUILayout.EndHorizontal();
            GUILayout.EndArea();

            if (GUI.changed)
            {
                ApplyLive();
            }
        }

        private void DrawSlider(string label, ref float value, float min, float max)
        {
            GUILayout.BeginHorizontal();
            GUILayout.Label(label, labelStyle, GUILayout.Width(160f));
            value = GUILayout.HorizontalSlider(value, min, max);
            GUILayout.Label(value.ToString("0.00"), labelStyle, GUILayout.Width(70f));
            GUILayout.EndHorizontal();
        }

        private void ApplyLive()
        {
            if (RebornGameManager.Instance != null && RebornGameManager.Instance.Hud != null)
            {
                RebornGameManager.Instance.Hud.ApplyCrosshairSettings();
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
            buttonStyle.fontSize = 14;

            boxStyle = new GUIStyle(GUI.skin.box);
            boxStyle.font = font;
            boxStyle.fontSize = 17;
            boxStyle.normal.textColor = Color.white;
        }
    }
}