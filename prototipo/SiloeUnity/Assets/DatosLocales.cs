using UnityEngine;

// Los ensayos usan el mismo código de guardado con un almacén en memoria.
// Se descarta al cerrar cada reproductor de pruebas, incluso si una prueba falla.
internal static class DatosLocales {
#if PRUEBA_PATIO && UNITY_STANDALONE_WIN
    static readonly System.Collections.Generic.Dictionary<string,object> memoria=new System.Collections.Generic.Dictionary<string,object>();
    public static int GetInt(string k,int defecto=0)=>memoria.TryGetValue(k,out var v) && v is int n?n:defecto;
    public static string GetString(string k,string defecto="")=>memoria.TryGetValue(k,out var v) && v is string s?s:defecto;
    public static void SetInt(string k,int valor)=>memoria[k]=valor;
    public static void SetString(string k,string valor)=>memoria[k]=valor;
    public static void Save(){}
#else
    public static int GetInt(string k,int defecto=0)=>PlayerPrefs.GetInt(k,defecto);
    public static string GetString(string k,string defecto="")=>PlayerPrefs.GetString(k,defecto);
    public static void SetInt(string k,int valor)=>PlayerPrefs.SetInt(k,valor);
    public static void SetString(string k,string valor)=>PlayerPrefs.SetString(k,valor);
    public static void Save()=>PlayerPrefs.Save();
#endif
}
