using UnityEngine;

// Cada juego conserva su código y su marca. Una visita solo sustituye la apariencia
// del diorama mientras está abierta. Nunca se escribe en el perfil del anfitrión.
public sealed partial class Tejo {
    const string ClaveInvitacion="siloe.postal.1";
    enum Hoja { Retos, Digitar, Visita, Codigo }
    Hoja hoja;
    Invitacion visita;
    bool EnVisita=>mode==Mode.Retos && hoja==Hoja.Visita;
    bool retoMesa,aceptado,marcaPropia;
    int mejorMarca;
    string AccionCodigo=>mejorMarca>marcaReto?"VER MI MEJOR MARCA":"VER MI CÓDIGO";
    Rect MejorarPostal=>Centrar(H*.704f,333,58);
    int semillaReto,marcaReto;
    string entradaPostal="",notaPostal="";
    string Comparacion=>!aceptado?"TU MARCA   "+Puntaje(marcaReto):
        marcaReto>visita.marca?"¡SUPERASTE LA MARCA!":marcaReto==visita.marca?"¡IGUALASTE LA MARCA!":"NO ALCANZASTE LA MARCA";
    static string Puntaje(int n)=>n>0?"+"+n:n.ToString();
    Rect EntradaRetos=>new Rect(269,H*.155f-23,114,46);
    Rect CrearPostal=>Centrar(H*.588f,340,58);
    Rect RecibirPostal=>Centrar(H*.705f,340,58);
    Rect RecordarPostal=>Centrar(H*.817f,340,49);
    Rect TeclaPostal(int pos)=>new Rect(32+pos%3*114,H*.318f+pos/3*H*.098f,108,H*.098f-8);
    Rect BotonPostal=>Centrar(H*.828f,333,59);
    Rect OtraPostal=>Centrar(H*.935f,308,48);
    void AbrirRetos(){
        tocandoSolar=false;
        hoja=Hoja.Retos;mode=Mode.Retos;
        ElegirPostal(juegoPostal);
        VistaPatio();
    }
    void IniciarReto(bool competir,bool propio=false){
        aceptado=competir;
        marcaPropia=propio;
        if(competir){
            ElegirPostal(visita.juego);
            if(juegoPostal<2)zonaPostal=visita.Barrio;
        }
        semillaReto=competir?visita.semilla:juegoPostal>=2?Random.Range(0,Invitacion.Repartos):
            Random.Range(0,Invitacion.Repartos/3)*3+zonaPostal;
        if(juegoPostal!=2){PrepararRetoIndividual();return;}
        modalidadMesa=0;
        retoMesa=true;
        JugarDomino();
    }
    void SellarPostal(){
        marcaReto=Invitacion.Puntuar(domino);
        GuardarPostal();
    }
    void GuardarPostal(){
        // Crear una prueba nueva inicia otra marca. Repetir conserva el mejor
        // resultado propio de esta semilla, incluso si el juego admite negativos.
        mejorMarca=marcaReto;
        if(aceptado && Invitacion.Leer(ultimaPostal,out var anterior) &&
           anterior.juego==juegoPostal && anterior.semilla==semillaReto && anterior.marca>=marcaReto){
            mejorMarca=anterior.marca;
            return;
        }
        ultimaPostal=marcaPropia?
            new Invitacion(semillaReto,marcaReto,visita.etapa,visita.ambiente,visita.nombre,visita.aspecto,juegoPostal).Codigo():
            new Invitacion(semillaReto,marcaReto,Local.etapa,Local.ambiente,Local.letrero,decorado,juegoPostal).Codigo();
        DatosLocales.SetString(clavesPostal[juegoPostal],ultimaPostal);
        DatosLocales.Save();
    }
    void RepetirDesafio(){
        // La meta de una visita la fija el anfitrión durante todos los intentos.
        if(!aceptado || marcaPropia){
            if(!Invitacion.Leer(ultimaPostal,out var propia) || propia.juego!=juegoPostal || propia.semilla!=semillaReto)return;
            visita=propia;
            marcaPropia=aceptado=true;
        }
        if(retoMesa)JugarDomino(true);
        else ReintentarPostal();
    }
    void VerCodigo(){
        Patio();
        AbrirRetos();
        hoja=Hoja.Codigo;
    }
    void AccionRetos(Vector2 p,bool down,bool held,bool up){
        if(Input.GetKeyDown(KeyCode.Escape) || down && (Volver.Contains(p) || OtraPostal.Contains(p))){
            if(hoja==Hoja.Retos)Patio();
            else{
                if(EnVisita)piezas.ElegirMesa(tipoMesa);
                piezas.Aplicar(decorado);
                AbrirRetos();
            }
            return;
        }
        if(EnVisita){
            if(down && BotonPostal.Contains(p)){
                piezas.ElegirMesa(tipoMesa);
                piezas.Aplicar(decorado);
                IniciarReto(true);
                return;
            }
            if(down){origenGiro=orbit;tocandoSolar=p.y<H*.69f;}
            if(up || !held || Input.touchCount>1)tocandoSolar=false;
            if(tocandoSolar){
                orbit=Mathf.Clamp(origenGiro+(p.x-press.x)*.17f,-22,22);
                VistaPatio();
            }
            return;
        }
        if(!down)return;
        if(hoja==Hoja.Retos){
            for(int i=0;i<5;i++){
                if(CambiarReto(i).Contains(p)){ElegirPostal(i);return;}
                if(juegoPostal<2 && i<3 && LugarReto(i).Contains(p)){zonaPostal=i;return;}
            }
            if(CrearPostal.Contains(p))IniciarReto(false);
            else if(RecibirPostal.Contains(p)){hoja=Hoja.Digitar;entradaPostal="";}
            else if(ultimaPostal!="" && RecordarPostal.Contains(p))hoja=Hoja.Codigo;
            return;
        }
        if(hoja==Hoja.Codigo){
            if(MejorarPostal.Contains(p)){
                if(Invitacion.Leer(ultimaPostal,out var propia) && propia.juego==juegoPostal){
                    visita=propia;
                    IniciarReto(true,true);
                }
                return;
            }
            if(BotonPostal.Contains(p)){
#if !PRUEBA_PATIO
                GUIUtility.systemCopyBuffer=ultimaPostal;
#endif
                notaPostal="CÓDIGO COPIADO";
            }
            return;
        }
        for(int i=0;i<12;i++)if(TeclaPostal(i).Contains(p)){
            notaPostal="";
            if(i==9){
#if !PRUEBA_PATIO
                string copia=Invitacion.Digitos(GUIUtility.systemCopyBuffer);
                if(copia.Length==16)entradaPostal=copia;
                else notaPostal="COPIA LOS 16 DÍGITOS";
#endif
            }else if(i==11){
                if(entradaPostal.Length>0)entradaPostal=entradaPostal.Substring(0,entradaPostal.Length-1);
            }else if(entradaPostal.Length<16)entradaPostal+=i==10?"0":(i+1).ToString();
            return;
        }
        if(!BotonPostal.Contains(p))return;
        if(!Invitacion.Leer(entradaPostal,out visita)){
            notaPostal=entradaPostal.Length<16?"FALTAN "+(16-entradaPostal.Length)+" DÍGITOS":"REVISA EL CÓDIGO";
            return;
        }
        notaPostal="";
        hoja=Hoja.Visita;
        piezas.ElegirMesa(MesaSapo.Siloe);
        piezas.Aplicar(visita.aspecto);
        VistaPatio();
    }
    void MostrarNumero(string numero,float y){
        string n=numero.PadRight(16,'-');
        for(int i=0;i<4;i++){
            var r=new Rect(15+i*94,y-24,88,48);
            Card(r,paper,10);
            Text(r,n.Substring(i*4,4),20,ink);
        }
    }
    void PintarRetos(){
        if(!EnVisita)Fill(new Rect(0,0,400,H),new Color(.09f,.03f,.135f,.935f));
        Card(Volver,paper,15);
        Dibujo(Arte("volver"),Cuadro(Volver.center,31));
        Title(EnVisita?"DE VISITA":hoja==Hoja.Codigo?"TU CÓDIGO":hoja==Hoja.Digitar?"VISITAR PATIO":"RETOS",48,24,gold);
        if(hoja==Hoja.Retos){
            CabeceraRetos();
            Button(CrearPostal,"JUGAR Y CREAR UN RETO",gold,17);
            Button(RecibirPostal,"VISITAR CON CÓDIGO",jade,17);
            if(ultimaPostal!="")Button(RecordarPostal,"MI CÓDIGO Y MI MARCA",uva,15);
            else Title("Sin internet, monedas ni copas.",H*.817f,14,paper);
        }else if(hoja==Hoja.Digitar){
            Title("CÓDIGO DE 16 DÍGITOS",H*.155f,14,paper);
            MostrarNumero(entradaPostal,H*.231f);
            for(int i=0;i<12;i++)
                Button(TeclaPostal(i),i==9?"PEGAR":i==11?"BORRAR":i==10?"0":(i+1).ToString(),i==9 || i==11?jade:uva,i==9 || i==11?14:21);
            Title(notaPostal,H*.742f,15,gold);
            Button(BotonPostal,"VISITAR PATIO",gold,18);
        }else if(EnVisita){
            var r=Centrar(H*.164f,282,47);
            Card(r,ink,18);
            Text(r,Negocio.Nombres[visita.nombre]+" • NIV. "+(visita.etapa+1),16,paper);
            Card(Centrar(H*.711f,363,66),ink,16);
            Title(Negocio.Juegos[visita.juego]+"  •  SUPERA "+Puntaje(visita.marca),H*.711f-12,18,gold);
            Title(DetalleReto(visita),H*.711f+13,13,paper);
            Button(BotonPostal,"ACEPTAR EL RETO",gold,18);
        }else if(Invitacion.Leer(ultimaPostal,out var postal)){
            Dibujo(insignia,Cuadro(new Vector2(200,H*.208f),86),20);
            Title(Negocio.Nombres[postal.nombre]+"  •  NIV. "+(postal.etapa+1),H*.311f,16,paper);
            Title(Negocio.Juegos[postal.juego]+"  •  TU MARCA "+Puntaje(postal.marca),H*.371f,19,gold);
            MostrarNumero(ultimaPostal,H*.465f);
            Title(DetalleReto(postal),H*.554f,13,paper);
            Title(notaPostal==""?"SE CONSERVA TU MEJOR RESULTADO":notaPostal,H*.608f,14,gold);
            Button(MejorarPostal,"REPETIR MI RETO",gold,18);
            Button(BotonPostal,"COPIAR CÓDIGO",jade,17);
        }
        Button(OtraPostal,hoja==Hoja.Retos?"MI PATIO":"VOLVER A RETOS",uva,15);
    }
}
