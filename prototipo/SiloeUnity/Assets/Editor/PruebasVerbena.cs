using UnityEngine;
public static class PruebasVerbena {
    static void Exigir(bool ok,string caso){
        if(!ok)throw new System.Exception("Verbena: "+caso);
    }
    public static void Ejecutar(){
        foreach(var n in new[]{"fondo","banderas","aviso","patio","titulo","jugar","revancha","boton","victoria","derrota","empate","corona","cambio","flecha","volver","listo","disco","casa","mapa","cali","llave","copa","pincel","toldo","flores","luces","frutas"})
            Exigir(Resources.Load<Texture2D>("Verbena/"+n),n);
        for(int i=0;i<Tejo.Nombres.Length;i++){
            foreach(var n in i<6?new[]{"cara","cinta","medalla"}:new[]{"cara","medalla","cuerpo","cinta"})
                Exigir(Resources.Load<Texture2D>("Verbena/"+n+i),n+i);
        }
        Exigir(Resources.Load<Shader>("Barrio"),"material de la ciudad");
        var ciudad=Cali.Leer(Resources.Load<TextAsset>("Cali").bytes);
        try{
            Exigir(ciudad.vertexCount>0 && ciudad.subMeshCount==1,"malla de Cali");
            int[] usos=new int[5];
            foreach(var c in ciudad.colors32)usos[c.a]++;
            foreach(var n in usos)Exigir(n>0,"luces, río, ruta y toldo");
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
        var perfil=LigaSiloe.Leer("");
        for(int i=0;i<5;i++){
            var p=perfil.Finalizar(0,true,4,2);
            Exigir(p.copa==(i==4) && Decoracion.Leer(16,perfil.copas).luces==p.copa,"premio de la final");
        }
        int copas=LigaSiloe.Leer(JsonUtility.ToJson(perfil)).copas;
        for(int k=0;k<64;k++){
            var estilo=Decoracion.Leer(k,copas,1);
            Exigir(estilo.Codigo(copas,1)==k && estilo.Codigo(copas)==(k&31),"recuperación de adornos");
            Exigir(!Decoracion.Leer(k,1,0).frutas && Decoracion.Leer(k,1,0).Codigo(1)==(k&31),"canastas bloqueadas");
            Exigir(estilo.Codigo(0)==(k&15) && !Decoracion.Leer(k,0).luces,"faroles bloqueados");
        }
        Exigir(Decoracion.Leer(-1,1).Codigo(1)==0 && Decoracion.Leer(64,1).Codigo(1)==0,"datos inválidos");
        foreach(string nombre in new[]{"Matera","Faroles","Canasta","Alameda"}){
            var pieza=Cali.Leer(Resources.Load<TextAsset>(nombre).bytes);
            try{
                Exigir(pieza.vertexCount>0 && pieza.triangles.Length<(nombre=="Alameda"?72000:12000),nombre);
                if(nombre=="Alameda")continue;
                var b=pieza.bounds;
                Exigir(nombre=="Faroles"?b.min.y>2f:Mathf.Max(-b.min.x,b.max.x)<.33f,"espacio libre en el carril");
            }finally{Object.DestroyImmediate(pieza);}
        }
        Debug.Log("Mi Patio OK: primera copa, 64 combinaciones, bloqueo y mallas");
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
