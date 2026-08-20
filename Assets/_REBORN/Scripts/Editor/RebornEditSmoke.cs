using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Reborn.EditorTools
{
    public static class RebornEditSmoke
    {
        public static void Run()
        {
            string resultPath = Path.Combine(Application.dataPath, "../Logs/edit_smoke_result.txt");
            try
            {
                Camera cam = new GameObject("SmokeCamera", typeof(Camera)).GetComponent<Camera>();
                cam.tag = "MainCamera";
                cam.fieldOfView = 70f;

                GameObject playerGo = new GameObject("SmokePlayer");
                playerGo.AddComponent<CharacterController>();
                RebornPlayer player = playerGo.AddComponent<RebornPlayer>();
                player.Setup(new Vector3(0f, 0f, 0f), 100f, cam);

                RebornUI ui = new GameObject("SmokeUI").AddComponent<RebornUI>();
                ui.Build();

                WeaponSystem ws = playerGo.AddComponent<WeaponSystem>();
                ws.Setup(null, player, cam, ui);

                MapData map = MapBuilder.Build(RebornMapTheme.City, new GameObject("SmokeMap").transform);
                if (map == null || map.Root == null) throw new Exception("Map build returned null");

                GameObject botGo = new GameObject("SmokeBot");
                RebornBotController bot = botGo.AddComponent<RebornBotController>();
                bot.Setup(map, new Vector3(5f, 0f, 5f), RebornBotMode.Patrol, false, player);
                bot.UpdateBot();

                ui.SetMinimapData(map);
                ui.UpdateMinimap(Vector3.zero, 0f, 1);
                ui.RefreshHealth(50, 100);
                ui.SetCrosshair(Color.green, 0.5f);
                ui.ShowHitMarker(false);
                ui.UpdateMenuStatus("smoke");

                File.WriteAllText(resultPath, "SMOKE_OK");
                Debug.Log("REBORN_EDIT_SMOKE_OK");
            }
            catch (Exception e)
            {
                File.WriteAllText(resultPath, "SMOKE_FAIL|" + e);
                Debug.LogError("REBORN_EDIT_SMOKE_FAIL|" + e);
            }
            EditorApplication.Exit(0);
        }
    }
}