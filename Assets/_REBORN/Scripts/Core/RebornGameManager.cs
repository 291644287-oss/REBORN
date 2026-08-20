using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace Reborn
{
    public class RebornGameManager : MonoBehaviour
    {
        public static RebornGameManager Instance { get; private set; }

        public RebornGameState State { get; private set; }
        public RebornSettings Settings { get; private set; }
        public RebornUI Hud { get; private set; }
        public RebornPlayer Player { get; private set; }
        public WeaponSystem Weapons { get; private set; }
        public MapData CurrentMap { get; private set; }
        public Vector3 CurrentSpawn { get { return CurrentMap != null ? CurrentMap.PlayerSpawn : new Vector3(0f, 0f, 44f); } }

        public int Kills { get; private set; }
        public int Deaths { get; private set; }
        public int BestStreak { get; private set; }
        public float MatchTime { get; private set; }

        private List<RebornBotController> bots = new List<RebornBotController>();
        public List<RebornBotController> GetAllBots() { return bots; }
        private Camera playerCamera;
        private RebornBuilder Builder;
        private float matchStartTime;
        private bool smokeMode;
        private bool smokeStarted;
        private bool smokeWinMode;
        private bool smokeWinStarted;
        private bool matchEnded;
        private int botTotal;
        private List<Vector3> shuffledSpawns = new List<Vector3>();

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Settings = RebornSave.Load();
            State = RebornGameState.Menu;

            BuildWorld();
            Hud = gameObject.AddComponent<RebornUI>();
            Hud.Build();
            Hud.RefreshMenuControls(Settings);
            Hud.UpdateMenuStatus("已读取存档，点击开始游戏");
            gameObject.AddComponent<RebornWeaponPanel>();
            gameObject.AddComponent<RebornCrosshairPanel>();
            gameObject.AddComponent<RebornMovementPanel>();
            gameObject.AddComponent<GunSoundPreview>();
            Hud.SetHudVisible(false);
            Hud.SetMenuVisible(true);

            if (Player != null && Player.PlayerCamera != null)
            {
                Player.PlayerCamera.gameObject.SetActive(false);
            }
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            smokeMode = HasCommandLineArg("-reborn-smoke");
            smokeWinMode = HasCommandLineArg("-reborn-smoke-win");
        }

        private void Update()
        {
            if (smokeWinMode && State == RebornGameState.Playing && !smokeWinStarted && Time.time - matchStartTime > 2f)
            {
                smokeWinStarted = true;
                Debug.Log("REBORN_SMOKE_WIN_KILL_ALL");
                for (int i = 0; i < bots.Count; i++)
                {
                    if (bots[i] != null && !bots[i].IsDead)
                    {
                        bots[i].TakeDamage(99999f, RebornHitPart.Head);
                    }
                }
            }
            if (smokeWinMode && State == RebornGameState.Dead && Time.time - matchStartTime > 4f)
            {
                Debug.Log("REBORN_SMOKE_WIN_OK_STATE_" + State);
                Application.Quit();
            }

            if (smokeMode || smokeWinMode)
            {
                if (State == RebornGameState.Menu && !smokeStarted && Time.frameCount > 2)
                {
                    smokeStarted = true;
                    Debug.Log("REBORN_SMOKE_START_MATCH");
                    StartMatch();
                }
                if ((State == RebornGameState.Playing || State == RebornGameState.Dead) && Time.time - matchStartTime > 8f)
                {
                    Debug.Log("REBORN_SMOKE_OK_STATE_" + State);
                    Application.Quit();
                }
                if (Time.time > 25f && State == RebornGameState.Menu)
                {
                    Debug.LogError("REBORN_SMOKE_TIMEOUT_STATE_" + State);
                    Application.Quit();
                }
            }
            if (State == RebornGameState.Playing)
            {
                MatchTime = Time.time - matchStartTime;
                Player.UpdatePlayer();
                Weapons.UpdateWeapon();
                if (Builder != null) Builder.UpdateBuilder();
                int aliveBots = 0;
                for (int i = bots.Count - 1; i >= 0; i--)
                {
                    if (bots[i] != null)
                    {
                        bots[i].UpdateBot();
                        if (!bots[i].IsDead) aliveBots++;
                    }
                    else
                    {
                        bots.RemoveAt(i);
                    }
                }
                Hud.UpdateKills(Kills, Player.CurrentStreak);
                Hud.UpdateBotProgress(aliveBots, botTotal, Kills);
                List<Vector3> botPositions = new List<Vector3>(bots.Count);
                for (int i = 0; i < bots.Count; i++)
                {
                    if (bots[i] != null && !bots[i].IsDead) botPositions.Add(bots[i].transform.position);
                }
                Hud.UpdateMinimap(Player.transform.position, Player.transform.eulerAngles.y, botPositions);

                if (bots.Count > 0 && aliveBots == 0 && !matchEnded)
                {
                    OnAllBotsDefeated();
                }

                if (Input.GetKeyDown(KeyCode.Tab))
                {
                    OpenTab();
                }
            }
            else if (State == RebornGameState.Paused)
            {
                if (Input.GetKeyDown(KeyCode.Tab))
                {
                    ResumeFromTab();
                }
            }

            if (Input.GetKeyDown(KeyCode.P) && (State == RebornGameState.Playing || State == RebornGameState.Paused))
            {
                ToggleWeaponPanel();
            }
        }

        private static bool HasCommandLineArg(string arg)
        {
            string[] args = System.Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length; i++)
            {
                if (string.Equals(args[i], arg, System.StringComparison.OrdinalIgnoreCase)) return true;
            }
            return false;
        }

        private void BuildWorld()
        {
            GameObject lightGo = new GameObject("Sun");
            Light sun = lightGo.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.intensity = 1.1f;
            sun.shadows = LightShadows.Soft;
            sun.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

            Camera cam = Camera.main;
            if (cam == null)
            {
                GameObject camGo = new GameObject("PlayerCamera", typeof(Camera), typeof(AudioListener));
                cam = camGo.GetComponent<Camera>();
                camGo.tag = "MainCamera";
            }
            cam.fieldOfView = 70f;
            cam.nearClipPlane = 0.05f;
            cam.farClipPlane = 400f;
            cam.clearFlags = CameraClearFlags.Skybox;
            cam.transform.position = new Vector3(0f, 0f, 44f);
            playerCamera = cam;

            GameObject playerGo = new GameObject("PlayerRoot");
            playerGo.transform.position = new Vector3(0f, 0f, 44f);
            CharacterController cc = playerGo.AddComponent<CharacterController>();
            cc.height = 1.8f;
            cc.radius = 0.35f;
            cc.center = new Vector3(0f, 0.9f, 0f);
            cam.transform.SetParent(playerGo.transform, false);
            cam.transform.localPosition = new Vector3(0f, 1.7f, 0f);
            cam.transform.localRotation = Quaternion.identity;
            Player = playerGo.AddComponent<RebornPlayer>();
            Player.Setup(new Vector3(0f, 0f, 44f), 100f, cam);
            Builder = playerGo.AddComponent<RebornBuilder>();
            Builder.Setup(cam);

            Weapons = playerGo.AddComponent<WeaponSystem>();
        }

        public void StartMatch()
        {
            ClearMatch();
            CurrentMap = MapBuilder.Build(Settings.MapTheme, transform);

            Player.transform.position = CurrentMap.PlayerSpawn;
            Player.Respawn(CurrentMap.PlayerSpawn);
            Player.ApplyMovementSettings(Settings);
            Player.PlayerCamera.transform.localPosition = new Vector3(0f, 1.7f, 0f);
            Player.PlayerCamera.gameObject.SetActive(true);
            Weapons.Setup(null, Player, Player.PlayerCamera, Hud);
            Weapons.ResetStats();

            SpawnBots();

            Kills = 0;
            Deaths = 0;
            BestStreak = 0;
            Player.Kills = 0;
            Player.Deaths = 0;
            Player.CurrentStreak = 0;
            MatchTime = 0f;
            matchStartTime = Time.time;

            matchEnded = false;
            State = RebornGameState.Playing;
            Hud.SetMinimapData(CurrentMap);
            Hud.SetHudVisible(true);
            GunSoundPreview.RefreshHud();
            Hud.SetMenuVisible(false);
            Hud.SetTabVisible(false);
            Hud.SetDeathVisible(false);
            if (RebornWeaponPanel.Instance != null) RebornWeaponPanel.Instance.Hide();
            if (RebornCrosshairPanel.Instance != null) RebornCrosshairPanel.Instance.Hide();
            Hud.RefreshHealth(Player.Health, Player.MaxHealth);
            Hud.UpdateMapName(CurrentMap.MapName);
            Hud.UpdateKills(0, 0);
            Hud.UpdateMenuStatus("");

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        public void BackToMenu()
        {
            if (Builder != null) Builder.ResetBuildMode();
            ClearMatch();
            State = RebornGameState.Menu;
            if (RebornWeaponPanel.Instance != null) RebornWeaponPanel.Instance.Hide();
            if (RebornCrosshairPanel.Instance != null) RebornCrosshairPanel.Instance.Hide();
            if (RebornMovementPanel.Instance != null) RebornMovementPanel.Instance.Hide();
            Hud.SetHudVisible(false);
            Hud.SetMenuVisible(true);
            Hud.SetTabVisible(false);
            Hud.SetDeathVisible(false);
            Hud.RefreshMenuControls(Settings);
            Hud.UpdateMenuStatus("已返回主菜单");
            if (Player != null && Player.PlayerCamera != null)
            {
                Player.PlayerCamera.gameObject.SetActive(false);
            }
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            smokeMode = HasCommandLineArg("-reborn-smoke");
            smokeWinMode = HasCommandLineArg("-reborn-smoke-win");
        }

        public void OpenTab()
        {
            State = RebornGameState.Paused;
            Hud.SetTabVisible(true);
            Hud.RefreshMenuControls(Settings);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            smokeMode = HasCommandLineArg("-reborn-smoke");
            smokeWinMode = HasCommandLineArg("-reborn-smoke-win");
        }

        public void ResumeFromTab()
        {
            State = RebornGameState.Playing;
            Hud.SetTabVisible(false);
            if (RebornMovementPanel.Instance != null) RebornMovementPanel.Instance.Hide();
            if (RebornWeaponPanel.Instance != null) RebornWeaponPanel.Instance.Hide();
            if (RebornCrosshairPanel.Instance != null) RebornCrosshairPanel.Instance.Hide();
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        public void ToggleWeaponPanel()
        {
            RebornWeaponPanel panel = RebornWeaponPanel.Instance;
            if (panel == null) return;
            if (panel.IsOpen)
            {
                panel.Hide();
                Hud.SetTabVisible(false);
                if (State == RebornGameState.Paused)
                {
                    State = RebornGameState.Playing;
                    Cursor.lockState = CursorLockMode.Locked;
                    Cursor.visible = false;
                }
            }
            else
            {
                panel.Show();
                Hud.SetTabVisible(false);
                if (State == RebornGameState.Playing)
                {
                    State = RebornGameState.Paused;
                    Cursor.lockState = CursorLockMode.None;
                    Cursor.visible = true;
                }
            }
        }

        public void OnPlayerDied()
        {
            matchEnded = true;
            State = RebornGameState.Dead;
            Deaths++;
            Hud.ShowDeathScreen(Kills, Deaths, BestStreak, Weapons != null ? Weapons.ShotsFired : 0, Weapons != null ? Weapons.ShotsHit : 0, MatchTime);
            Hud.SetScopeActive(false);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            smokeMode = HasCommandLineArg("-reborn-smoke");
            smokeWinMode = HasCommandLineArg("-reborn-smoke-win");
        }

        public void OnAllBotsDefeated()
        {
            matchEnded = true;
            State = RebornGameState.Dead;
            Hud.ShowVictoryScreen(Kills, Deaths, BestStreak, Weapons != null ? Weapons.ShotsFired : 0, Weapons != null ? Weapons.ShotsHit : 0, MatchTime);
            Hud.SetScopeActive(false);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            smokeMode = HasCommandLineArg("-reborn-smoke");
            smokeWinMode = HasCommandLineArg("-reborn-smoke-win");
        }

        public void OnBotKilled(RebornBotController bot)
        {
            Kills++;
            Player.CurrentStreak++;
            if (Player.CurrentStreak > BestStreak) BestStreak = Player.CurrentStreak;
            Hud.UpdateKills(Kills, Player.CurrentStreak);
        }

        public void SetMap(int index)
        {
            Settings.mapTheme = Mathf.Clamp(index, 0, 2);
            Hud.RefreshMenuControls(Settings);
            if (State == RebornGameState.Playing || State == RebornGameState.Paused)
            {
                StartMatch();
            }
        }

        public void ChangeBotCount(int delta)
        {
            Settings.botCount = Mathf.Clamp(Settings.botCount + delta, 0, 12);
            Hud.RefreshMenuControls(Settings);
            if (State == RebornGameState.Playing || State == RebornGameState.Paused)
            {
                StartMatch();
            }
        }

        public void CycleMode()
        {
            Settings.botMode = (Settings.botMode + 1) % 4;
            Hud.RefreshMenuControls(Settings);
            if (State == RebornGameState.Playing || State == RebornGameState.Paused)
            {
                StartMatch();
            }
        }

        public void SaveSettings()
        {
            RebornSave.Save(Settings);
            Hud.UpdateMenuStatus("设置已保存到本地存档");
        }

        private void SpawnBots()
        {
            foreach (RebornBotController old in bots)
            {
                if (old != null) Destroy(old.gameObject);
            }
            bots.Clear();

            int total = Settings.botCount;
            if (Settings.includeHeavy && total > 0)
            {
                total++;
            }
            botTotal = total;
            Debug.Log("REBORN_BOT_SPAWN requested=" + Settings.botCount + " total=" + total);

            for (int i = 0; i < total; i++)
            {
                Vector3 spawn = PickBotSpawn(i, total);
                GameObject botGo = new GameObject("Bot_" + i);
                botGo.transform.position = spawn;
                RebornBotController bot = botGo.AddComponent<RebornBotController>();
                bool heavy = Settings.includeHeavy && i == 0;
                bot.Setup(CurrentMap, spawn, Settings.BotMode, heavy, Player);
                bots.Add(bot);
            }
        }

        private Vector3 PickBotSpawn(int index, int total)
        {
            if (CurrentMap != null && CurrentMap.BotSpawns != null && CurrentMap.BotSpawns.Count > 0)
            {
                if (shuffledSpawns.Count == 0)
                {
                    shuffledSpawns = new List<Vector3>();
                    for (int k = 0; k < CurrentMap.BotSpawns.Count; k++)
                    {
                        if (!IsInsideBuilding(CurrentMap.BotSpawns[k])) shuffledSpawns.Add(CurrentMap.BotSpawns[k]);
                    }
                    for (int k = shuffledSpawns.Count - 1; k > 0; k--)
                    {
                        int j = Random.Range(0, k + 1);
                        Vector3 tmp = shuffledSpawns[k];
                        shuffledSpawns[k] = shuffledSpawns[j];
                        shuffledSpawns[j] = tmp;
                    }
                }
                if (shuffledSpawns.Count > 0)
                {
                    if (index < shuffledSpawns.Count) return shuffledSpawns[index];
                    return PickRandomOpenSpawn();
                }
            }
            return PickRandomOpenSpawn();
        }

        private Vector3 PickRandomOpenSpawn()
        {
            if (CurrentMap != null)
            {
                Bounds b = CurrentMap.ArenaBounds;
                if (b.size.sqrMagnitude > 1f)
                {
                    for (int attempt = 0; attempt < 20; attempt++)
                    {
                        float x = Random.Range(b.min.x + 8f, b.max.x - 8f);
                        float z = Random.Range(b.min.z + 8f, b.max.z - 8f);
                        Vector3 candidate = new Vector3(x, 0.5f, z);
                        if (IsInsideBuilding(candidate)) continue;
                        if (NavMesh.SamplePosition(candidate, out NavMeshHit navHit, 30f, NavMesh.AllAreas))
                        {
                            candidate.y = navHit.position.y + 0.1f;
                        }
                        return candidate;
                    }
                    return CurrentMap.PlayerSpawn + new Vector3(Random.Range(-8f, 8f), 0f, Random.Range(-8f, 8f));
                }
            }
            return new Vector3(Random.Range(-80f, 80f), 0.5f, Random.Range(-50f, 50f));
        }

        private static bool IsInsideBuilding(Vector3 point)
        {
            MapData map = RebornGameManager.Instance != null ? RebornGameManager.Instance.CurrentMap : null;
            if (map == null || map.BuildingRects == null) return false;
            for (int i = 0; i < map.BuildingRects.Count; i++)
            {
                Vector4 r = map.BuildingRects[i];
                float hx = r.z * 0.5f + 1.2f;
                float hz = r.w * 0.5f + 1.2f;
                if (Mathf.Abs(point.x - r.x) < hx && Mathf.Abs(point.z - r.y) < hz) return true;
            }
            return false;
        }

        private void ClearMatch()
        {
            if (CurrentMap != null && CurrentMap.Root != null)
            {
                Destroy(CurrentMap.Root);
            }
            foreach (RebornBotController bot in bots)
            {
                if (bot != null) Destroy(bot.gameObject);
            }
            bots.Clear();
            botTotal = 0;
            shuffledSpawns.Clear();
            CurrentMap = null;
            if (Weapons != null) Weapons.ForceReloadCancel();
        }
    }
}
