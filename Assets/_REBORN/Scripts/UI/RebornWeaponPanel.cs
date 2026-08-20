using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace Reborn
{
    public class RebornWeaponPanel : MonoBehaviour
    {
        public static RebornWeaponPanel Instance { get; private set; }

        private RebornWeaponConfig config;
        private WeaponDefinition[] defs;
        private int selectedIndex;
        private bool show;
        private readonly Dictionary<string, string> editTexts = new Dictionary<string, string>();
        private Font font;
        private GUIStyle labelStyle;
        private GUIStyle buttonStyle;
        private GUIStyle boxStyle;
        private string[] weaponNames = { "步枪（1）", "手枪（2）", "狙击（3）" };

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(this);
                return;
            }
            Instance = this;
            config = RebornWeaponSave.Load();
            LoadDefs();
            font = Font.CreateDynamicFontFromOSFont(new[] { "Microsoft YaHei", "SimHei", "Arial" }, 16);
        }

        public bool IsOpen { get { return show; } }

        public void Toggle()
        {
            show = !show;
        }

        public void Show()
        {
            show = true;
        }

        public void Hide()
        {
            if (show)
            {
                CommitPendingEdits();
                SaveAndApply();
            }
            show = false;
        }

        private void OnGUI()
        {
            if (!show) return;
            EnsureStyles();

            float w = 720f;
            float h = 560f;
            Rect area = new Rect((Screen.width - w) * 0.5f, 50f, w, h);
            GUI.Box(area, "武器数值调整（游戏内）", boxStyle);

            GUILayout.BeginArea(new Rect(area.x + 20f, area.y + 20f, area.width - 40f, area.height - 40f));
            GUILayout.Label("选择武器后修改参数，保存后立即应用到当前对局并写入存档。", labelStyle);
            GUILayout.Space(10f);

            GUILayout.BeginHorizontal();
            for (int i = 0; i < weaponNames.Length; i++)
            {
                bool selected = GUILayout.Toggle(selectedIndex == i, weaponNames[i], buttonStyle);
                if (selected) selectedIndex = i;
            }
            GUILayout.EndHorizontal();
            GUILayout.Space(10f);

            RebornWeaponStats stats = GetStats(selectedIndex);
            GUILayout.Label("当前武器：" + weaponNames[selectedIndex], labelStyle);
            GUILayout.Space(6f);
            DrawInt("爆头伤害", ref stats.damageHead, 1, 999);
            DrawInt("身体伤害", ref stats.damageBody, 1, 999);
            DrawInt("腿部伤害", ref stats.damageLeg, 1, 999);
            DrawInt("弹匣容量", ref stats.magazineSize, 1, 300);
            DrawFloat("射击间隔（越小越快）", ref stats.fireInterval, 0.02f, 5f);
            DrawFloat("换弹时间", ref stats.reloadTime, 0.3f, 8f);
            DrawFloat("后坐力上跳", ref stats.recoilPitch, 0f, 10f);
            DrawFloat("后坐力左右", ref stats.recoilYaw, 0f, 6f);
            DrawFloat("基础散布", ref stats.baseSpread, 0f, 0.3f);
            DrawFloat("移动散布", ref stats.moveSpread, 0f, 0.3f);
            GUILayout.Space(16f);

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("保存并立即应用", buttonStyle, GUILayout.Height(38f)))
            {
                SaveAndApply();
            }
            if (GUILayout.Button("关闭", buttonStyle, GUILayout.Height(38f)))
            {
                CloseAndResume();
            }
            GUILayout.EndHorizontal();
            GUILayout.EndArea();
        }

        private void DrawFloat(string label, ref float value, float min, float max)
        {
            string key = "F_" + label;
            string fallback = value.ToString("0.00", CultureInfo.InvariantCulture);
            string text = editTexts.ContainsKey(key) ? editTexts[key] : fallback;
            GUILayout.BeginHorizontal();
            GUILayout.Label(label, labelStyle, GUILayout.Width(200f));
            GUI.SetNextControlName(key);
            GUI.changed = false;
            text = GUILayout.TextField(text, GUILayout.Width(120f));
            if (GUI.GetNameOfFocusedControl() == key)
            {
                editTexts[key] = text;
                float parsed;
                if (float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out parsed))
                {
                    value = Mathf.Clamp(parsed, min, max);
                }
            }
            else
            {
                editTexts.Remove(key);
            }
            GUILayout.EndHorizontal();
        }

        private void DrawInt(string label, ref int value, int min, int max)
        {
            string key = "I_" + label;
            string fallback = value.ToString();
            string text = editTexts.ContainsKey(key) ? editTexts[key] : fallback;
            GUILayout.BeginHorizontal();
            GUILayout.Label(label, labelStyle, GUILayout.Width(200f));
            GUI.SetNextControlName(key);
            GUI.changed = false;
            text = GUILayout.TextField(text, GUILayout.Width(120f));
            if (GUI.GetNameOfFocusedControl() == key)
            {
                editTexts[key] = text;
                int parsed;
                if (int.TryParse(text, out parsed))
                {
                    value = Mathf.Clamp(parsed, min, max);
                }
            }
            else
            {
                editTexts.Remove(key);
            }
            GUILayout.EndHorizontal();
        }

        private void CommitPendingEdits()
        {
            GUI.FocusControl(null);
            editTexts.Clear();
        }

        private RebornWeaponStats GetStats(int index)
        {
            if (index == 0) return config.rifle;
            if (index == 1) return config.pistol;
            return config.sniper;
        }

        public void CloseAndResume()
        {
            Hide();
            if (RebornGameManager.Instance != null && RebornGameManager.Instance.State == RebornGameState.Paused)
            {
                RebornGameManager.Instance.ResumeFromTab();
            }
        }

        private void SaveAndApply()
        {
            CommitPendingEdits();
            RebornWeaponSave.Save(config);
            WeaponSystem ws = RebornGameManager.Instance != null ? RebornGameManager.Instance.Weapons : null;
            if (ws != null && ws.Weapons != null)
            {
                RebornWeaponSave.Apply(ws.Weapons);
            }
            Debug.Log("REBORN weapon config saved and applied.");
        }

        private void LoadDefs()
        {
            defs = new[]
            {
                Resources.Load<WeaponDefinition>("Weapons/Weapon_Rifle"),
                Resources.Load<WeaponDefinition>("Weapons/Weapon_Pistol"),
                Resources.Load<WeaponDefinition>("Weapons/Weapon_Sniper")
            };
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