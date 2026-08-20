using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Reborn.EditorTools
{
    public static class RebornBuild
    {
        private const string ScenePath = "Assets/_REBORN/Scenes/REBORN_Main.unity";
        private const string OutputRoot = "Builds/REBORN_Win";

        [MenuItem("REBORN/构建 Windows 测试版")]
        public static void BuildWindows()
        {
            string output = Path.Combine(Application.dataPath, "../" + OutputRoot);
            Directory.CreateDirectory(output);
            string exe = Path.Combine(output, "REBORN.exe");

            PlayerSettings.productName = "REBORN 重生射击训练";
            BuildPlayerOptions options = new BuildPlayerOptions();
            options.scenes = new[] { ScenePath };
            options.locationPathName = exe;
            options.target = BuildTarget.StandaloneWindows64;
            options.options = BuildOptions.None;

            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result == BuildResult.Succeeded)
            {
                Debug.Log("REBORN_BUILD_OK " + exe);
            }
            else
            {
                Debug.LogError("REBORN_BUILD_FAIL " + report.summary.result);
                EditorApplication.Exit(1);
            }
        }
    }
}