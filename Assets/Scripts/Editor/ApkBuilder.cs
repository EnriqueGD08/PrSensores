using UnityEditor;
using UnityEngine;

public static class ApkBuilder
{
    public static void BuildAll() { PracticeBuilder.Build(); Build(); }

    [MenuItem("Practica/Compilar APK")]
    public static void Build()
    {
        PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Android, "com.interfaces.sensores");
        PlayerSettings.productName = "PrSensores";
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
        PlayerSettings.SetScriptingBackend(UnityEditor.Build.NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        System.IO.Directory.CreateDirectory("Builds");
        var opts = new BuildPlayerOptions {
            scenes = new[] { "Assets/Scenes/Sensores.unity", "Assets/Scenes/Personaje.unity" },
            locationPathName = "Builds/PrSensores.apk",
            target = BuildTarget.Android,
            targetGroup = BuildTargetGroup.Android };
        var r = BuildPipeline.BuildPlayer(opts);
        Debug.Log("APK: " + r.summary.result + " " + r.summary.totalSize + " bytes, errores " + r.summary.totalErrors);
    }
}

public static class FullBuild
{
    public static void Run() { PracticeBuilder.Build(); ApkBuilder.Build(); }
}
