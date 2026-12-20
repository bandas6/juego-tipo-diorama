using UnityEngine;

public sealed partial class Tejo {
    int piezaNorte=-1;
    bool premioNorte;
    Rect FichaNorte=>Centrar(H-141,366,44);
    Rect RegaloMauro=>Centrar(H*.668f,354,93);
    Rect RegaloVera=>Centrar(CentroCanicas.y,324,138);
    Rect OpcionNorte(int i)=>new Rect(79+i*103,21,99,49);
    Rect AccionNorte=>Centrar(H-118,342,50);
    Rect CerrarNorte=>Centrar(H-53,342,50);
    bool TengoRecuerdo=>(Local.RecuerdosNorte&(1<<piezaNorte))!=0;
    bool Exhibido=>(Local.EnRepisa&(1<<piezaNorte))!=0;
    void VerNorte(int i){
        piezaNorte=i;
        if(!viendoRecuerdo)VerRecuerdo();
        else{
            recuerdoGrande.sharedMesh=piezas.Recuerdo(IdRecuerdo);
            anguloRecuerdo=-18;
            girandoRecuerdo=false;
            MostrarRecuerdo();
        }
    }
    bool TocarRecuerdoNorte(Vector2 p){
        if(mode==Mode.Patio){
            for(int i=0;i<3;i++)if(OpcionNorte(i).Contains(p)){VerNorte(i);return true;}
        }
        if(CerrarNorte.Contains(p)){CerrarRecuerdo();return true;}
        if(!AccionNorte.Contains(p))return false;
        if(TengoRecuerdo){
            Local.recuerdosGuardados^=1<<piezaNorte;
            GuardarLocal();
            piezas.ExponerNorte(Local.EnRepisa);
        }else{
            int id=piezaNorte==2?Pasaporte.Cucunuba:piezaNorte==0?Pasaporte.Altagracia:Pasaporte.Caldas;
            CerrarRecuerdo();
            if(mode==Mode.Patio){
                ReiniciarPaseo();
                OcultarSolar();
                AbrirPasaporte(destino:id);
                desdeVitrina=true;
                EntrarZaguan();
            }else if(CalleRuta)EntrarZaguan();
            else if(mode==Mode.Viaje && canicas==null && puertas==null)IniciarEscala();
        }
        return true;
    }
    void PintarRecuerdoNorte(){
        bool vera=piezaNorte==1,finca=piezaNorte==2;
        int ganadas=finca?Local.victoriasFinca:vera?Local.victoriasVera:Local.victoriasMauro;
        Banderas(-34);
        Card(Volver,paper,15);
        Dibujo(Arte("volver"),Cuadro(Volver.center,31));
        if(mode==Mode.Patio){
            Button(OpcionNorte(0),"ALTAGRACIA",piezaNorte==0?gold:uva,11);
            Button(OpcionNorte(1),"CALDAS",vera?gold:uva,12);
            Button(OpcionNorte(2),"CUCUNUBÁ",finca?gold:uva,12);
        }else{
            var banda=new Rect(86,20,295,48);
            Card(banda,ink,15);
            Text(banda,premioNorte && (canicas!=null || puertas!=null || mode==Mode.Sapo)?"¡NUEVO RECUERDO!":finca?"CUCUNUBÁ":vera?"CALDAS":"ALTAGRACIA",19,gold);
        }
        Title(finca?"OVEJITA DEL TELAR":vera?"MATERA ESMALTADA":"MOLINO DE CAFÉ",Mathf.Max(97,H*.145f),22,paper);
        Title("DESLIZA PARA GIRAR",H*.515f,12,gold);
        float y=(H*.54f+AccionNorte.y)*.5f;
        Card(Centrar(y,352,Mathf.Min(122,AccionNorte.y-H*.54f-22)),ink,15);
        Dibujo(medallas[finca?Pasaporte.Anfitrion(Pasaporte.Cucunuba,jugador):vera?Grada.Vera:Grada.Mauro],Cuadro(new Vector2(71,y),73));
        Text(new Rect(111,y-40,254,27),finca?"FINCA DEL TELAR":vera?"VERA • LA CERAMISTA":"MAURO • EL CAFETERO",15,gold);
        Text(new Rect(109,y-13,258,27),TengoRecuerdo?(Exhibido?"EN MI PATIO":"EN LA COLECCIÓN"):finca?"GANA EN CUCUNUBÁ":vera?"GANA EL DUELO DE CANICAS":"GANA EL DUELO DE SAPO",13,paper);
        Text(new Rect(109,y+13,258,27),ganadas==0?(finca?"El centro vale diez":vera?"Busca un doble choque":"Apunta a las bocas laterales"):ganadas+(ganadas==1?" VICTORIA":" VICTORIAS")+"  •  RÉCORD "+(finca?Local.marcaFinca:vera?Local.marcaVera:Local.marcaMauro),12,paper);
        Button(AccionNorte,TengoRecuerdo?(Exhibido?"GUARDAR EN LA COLECCIÓN":"EXHIBIR EN MI PATIO"):finca?"IR A JUGAR CUCUNUBÁ":vera?"IR A JUGAR CON VERA":"IR A JUGAR CON MAURO",gold,16);
        Button(CerrarNorte,mode==Mode.Patio?"VOLVER A LA VITRINA":canicas!=null || puertas!=null || mode==Mode.Sapo?"VOLVER AL RESULTADO":"VOLVER",uva,15);
    }
}
