using UnityEngine;
public static class PruebasVerbena {
    static void Exigir(bool ok,string caso){
        if(!ok)throw new System.Exception("Verbena: "+caso);
    }
    public static void Ejecutar(){
        foreach(var n in new[]{"fondo","banderas","aviso","patio","titulo","jugar","revancha","boton","victoria","derrota","empate","corona","cambio","flecha","volver","listo","disco"})
            Exigir(Resources.Load<Texture2D>("Verbena/"+n),n);
        for(int i=0;i<Tejo.Nombres.Length;i++){
            foreach(var n in new[]{"cara","cinta","medalla"})
                Exigir(Resources.Load<Texture2D>("Verbena/"+n+i),n+i);
        }
        var r=new ResumenSiloe();
        r.Anotar(9,false);r.Anotar(6,false);r.Anotar(9,false);r.Anotar(6,false);r.Anotar(0,true);
        Exigir(r.Cantidad(0)==2 && r.Cantidad(1)==2 && r.Cantidad(2)==1 && r.Etiqueta(2)=="FUERA","partida de referencia");
        r.Reiniciar();
        r.Anotar(0,false);r.Mano();r.Anotar(0,false);r.Anotar(3,false);r.Anotar(6,false);r.Anotar(9,false);
        Exigir(r.Columnas==5 && r.Etiqueta(3)=="MANOS","punto por cercanía");
        for(int i=0;i<5;i++)Exigir(r.Cantidad(i)==1,"conteo");
        r.Reiniciar();
        for(int i=0;i<5;i++)r.Anotar(0,true);
        Exigir(r.Columnas==3 && r.Cantidad(0)==5 && r.Cantidad(1)==0 && r.Cantidad(2)==0,"revancha");
        Debug.Log("Verbena OK: recursos, cinco categorías, mano, revancha");
    }
}
