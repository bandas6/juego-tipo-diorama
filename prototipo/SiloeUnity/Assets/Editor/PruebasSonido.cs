using UnityEngine;
using Golpe=Tiro.Golpe;

public static class PruebasSonido {
    static void Verificar(bool valor,string mensaje){
        if(!valor)throw new System.Exception("Audio: "+mensaje);
    }
    static void Revisar(string nombre,bool gesto=false){
        var clip=Resources.Load<AudioClip>("Audio/"+nombre);
        Verificar(clip && clip.length>.1f && clip.channels==1,nombre);
        if(gesto)Verificar(clip.length<1.3f,"gesto demasiado largo "+nombre);
    }
    public static void Ejecutar(){
        foreach(string nombre in Sonidos.Ciclo){
            var fondo=Resources.Load<AudioClip>(nombre);
            Verificar(fondo && fondo.channels==1 && fondo.length>17.9f,nombre);
        }
        for(int s=0;s<=180;s++){
            var luz=Tejo.LuzDelMapa(s);
            Verificar(luz.x>=0 && luz.y>=0 && luz.x+luz.y<=1.001f,"mezcla de luz");
        }
        Verificar(Tejo.LuzDelMapa(75)==Vector2.right && Tejo.LuzDelMapa(124)==Vector2.up && Tejo.LuzDelMapa(180)==Vector2.zero,"ciclo del mapa");
        foreach(string n in Sonidos.Efectos)Revisar(n);
        for(int i=0;i<Tejo.Nombres.Length;i++)Revisar("Turno"+i,true);
        Verificar(Resources.LoadAll<AudioClip>("Audio").Length==Sonidos.Efectos.Length+7*Tejo.Nombres.Length,"banco inesperado");
        foreach(Golpe g in System.Enum.GetValues(typeof(Golpe))){
            if(g!=Golpe.Ninguno)Revisar(g.ToString());
        }
        string[] actores=Sonidos.Actores;
        Verificar(actores.Length==Tejo.Nombres.Length,"elenco");
        var variantes=new Sonidos.Variantes();
        Verificar(variantes.Elegir("FlacoFiesta")=="FlacoFiesta","primer festejo");
        Verificar(variantes.Elegir("MonoFiesta")=="MonoFiesta","otro personaje");
        Verificar(variantes.Elegir("FlacoPena")=="FlacoPena","otro gesto");
        Verificar(variantes.Elegir("FlacoFiesta")=="FlacoFiesta2","segundo festejo");
        Verificar(variantes.Elegir("FlacoFiesta")=="FlacoFiesta","repetir ciclo");
        for(int i=0;i<actores.Length;i++){
            int turno=i%2;
            string actor=actores[i];
            foreach(string tipo in new[]{"Fiesta","Susto","Pena"}){
                Revisar(actor+tipo,true);
                Revisar(actor+tipo+"2",true);
            }
            Verificar(Sonidos.Elegir(0,0,Golpe.Bocin,6,i)==actor+"Fiesta","banco propio");
            if(i>=4)continue;
            Verificar(Sonidos.Elegir(i,1-turno,Golpe.Bocin,9)==actor+"Fiesta","moñona");
            Verificar(Sonidos.Elegir(i,turno,Golpe.Bocin,6)==actor+"Fiesta","embocinada");
            Verificar(Sonidos.Elegir(i,turno,Golpe.Borde,3)==actor+"Fiesta","mecha");
            Verificar(Sonidos.Elegir(i,1-turno,Golpe.Borde,3)==actor+"Susto","mecha rival");
            Verificar(Sonidos.Elegir(i,turno,Golpe.Piso,0)==actor+"Pena","piso");
            Verificar(Sonidos.Elegir(i,1-turno,Golpe.Piso,0)==null,"asentir");
            foreach(Golpe choque in new[]{Golpe.Borde,Golpe.Madera,Golpe.Tejo})
                Verificar(Sonidos.Elegir(i,turno,choque,0)==actor+(i%2==0?"Pena":"Susto"),"choque");
            Verificar(Sonidos.Elegir(i,turno,Golpe.Greda,0)==null,"greda");
        }
        for(int i=1;i<Sonidos.Fondos.Length;i++){
            var fondo=Resources.Load<AudioClip>(Sonidos.Fondos[i]);
            Verificar(fondo && fondo.channels==1 && Mathf.Abs(fondo.length-24)<.05f &&
                fondo.loadType==AudioClipLoadType.CompressedInMemory,Sonidos.Fondos[i]);
        }
        float[] duraciones={16*240f/103,40,18*240f/114,16*240f/108,40,36,32,38.4f,4.49f,1.095f,2.064f};
        foreach(Rocola.Pista p in System.Enum.GetValues(typeof(Rocola.Pista))){
            var pista=Resources.Load<AudioClip>("Musica/"+p);
            Verificar(pista && pista.channels==2 && Mathf.Abs(pista.length-duraciones[(int)p])<.05f,"duración o estéreo "+p);
            Verificar(pista.loadType==AudioClipLoadType.CompressedInMemory,"compresión "+p);
            Verificar(Rocola.Bucle(p)==((int)p<8),"bucle "+p);
        }
        Verificar(Rocola.Resultado(6,3)==Rocola.Pista.Victoria,"victoria");
        Verificar(Rocola.Resultado(1,9)==Rocola.Pista.Derrota,"derrota");
        Verificar(Rocola.Resultado(4,4)==Rocola.Pista.Empate,"empate");
        Verificar(Rocola.Siguiente(0,-1)==7 && Rocola.Siguiente(7,1)==0,"volver al principio");
        Debug.Log("Siloe OK: 12 efectos, 16 llamadas, 96 reacciones, 16 personajes, rocola, 8 canciones, 6 ambientes de barrio y 3 remates.");
    }
}
