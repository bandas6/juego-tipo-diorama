using UnityEngine;

public sealed partial class Grada {
    public sealed class Vecinos {
        // Coordenadas de la carretera de Blender. Los pies son fijos mientras la cámara recorre el mapa.
        static readonly Vector3[] pies={
            Cali.Parada(-80,71),Cali.Parada(155,189),Cali.Parada(-156,303),
            Cali.Parada(62,51),Cali.Parada(-75,654),Cali.Parada(82,656),
            Cali.Parada(45,1166),Cali.Parada(-55,1683),Cali.Parada(47,2207),Cali.Parada(32,2730),Cali.Parada(65,3246)
        };
        static readonly float[] tallas={86,82,78,75,96,88,106,105,101,95,93};
        readonly Grada grada;
        readonly Transform mapa;
        readonly Actor[] copias=new Actor[Vera+7];
        readonly int[] presentes={-1,-1,-1,-1,-1,-1,-1,-1,-1,-1,-1};
        float reloj,siguiente;
        int turno,foco=-1;
        int destino=-1;
        public Vecinos(Grada origen,Cali ciudad){
            grada=origen;
            mapa=ciudad.Maqueta;
            ciudad.Apoyos(pies);
        }
        // En Medellín puede recibirnos alguien que también está en una copa de Cali.
        static int Copia(int i,int id)=>i<8?id:Vera+1+2*(i-8)+(id==10 || id==5 || id==13?0:1);
        public int Identidad(int i)=>presentes[i];
        public static Vector3 Centro(int i,Camera cam)=>pies[i]+cam.transform.up*(tallas[i]*.5f);
        public static int EnParada(Camera cam,Vector2 punto,float alto){
            for(int i=0;i<4;i++){
                var v=cam.WorldToViewportPoint(Centro(i,cam));
                if(Mathf.Abs(punto.x-v.x*400)<23 && Mathf.Abs(punto.y-(1-v.y)*alto)<.5f*tallas[i]*alto/(2*cam.orthographicSize))
                    return i;
            }
            return -1;
        }
        public void Mostrar(int[] ids,Camera cam,float dt,int elegido,float viaje,bool estable){
            // Retirar primero a quienes cambian de sitio para intercambiar dos puestos sin duplicados.
            for(int i=0;i<pies.Length;i++){
                if(ids[i]!=presentes[i] && presentes[i]>=0)copias[Copia(i,presentes[i])].Visible(false);
            }
            reloj+=dt;
            int estacion=Mathf.RoundToInt(viaje);
            bool llegada=estacion>0;
            bool saludar=estacion!=destino || foco!=elegido;
            destino=estacion;foco=elegido;
            if(saludar)siguiente=reloj+3.6f;
            bool relevo=reloj>=siguiente;
            if(relevo){siguiente=reloj+3.1f;turno++;}
            var giro=cam.transform.rotation;
            for(int i=0;i<pies.Length;i++){
                int id=ids[i];
                int indice=Copia(i,id);
                var actor=copias[indice]??(copias[indice]=new Actor(grada.elenco[Indice(id)],mapa));
                bool nuevo=presentes[i]!=id;
                if(nuevo){
                    actor.Visible(true);
                    presentes[i]=id;
                    actor.Ubicar(pies[i].x<0,pies[i],tallas[i],giro,mapa.gameObject.layer);
                    actor.Animar(reloj,.35f,0,0);
                }
                float y=cam.WorldToViewportPoint(pies[i]).y;
                if(y<-.35f || y>1.05f)continue;
                if(!estable){
                    if((saludar || nuevo) && (llegada?i>=4:i==elegido))
                        actor.Gesticular(i==5?Gesto.Asentir:Gesto.Festejar,i==5?-.18f:.28f);
                    else if(relevo && i==(estacion>1?estacion+4:llegada?4+turno%2:turno%4))actor.Gesticular(saludos[id],.18f);
                }
                float atencion=estable?0:Mathf.Clamp01(1-Mathf.Abs(y-.46f)*5)*Mathf.Abs(Mathf.Sin(viaje*Mathf.PI));
                actor.Animar(reloj,dt,atencion,0);
            }
        }
    }
}

public sealed partial class Tejo {
    Grada.Vecinos vecinos;
    readonly int[] paradas={0,0,0,0,Grada.Ines,Grada.Nico,Grada.Mauro,Grada.Vera,10,5,13};
    readonly int[] mesaParada=new int[4];
    int RivalParada(int z,int pasoParada){
        if(mapaDomino){
            LigaDomino.Sentar(mesaParada,jugador,Rival,z,pasoParada);
            return mesaParada[1];
        }
        return mapaSapo?LigaSapo.Oponente(jugador,z,pasoParada):LigaSiloe.Oponente(jugador,pasoParada,z);
    }
    void AnimarParadas(){
        int ocupados=1<<jugador;
        paradas[3]=jugador;
        // El rival del barrio elegido tiene prioridad. Si coincide con otro anfitrión,
        // el segundo puesto lo cubre un vecino de su propia copa.
        for(int k=0;k<3;k++){
            int z=(zona+k)%3;
            int ronda=mapaDomino?LigaMesa.Actual(jugador,z).victorias:
                mapaSapo?ligaSapo.Actual(jugador,z).victorias:liga.Actual(jugador,z).victorias;
            int id=RivalParada(z,ronda);
            for(int salto=1;salto<5 && (ocupados&(1<<id))!=0;salto++)
                id=RivalParada(z,(ronda+salto)%5);
            paradas[z]=id;
            ocupados|=1<<id;
        }
        paradas[8]=Pasaporte.Anfitrion(0,jugador);
        paradas[9]=Pasaporte.Anfitrion(Pasaporte.Cucunuba,jugador);
        paradas[10]=Pasaporte.Anfitrion(1,jugador);
        ciudad.AnimarCalle(Time.deltaTime,CamaraEstable);
        vecinos.Mostrar(paradas,court.cam,Time.deltaTime,zona,recorriendo?tramo:ParadaActual,CamaraEstable);
    }
}
