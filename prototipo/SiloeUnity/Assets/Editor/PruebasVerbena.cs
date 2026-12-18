using UnityEngine;
public static class PruebasVerbena {
    static void Exigir(bool ok,string caso){
        if(!ok)throw new System.Exception("Verbena: "+caso);
    }
    static void ProbarMovimiento(string nombre,int marca,int limite){
        var m=Cali.Leer(Resources.Load<TextAsset>(nombre).bytes);
        try{
            Exigir(m.subMeshCount==1 && m.vertexCount<limite,"geometría "+nombre);
            Exigir(System.Array.Exists(m.colors32,c=>c.a==marca),"falta animación "+nombre);
        }finally{Object.DestroyImmediate(m);}
    }
    static void ProbarSolar(){
        int[] marcasTejo={20,21,19},marcasSapo={15,16,19};
        for(int z=0;z<LigaSapo.Zonas;z++){
            ProbarMovimiento(Cancha.Entornos[z],marcasTejo[z],60000);
            ProbarMovimiento(PiezasPatio.Escenarios[z],marcasSapo[z],125000);
        }
        var go=new GameObject("Probar estaciones");
        var cam=go.AddComponent<Camera>();
        cam.enabled=false;
        cam.farClipPlane=42;
        var m=Cali.Leer(Resources.Load<TextAsset>("PatioD").bytes);
        try{
            int toldo=0,luces=0,sombras=0;
            foreach(var color in m.colors32){
                if(color.a==4)toldo++;
                if(color.a==5)luces++;
                if(color.a>=6 && color.a<10)sombras|=1<<(color.a-6);
            }
            Exigir(sombras==15 && toldo>0 && luces>0 && m.subMeshCount==1,"piezas de Mi Patio");
            var caja=new Vector3(-1.23f,.67f,.446f);
            var sapo=new Vector3(2.283f,1.22f,.661f);
            foreach(float alto in new[]{640f,712,800,854,890}){
                cam.aspect=400/alto;
                foreach(float giro in new[]{-22f,0,22}){
                    EstacionesPatio.Encuadrar(cam,EstacionesPatio.Lugar.Patio,0,giro,0);
                    void Probar(Vector3 punto,EstacionesPatio.Lugar sitio){
                        var pos=cam.WorldToViewportPoint(punto);
                        Exigir(pos.x>.02f && pos.x<.98f && pos.y>.33f && pos.y<.81f,"blanco visible "+sitio);
                        Exigir(EstacionesPatio.Tocar(cam.ViewportPointToRay(pos))==sitio,"toque en "+sitio);
                    }
                    Probar(caja,EstacionesPatio.Lugar.Tejo);
                    Probar(new Vector3(-1.23f,.21f,-3.044f),EstacionesPatio.Lugar.Tejo);
                    Probar(sapo,EstacionesPatio.Lugar.Sapo);
                    Probar(EstacionesPatio.Tablero,EstacionesPatio.Lugar.Domino);
                    var inicio=cam.transform.position;
                    float ancho=cam.orthographicSize;
                    foreach(var lugar in new[]{EstacionesPatio.Lugar.Tejo,EstacionesPatio.Lugar.Sapo,EstacionesPatio.Lugar.Domino,EstacionesPatio.Lugar.Vitrina}){
                        float previo=ancho;
                        for(int i=1;i<=24;i++){
                            EstacionesPatio.Encuadrar(cam,lugar,i/24f,giro,giro);
                            Exigir(cam.orthographicSize<previo,"zoom progresivo");
                            previo=cam.orthographicSize;
                        }
                        var meta=lugar==EstacionesPatio.Lugar.Domino?EstacionesPatio.Tablero:lugar==EstacionesPatio.Lugar.Vitrina?EstacionesPatio.Repisa:lugar==EstacionesPatio.Lugar.Tejo?caja:sapo;
                        var centro=cam.WorldToViewportPoint(meta);
                        Exigir(Mathf.Abs(centro.x-.5f)<.01f && centro.y>.50f && centro.y<.65f,"detalle");
                        EstacionesPatio.Encuadrar(cam,lugar,0,giro,giro);
                        Exigir(Vector3.Distance(inicio,cam.transform.position)<.001f,"recuperar giro");
                    }
                }
            }
            Debug.Log($"Patio D OK: {m.vertexCount} vértices, {m.triangles.Length/3} triángulos, tres juegos, vitrina y retorno en 15 vistas.");
        }finally{Object.DestroyImmediate(m);Object.DestroyImmediate(go);}
    }
    public static void Ejecutar(){
        ProbarSolar();
        foreach(var n in new[]{"fondo","banderas","aviso","patio","titulo","jugar","revancha","boton","victoria","derrota","empate","corona","cambio","flecha","volver","listo","disco","casa","mapa","cali","llave","copa","pincel","toldo","flores","luces","frutas"})
            Exigir(Resources.Load<Texture2D>("Verbena/"+n),n);
        for(int i=0;i<Tejo.Nombres.Length;i++){
            foreach(var n in i<6?new[]{"cara","cinta","medalla"}:new[]{"cara","medalla","cuerpo","cinta"})
                Exigir(Resources.Load<Texture2D>("Verbena/"+n+i),n+i);
        }
        Exigir(Resources.Load<Shader>("Barrio"),"material de la ciudad");
        Exigir(Resources.Load<Shader>("RutaD"),"material de la ruta");
        ProbarMovimiento("RutaD",6,170000);
        ProbarMovimiento("RutaNorte",0,150000);
        ProbarMovimiento("RutaSabana",0,80000);
        ProbarMovimiento("RutaFaroles",22,20000);
        ProbarMovimiento("RutaOvejita",0,1500);
        ProbarMovimiento("ViajeAltagracia",14,90000);
        ProbarMovimiento("ViajeCaldas",14,60000);
        ProbarMovimiento("CamperoD",0,1000);
        Exigir(Resources.Load<Shader>("VidaRuta"),"material de los vecinos");
        ProbarMovimiento("RutaChiva",0,1200);
        ProbarMovimiento("RutaCabina",0,190);
        ProbarMovimiento("RutaFrutera",0,1800);
        ProbarMovimiento("RutaCafetero",11,1500);
        ProbarMovimiento("RutaFlorista",18,3900);
        ProbarMovimiento("RutaMensajero",17,1300);
        ProbarMovimiento("RutaMariposa",16,100);
        ProbarMovimiento("RutaTinto",13,800);
        var muestras=Resources.Load<TextAsset>("CaminoD").bytes;
        Exigir(muestras.Length>=32 && muestras.Length%8==0,"curva del campero");
        float fondo=float.NegativeInfinity;
        for(int k=4;k<muestras.Length;k+=8){
            var z=System.BitConverter.ToSingle(muestras,k);
            Exigir(z>fondo,"orden de la carretera");
            fondo=z;
        }
        Exigir(fondo*.62f>=627,"llegada del campero");
        var norte=Resources.Load<TextAsset>("CaminoNorte").bytes;
        Exigir(System.BitConverter.ToSingle(norte,4)==fondo,"empalme de la curva");
        for(int k=12;k<norte.Length;k+=8){
            float z=System.BitConverter.ToSingle(norte,k);
            Exigir(z>fondo,"orden de la carretera norte");
            fondo=z;
        }
        Exigir(fondo*.62f>=2198,"final del tráfico");
        var sabana=Resources.Load<TextAsset>("CaminoSabana").bytes;
        Exigir(System.BitConverter.ToSingle(sabana,4)==fondo,"empalme de la sabana");
        for(int k=12;k<sabana.Length;k+=8){
            float z=System.BitConverter.ToSingle(sabana,k);
            Exigir(z>fondo,"camino de Bogotá");
            fondo=z;
        }
        Exigir(fondo*.62f>=3200,"llegada a Bogotá");
        Debug.Log("Ruta D OK: diorama, campero y carretera de Cali a Salento.");
        var ciudad=Cali.Leer(Resources.Load<TextAsset>("Cali").bytes);
        try{
            Exigir(ciudad.vertexCount>0 && ciudad.subMeshCount==1,"malla de Cali");
            int[] usos=new int[5];
            foreach(var c in ciudad.colors32)usos[c.a]++;
            foreach(var n in usos)Exigir(n>0,"luces, río, ruta y toldo");
            var anclas=new[]{new Vector2(95,531),new Vector2(293,381),new Vector2(103,256),new Vector2(308,538)};
            foreach(float h in new[]{380f,490f,575f,655f}){
                for(int i=0;i<4;i++){
                    Vector2 pos=new Vector2(anclas[i].x,Cali.Pantalla(anclas[i].y,h));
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
        foreach(string nombre in new[]{"Matera","Faroles","Estrellas","Canasta","Alameda"}){
            var pieza=Cali.Leer(Resources.Load<TextAsset>(nombre).bytes);
            try{
                Exigir(pieza.vertexCount>0 && pieza.triangles.Length<(nombre=="Alameda"?72000:12000),nombre);
                if(nombre=="Alameda")continue;
                var b=pieza.bounds;
                Exigir(nombre=="Faroles" || nombre=="Estrellas"?b.min.y>2f:Mathf.Max(-b.min.x,b.max.x)<.33f,"espacio libre en el carril");
            }finally{Object.DestroyImmediate(pieza);}
        }
        for(int i=0;i<64;i++){
            int codigo=(i&47)|64;
            var d=Decoracion.Leer(codigo,1,1,1);
            Exigir(d.estrellas && !d.luces && d.Codigo(1,1,1)==codigo && d.Codigo(1,1)==(codigo&47),"premio del mirador");
        }
        for(int k=0;k<9;k++){
            var d=Decoracion.Leer(31,1).ConPosiciones(k);
            Exigir(d.Codigo(1)==31 && d.Sitio(0)+3*d.Sitio(1)==k,"migración del taller");
            Exigir(!d.Mover(0,1,1) && d.PosicionesGuardadas==k,"lado ocupado");
            for(int lado=0;lado<=1;lado++)for(int j=0;j<3;j++){
                var copia=d;
                Exigir(copia.Mover(lado,lado,j) && copia.Sitio(lado)==j && copia.Sitio(1-lado)==d.Sitio(1-lado),"mover sin pisar otro adorno");
                copia.flores=1<<lado;
                Exigir(copia.Mover(lado,1-lado,j) && copia.flores==(1<<(1-lado)),"cambiar de lado");
            }
        }
        Exigir(default(Decoracion).ConPosiciones(-1).PosicionesGuardadas==0 && default(Decoracion).ConPosiciones(9).PosicionesGuardadas==0,"ubicación inválida");
        Debug.Log("Mi Patio OK: 96 combinaciones, bloqueo y mallas");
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
