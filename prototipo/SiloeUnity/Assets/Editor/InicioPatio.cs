#if UNITY_ANDROID
using System.IO;
using System.Xml;
using UnityEditor.Android;
using UnityEditor.Build;

// La actividad de Unity sigue siendo la única entrada. El instalador actúa
// sobre el proyecto Gradle generado, tanto para la beta como para los AAB.
public sealed class InicioPatio : IPostGenerateGradleAndroidProject {
    public int callbackOrder=>110;
    public void OnPostGenerateGradleAndroidProject(string path){
        // El candidato queda sin firma. Ninguna clave pasa por el proyecto Unity.
        string gradle=Path.Combine(path,"../launcher/build.gradle");
        const string desactivar="android.buildTypes.release.signingConfig = null // PatioPlay";
        string texto=File.ReadAllText(gradle).Replace(desactivar,"").TrimEnd();
        bool play=UnityEditor.PlayerSettings.GetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Android)==BuildSiloe.PaquetePlay;
        if(play){
            if(!UnityEditor.EditorUserBuildSettings.buildAppBundle || !texto.Contains("applicationId \""+BuildSiloe.PaquetePlay+"\""))
                throw new BuildFailedException("Perfil de Google Play incoherente.");
            texto+="\n"+desactivar;
        }
        File.WriteAllText(gradle,texto+"\n");
        var raiz=Path.Combine(path,"src/main");
        var java=Path.Combine(raiz,"java/com/unity3d/player");
        var actividad=Path.Combine(java,"UnityPlayerGameActivity.java");
        var codigo=File.ReadAllText(actividad);
        const string baseInicio="super.onCreate(savedInstanceState);";
        const string inicio="EntradaPatio.mostrar(this);";
        if(!codigo.Contains(inicio)){
            if(!codigo.Contains(baseInicio))throw new BuildFailedException("Revisar el inicio de GameActivity para esta versión de Unity");
            File.WriteAllText(actividad,codigo.Replace(baseInicio,baseInicio+"\n        "+inicio));
        }
        File.Copy("Assets/Editor/EntradaPatio.java.txt",Path.Combine(java,"EntradaPatio.java"),true);
        string recursos=Path.Combine(raiz,"res");
        var arte=Path.Combine(recursos,"drawable-nodpi");
        Directory.CreateDirectory(arte);
        File.Copy("Assets/Resources/RotuloPatio.png",Path.Combine(arte,"tienda_patio.png"),true);
        File.Copy("Assets/Resources/SapoPatio.png",Path.Combine(arte,"sapo_patio.png"),true);
        foreach(bool moderno in new[]{false,true}){
            var carpeta=Path.Combine(recursos,moderno?"values-v31":"values");
            Directory.CreateDirectory(carpeta);
            string sistema=moderno?"<item name='android:windowSplashScreenBackground'>#27142D</item>":"";
            File.WriteAllText(Path.Combine(carpeta,"patio_inicio.xml"),
                "<resources><style name='InicioPatio' parent='@style/BaseUnityGameActivityTheme'>"+
                "<item name='android:windowBackground'>#27142D</item>"+sistema+"</style></resources>");
        }
        var xml=new XmlDocument();
        string manifiesto=Path.Combine(raiz,"AndroidManifest.xml");
        xml.Load(manifiesto);
        const string android="http://schemas.android.com/apk/res/android";
        var ns=new XmlNamespaceManager(xml.NameTable);
        ns.AddNamespace("android",android);
        var nodo=(XmlElement)xml.SelectSingleNode("/manifest/application/activity[@android:name='com.unity3d.player.UnityPlayerGameActivity']",ns);
        if(nodo==null)throw new BuildFailedException("No se encontró la actividad de inicio");
        nodo.SetAttribute("theme",android,"@style/InicioPatio");
        xml.Save(manifiesto);
        UnityEngine.Debug.Log("Inicio Android OK · tienda, sapo y tema nativo");
    }
}
#endif
