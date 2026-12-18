using UnityEngine;
using Lugar=EstacionesPatio.Lugar;

public sealed partial class Tejo {
    Lugar lugar;
    Lugar MesaDeCasa=>(mode==Mode.Decorar?mesaTaller:Local.mesa) switch {1=>Lugar.Billar,2=>Lugar.Parques,_=>Lugar.Domino};
    int canchaLibre;
    Rect OpcionCancha(int i)=>new Rect(14+i*126,Mathf.Max(94,H*.139f),118,47);
    float acercamiento,giroDetalle,origenGiro;
    bool regresando,tocandoSolar,arrastre;
    bool EnDetalle=>lugar!=Lugar.Patio;
    bool EnMesaPatio=>lugar==Lugar.Domino || lugar==Lugar.Billar || lugar==Lugar.Parques;
    const float GiroMaxMesa=11;
    bool EnMovimiento=>regresando || (EnDetalle && acercamiento<1);
    Rect AccesoJuego(int i)=>new Rect(10+i*78,H*.708f-30,69,60);
    void ReiniciarPaseo(){
        desdeJuegos=false;
        viendoFichas=false;
        Shader.SetGlobalFloat("_CarrilSapo",0);
        mismoCelular=recibiendo=manoOculta=entregar=false;
        serieLocal=default;
        estante=PiezasPatio.Estante.Copas;
        lugar=Lugar.Patio;
        acercamiento=giroDetalle=0;
        tocandoSolar=regresando=arrastre=false;
    }
    void VistaPatio(){
        var cam=court.cam;
        var encuadre=EnVisita?LugarVisita:lugar;
        float avance=EnVisita?zoomVisita:acercamiento;
        EstacionesPatio.Encuadrar(cam,encuadre,avance,EnVisita?giroVisita:orbit,EnVisita?giroJuegoVisita:giroDetalle,mode==Mode.Decorar,EtapaVisible,EnVisita,
            mode==Mode.NegocioPatio && fichaLocal==1?InicioLocal:0);
        piezas.CambiarAviso(EnVisita?visita.nombre:mode==Mode.NegocioPatio?nombreLocal:Local.letrero,!EstadioSapo);
        piezas.Ampliar(EtapaVisible,EstadioSapo?0:HoraVisible);
        if(EtapaVisible>0){
            piezas.Servir(lugar==Lugar.Jugos && !regresando?bebidaVista:EnVisita?0:Local.bebida);
            piezas.ArrimarVaso(0);
        }
        // La postal no contiene premios privados. Ocultar la cometa al acercarse a una mesa.
        bool estiloLocal=mode==Mode.NegocioPatio && fichaLocal==2;
        piezas.Volar(EnVisita || EnDetalle || mode==Mode.Decorar?0:estiloLocal?cometaLocal:Local.cometa);
        if(estiloLocal && cometaLocal>0){
            float ancho=8.37f;
            var rot=Quaternion.Euler(25,-8,0);
            cam.orthographicSize=ancho/(2*cam.aspect);
            var centro=new Vector3(1.4f,3.32f,2.53f)+rot*Vector3.up*((InicioLocal*.5f+19-H*.5f)*ancho/400);
            cam.transform.SetPositionAndRotation(centro-rot*Vector3.forward*19,rot);
        }
        if(mode==Mode.Decorar && seccion==4 && !verPatioTaller){
            var rot=Quaternion.Euler(49,orbit,0);
            float ancho=Mathf.Max(4.42f,1080/Mathf.Max(160,Tope-154));
            cam.orthographicSize=ancho/(2*cam.aspect);
            var centro=EstacionesPatio.Tablero+rot*Vector3.up*((Tope*.5f+9-H*.5f)*ancho/400);
            cam.transform.SetPositionAndRotation(centro-rot*Vector3.forward*19,rot);
        }
        if(mode==Mode.Decorar && seccion==1){
            var rot=Quaternion.Euler(61,0,0);
            float ancho=Mathf.Clamp(1700/(Tope-143),5.56f,7.35f);
            cam.orthographicSize=ancho/(2*cam.aspect);
            var centro=new Vector3(-1.31f,.3f,-3.15f)+rot*Vector3.up*((Tope*.5f+9-H*.5f)*ancho/400);
            cam.transform.SetPositionAndRotation(centro-rot*Vector3.forward*19,rot);
        }
        piezas.solar.SetActive(true);
        piezas.MostrarClub(!EstadioSapo,lugar!=Lugar.Sapo);
        piezas.ExponerNorte(EnVisita || EstadioSapo?0:Local.EnRepisa);
        // La mesa del patio es local. Las postales y los torneos conservan su propia preparación.
        var mesa=EnVisita?LugarVisita:!EnDetalle && (mode==Mode.Patio || mode==Mode.NegocioPatio || mode==Mode.Decorar)?MesaDeCasa:lugar;
        SalonVisible(mesa==Lugar.Billar);
        MostrarParques(mesa==Lugar.Parques);
        AnimarMesa(0);
        for(int i=0;i<3;i++)piezas.Premios(i,EnVisita?0:Ganadas(i),EnVisita?0:Ganadas(i+3),estante);
        fondoPatio.layer=EnTerraza?EstacionesPatio.Anexos:lugar==Lugar.Vitrina?EstacionesPatio.Exhibicion:EstacionesPatio.Capa;
        fondoPatio.SetActive(true);
        float h=cam.orthographicSize;
        fondoPatio.transform.localScale=new Vector3(h*cam.aspect,h,1);
        if((mode==Mode.Patio || mode==Mode.NegocioPatio) && (!EnDetalle || EnTerraza))
            court.grada.Recibir(jugador,Rival,Local.reputacion,EtapaVisible);
        else court.grada.RetirarClientes();
        court.grada.EnPatio(cam.transform.rotation,Mathf.SmoothStep(0,1,avance),encuadre==Lugar.Sapo,EstadioSapo,EnVisita,EnMesaPatio && !EnVisita);
    }
    void OcultarSolar(){
        court.grada.RetirarClientes();
        piezas.Ampliar(0,0);
        piezas.solar.SetActive(false);
        fondoPatio.SetActive(false);
        fondoPatio.layer=0;
        court.cam.cullingMask=-1;
    }
    void Visitar(Lugar destino){
        tocandoSolar=false;
        if(destino==Lugar.Patio && !EnDetalle)return;
        regresando=destino==Lugar.Patio;
        if(!regresando)lugar=destino;
        if(destino==Lugar.Billar)MostrarVariante();
        if(destino==Lugar.Vitrina)SugerirCopa();
        if(destino==Lugar.Jugos){bebidaVista=Local.bebida;servirHasta=0;}
        if(destino==Lugar.Domino){modalidadMesa=0;zonaMesa=LigaMesa.ultimaZona;ReunirMesa();}
        Application.targetFrameRate=30;
    }
    void AccionPatio(Vector2 p,bool down,bool held,bool up){
        if(viendoFichas){
            if(Input.GetKeyDown(KeyCode.Escape)){
                if(EnRepeticion)inicioRepeticion=-1;
                else viendoFichas=false;
            }
            else if(down && Input.touchCount<=1)TocarFichas(p);
            return;
        }
        if(Input.GetKeyDown(KeyCode.Escape) || (down && (EnDetalle?Volver:EntradaTorneo).Contains(p))){
            if(desdeJuegos){
                AbrirCiudad();
                entrar=0;
                ciudad.Mostrar(ProporcionMapa);
                Application.targetFrameRate=20;
                panelRuta=PanelRuta.Juegos;
            }else if(EnDetalle)Visitar(Lugar.Patio);else AbrirCiudad();
            return;
        }
        if(EnMovimiento){
            acercamiento=Mathf.MoveTowards(acercamiento,regresando?0:1,CamaraEstable?1:Time.unscaledDeltaTime/(regresando?.55f:.76f));
            if(regresando && acercamiento==0){
                ReiniciarPaseo();
                Application.targetFrameRate=20;
            }
            VistaPatio();
            if(!EnMovimiento)Debug.Log("Siloe Mi Patio · "+lugar);
            return;
        }
        if(Input.touchCount>1 || (Input.touchCount==1 && Input.GetTouch(0).phase==TouchPhase.Canceled)){
            tocandoSolar=false;
            return;
        }
        if(down){
            tocandoSolar=false;
            if(BotonRocola.Contains(p)){
                paused=true;
                sonido.Pausar(true);
                return;
            }
            if(!EnDetalle){
                if(EntradaRetos.Contains(p)){AbrirRetos();return;}
                if(EntradaNegocio.Contains(p)){AbrirNegocio();return;}
                if(EntradaCopas.Contains(p)){Visitar(Lugar.Vitrina);return;}
                if(DecorarPatio.Contains(p)){AbrirTaller(false);return;}
                if(EntradaEscuela.Contains(p)){AbrirEscuela();return;}
                if(Ficha.Contains(p)){
                    fichaVista=jugador;
                    seleccionCiudad=false;
                    mode=Mode.Seleccion;
                    court.cam.cullingMask=0;
                    cambio=Time.time;
                    return;
                }
                if(AccesoJuego(0).Contains(p)){Visitar(Lugar.Tejo);return;}
                if(AccesoJuego(1).Contains(p)){Visitar(Lugar.Sapo);return;}
                if(AccesoJuego(2).Contains(p)){Visitar(Lugar.Domino);return;}
                if(AccesoJuego(3).Contains(p)){Visitar(Lugar.Billar);return;}
                if(AccesoJuego(4).Contains(p)){Visitar(Lugar.Parques);return;}
            }else{
                if(EnTerraza){TocarTerraza(p);return;}
                if(lugar==Lugar.Vitrina){TocarColeccion(p);return;}
                if(lugar==Lugar.Domino && ElegirDomino(p))return;
                if(lugar==Lugar.Parques && ElegirParques(p))return;
                if((lugar==Lugar.Billar && variante==VarianteBillar.Bandas || lugar==Lugar.Parques && !mesaTradicional) && EntrenarBillar.Contains(p)){
                    PracticarMesa(lugar==Lugar.Billar?3:4,false);return;
                }
                if(lugar==Lugar.Sapo && ElegirOpcionSapo(p))return;
                if(lugar==Lugar.Billar){
                    for(int i=0;i<4;i++)if(OpcionBillar(i).Contains(p)){
                        variante=(VarianteBillar)i;
                        MostrarVariante();
                        return;
                    }
                    for(int i=0;i<3;i++)if(OpcionSalon(i).Contains(p)){
                        barrioBillar=i;
                        salon.Vestir(i);
                        return;
                    }
                }
                if(lugar==Lugar.Tejo){
                    for(int i=0;i<3;i++){
                        if(!OpcionCancha(i).Contains(p))continue;
                        canchaLibre=i;
                        return;
                    }
                }
                if(PlayButton.Contains(p)){
                    if(lugar==Lugar.Sapo)JugarSapo();
                    else if(lugar==Lugar.Domino)JugarDomino();
                    else if(lugar==Lugar.Billar)JugarBillar();
                    else if(lugar==Lugar.Parques)JugarParques();
                    else Play();
                    return;
                }
                if(lugar!=Lugar.Domino && ElegirDos.Contains(p)){mismoCelular=!mismoCelular;return;}
                if(lugar!=Lugar.Domino && SegundoActor.Contains(p)){SiguienteRival();VistaPatio();return;}
            }
            origenGiro=EnDetalle?giroDetalle:orbit;
            tocandoSolar=true;
            arrastre=false;
        }
        if(!tocandoSolar)return;
        if(!held && !up){tocandoSolar=false;return;}
        if((p-press).sqrMagnitude>64)arrastre=true;
        if(arrastre){
            float limite=EnMesaPatio?GiroMaxMesa:22;
            float angulo=Mathf.Clamp(origenGiro+(p.x-press.x)*.17f,-limite,limite);
            if(EnDetalle)giroDetalle=angulo;else orbit=angulo;
            VistaPatio();
        }
        if(!up)return;
        tocandoSolar=false;
        if(arrastre || EnDetalle)return;
        var rayo=court.cam.ViewportPointToRay(AlViewport(p));
        var destino=EstacionesPatio.Tocar(rayo,Local.etapa);
        Visitar(destino==Lugar.Domino?MesaDeCasa:destino);
    }
    void OpcionJuego(int i){
        var r=AccesoJuego(i);
        Card(r,i==0?gold:i==1?jade:i==2?uva:i==3?new Color32(16,87,148,255):new Color32(181,41,76,255),12);
        Color c=i==0?ink:paper;
        Text(new Rect(r.x,r.y+3,r.width,33),Negocio.Juegos[i],i==4?11:13,c);
        bool nuevas=i==4 && FichasNuevas!=0;
        Text(new Rect(r.x,r.y+33,r.width,22),nuevas?"¡FICHAS!":i==3?"4 MODOS":i==4?"2 MODOS":"DUELO",10,nuevas?gold:c);
    }
    void Inicio(){
        if(viendoFichas){MostrarFichas();return;}
        if(!EnDetalle){
            Banderas(-26);
            InsigniaTorneo();
            IconoRocola();
            RotuloNegocio();
            Button(EntradaRetos,"RETOS",jade,16);
            for(int i=0;i<5;i++)OpcionJuego(i);
            AccesoColeccion();
            EntradaTaller();
            PerfilPatio();
            ResumenEscuela();
            return;
        }
        if(EnMesaPatio){
            // Reservar una franja limpia para las reglas y la modalidad.
            float avance=Mathf.SmoothStep(0,1,acercamiento);
            float alto=H*.306f;
            if(lugar==Lugar.Domino && (EnCopaMesa || IndividualMesa))alto=Mathf.Max(alto,BarrioMesa(0).yMax+53);
            Color fondo=new Color32(53,28,60,255);
            fondo.a=avance;
            Fill(new Rect(0,0,400,alto),fondo);
            Fill(new Rect(0,H*.62f,400,H*.38f),fondo);
            if(!EnMovimiento)Banderas(-36);
        }
        Card(Volver,paper,15);
        Dibujo(Arte("volver"),Cuadro(Volver.center,31));
        if(EnMovimiento)return;
        IconoRocola();
        if(EnTerraza){PintarTerraza();return;}
        if(lugar==Lugar.Vitrina){MostrarColeccion();return;}
        bool tejo=lugar==Lugar.Tejo;
        Card(Centrar(52,184,60),ink,16);
        Text(Centrar(40,177,28),tejo?"TEJO":lugar==Lugar.Domino?"DOMINÓ":lugar==Lugar.Billar?"BILLAR":lugar==Lugar.Parques?"PARQUÉS":"SAPO",22,gold);
        Text(Centrar(67,177,19),lugar==Lugar.Domino && EnCopaMesa?"COPA POR PAREJAS":lugar==Lugar.Domino && EsSala?"SALA LOCAL":Dos?"MISMO CELULAR":"DUELO LIBRE",12,paper);
        if(tejo){
            for(int i=0;i<3;i++)Button(OpcionCancha(i),barrios[i],canchaLibre==i?gold:ink,i==2?12:15);
            Title("5 RONDAS • "+barrios[canchaLibre],H*.733f,16,paper);
        }
        else if(lugar==Lugar.Domino)ReglasDomino();
        else if(lugar==Lugar.Billar)SalidaBillar();
        else if(lugar==Lugar.Parques)ElegirFamilia();
        else OpcionesSapo();
        Rotulo("jugar",PlayButton.center.y+2,350);
        if(lugar!=Lugar.Domino)SelectorDos();
    }
}
