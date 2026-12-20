using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine.Rendering;
using System.IO;

public static class BuildSiloe {
    public const string PaqueteUSB="co.juegosdecasa.siloe.prueba";
    public const string PaquetePlay="com.bandsoft.depatioenpatio";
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
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android,PaqueteUSB);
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
        var args=System.Environment.GetCommandLineArgs();
        bool ensayo=System.Array.IndexOf(args,"-ensayoBundle")>=0;
        int indice=System.Array.IndexOf(args,"-codigoPlay");
        bool play=indice>=0;
        int codigo=0;
        if(play && (ensayo || indice+1>=args.Length || !int.TryParse(args[indice+1],out codigo) || codigo<1 || codigo>2100000000))
            throw new BuildFailedException("Indica un código de versión válido para Google Play");
        int previo=PlayerSettings.Android.bundleVersionCode;
        bool paqueteAnterior=EditorUserBuildSettings.buildAppBundle;
        string archivo=play?"Build/Play/DePatioEnPatio-"+codigo+"-sin-firma.aab":
            ensayo?"Build/Ensayo-local.aab":"Build/Tejo-Siloe.apk";
        Directory.CreateDirectory(Path.GetDirectoryName(archivo));
        try{
            if(play){
                PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android,PaquetePlay);
                PlayerSettings.Android.bundleVersionCode=codigo;
            }
            EditorUserBuildSettings.buildAppBundle=ensayo || play;
            AssetDatabase.SaveAssets();
            var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions {
                scenes=new[]{path},locationPathName=archivo,
                target=BuildTarget.Android, options=BuildOptions.None
            });
            if(report.summary.result!=BuildResult.Succeeded)throw new BuildFailedException(report.summary.result.ToString());
        }finally{
            EditorUserBuildSettings.buildAppBundle=paqueteAnterior;
            if(play){
                PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android,PaqueteUSB);
                PlayerSettings.Android.bundleVersionCode=previo;
                AssetDatabase.SaveAssets();
            }
        }
    }
}
