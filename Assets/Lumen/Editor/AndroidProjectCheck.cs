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
            Validate();
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android ||
                !BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android, BuildTarget.Android))
                throw new InvalidOperationException("Run with -buildTarget Android.");
            if (PlayerSettings.Android.useCustomKeystore || EditorUserBuildSettings.buildAppBundle ||
                EditorUserBuildSettings.exportAsGoogleAndroidProject)
                throw new InvalidOperationException("Expected a local APK with debug signing.");

            const string path = "Builds/Android/LUMEN-M1.apk";
            System.IO.Directory.CreateDirectory("Builds/Android");
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { "Assets/Scenes/StoneAgePrototype.unity" },
                target = BuildTarget.Android,
                locationPathName = path,
                options = BuildOptions.None
            });
            if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded ||
                !System.IO.File.Exists(path))
                throw new InvalidOperationException($"Android build: {report.summary.result}");
            Debug.Log($"LUMEN APK: {path} ({report.summary.totalSize} bytes)");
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
