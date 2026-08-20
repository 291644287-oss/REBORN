using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Reborn
{
    public class RebornUI : MonoBehaviour
    {
        public Canvas Canvas { get; private set; }

        private Font font;
        private RectTransform hudRoot;
        private RectTransform menuRoot;
        private RectTransform tabRoot;
        private RectTransform deathRoot;
        private RectTransform scopeRoot;
        private RectTransform minimapRect;
        private RectTransform playerDot;
        private RectTransform botDotPrefab;
        private List<RectTransform> botDots = new List<RectTransform>();

        private Image healthFill;
        private Text healthText;
        private Image bottomHealthFill;
        private Text bottomHealthText;
        private Text ammoText;
        private Text weaponText;
        private Text mapText;
        private Text killText;
        private Text streakText;
        private Text saveHintText;
        private Text builderText;
        private Text botProgressText;
        private Text reloadHintText;
        private Text gunSoundText;

        private Image[] crosshairBars = new Image[4];
        private Image crosshairDot;
        private Color lastCrosshairColor = Color.green;
        private float lastCrosshairSpread;
        private Image hitMarker;
        private Image damageVignette;

        private Image scopeBack;
        private RectTransform[] scopeLines = new RectTransform[4];
        private Text deathStats;
        private Text deathTitle;
        private Text menuStatus;
        private Text tabStatus;
        private Text menuBotCountText;
        private Text menuModeText;
        private Text tabBotCountText;
        private Text tabModeText;
        private Text mapTextMenu;

        private MapData minimapData;
        private bool isHudVisible;
        private bool isMenuVisible;
        private bool isTabVisible;
        private bool isDeathVisible;

        public void Build()
        {
            font = GetFont();
            BuildCanvas();
            BuildEventSystem();

            hudRoot = BuildPanel("HUD", Canvas.transform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(20f, -20f), new Vector2(900f, 260f));
            hudRoot.gameObject.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0f);
            BuildHud();

            menuRoot = BuildPanel("MainMenu", Canvas.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(640f, 760f));
            BuildMenu();

            tabRoot = BuildPanel("TabMenu", Canvas.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(520f, 620f));
            BuildTab();

            deathRoot = BuildPanel("DeathScreen", Canvas.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(720f, 480f));
            BuildDeath();

            scopeRoot = BuildPanel("ScopeOverlay", Canvas.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1920f, 1080f));
            BuildScope();

            SetHudVisible(false);
            SetMenuVisible(true);
            SetTabVisible(false);
            SetDeathVisible(false);
        }

        public void SetHudVisible(bool visible)
        {
            isHudVisible = visible;
            if (hudRoot != null) hudRoot.gameObject.SetActive(visible);
        }

        public void SetMenuVisible(bool visible)
        {
            isMenuVisible = visible;
            if (menuRoot != null) menuRoot.gameObject.SetActive(visible);
        }

        public void SetTabVisible(bool visible)
        {
            isTabVisible = visible;
            if (tabRoot != null) tabRoot.gameObject.SetActive(visible);
        }

        public void SetDeathVisible(bool visible)
        {
            isDeathVisible = visible;
            if (deathRoot != null) deathRoot.gameObject.SetActive(visible);
        }

        public void UpdateBuilder(string text)
        {
            if (builderText == null) return;
            builderText.text = text;
            builderText.gameObject.SetActive(!string.IsNullOrEmpty(text));
        }

        public void SetScopeActive(bool active)
        {
            if (scopeRoot != null) scopeRoot.gameObject.SetActive(active);
        }

        public void RefreshHealth(int health, int max)
        {
            if (healthFill != null)
            {
                healthFill.fillAmount = max > 0 ? (float)health / max : 0f;
                healthFill.color = Color.Lerp(Color.red, Color.green, (float)health / max);
            }
            if (healthText != null)
            {
                healthText.text = "HP " + health + " / " + max;
            }
            if (bottomHealthFill != null)
            {
                bottomHealthFill.fillAmount = max > 0 ? (float)health / max : 0f;
                bottomHealthFill.color = Color.Lerp(Color.red, new Color(0.2f, 0.85f, 0.35f, 1f), bottomHealthFill.fillAmount);
            }
            if (bottomHealthText != null)
            {
                bottomHealthText.text = "生命 " + health + " / " + max;
            }
        }

        public void UpdateAmmo(int mag, int max, bool reloading, float progress, int reserve)
        {
            if (ammoText == null) return;
            if (reloading)
            {
                ammoText.text = "换弹中 " + Mathf.CeilToInt(progress * 100f) + "%";
            }
            else
            {
                ammoText.text = "弹药 无限";
            }
        }

        public void UpdateGunSoundName(string name)
        {
            if (gunSoundText != null) gunSoundText.text = "音色: " + name + "（按G切换/试听）";
        }

        public void UpdateWeaponName(string name)
        {
            if (weaponText != null) weaponText.text = "武器: " + name;
        }

        public void UpdateMapName(string name)
        {
            if (mapText != null) mapText.text = name;
        }

        public void UpdateKills(int kills, int streak)
        {
            if (killText != null) killText.text = "击杀 " + kills;
            if (streakText != null) streakText.text = streak >= 2 ? "连杀 x" + streak : "";
        }

        public void SetCrosshair(Color color, float spread)
        {
            lastCrosshairColor = color;
            lastCrosshairSpread = spread;
            ApplyCrosshairSettings();
        }

        public void ApplyCrosshairSettings()
        {
            RebornCrosshairConfig cfg = RebornCrosshairSave.Current;
            Color c = RebornCrosshairSave.ResolveColor(cfg, lastCrosshairColor);
            c.a = Mathf.Clamp01(cfg.opacity);
            float spread = lastCrosshairSpread * cfg.spreadScale;
            float len = cfg.length + spread * 34f;
            float gap = cfg.gap + spread * 18f;
            float thickness = cfg.thickness;

            if (crosshairDot != null)
            {
                crosshairDot.gameObject.SetActive(cfg.dotEnabled);
                crosshairDot.color = c;
                crosshairDot.rectTransform.sizeDelta = new Vector2(cfg.dotSize, cfg.dotSize);
            }
            for (int i = 0; i < crosshairBars.Length; i++)
            {
                if (crosshairBars[i] == null) continue;
                RectTransform rt = crosshairBars[i].rectTransform;
                if (i == 0 || i == 1)
                {
                    rt.sizeDelta = new Vector2(len, thickness);
                    rt.anchoredPosition = new Vector2(i == 0 ? gap + len * 0.5f : -(gap + len * 0.5f), 0f);
                }
                else
                {
                    rt.sizeDelta = new Vector2(thickness, len);
                    rt.anchoredPosition = new Vector2(0f, i == 2 ? gap + len * 0.5f : -(gap + len * 0.5f));
                }
                crosshairBars[i].color = c;
                Outline outline = crosshairBars[i].GetComponent<Outline>();
                if (outline != null)
                {
                    outline.effectColor = new Color(0f, 0f, 0f, cfg.outlineEnabled ? 0.9f : 0f);
                }
            }
            if (crosshairDot != null)
            {
                Outline outline = crosshairDot.GetComponent<Outline>();
                if (outline != null)
                {
                    outline.effectColor = new Color(0f, 0f, 0f, cfg.outlineEnabled ? 0.9f : 0f);
                }
            }
        }

        public void UpdateBotProgress(int alive, int total)
        {
            if (botProgressText != null)
            {
                botProgressText.text = "Bot 存活 " + alive + " / " + total;
                botProgressText.gameObject.SetActive(true);
            }
        }

        public void ShowHitMarker(bool headshot)
        {
            if (hitMarker == null) return;
            hitMarker.gameObject.SetActive(true);
            hitMarker.color = headshot ? new Color(1f, 0.35f, 0.2f, 1f) : Color.white;
            StopAllCoroutines();
            StartCoroutine(HideAfter(hitMarker, 0.12f));
        }
        public void ShowDamageVignette()
        {
            return;
        }

        public void UpdateBotProgress(int alive, int total, int kills)
        {
            if (botProgressText != null)
            {
                botProgressText.text = "敌人 剩余 " + alive + " / " + total + "  |  已击杀 " + kills;
                botProgressText.gameObject.SetActive(true);
            }
        }

        public void UpdateReloadHint(string message)
        {
            if (reloadHintText == null) return;
            reloadHintText.text = message;
            reloadHintText.gameObject.SetActive(!string.IsNullOrEmpty(message));
        }

        public void ShowDeathScreen(int kills, int deaths, int streak, int shots, int hits, float matchTime)
        {
            if (deathTitle != null) deathTitle.text = "你已阵亡";
            ShowMatchEndStats(kills, deaths, streak, shots, hits, matchTime);
        }

        public void ShowVictoryScreen(int kills, int deaths, int streak, int shots, int hits, float matchTime)
        {
            if (deathTitle != null) deathTitle.text = "全歼 Bot，训练完成";
            ShowMatchEndStats(kills, deaths, streak, shots, hits, matchTime);
        }

        private void ShowMatchEndStats(int kills, int deaths, int streak, int shots, int hits, float matchTime)
        {
            SetHudVisible(false);
            SetDeathVisible(true);
            float accuracy = shots > 0 ? (float)hits / shots * 100f : 0f;
            if (deathStats != null)
            {
                deathStats.text = "本局统计\n\n击杀: " + kills + "\n阵亡: " + deaths + "\n最高连杀: " + streak + "\n命中率: " + accuracy.ToString("0.0") + "%\n对局时长: " + Mathf.FloorToInt(matchTime / 60f) + "分" + Mathf.FloorToInt(matchTime % 60f) + "秒";
            }
        }

        public void UpdateMenuStatus(string message)
        {
            if (menuStatus != null) menuStatus.text = message;
            if (tabStatus != null) tabStatus.text = message;
            if (saveHintText != null) saveHintText.text = message;
        }

        public void RefreshMenuControls(RebornSettings settings)
        {
            if (menuBotCountText != null) menuBotCountText.text = settings.botCount.ToString();
            if (tabBotCountText != null) tabBotCountText.text = settings.botCount.ToString();
            if (menuModeText != null) menuModeText.text = ModeName(settings.BotMode);
            if (tabModeText != null) tabModeText.text = ModeName(settings.BotMode);
            if (mapTextMenu != null) mapTextMenu.text = MapName(settings.MapTheme);
        }

        public void SetMinimapData(MapData data)
        {
            minimapData = data;
        }

        public void UpdateMinimap(Vector3 playerPos, float playerYaw, int botCount)
        {
            if (minimapRect == null || minimapData == null) return;
            Vector3 min = minimapData.ArenaBounds.min;
            Vector3 max = minimapData.ArenaBounds.max;
            float xNorm = Mathf.InverseLerp(min.x, max.x, playerPos.x);
            float zNorm = Mathf.InverseLerp(min.z, max.z, playerPos.z);
            Vector2 size = minimapRect.rect.size;
            float px = (xNorm - 0.5f) * size.x;
            float pz = (zNorm - 0.5f) * size.y;
            if (playerDot != null)
            {
                playerDot.anchoredPosition = new Vector2(px, pz);
                playerDot.localRotation = Quaternion.Euler(0f, 0f, -playerYaw);
            }

            int targetDots = Mathf.Min(botCount, 24);
            while (botDots.Count < targetDots)
            {
                RectTransform dot = Instantiate(botDotPrefab, minimapRect);
                dot.anchoredPosition = Vector2.zero;
                botDots.Add(dot);
            }
            for (int i = 0; i < botDots.Count; i++)
            {
                botDots[i].gameObject.SetActive(i < targetDots);
            }
        }

        public void UpdateMinimap(Vector3 playerPos, float playerYaw, IList<Vector3> botPositions)
        {
            if (minimapRect == null || minimapData == null) return;
            Vector3 min = minimapData.ArenaBounds.min;
            Vector3 max = minimapData.ArenaBounds.max;
            Vector2 size = minimapRect.rect.size;
            if (playerDot != null)
            {
                float xNorm = Mathf.InverseLerp(min.x, max.x, playerPos.x);
                float zNorm = Mathf.InverseLerp(min.z, max.z, playerPos.z);
                playerDot.anchoredPosition = new Vector2((xNorm - 0.5f) * size.x, (zNorm - 0.5f) * size.y);
                playerDot.localRotation = Quaternion.Euler(0f, 0f, -playerYaw);
            }

            int targetDots = botPositions == null ? 0 : Mathf.Min(botPositions.Count, 24);
            while (botDots.Count < targetDots)
            {
                RectTransform dot = Instantiate(botDotPrefab, minimapRect);
                dot.anchoredPosition = Vector2.zero;
                botDots.Add(dot);
            }
            for (int i = 0; i < botDots.Count; i++)
            {
                botDots[i].gameObject.SetActive(i < targetDots);
                if (i < targetDots && botPositions != null)
                {
                    Vector3 bp = botPositions[i];
                    float bx = Mathf.InverseLerp(min.x, max.x, bp.x);
                    float bz = Mathf.InverseLerp(min.z, max.z, bp.z);
                    botDots[i].anchoredPosition = new Vector2((bx - 0.5f) * size.x, (bz - 0.5f) * size.y);
                }
            }
        }

        public RectTransform GetMinimapRect()
        {
            return minimapRect;
        }

        private void BuildHud()
        {
            healthFill = BuildImage("HealthFill", hudRoot, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(130f, -55f), new Vector2(220f, 18f), new Color(0.2f, 0.8f, 0.3f, 0.9f));
            healthFill.type = Image.Type.Filled;
            healthFill.fillMethod = Image.FillMethod.Horizontal;
            healthFill.fillAmount = 1f;
            healthText = BuildText("HealthText", hudRoot, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(130f, -35f), new Vector2(220f, 22f), 18, Color.white, TextAnchor.MiddleCenter);

            ammoText = BuildText("AmmoText", hudRoot, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(24f, 34f), new Vector2(240f, 30f), 24, Color.white, TextAnchor.MiddleLeft);
            weaponText = BuildText("WeaponText", hudRoot, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(24f, 10f), new Vector2(240f, 24f), 16, new Color(1f, 1f, 1f, 0.85f), TextAnchor.MiddleLeft);
            builderText = BuildText("BuilderHint", hudRoot, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 44f), new Vector2(700f, 30f), 18, new Color(1f, 0.9f, 0.4f), TextAnchor.MiddleCenter);
            builderText.gameObject.SetActive(false);
            mapText = BuildText("MapText", hudRoot, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -12f), new Vector2(360f, 26f), 20, Color.white, TextAnchor.MiddleCenter);
            killText = BuildText("KillText", hudRoot, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-20f, 40f), new Vector2(180f, 28f), 20, Color.white, TextAnchor.MiddleRight);
            streakText = BuildText("StreakText", hudRoot, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-20f, 12f), new Vector2(180f, 24f), 18, new Color(1f, 0.85f, 0.2f), TextAnchor.MiddleRight);
            botProgressText = BuildText("BotProgress", hudRoot, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-20f, -60f), new Vector2(340f, 24f), 16, new Color(1f, 0.75f, 0.35f), TextAnchor.MiddleRight);
            reloadHintText = BuildText("ReloadHint", hudRoot, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -70f), new Vector2(420f, 30f), 18, new Color(1f, 0.85f, 0.3f), TextAnchor.MiddleCenter);
            gunSoundText = BuildText("GunSound", hudRoot, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -44f), new Vector2(420f, 24f), 15, new Color(1f, 0.9f, 0.55f), TextAnchor.MiddleCenter);
            reloadHintText.gameObject.SetActive(false);

            minimapRect = BuildPanel("Minimap", hudRoot, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, -210f), new Vector2(170f, 170f));
            Image minimapBg = minimapRect.gameObject.AddComponent<Image>();
            minimapBg.color = new Color(0.05f, 0.06f, 0.08f, 0.85f);

            botDotPrefab = BuildDot(new Color(1f, 0.2f, 0.2f, 1f));
            botDotPrefab.gameObject.SetActive(false);
            playerDot = BuildDot(new Color(1f, 0.9f, 0.2f, 1f));

            RectTransform crosshairRoot = BuildPanel("Crosshair", Canvas.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(120f, 120f));
            for (int i = 0; i < 4; i++)
            {
                crosshairBars[i] = BuildImage("Bar" + i, crosshairRoot, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(12f, 2f), Color.green);
                crosshairBars[i].raycastTarget = false;
                Outline barOutline = crosshairBars[i].gameObject.AddComponent<Outline>();
                barOutline.effectDistance = new Vector2(1.5f, 1.5f);
            }
            crosshairDot = BuildImage("Dot", crosshairRoot, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(3f, 3f), Color.green);
            crosshairDot.raycastTarget = false;
            Outline dotOutline = crosshairDot.gameObject.AddComponent<Outline>();
            dotOutline.effectDistance = new Vector2(1.5f, 1.5f);

            hitMarker = BuildImage("HitMarker", Canvas.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(46f, 46f), Color.white);
            hitMarker.raycastTarget = false;
            BuildImage("HitBar1", hitMarker.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(44f, 3f), Color.white).transform.localRotation = Quaternion.Euler(0f, 0f, 45f);
            BuildImage("HitBar2", hitMarker.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(44f, 3f), Color.white).transform.localRotation = Quaternion.Euler(0f, 0f, -45f);
            hitMarker.gameObject.SetActive(false);

            damageVignette = BuildImage("DamageVignette", Canvas.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1920f, 1080f), new Color(1f, 0f, 0f, 0f));
            damageVignette.raycastTarget = false;

            Image bottomBg = BuildImage("BottomHealthBg", Canvas.transform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 46f), new Vector2(400f, 24f), new Color(0.04f, 0.05f, 0.07f, 0.92f));
            bottomHealthFill = BuildImage("BottomHealthFill", bottomBg.transform, new Vector2(0.02f, 0.12f), new Vector2(0.98f, 0.88f), Vector2.zero, Vector2.zero, new Color(0.2f, 0.85f, 0.35f, 1f));
            bottomHealthFill.type = Image.Type.Filled;
            bottomHealthFill.fillMethod = Image.FillMethod.Horizontal;
            bottomHealthFill.fillAmount = 1f;
            bottomHealthText = BuildText("BottomHealthText", Canvas.transform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 24f), new Vector2(400f, 22f), 16, Color.white, TextAnchor.MiddleCenter);
        }

        private void BuildMenu()
        {
            Image bg = menuRoot.gameObject.AddComponent<Image>();
            bg.color = new Color(0.06f, 0.07f, 0.1f, 0.97f);

            BuildText("Title", menuRoot, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -55f), new Vector2(560f, 50f), 34, Color.white, TextAnchor.MiddleCenter).text = "REBORN 重生射击训练";

            BuildText("MapLabel", menuRoot, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(-130f, -140f), new Vector2(300f, 30f), 20, new Color(1f, 1f, 1f, 0.8f), TextAnchor.MiddleLeft).text = "选择地图";
                        CreateButton(menuRoot, "CityBtn", "城市竞技场", new Vector2(-270f, -190f), new Vector2(180f, 42f), () => RebornGameManager.Instance.SetMap(0));
            CreateButton(menuRoot, "DesertBtn", "荒漠遗迹", new Vector2(0f, -190f), new Vector2(180f, 42f), () => RebornGameManager.Instance.SetMap(1));
            CreateButton(menuRoot, "JungleBtn", "丛林遗迹", new Vector2(270f, -190f), new Vector2(180f, 42f), () => RebornGameManager.Instance.SetMap(2));
            mapTextMenu = BuildText("MapSelected", menuRoot, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -230f), new Vector2(300f, 24f), 16, new Color(1f, 0.9f, 0.5f), TextAnchor.MiddleCenter);

            BuildText("BotLabel", menuRoot, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(-130f, -290f), new Vector2(300f, 30f), 20, new Color(1f, 1f, 1f, 0.8f), TextAnchor.MiddleLeft).text = "Bot 数量";
            CreateButton(menuRoot, "BotMinus", "-", new Vector2(-190f, -340f), new Vector2(50f, 42f), () => RebornGameManager.Instance.ChangeBotCount(-1));
            CreateButton(menuRoot, "BotPlus", "+", new Vector2(190f, -340f), new Vector2(50f, 42f), () => RebornGameManager.Instance.ChangeBotCount(1));
            menuBotCountText = BuildText("BotCount", menuRoot, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -340f), new Vector2(120f, 42f), 26, Color.white, TextAnchor.MiddleCenter);

            BuildText("ModeLabel", menuRoot, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(-130f, -410f), new Vector2(300f, 30f), 20, new Color(1f, 1f, 1f, 0.8f), TextAnchor.MiddleLeft).text = "Bot 模式";
            CreateButton(menuRoot, "ModeBtn", "切换模式", new Vector2(130f, -410f), new Vector2(260f, 42f), () => RebornGameManager.Instance.CycleMode());
            menuModeText = BuildText("ModeSelected", menuRoot, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(-130f, -460f), new Vector2(260f, 30f), 18, new Color(1f, 0.9f, 0.5f), TextAnchor.MiddleLeft);

            CreateButton(menuRoot, "SaveBtn", "保存设置", new Vector2(0f, -520f), new Vector2(220f, 42f), () => RebornGameManager.Instance.SaveSettings());
            menuStatus = BuildText("MenuStatus", menuRoot, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -570f), new Vector2(560f, 28f), 16, new Color(0.7f, 1f, 0.7f), TextAnchor.MiddleCenter);

                        CreateButton(menuRoot, "WeaponBtn", "武器数值", new Vector2(-240f, -640f), new Vector2(150f, 56f), () => { if (RebornWeaponPanel.Instance != null) RebornWeaponPanel.Instance.Toggle(); });
            CreateButton(menuRoot, "CrosshairBtn", "准心设置", new Vector2(0f, -640f), new Vector2(150f, 56f), () => { if (RebornCrosshairPanel.Instance != null) RebornCrosshairPanel.Instance.Toggle(); });
            CreateButton(menuRoot, "MovementBtn", "移动参数", new Vector2(240f, -640f), new Vector2(150f, 56f), () => { if (RebornMovementPanel.Instance != null) RebornMovementPanel.Instance.Toggle(); });
            CreateButton(menuRoot, "StartBtn", "开始游戏", new Vector2(0f, -720f), new Vector2(260f, 56f), () => RebornGameManager.Instance.StartMatch());
            saveHintText = menuStatus;
        }

        private void BuildTab()
        {
            Image bg = tabRoot.gameObject.AddComponent<Image>();
            bg.color = new Color(0.04f, 0.05f, 0.08f, 0.94f);

            BuildText("TabTitle", tabRoot, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -45f), new Vector2(400f, 40f), 26, Color.white, TextAnchor.MiddleCenter).text = "游戏设置";

                        CreateButton(tabRoot, "Map0", "城市竞技场", new Vector2(-120f, -120f), new Vector2(200f, 34f), () => RebornGameManager.Instance.SetMap(0));
            CreateButton(tabRoot, "Map1", "荒漠遗迹", new Vector2(120f, -120f), new Vector2(200f, 34f), () => RebornGameManager.Instance.SetMap(1));
            CreateButton(tabRoot, "Map2", "丛林遗迹", new Vector2(0f, -165f), new Vector2(220f, 30f), () => RebornGameManager.Instance.SetMap(2));
            CreateButton(tabRoot, "Minus", "-", new Vector2(-190f, -190f), new Vector2(50f, 40f), () => RebornGameManager.Instance.ChangeBotCount(-1));
            CreateButton(tabRoot, "Plus", "+", new Vector2(190f, -190f), new Vector2(50f, 40f), () => RebornGameManager.Instance.ChangeBotCount(1));
            tabBotCountText = BuildText("TabBotCount", tabRoot, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -190f), new Vector2(100f, 40f), 24, Color.white, TextAnchor.MiddleCenter);
            CreateButton(tabRoot, "Mode", "切换模式", new Vector2(0f, -260f), new Vector2(220f, 40f), () => RebornGameManager.Instance.CycleMode());
            tabModeText = BuildText("TabMode", tabRoot, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -310f), new Vector2(400f, 30f), 18, new Color(1f, 0.9f, 0.5f), TextAnchor.MiddleCenter);
            CreateButton(tabRoot, "Save", "保存设置", new Vector2(-120f, -380f), new Vector2(220f, 40f), () => RebornGameManager.Instance.SaveSettings());
                        CreateButton(tabRoot, "Resume", "继续游戏", new Vector2(120f, -380f), new Vector2(220f, 40f), () => RebornGameManager.Instance.ResumeFromTab());
            CreateButton(tabRoot, "WeaponTab", "武器数值", new Vector2(-200f, -500f), new Vector2(150f, 40f), () => { if (RebornWeaponPanel.Instance != null) RebornWeaponPanel.Instance.Toggle(); });
            CreateButton(tabRoot, "CrosshairTab", "准心设置", new Vector2(0f, -500f), new Vector2(150f, 40f), () => { if (RebornCrosshairPanel.Instance != null) RebornCrosshairPanel.Instance.Toggle(); });
            CreateButton(tabRoot, "MovementTab", "移动参数", new Vector2(200f, -500f), new Vector2(150f, 40f), () => { if (RebornMovementPanel.Instance != null) RebornMovementPanel.Instance.Toggle(); });
            tabStatus = BuildText("TabStatus", tabRoot, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -440f), new Vector2(460f, 28f), 15, new Color(0.7f, 1f, 0.7f), TextAnchor.MiddleCenter);
        }

        private void BuildDeath()
        {
            Image bg = deathRoot.gameObject.AddComponent<Image>();
            bg.color = new Color(0.05f, 0.03f, 0.03f, 0.96f);
            deathTitle = BuildText("DeathTitle", deathRoot, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -60f), new Vector2(500f, 50f), 34, new Color(1f, 0.3f, 0.25f), TextAnchor.MiddleCenter);
            deathTitle.text = "你已阵亡";
            deathStats = BuildText("DeathStats", deathRoot, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 40f), new Vector2(500f, 220f), 22, Color.white, TextAnchor.MiddleCenter);
            CreateButton(deathRoot, "Restart", "重新开始", new Vector2(-120f, -170f), new Vector2(220f, 48f), () => RebornGameManager.Instance.StartMatch());
            CreateButton(deathRoot, "BackMenu", "返回主菜单", new Vector2(120f, -170f), new Vector2(220f, 48f), () => RebornGameManager.Instance.BackToMenu());
        }

        private void BuildScope()
        {
            scopeBack = BuildImage("ScopeBack", scopeRoot, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1920f, 1080f), new Color(0f, 0f, 0f, 0.55f));
            scopeBack.raycastTarget = false;

            Image lensMask = BuildImage("ScopeLensMask", scopeRoot, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1920f, 1080f), Color.black);
            lensMask.sprite = BuildScopeLensSprite();
            lensMask.raycastTarget = false;

            RectTransform frame = BuildPanel("ScopeFrame", scopeRoot, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(900f, 900f));
            BuildScopeFrameRing(frame, 4f, new Color(0.05f, 0.05f, 0.05f, 0.98f));
            BuildScopeFrameRing(frame, 1.5f, new Color(0f, 0f, 0f, 0.35f));

            RectTransform reticle = BuildPanel("ScopeReticle", scopeRoot, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(760f, 760f));
            scopeLines[0] = BuildImage("ScopeLineV", reticle, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(3.5f, 760f), new Color(0.92f, 0.96f, 1f, 0.96f)).rectTransform;
            scopeLines[1] = BuildImage("ScopeLineH", reticle, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(760f, 3.5f), new Color(0.92f, 0.96f, 1f, 0.96f)).rectTransform;
            scopeLines[2] = BuildImage("ScopeLineTL", reticle, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(760f, 1.5f), new Color(0.5f, 0.6f, 0.75f, 0.6f)).rectTransform;
            scopeLines[3] = BuildImage("ScopeLineTR", reticle, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(760f, 1.5f), new Color(0.5f, 0.6f, 0.75f, 0.6f)).rectTransform;
            scopeLines[2].localRotation = Quaternion.Euler(0f, 0f, 45f);
            scopeLines[3].localRotation = Quaternion.Euler(0f, 0f, -45f);

            BuildScopeTick(reticle, new Vector2(0f, 62f), new Vector2(18f, 2.5f));
            BuildScopeTick(reticle, new Vector2(0f, -62f), new Vector2(18f, 2.5f));
            BuildScopeTick(reticle, new Vector2(62f, 0f), new Vector2(2.5f, 18f));
            BuildScopeTick(reticle, new Vector2(-62f, 0f), new Vector2(2.5f, 18f));
            BuildScopeTick(reticle, new Vector2(0f, 124f), new Vector2(12f, 2f));
            BuildScopeTick(reticle, new Vector2(0f, -124f), new Vector2(12f, 2f));
            BuildScopeTick(reticle, new Vector2(124f, 0f), new Vector2(2f, 12f));
            BuildScopeTick(reticle, new Vector2(-124f, 0f), new Vector2(2f, 12f));
            BuildScopeTick(reticle, new Vector2(0f, 186f), new Vector2(7f, 1.5f));
            BuildScopeTick(reticle, new Vector2(0f, -186f), new Vector2(7f, 1.5f));
            BuildScopeTick(reticle, new Vector2(186f, 0f), new Vector2(1.5f, 7f));
            BuildScopeTick(reticle, new Vector2(-186f, 0f), new Vector2(1.5f, 7f));

            Image centerDot = BuildImage("ScopeCenterDot", reticle, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(3f, 3f), new Color(1f, 0.25f, 0.2f, 0.9f));
            centerDot.raycastTarget = false;
            scopeRoot.gameObject.SetActive(false);
        }

        private Sprite BuildScopeLensSprite()
        {
            const int size = 512;
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;
            float center = (size - 1) * 0.5f;
            float radius = size * 0.475f;
            float fade = Mathf.Max(1.5f, size * 0.008f);
            Color opaque = new Color(1f, 1f, 1f, 1f);
            Color clear = new Color(1f, 1f, 1f, 0f);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = x - center;
                    float dy = y - center;
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);
                    float alpha = Mathf.Clamp01((dist - radius) / fade + 0.5f);
                    tex.SetPixel(x, y, Color.Lerp(clear, opaque, alpha));
                }
            }
            tex.Apply();
            return Sprite.Create(tex, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), 100f);
        }

        private void BuildScopeFrameRing(RectTransform frame, float thickness, Color color)
        {
            BuildImage("ScopeFrameTop", frame, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, 0f), new Vector2(900f + thickness * 2f, thickness), color);
            BuildImage("ScopeFrameBottom", frame, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 0f), new Vector2(900f + thickness * 2f, thickness), color);
            BuildImage("ScopeFrameLeft", frame, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0f), new Vector2(thickness, 900f), color);
            BuildImage("ScopeFrameRight", frame, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(0f, 0f), new Vector2(thickness, 900f), color);
        }

        private void BuildScopeTick(RectTransform parent, Vector2 pos, Vector2 size)
        {
            Image tick = BuildImage("ScopeTick", parent, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), pos, size, new Color(0.92f, 0.96f, 1f, 0.95f));
            tick.raycastTarget = false;
        }

        private void BuildCanvas()
        {
            GameObject go = new GameObject("REBORN_Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            go.transform.SetParent(transform, false);
            Canvas = go.GetComponent<Canvas>();
            Canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
        }

        private void BuildEventSystem()
        {
            if (Object.FindFirstObjectByType<EventSystem>() != null) return;
            GameObject go = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            go.transform.SetParent(transform, false);
        }

        private Font GetFont()
        {
            Font f = Font.CreateDynamicFontFromOSFont(new[] { "Microsoft YaHei", "SimHei", "Arial" }, 18);
            if (f != null) return f;
            f = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (f == null) f = Resources.GetBuiltinResource<Font>("Arial.ttf");
            return f;
        }

        private RectTransform BuildPanel(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 pos, Vector2 size)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            return rt;
        }

        private Text BuildText(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 pos, Vector2 size, int fontSize, Color color, TextAnchor align)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            Text t = go.GetComponent<Text>();
            t.font = font;
            t.fontSize = fontSize;
            t.color = color;
            t.alignment = align;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            return t;
        }

        private Image BuildImage(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 pos, Vector2 size, Color color)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            Image img = go.GetComponent<Image>();
            img.color = color;
            img.raycastTarget = false;
            return img;
        }

        private RectTransform BuildDot(Color color)
        {
            Image img = BuildImage("Dot", minimapRect, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(10f, 10f), color);
            img.rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
            img.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            img.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            return img.rectTransform;
        }

        private Button CreateButton(Transform parent, string name, string label, Vector2 pos, Vector2 size, UnityEngine.Events.UnityAction onClick)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f);
            rt.anchorMax = new Vector2(0.5f, 1f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            Image img = go.GetComponent<Image>();
            img.color = new Color(0.16f, 0.35f, 0.6f, 0.9f);
            img.raycastTarget = true;
            Button btn = go.GetComponent<Button>();
            ColorBlock colors = btn.colors;
            colors.highlightedColor = new Color(0.25f, 0.5f, 0.8f, 1f);
            colors.pressedColor = new Color(0.1f, 0.2f, 0.4f, 1f);
            btn.colors = colors;
            btn.onClick.AddListener(onClick);

            Text t = BuildText("Label", go.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, size, 20, Color.white, TextAnchor.MiddleCenter);
            t.text = label;
            t.raycastTarget = false;
            return btn;
        }

        private System.Collections.IEnumerator HideAfter(Graphic g, float delay)
        {
            yield return new WaitForSeconds(delay);
            if (g != null) g.gameObject.SetActive(false);
        }

        private System.Collections.IEnumerator FadeVignette()
        {
            float t = 0f;
            while (damageVignette != null && t < 0.8f)
            {
                t += Time.deltaTime;
                damageVignette.color = Color.Lerp(new Color(1f, 0f, 0f, 0.25f), new Color(1f, 0f, 0f, 0f), t / 0.8f);
                yield return null;
            }
        }

        private static string MapName(RebornMapTheme theme)
        {
            switch (theme)
            {
                case RebornMapTheme.City: return "城市竞技场";
                case RebornMapTheme.Desert: return "荒漠遗迹";
                default: return "丛林遗迹";
            }
        }

        private static string ModeName(RebornBotMode mode)
        {
            switch (mode)
            {
                case RebornBotMode.Patrol: return "巡逻作战";
                case RebornBotMode.Strafe: return "横移射击";
                case RebornBotMode.Track: return "追踪射击";
                case RebornBotMode.Crouch: return "蹲拉射击";
                default: return "巡逻作战";
            }
        }
    }
}
