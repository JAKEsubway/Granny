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
        SetupAndroidTools();

        string[] scenes = { "Assets/1_Scenes/Menu.unity", "Assets/1_Scenes/Scene.unity", "Assets/1_Scenes/EndScene.unity" };
        EditorBuildSettings.scenes = scenes.Select(x => new EditorBuildSettingsScene(x, true)).ToArray();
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

    static string FirstDir(params string[] c)
    {
        foreach (var d in c) if (!string.IsNullOrEmpty(d) && Directory.Exists(d)) return d;
        return null;
    }

    static void SetupAndroidTools()
    {
        string pe = Path.Combine(EditorApplication.applicationContentsPath, "PlaybackEngines/AndroidPlayer");
        string sdk = FirstDir(Path.Combine(pe, "SDK"), Environment.GetEnvironmentVariable("ANDROID_SDK_ROOT"), Environment.GetEnvironmentVariable("ANDROID_HOME"));
        string ndk = FirstDir(Path.Combine(pe, "NDK"), Environment.GetEnvironmentVariable("ANDROID_NDK_HOME"));
        string jdk = FirstDir(Path.Combine(pe, "OpenJDK"), Environment.GetEnvironmentVariable("JAVA_HOME"));
        Debug.Log("[BuildArm64] sdk=" + sdk + " ndk=" + ndk + " jdk=" + jdk);
        if (sdk != null) EditorPrefs.SetString("AndroidSdkRoot", sdk);
        if (ndk != null) EditorPrefs.SetString("AndroidNdkRoot", ndk);
        if (ndk != null) EditorPrefs.SetString("AndroidNdkRootR16b", ndk);
        if (jdk != null) EditorPrefs.SetString("JdkPath", jdk);
    }
}
