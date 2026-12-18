// Copied into Project/Assets/Editor at build time.
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class BuildArm64
{
    public static void Build()
    {
        PlayerSettings.companyName = "DVloper";
        PlayerSettings.productName = "Granny";
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.dvloper.granny");
        PlayerSettings.bundleVersion = "1.0";
        PlayerSettings.Android.bundleVersionCode = 1;
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64 | AndroidArchitecture.ARMv7;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel19;
        PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
        PlayerSettings.SetApiCompatibilityLevel(BuildTargetGroup.Android, ApiCompatibilityLevel.NET_2_0);
        PlayerSettings.stripEngineCode = false;
        PlayerSettings.SetManagedStrippingLevel(BuildTargetGroup.Android, ManagedStrippingLevel.Disabled);
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
        PlayerSettings.allowedAutorotateToLandscapeLeft = true;
        PlayerSettings.allowedAutorotateToLandscapeRight = true;
        PlayerSettings.allowedAutorotateToPortrait = false;
        PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
        EditorUserBuildSettings.androidBuildSystem = AndroidBuildSystem.Gradle;

        string[] scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
        if (scenes.Length == 0)
            scenes = Directory.GetFiles("Assets", "*.unity", SearchOption.AllDirectories).OrderBy(p => p).ToArray();
        Debug.Log("[BuildArm64] scenes: " + string.Join(", ", scenes));

        Directory.CreateDirectory("../out");
        BuildReport r = BuildPipeline.BuildPlayer(scenes, "../out/Granny_1.0_arm64.apk", BuildTarget.Android, BuildOptions.None);
        Debug.Log("[BuildArm64] result: " + r.summary.result + " errors=" + r.summary.totalErrors);
        foreach (var step in r.steps)
            foreach (var m in step.messages)
                if (m.type == LogType.Error || m.type == LogType.Exception)
                    Debug.Log("[BuildArm64][ERR] " + m.content);
        EditorApplication.Exit(r.summary.result == BuildResult.Succeeded ? 0 : 1);
    }
}
