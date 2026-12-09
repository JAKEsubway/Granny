using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

// Command-line Android build used by .github/workflows/android.yml
// Also available in the editor menu: Build > Android APK (arm64 + armv7)
public static class MobileBuild
{
	[MenuItem("Build/Android APK (arm64 + armv7)")]
	public static void BuildAndroid()
	{
		string ws = Environment.GetEnvironmentVariable("GITHUB_WORKSPACE");
		if (string.IsNullOrEmpty(ws)) ws = Directory.GetCurrentDirectory();

		// Android NDK r16b (needed by IL2CPP in Unity 2018.2), downloaded by the workflow
		string ndk = Environment.GetEnvironmentVariable("GRANNY_NDK");
		if (string.IsNullOrEmpty(ndk)) ndk = Path.Combine(ws, "ndk/android-ndk-r16b");
		if (Directory.Exists(ndk))
		{
			EditorPrefs.SetString("AndroidNdkRoot", ndk);
			Debug.Log("[MobileBuild] NDK: " + ndk);
		}
		string sdk = Environment.GetEnvironmentVariable("ANDROID_SDK_ROOT") ?? Environment.GetEnvironmentVariable("ANDROID_HOME");
		if (!string.IsNullOrEmpty(sdk) && Directory.Exists(sdk)) EditorPrefs.SetString("AndroidSdkRoot", sdk);

		EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);

		PlayerSettings.companyName = "JAKEsubway";
		PlayerSettings.productName = "Granny";
		PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.jakesubway.granny");
		PlayerSettings.bundleVersion = "1.2";
		PlayerSettings.Android.bundleVersionCode = Math.Max(1, ParseInt(Environment.GetEnvironmentVariable("GITHUB_RUN_NUMBER")));
		PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
		PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARMv7 | AndroidArchitecture.ARM64;
		PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel19;
		PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
		PlayerSettings.Android.forceInternetPermission = false;
		PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
		PlayerSettings.allowedAutorotateToLandscapeLeft = true;
		PlayerSettings.allowedAutorotateToLandscapeRight = true;
		PlayerSettings.allowedAutorotateToPortrait = false;
		PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
		PlayerSettings.Android.preferredInstallLocation = AndroidPreferredInstallLocation.Auto;
		PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
		PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[] { UnityEngine.Rendering.GraphicsDeviceType.OpenGLES3, UnityEngine.Rendering.GraphicsDeviceType.OpenGLES2 });
		EditorUserBuildSettings.androidBuildSystem = AndroidBuildSystem.Gradle;
		EditorUserBuildSettings.exportAsGoogleAndroidProject = false;

		// Debug keystore (no signing secrets needed for sideloading)
		PlayerSettings.Android.useCustomKeystore = false;

		string[] scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
		string outDir = Path.Combine(ws, "build/Android");
		Directory.CreateDirectory(outDir);
		string apk = Path.Combine(outDir, "Granny.apk");

		var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
		{
			scenes = scenes,
			locationPathName = apk,
			target = BuildTarget.Android,
			options = BuildOptions.None
		});
		Debug.Log("[MobileBuild] result: " + report.summary.result + " size " + report.summary.totalSize);
		if (Application.isBatchMode)
			EditorApplication.Exit(report.summary.result == UnityEditor.Build.Reporting.BuildResult.Succeeded ? 0 : 1);
	}

	static int ParseInt(string s)
	{
		int v; return int.TryParse(s, out v) ? v : 1;
	}
}
