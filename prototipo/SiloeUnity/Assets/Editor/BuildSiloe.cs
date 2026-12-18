using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine.Rendering;
using System.IO;

public static class BuildSiloe {
    public static void Android() {
        IconoPatio.Configurar();
        PruebasNegocio.Ejecutar();
        PruebasFluidez.Ejecutar();
        PruebasDomino.Ejecutar();
        PruebasRetos.Ejecutar();
        PruebasSala.Ejecutar();
        PruebasBillar.Ejecutar();
        PruebasParques.Ejecutar();
        PruebasTalento.Ejecutar();
        PruebasPasaporte.Ejecutar();
        PruebasLiga.Ejecutar();
        BalanceSiloe.Medir();
        PruebasVerbena.Ejecutar();
        PruebasTiro.Verificar();
        PruebasSapo.Ejecutar();
        PruebasLigaSapo.Ejecutar();
        PruebasGrada.Ejecutar();
        PruebasSonido.Ejecutar();
        const string path = "Assets/Patio.unity";
        if (!File.Exists(path)) {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            EditorSceneManager.SaveScene(scene,path);
        }
        EditorBuildSettings.scenes = new[]{new EditorBuildSettingsScene(path,true)};
        PlayerSettings.companyName = "Juegos de casa";
        PlayerSettings.productName = "De Patio en Patio";
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android,"co.juegosdecasa.siloe.prueba");
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
        PlayerSettings.Android.targetSdkVersion = (AndroidSdkVersions)36;
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android,ScriptingImplementation.IL2CPP);
        PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android,false);
        PlayerSettings.SetGraphicsAPIs(BuildTarget.Android,new[]{GraphicsDeviceType.OpenGLES3});
        PlayerSettings.colorSpace=ColorSpace.Gamma;
        // La escena se monta en ejecución. Conservar los tipos nativos de la interfaz IMGUI.
        PlayerSettings.stripEngineCode=false;
        PlayerSettings.Android.startInFullscreen=true;
        PlayerSettings.Android.fullscreenMode=FullScreenMode.FullScreenWindow;
        PlayerSettings.Android.renderOutsideSafeArea=true;
        PlayerSettings.SplashScreen.show=false;
        bool ensayo=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-ensayoBundle")>=0;
        EditorUserBuildSettings.buildAppBundle=ensayo;
        Directory.CreateDirectory("Build");
        AssetDatabase.SaveAssets();
        var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions {
            scenes=new[]{path},locationPathName=ensayo?"Build/Ensayo-local.aab":"Build/Tejo-Siloe.apk",
            target=BuildTarget.Android, options=BuildOptions.None
        });
        EditorUserBuildSettings.buildAppBundle=false;
        if(report.summary.result!=BuildResult.Succeeded)throw new BuildFailedException(report.summary.result.ToString());
    }
}
