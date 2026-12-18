using System;
using UnityEngine;

// Cada liga conserva dos copias dentro del almacenamiento privado del juego.
// Los datos de una versión anterior se aceptan y migran en el lector de cada liga.
public static class Respaldo {
    public enum Origen { Principal, Copia, Anterior, Vacio }
    public static bool Recuperado{get;private set;}
    [Serializable] class Perfil {
        [Serializable] public class Progreso {
            public int victorias=0;
        }
        public Progreso[] rutas=null;
    }
    static bool Legible(string json){
        if(string.IsNullOrWhiteSpace(json) || json.Length>4000000)return false;
        string texto=json.Trim();
        if(!texto.StartsWith("{",StringComparison.Ordinal) || !texto.EndsWith("}",StringComparison.Ordinal))return false;
        try{
            var datos=JsonUtility.FromJson<Perfil>(texto);
            return datos?.rutas!=null && datos.rutas.Length>0;
        }catch(ArgumentException){return false;}
    }
    public static Origen Elegir(string original,string copia,string anterior,out string limpio){
        if(Legible(original)){limpio=original;return Origen.Principal;}
        if(Legible(copia)){limpio=copia;return Origen.Copia;}
        if(Legible(anterior)){limpio=anterior;return Origen.Anterior;}
        // Una versión muy antigua puede no tener el bloque de rutas todavía.
        limpio=original;
        return Origen.Vacio;
    }
    public static string Cargar(string clave){
        string actual=DatosLocales.GetString(clave,"");
        var origen=Elegir(actual,DatosLocales.GetString(clave+".copia",""),DatosLocales.GetString(clave+".anterior",""),out string json);
        if(origen==Origen.Copia || origen==Origen.Anterior){
            Recuperado=true;
            Debug.LogWarning("Se recuperó una copia local de "+clave);
        }
        return json;
    }
    public static void Guardar(string clave,string json){
        if(!Legible(json))throw new ArgumentException("Perfil incompleto");
        var previa=Cargar(clave);
        if(previa!=json && Legible(previa))DatosLocales.SetString(clave+".anterior",previa);
        DatosLocales.SetString(clave+".copia",json);
        DatosLocales.SetString(clave,json);
        DatosLocales.Save();
    }
}
