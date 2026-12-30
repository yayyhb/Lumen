using System;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Lumen.Editor
{
    public static class AndroidProjectCheck
    {
        public static void BuildTestApk()
        {
            BuildApk("Assets/Scenes/StoneAgePrototype.unity", "Builds/Android/LUMEN-M1.apk");
        }

        [MenuItem("LUMEN/Build M2 Android APK")]
        public static void BuildM2TestApk()
        {
            BuildApk("Assets/Scenes/StoneAgeZoneM2.unity", "Builds/Android/LUMEN-M2.apk");
        }

        [MenuItem("LUMEN/Build M4 Android APK")]
        public static void BuildM4TestApk()
        {
            BuildApk("Assets/Scenes/StoneAgeZoneM2.unity", "Builds/Android/LUMEN-M4.apk");
        }

        [MenuItem("LUMEN/Build M5 Android APK")]
        public static void BuildM5TestApk()
        {
            BuildApk("Assets/Scenes/StoneAgeZoneM2.unity", "Builds/Android/LUMEN-M5.apk");
        }

        [MenuItem("LUMEN/Build M7 Android APK")]
        public static void BuildM7TestApk()
        {
            BuildApk("Assets/Scenes/StoneAgeZoneM2.unity", "Builds/Android/LUMEN-M7.apk");
        }

        [MenuItem("LUMEN/Build M6 Android APK")]
        public static void BuildM6TestApk()
        {
            BuildApk("Assets/Scenes/StoneAgeZoneM2.unity", "Builds/Android/LUMEN-M6.apk");
        }

        static void BuildApk(string scenePath, string outputPath)
        {
            Validate();
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android ||
                !BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android, BuildTarget.Android))
                throw new InvalidOperationException("Run with -buildTarget Android.");
            if (PlayerSettings.Android.useCustomKeystore || EditorUserBuildSettings.buildAppBundle ||
                EditorUserBuildSettings.exportAsGoogleAndroidProject)
                throw new InvalidOperationException("Expected a local APK with debug signing.");
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(scenePath) == null)
                throw new InvalidOperationException($"Missing scene: {scenePath}");

            System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(outputPath));
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { scenePath },
                target = BuildTarget.Android,
                locationPathName = outputPath,
                options = BuildOptions.None
            });
            if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded ||
                !System.IO.File.Exists(outputPath))
                throw new InvalidOperationException($"Android build: {report.summary.result}");
            Debug.Log($"LUMEN APK: {outputPath} ({report.summary.totalSize} bytes)");
        }

        [MenuItem("LUMEN/Check Android Settings")]
        public static void Validate()
        {
            if (PlayerSettings.defaultInterfaceOrientation != UIOrientation.AutoRotation ||
                PlayerSettings.allowedAutorotateToPortrait ||
                PlayerSettings.allowedAutorotateToPortraitUpsideDown ||
                !PlayerSettings.allowedAutorotateToLandscapeLeft ||
                !PlayerSettings.allowedAutorotateToLandscapeRight)
                throw new InvalidOperationException("Expected landscape rotation in both directions.");

            if (PlayerSettings.GetScriptingBackend(NamedBuildTarget.Android) != ScriptingImplementation.IL2CPP ||
                PlayerSettings.Android.targetArchitectures != AndroidArchitecture.ARM64)
                throw new InvalidOperationException("Expected Android ARM64 with IL2CPP.");

            var pipeline = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(
                "Assets/Settings/Mobile_RPAsset.asset");
            if (pipeline == null || pipeline.rendererDataList.Length == 0 || pipeline.rendererDataList[0] == null)
                throw new InvalidOperationException("Mobile URP asset or renderer missing.");

            bool supported = BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android, BuildTarget.Android);
            Debug.Log($"LUMEN Android settings OK. Android build support: {supported}. Active target: {EditorUserBuildSettings.activeBuildTarget}.");
        }
    }
}
