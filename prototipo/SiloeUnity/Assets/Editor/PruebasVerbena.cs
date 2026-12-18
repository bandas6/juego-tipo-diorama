using UnityEngine;
public static class PruebasVerbena {
    static void Exigir(bool ok,string caso){
        if(!ok)throw new System.Exception("Verbena: "+caso);
    }
    public static void Ejecutar(){
        foreach(var n in new[]{"fondo","banderas","aviso","patio","titulo","jugar","revancha","boton","victoria","derrota","empate","corona","cambio","flecha","volver","listo","disco","casa","mapa","cali","llave","copa"})
            Exigir(Resources.Load<Texture2D>("Verbena/"+n),n);
        for(int i=0;i<Tejo.Nombres.Length;i++){
            foreach(var n in new[]{"cara","cinta","medalla"})
                Exigir(Resources.Load<Texture2D>("Verbena/"+n+i),n+i);
        }
        Exigir(Resources.Load<Shader>("Barrio"),"material de la ciudad");
        var ciudad=Cali.Leer(Resources.Load<TextAsset>("Cali").bytes);
        try{
            Exigir(ciudad.vertexCount>0 && ciudad.subMeshCount==1,"malla de Cali");
            int[] usos=new int[4];
            foreach(var c in ciudad.colors32)usos[c.a]++;
            foreach(var n in usos)Exigir(n>0,"luces, río y ruta");
            var anclas=new[]{new Vector2(95,531),new Vector2(293,381),new Vector2(103,256),new Vector2(308,538)};
            foreach(float h in new[]{380f,490f,575f,655f}){
                for(int i=0;i<4;i++){
                    Vector2 pos=new Vector2(anclas[i].x,anclas[i].y*h/Cali.Alto);
                    Exigir(Tejo.BarrioEn(pos,h)==i,"rótulo con altura "+h);
                }
                Exigir(Tejo.BarrioEn(new Vector2(199,h*.42f),h)==-1,"calle");
            }
            Debug.Log($"Siloe OK: Cali en un lote, {ciudad.vertexCount} vértices, {ciudad.triangles.Length/3} triángulos y cuatro accesos.");
        }finally{Object.DestroyImmediate(ciudad);}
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
