#if PRUEBA_PATIO && UNITY_STANDALONE_WIN
using System.Collections;
using UnityEngine;
using Lugar=EstacionesPatio.Lugar;

public sealed partial class Tejo {
    IEnumerator EnsayoPeones(){
        void Ver(bool ok,string caso){if(!ok)throw new System.Exception("Exhibición de parqués · "+caso);}
        var perfil=JsonUtility.ToJson(liga);
        var partida=parques;
        var mesa=new Parques(1);
        float t=.83f;
        int pasos=0;
        void Comparar(){
            for(int i=0;i<4;i++){
                int j=i/2,f=i%2;
                var salto=RondaPeones.Desplazar(i,t);
                Vector2 a=SitioParques(j,f,f==0?0:-1);
                Vector2 b=SitioParques(j,f,mesa.Avance(j,f));
                var fin=a+new Vector2(salto.x,-salto.z)*(Celda*13/1.26f);
                Ver((b-fin).sqrMagnitude<.001f && Mathf.Abs(salto.y)<.0001f,"Centro de la casilla "+i+" a "+t);
            }
        }
        Comparar();
        foreach(var tiro in RondaPeones.tiradas){
            Ver(mesa.Turno==tiro.jugador && mesa.Lanzar(tiro.a,tiro.b),"Dados y turno");
            if(mesa.Salieron){t+=.47f;Comparar();}
            for(int d=0;d<2;d++){
                Ver(mesa.Mover(d,d==0?tiro.primera:tiro.segunda),"Movimiento legal");
                t+=mesa.Dado(d)*.23f+.12f;
                pasos+=mesa.Dado(d);
                Comparar();
            }
            t+=.42f;
        }
        Ver(pasos==40 && t<RondaPeones.Duracion,"Recorrido de las dos parejas");
        for(int i=0;i<4;i++)Ver(RondaPeones.Desplazar(i,RondaPeones.Duracion)==Vector3.zero,"Recoger");
        int ayudas=preferenciasVista;
        preferenciasVista&=~1;
        for(int i=0;i<3;i++){
            relojMesa=i==0?0:i==1?7.55f:14.96f;
            yield return Captura("ExhibicionPeones"+i);
            if(i==2)for(int k=0;k<4;k++)Ver(desplazamientos[k].sqrMagnitude>.001f,"Peón en movimiento "+k);
        }
        float instante=relojMesa;
        paused=true;AnimarMesa(.05f);paused=false;
        Ver(relojMesa==instante,"Pausa");
        preferenciasVista|=1;AnimarMesa(.05f);
        Ver(relojMesa==0 && !cadenaActiva,"Reducción de movimiento");
        for(int i=0;i<4;i++)Ver(desplazamientos[i]==Vector4.zero,"Posición fija");
        preferenciasVista=ayudas;
        AnimarMesa(.05f);
        long inicio=System.GC.GetAllocatedBytesForCurrentThread();
        for(int i=0;i<720;i++)AnimarMesa(.05f);
        long bytes=System.GC.GetAllocatedBytesForCurrentThread()-inicio;
        Ver(partida==parques && perfil==JsonUtility.ToJson(liga),"Partida y perfil intactos");
        Debug.Log("Peones de muestra OK · 40 pasos, dos salidas, pausa, cámara fija y "+bytes+" bytes en 720 cuadros");
    }
    IEnumerator EnsayoMesaPatio(){
        void Ver(bool ok,string caso){if(!ok)throw new System.Exception("Mesa de casa · "+caso);}
        void Tocar(Rect r)=>AccionPatio(r.center,true,true,false);
        void Editar(Rect r)=>AccionTaller(r.center,true,true,false);
        void Visible(int mesa){
            Ver((salon!=null && salon.Visible)==(mesa==1),"billar "+mesa);
            Ver(piezas.domino.activeInHierarchy==(mesa!=1),"base "+mesa);
            Ver((placaParques && placaParques.activeInHierarchy)==(mesa==2),"parqués "+mesa);
            Ver(piezas.muestra.activeInHierarchy==(mesa==0),"fichas "+mesa);
            int capa=mesa==2?25:mesa==1?26:EstacionesPatio.Capa;
            Ver((court.cam.cullingMask&(1<<capa))!=0,"capa "+mesa);
        }
        var perfil=liga;
        var original=decorado;
        int postalAnterior=juegoPostal;
        float anterior=orbit;
        var sitios=new[]{Lugar.Domino,Lugar.Billar,Lugar.Parques};
        var modos=new[]{Mode.Domino,Mode.Billar,Mode.Parques};
        liga=LigaSiloe.Leer("");
        Local.reputacion=33;
        ciudad.Ocultar();Patio();
        Tocar(DecorarPatio);Editar(Pestana(4));Editar(Variante(1));Visible(1);
        Editar(Pestana(0));Editar(Variante((borrador.toldo+1)%4));
        Editar(Deshacer);Ver(borrador.toldo==original.toldo && mesaTaller==1,"deshacer toldo");
        Editar(Deshacer);Ver(mesaTaller==0,"deshacer mesa");Visible(0);
        Editar(Pestana(4));Editar(Variante(2));Visible(2);Editar(Volver);
        Ver(Local.mesa==0 && mode==Mode.Patio,"cancelar");Visible(0);
        for(int k=0;k<3;k++){
            int m=(k+1)%3;
            Local.etapa=k;Local.ambiente=k;
            orbit=0;
            Tocar(DecorarPatio);Editar(Pestana(4));Editar(Variante(m));Visible(m);
            yield return Captura("TallerMesa"+m);
            Ver(!cadenaActiva && relojMesa==0,"Taller sin exhibición");
            Editar(VerTiro);
            Ver(verPatioTaller && !vistaTiro && Local.mesa!=m,"panorámica sin guardar");Visible(m);
            Editar(GuardarPatio);
            Ver(mode==Mode.Patio && Local.mesa==m && LigaSiloe.Cargar().negocio.mesa==m && Local.monedas==0,"persistencia");
            Visible(m);
            yield return Captura("MiMesa"+m);
            string saldo=JsonUtility.ToJson(liga);
            for(int giro=-1;giro<=1;giro++){
                orbit=giro*22;
                VistaPatio();
                press=Project(EstacionesPatio.Tablero);
                AccionPatio(press,true,true,false);AccionPatio(press,false,false,true);
                Ver(lugar==sitios[m],"toque real "+m+" giro "+giro+" en "+press);
                while(EnMovimiento)yield return null;
                Visible(m);
                if(giro!=0){
                    press=new Vector2(200,H*.46f);
                    Vector2 fin=press+Vector2.right*giro*140;
                    AccionPatio(press,true,true,false);AccionPatio(fin,false,true,false);AccionPatio(fin,false,false,true);
                    Ver(giroDetalle==giro*GiroMaxMesa && Shader.GetGlobalFloat("_FondoPatio")>1.5f,"Giro y grada");
                    for(int id=1;id<=2;id++){
                        var pie=Grada.PosicionPatio(id,Shader.GetGlobalVector("_PasoPatio"),Shader.GetGlobalFloat("_FondoPatio"));
                        Ver(court.cam.WorldToViewportPoint(pie).y>.70f,"Vecino tras la cabecera");
                    }
                    yield return Captura("EncuadreMesa"+m+(giro<0?"Izq":"Der"));
                }
                if(giro==0){
                    if(m==2)yield return EnsayoPeones();
                    Tocar(PlayButton);
                    Ver(mode==modos[m],"partida desde el tablero");
                    yield return null;
                    SalirDelDuelo();
                }else{
                    Tocar(Volver);
                    while(EnMovimiento)yield return null;
                }
                Ver(!EnDetalle && mode==Mode.Patio,"volver al patio");Visible(m);
            }
            int otro=(m+1)%3;
            Tocar(AccesoJuego(otro+2));
            while(EnMovimiento)yield return null;
            Visible(otro);Tocar(PlayButton);Ver(mode==modos[otro],"atajo a otra mesa");SalirDelDuelo();
            Visible(m);
            if(m==1){
                PracticarMesa(4,false);
                Ver(mode==Mode.Parques && placaParques.activeInHierarchy,"práctica con parqués");
                FinEnsayo();Visible(m);
            }
            Tocar(EntradaRetos);
            ElegirPostal(otro+2);IniciarReto(false);
            Ver(mode==modos[otro],"reto sin mezclar mueble");
            SalirDelDuelo();Patio();Visible(m);
            Ver(JsonUtility.ToJson(liga)==saldo,"sin cargos ni cambios de progreso al salir");
        }
        liga=perfil;decorado=original;orbit=anterior;
        GuardarLocal();ElegirPostal(postalAnterior);
        decorado.Guardar(liga.copas,liga.copasPlaza,liga.copasTerraza);
        avisoPatio=0;Patio();AbrirCiudad();
        while(entrar!=0)yield return null;
        Debug.Log("Mesa de casa OK · deshacer, cancelar, recargar, tres etapas, nueve toques, atajos, retos y práctica");
    }
}
#endif
