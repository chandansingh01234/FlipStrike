using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace FlipStrike.EditorTools
{
    /// <summary>
    /// WebGL build for hosting on Unity Play / itch.io / GitHub Pages.
    /// 1920x1080 canvas, compression disabled (loads on any static host without server headers).
    /// Menu: Flip Strike/Build WebGL. CLI: unity build --target WebGL --execute-method FlipStrike.EditorTools.WebGLBuild.BuildFromCli
    /// </summary>
    public static class WebGLBuild
    {
        public const string DefaultOutput = "Builds/WebGL";

        [MenuItem("Flip Strike/Apply WebGL Player Settings")]
        public static void ApplySettings()
        {
            PlayerSettings.productName = "Flip Strike";
            PlayerSettings.companyName = "Flip Strike";
            PlayerSettings.defaultWebScreenWidth = 1920;
            PlayerSettings.defaultWebScreenHeight = 1080;
            PlayerSettings.runInBackground = true;
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
            PlayerSettings.WebGL.decompressionFallback = false;
            PlayerSettings.WebGL.dataCaching = true;
            PlayerSettings.WebGL.nameFilesAsHashes = false;
            PlayerSettings.WebGL.template = "APPLICATION:Default"; // includes the fullscreen button
            AssetDatabase.SaveAssets();
        }

        [MenuItem("Flip Strike/Build WebGL")]
        public static void BuildMenu() => Build(DefaultOutput);

        /// <summary>Entry point for `unity build --execute-method`; honours -buildOutput.</summary>
        public static void BuildFromCli()
        {
            string output = DefaultOutput;
            var args = Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length - 1; i++)
                if (args[i] == "-buildOutput") output = args[i + 1];
            var report = Build(output);
            if (Application.isBatchMode)
                EditorApplication.Exit(report.summary.result == BuildResult.Succeeded ? 0 : 1);
        }

        public static BuildReport Build(string output)
        {
            ApplySettings();
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.WebGL)
                EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.WebGL, BuildTarget.WebGL);

            Directory.CreateDirectory(output);
            var options = new BuildPlayerOptions
            {
                scenes = new[] { "Assets/_Project/Scenes/Main.unity" },
                locationPathName = output,
                target = BuildTarget.WebGL,
                targetGroup = BuildTargetGroup.WebGL,
                options = BuildOptions.None
            };
            var report = BuildPipeline.BuildPlayer(options);
            Debug.Log($"Flip Strike WebGL build: {report.summary.result}, {report.summary.totalSize / (1024f * 1024f):0.0} MB, " +
                      $"{report.summary.totalTime.TotalSeconds:0}s -> {Path.GetFullPath(output)}");
            return report;
        }
    }
}
