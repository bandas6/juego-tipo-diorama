using System;
using UnityEngine;

// Cada liga conserva dos copias dentro del almacenamiento privado del juego.
// Los datos de una versión anterior se aceptan y migran en el lector de cada liga.
public sealed class Respaldo {
    readonly string clave,duplicado,firma,anterior,firmaAnterior;
    // Solo se reutiliza la validación del último guardado si ambas lecturas y
    // el control coinciden exactamente. Una reparación siempre relee las copias.
    string confirmado;
    int controlConfirmado;
    public Respaldo(string clave){
        this.clave=clave;
        duplicado=clave+".copia";
        firma=clave+".control";
        anterior=clave+".anterior";
        firmaAnterior=clave+".anterior.control";
    }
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
    // Suma de control local para detectar cambios accidentales de dígitos en
    // archivos que todavía son JSON válido. Cero identifica guardados antiguos.
    static int Control(string json){
        unchecked{
            uint suma=2166136261u;
            for(int i=0;i<json.Length;i++)suma=(suma^json[i])*16777619u;
            return suma==0?1:(int)suma;
        }
    }
    public static Origen Elegir(string original,string copia,string anterior,out string limpio,int control=0,int previo=0){
        bool legible=Legible(original);
        if(legible && (control==0 || original==copia || Control(original)==control)){
            limpio=original;return Origen.Principal;
        }
        bool copiaValida=copia!=original && Legible(copia);
        if(copiaValida && (control==0 || Control(copia)==control)){
            limpio=copia;return Origen.Copia;
        }
        if(Legible(anterior) && (previo==0 || Control(anterior)==previo)){
            limpio=anterior;return Origen.Anterior;
        }
        // Si solo falló el dato de control y se perdió la otra copia, conservar
        // cualquier progreso legible. Las versiones más antiguas aún no tenían rutas.
        if(!legible && copiaValida){limpio=copia;return Origen.Copia;}
        limpio=original;
        return legible?Origen.Principal:Origen.Vacio;
    }
    string Recuperar(string actual,string copia,int control,out bool valido){
        if(confirmado!=null && control==controlConfirmado && actual==confirmado && copia==confirmado){
            valido=true;
            return actual;
        }
        var origen=Elegir(actual,copia,DatosLocales.GetString(anterior),out string json,
            control,DatosLocales.GetInt(firmaAnterior));
        valido=origen!=Origen.Vacio;
        if(origen==Origen.Copia || origen==Origen.Anterior){
            Recuperado=true;
            Debug.LogWarning("Se recuperó una copia local de "+clave);
        }
        return json;
    }
    public string Cargar(){
        return Recuperar(DatosLocales.GetString(clave),DatosLocales.GetString(duplicado),DatosLocales.GetInt(firma),out _);
    }
    public void Guardar(string json){
        bool repetido=confirmado!=null && json==confirmado;
        if(!repetido && !Legible(json))throw new ArgumentException("Perfil incompleto");
        string actual=DatosLocales.GetString(clave),copia=DatosLocales.GetString(duplicado);
        int control=DatosLocales.GetInt(firma),nuevo=repetido?controlConfirmado:Control(json);
        if(actual!=json || copia!=json || control!=nuevo){
            string previa=Recuperar(actual,copia,control,out bool valida);
            if(valida && previa!=json){
                DatosLocales.SetString(anterior,previa);
                DatosLocales.SetInt(firmaAnterior,previa==confirmado?controlConfirmado:Control(previa));
            }
            DatosLocales.SetString(duplicado,json);
            DatosLocales.SetString(clave,json);
            DatosLocales.SetInt(firma,nuevo);
        }
        DatosLocales.Save();
        confirmado=json;
        controlConfirmado=nuevo;
    }
}
