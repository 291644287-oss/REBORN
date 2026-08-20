using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Reborn.EditorTools
{
    public static class RebornSmokeTest
    {
        private const string ScenePath = "Assets/_REBORN/Scenes/REBORN_Main.unity";
        private static bool started;
        private static int frames;
        private static readonly List<string> Errors = new List<string>();

        public static void Run()
        {
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            Application.logMessageReceived += OnLog;
            EditorApplication.update += OnUpdate;
            EditorApplication.isPlaying = true;
        }

        private static void OnLog(string condition, string stackTrace, LogType type)
        {
            if (type == LogType.Error || type == LogType.Exception)
            {
                Errors.Add(condition);
            }
        }

        private static void OnUpdate()
        {
            if (EditorApplication.isPlaying && !started)
            {
                started = true;
                frames = 0;
            }

            if (!EditorApplication.isPlaying)
            {
                if (started)
                {
                    EditorApplication.update -= OnUpdate;
                    Application.logMessageReceived -= OnLog;
                    string result = Errors.Count == 0 ? "SMOKE_OK" : "SMOKE_FAIL|" + string.Join("||", Errors.ToArray());
                    File.WriteAllText(Path.Combine(Application.dataPath, "../Logs/smoke_result.txt"), result);
                    Debug.Log(result);
                    EditorApplication.Exit(Errors.Count == 0 ? 0 : 1);
                }
                return;
            }

            frames++;
            if (frames == 20)
            {
                RebornGameManager mgr = Object.FindFirstObjectByType<RebornGameManager>();
                if (mgr != null)
                {
                    mgr.StartMatch();
                }
            }
            if (frames >= 600)
            {
                EditorApplication.isPlaying = false;
            }
        }
    }
}