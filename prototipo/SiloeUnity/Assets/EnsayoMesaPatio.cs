#if PRUEBA_PATIO && UNITY_STANDALONE_WIN
using System.Collections;
using UnityEngine;
using Lugar=EstacionesPatio.Lugar;

public sealed partial class Tejo {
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
                if(giro==0){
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
