using UnityEngine;

public sealed partial class Tejo {
    Negocio Local=>liga.negocio;
    int fichaLocal,vistaLocal,horaLocal,nombreLocal,cometaLocal;
    bool confirmarObra;
    float finMensaje;
    string notaLocal;
    Negocio.Pago pago;
    float hastaBono=-1,actualizarMetas;
    string Recibo{
        get{
            if(premioFichas!=0){
                if(finFichas<0)finFichas=Time.unscaledTime+3;
                if(Time.unscaledTime<finFichas)return "¡PARQUÉS • "+seriesPeon[premioFichas]+"!";
            }
            if(pago.mecha || pago.vuelta){
                if(hastaBono<0)hastaBono=Time.unscaledTime+2.3f;
                if(Time.unscaledTime<hastaBono)return pago.mecha && pago.vuelta?"MECHA +5 • SEMANA +40":
                    pago.mecha?"MECHA DEL DÍA +5":"¡VUELTA SEMANAL! +40";
            }
            return "+"+pago.monedas+" MONEDAS   •   +"+pago.rep+" FAMA"+(pago.xp==0?"":"   •   +"+pago.xp+" XP");
        }
    }
    int EtapaVisible=>EnVisita?visita.etapa:EstadioSapo?0:mode==Mode.NegocioPatio?vistaLocal:Local.etapa;
    int HoraVisible=>EnVisita?visita.ambiente:mode==Mode.NegocioPatio?horaLocal:Local.ambiente;
    Rect EntradaNegocio=>new Rect(17,H*.155f-23,241,46);
    float InicioLocal=>H-(fichaLocal==2?Mathf.Clamp(H*.45f,307,376):fichaLocal==1?Mathf.Clamp(H*.60f,476,512):Mathf.Clamp(H*.38f,258,338));
    float PasoLocal=>(H-InicioLocal-236)/Negocio.Juegos.Length;
    Rect PestanaLocal(int i)=>new Rect(15+i*125,InicioLocal+11,119,46);
    Rect FilaLocal(int i)=>Centrar(InicioLocal+117+(i+.5f)*PasoLocal,365,PasoLocal);
    Rect AceptarObra=>Centrar(H*.48f+108,310,56);
    Rect AccionLocal=>Centrar(H-47,348,59);
    Rect ElegirObra(int i)=>new Rect(19+i*124,InicioLocal+66,114,46);
    Rect FlechaLocal(int fila,int dir)=>new Rect(dir<0?17:326,InicioLocal+65+fila*(H-InicioLocal-149)/3,57,(H-InicioLocal-149)/3-5);
    static readonly string[] pestanasLocal={"AMPLIAR","METAS","ESTILO"};
    void GuardarLocal(){
        liga.Guardar();
    }
    void Pagar(int juego,int resultado,bool copa){
        premioFichas=copa?PremioDeFichas(juego==2?zonaMesa:zona):0;
        finFichas=-1;
        hastaBono=-1;
        pago=Local.Completar(juego,resultado,copa,Negocio.Hoy,juego==0 && resumen.Mecha);
        liga.experiencia=Mathf.Min(Negocio.Maximo,liga.experiencia+pago.xp);
        if(juego!=0)GuardarLocal();
    }
    void RotuloNegocio(){
        string nombre=Negocio.Nombres[Local.letrero];
        Text(new Rect(122,H*.081f-20,201,40),nombre,nombre.Length>10?17:22,gold,true);
        var r=EntradaNegocio;
        Card(r,ink,19);
        Dot(new Vector2(r.x+19,r.center.y),10,gold);
        Dot(new Vector2(r.x+19,r.center.y),6,new Color32(218,128,24,255));
        Text(new Rect(r.x+31,r.y,64,46),Local.monedas.ToString(),Local.monedas>9999?11:16,gold);
        Text(new Rect(r.x+90,r.y,145,46),"MI LOCAL • NIV. "+(Local.etapa+1),14,paper);
    }
    void AbrirNegocio(){
        RevisarFecha(Negocio.Hoy);
        fichaLocal=0;viendoAbono=confirmarObra=vistaSemana=false;
        horaLocal=Local.ambiente;nombreLocal=Local.letrero;cometaLocal=Local.cometa;
        vistaLocal=Mathf.Min(Local.etapa+1,2);
        finMensaje=0;
        mode=Mode.NegocioPatio;
        VistaPatio();
    }
    void CambiarPaginaLocal(int i){
        fichaLocal=i;confirmarObra=false;
        horaLocal=Local.ambiente;nombreLocal=Local.letrero;cometaLocal=Local.cometa;
        vistaLocal=i==0?Mathf.Min(Local.etapa+1,2):Local.etapa;
        finMensaje=0;
        VistaPatio();
    }
    void MensajeLocal(string nota){
        finMensaje=Time.time+2.4f;notaLocal=nota;
    }
    void AccionNegocio(Vector2 p,bool down){
        if(Time.unscaledTime>=actualizarMetas)RevisarFecha(Negocio.Hoy);
        if(viendoAbono){
            if(Input.GetKeyDown(KeyCode.Escape) || down && (Volver.Contains(p) || CerrarAbono.Contains(p)))viendoAbono=false;
            return;
        }
        if(!confirmarObra && down && VerAbono.Contains(p)){viendoAbono=true;return;}
        if(Input.GetKeyDown(KeyCode.Escape) || (down && Volver.Contains(p))){
            if(confirmarObra){confirmarObra=false;return;}
            mode=Mode.Patio;VistaPatio();return;
        }
        if(!down)return;
        if(confirmarObra){
            if(AceptarObra.Contains(p) && Local.Ampliar(vistaLocal)){
                GuardarLocal();
                VistaPatio();
                MensajeLocal("¡NIVEL "+(Local.etapa+1)+" ESTRENADO!");
            }
            confirmarObra=false;
            return;
        }
        for(int i=0;i<3;i++)if(PestanaLocal(i).Contains(p)){CambiarPaginaLocal(i);return;}
        if(fichaLocal==0){
            for(int i=0;i<3;i++)if(ElegirObra(i).Contains(p)){
                vistaLocal=i;finMensaje=0;VistaPatio();return;
            }
        }
        if(fichaLocal==1){
            if(DiaOSemana(false).Contains(p)){vistaSemana=false;return;}
            if(DiaOSemana(true).Contains(p)){vistaSemana=true;return;}
            for(int i=0;i<Negocio.Juegos.Length;i++)
                if((vistaSemana?FichaSemanal(i):FilaLocal(i)).Contains(p)){IrDesdeCalendario(i);return;}
            if(AccionLocal.Contains(p))SeguirMeta();
            return;
        }
        if(fichaLocal==2){
            for(int d=-1;d<=1;d+=2)for(int f=0;f<3;f++)if(FlechaLocal(f,d).Contains(p)){
                if(f==0)nombreLocal=(nombreLocal+d+Negocio.Nombres.Length)%Negocio.Nombres.Length;
                else if(f==1)horaLocal=(horaLocal+d+3)%3;
                else cometaLocal=(cometaLocal+d+Negocio.Cometas.Length)%Negocio.Cometas.Length;
                finMensaje=0;VistaPatio();return;
            }
        }
        if(!AccionLocal.Contains(p))return;
        if(fichaLocal==2){
            if(!Local.Equipar(cometaLocal)){
                CambiarPaginaLocal(1);vistaSemana=true;
                return;
            }
            Local.ambiente=horaLocal;Local.letrero=nombreLocal;
            GuardarLocal();
        }else if(fichaLocal==0 && vistaLocal>Local.etapa){
            if(Local.Disponible(vistaLocal)){confirmarObra=true;return;}
            if(vistaLocal>Local.etapa+1){vistaLocal=Local.etapa+1;VistaPatio();return;}
            CambiarPaginaLocal(1);
            return;
        }
        mode=Mode.Patio;VistaPatio();
        if(fichaLocal==0 && vistaLocal>0)
            Visitar(vistaLocal==1?EstacionesPatio.Lugar.Jugos:EstacionesPatio.Lugar.Tarima);
    }
    void PintarNegocio(){
        if(viendoAbono){PintarAbono();return;}
        Card(Volver,paper,15);
        Dibujo(Arte("volver"),Cuadro(Volver.center,31));
        string nombre=Negocio.Nombres[nombreLocal];
        if(!SaldoEnCabecera)Title(nombre,38,nombre.Length>11?21:25,gold);
        SaldoLocal();
        string aviso=fichaLocal==0?(vistaLocal==Local.etapa?"TU LOCAL":"VISTA PREVIA")+"   •   "+Negocio.Locales[vistaLocal]:
            fichaLocal==1?EncabezadoMetas():"VISTA PREVIA • "+Negocio.Ambientes[horaLocal];
        Card(Centrar(InicioLocal-25,346,33),ink,15);
        Text(Centrar(InicioLocal-25,344,33),Time.time<finMensaje?notaLocal:aviso,14,gold);
        Fill(new Rect(0,InicioLocal-3,400,H-InicioLocal+20),gold,24);
        Fill(new Rect(0,InicioLocal,400,H-InicioLocal+20),ink,24);
        for(int i=0;i<3;i++){
            var r=PestanaLocal(i);
            Fill(r,i==fichaLocal?gold:uva,13);
            Text(r,pestanasLocal[i],15,i==fichaLocal?ink:paper);
        }
        string accion="VOLVER AL PATIO";
        if(fichaLocal==0){
            for(int i=0;i<3;i++){
                var r=ElegirObra(i);
                Fill(r,vistaLocal==i?paper:uva,11);
                Text(r,"NIVEL "+(i+1),15,vistaLocal==i?ink:paper);
            }
            bool falta=vistaLocal>Local.etapa;
            bool salta=vistaLocal>Local.etapa+1;
            float medio=(InicioLocal+114+H-79)/2;
            string linea=salta?"AMPLÍA PRIMERO AL NIVEL 2":falta?Negocio.Precio(vistaLocal)+" MONEDAS   •   "+Negocio.Requisito(vistaLocal)+" FAMA":
                vistaLocal<Local.etapa?"YA CONSTRUIDO":"NIVEL ACTUAL";
            Text(Centrar(medio-13,370,26),linea,16,gold);
            Text(Centrar(medio+12,370,22),vistaLocal==0?"La casa donde empezó todo":vistaLocal==1?
                "Elige la bebida de la casa":"Pon a bailar al barrio con tu rocola",13,paper);
            if(falta)accion=salta?"VER NIVEL 2":Local.Disponible(vistaLocal)?"AMPLIAR MI LOCAL":"CÓMO GANAR MONEDAS";
            else if(vistaLocal>0)accion=vistaLocal==1?"IR AL PUESTO DE JUGOS":"IR A LA TARIMA";
        }else if(fichaLocal==1){
            PintarCalendario();
            accion=AccionMetas();
        }else{
            for(int f=0;f<3;f++){
                for(int d=-1;d<=1;d+=2){
                    var r=FlechaLocal(f,d);
                    Fill(r,paper,12);
                    Text(r,d<0?"ANT.":"SIG.",14,ink);
                }
                float y=FlechaLocal(f,1).center.y;
                Text(Centrar(y-11,240,20),f==0?"NOMBRE":f==1?"AMBIENTE":Local.Ganada(cometaLocal)?"COMETA":"COMPLETA "+cometaLocal+(cometaLocal==1?" VUELTA":" VUELTAS"),12,gold);
                Text(Centrar(y+10,240,22),f==0?nombre:f==1?Negocio.Ambientes[horaLocal]:Negocio.Cometas[cometaLocal],16,paper);
            }
            accion=Local.Ganada(cometaLocal)?"GUARDAR ESTILO":"VER META SEMANAL";
        }
        if(confirmarObra){
            Fill(new Rect(0,0,400,H),new Color(.07f,.02f,.12f,.82f));
            Card(Centrar(H*.48f,348,169),uva,23);
            Title(Negocio.Locales[vistaLocal],H*.48f-46,20,gold);
            Title("GASTAS "+Negocio.Precio(vistaLocal)+" MONEDAS",H*.48f-6,16,paper);
            Title("TE QUEDAN "+(Local.monedas-Negocio.Precio(vistaLocal)),H*.48f+26,15,gold);
            Title("Toca fuera para cancelar",H*.48f+60,12,paper);
            Button(AceptarObra,"CONFIRMAR MEJORA",gold,19);
            return;
        }
        Button(AccionLocal,accion,gold,accion.Length>18?16:19);
    }
}
