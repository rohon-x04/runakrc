using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace RunakRC.EditorTools
{
    /// <summary>One-click project setup + Android build. Used by the menu (RunakRC > Prepare Project)
    /// and by the GitHub Action (buildMethod RunakRC.EditorTools.BuildScript.BuildAndroid).</summary>
    public static class BuildScript
    {
        const string ScenePath = "Assets/Scenes/Main.scene";

        [MenuItem("RunakRC/Prepare Project")]
        public static void Prepare()
        {
            CreateMaterials();
            CreateScene();
            ApplySettings();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        static void MakeMat(string name, string shader)
        {
            string path = "Assets/Resources/Mats/" + name + ".mat";
            if (AssetDatabase.LoadAssetAtPath<Material>(path) != null) return;
            Shader s = Shader.Find(shader);
            if (s == null) { Debug.LogError("Shader not found: " + shader); s = Shader.Find("Standard"); }
            AssetDatabase.CreateAsset(new Material(s), path);
        }

        static void CreateMaterials()
        {
            Directory.CreateDirectory("Assets/Resources/Mats");
            MakeMat("Lit", "Standard");
            MakeMat("Unlit", "Unlit/Color");
            MakeMat("Add", "Legacy Shaders/Particles/Additive");
            MakeMat("UnlitTex", "Unlit/Texture");
            MakeMat("Terrain", "Nature/Terrain/Diffuse");
        }

        static void CreateScene()
        {
            Directory.CreateDirectory("Assets/Scenes");
            // The whole game is created at runtime by RunakRC.Game (RuntimeInitializeOnLoadMethod),
            // so the scene is intentionally empty.
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        }

        static void ApplySettings()
        {
            PlayerSettings.companyName = "RunakRC";
            PlayerSettings.productName = "RunakRC";
            PlayerSettings.bundleVersion = "1.0";
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.rohonx04.runakrc");
            try
            {
                AssetDatabase.ImportAsset("Assets/Resources/AppIcon.png");
                Texture2D icon = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Resources/AppIcon.png");
                if (icon != null) PlayerSettings.SetIcons(UnityEditor.Build.NamedBuildTarget.Unknown, new[] { icon }, IconKind.Application);
            }
            catch (Exception e) { Debug.LogWarning("RunakRC: could not set app icon: " + e.Message); }
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel24;
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARMv7 | AndroidArchitecture.ARM64;
            PlayerSettings.SetManagedStrippingLevel(BuildTargetGroup.Android, ManagedStrippingLevel.Low);
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[] { GraphicsDeviceType.OpenGLES3 });
            PlayerSettings.colorSpace = ColorSpace.Gamma;   // cheaper on mid-range phones
            PlayerSettings.gpuSkinning = true;
            PlayerSettings.stripEngineCode = true;
        }

        public static void BuildAndroid() { Build(false); }
        public static void BuildAndroidAab() { Build(true); }

        static void Build(bool aab)
        {
            Prepare();
            string ext = aab ? ".aab" : ".apk";
            string path = "build/Android/RunakRC" + ext;
            string[] args = Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length - 1; i++)
                if (args[i] == "-customBuildPath") path = args[i + 1];
            if (!path.EndsWith(ext, StringComparison.OrdinalIgnoreCase)) path = Path.Combine(path, "RunakRC" + ext);
            Directory.CreateDirectory(Path.GetDirectoryName(path));

            EditorUserBuildSettings.buildAppBundle = aab;
            EditorUserBuildSettings.androidBuildSystem = AndroidBuildSystem.Gradle;
            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);

            BuildPlayerOptions o = new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = path,
                target = BuildTarget.Android,
                options = BuildOptions.None
            };
            BuildReport r = BuildPipeline.BuildPlayer(o);
            Debug.Log("RunakRC build: " + r.summary.result + " -> " + path);
            if (r.summary.result != BuildResult.Succeeded) EditorApplication.Exit(1);
        }
    }
}
