#if PRUEBA_PATIO && UNITY_STANDALONE_WIN
using System.Collections;
using UnityEngine;
using Lugar=EstacionesPatio.Lugar;

public sealed partial class Tejo {
    IEnumerator EnsayoTerraza(){
        void Ver(bool ok,string caso){if(!ok)throw new System.Exception("Terraza · "+caso);}
        void Tocar(Rect r)=>AccionPatio(r.center,true,true,false);
        void Acercar(Vector3 punto,float angulo){
            orbit=angulo;
            VistaPatio();
            press=Project(punto);
            AccionPatio(press,true,true,false);
            AccionPatio(press,false,false,true);
        }
        var perfil=liga;
        float anterior=orbit;
        liga=LigaSiloe.Leer("");
        ciudad.Ocultar();Patio();
        var barra=EstacionesPatio.Barra;
        var tarima=EstacionesPatio.Escenario;
        Acercar(barra,0);Ver(!EnDetalle,"sin puesto al inicio");
        Acercar(tarima,0);Ver(!EnDetalle,"sin tarima al inicio");
        Local.etapa=1;Local.reputacion=8;
        Acercar(tarima,0);Ver(!EnDetalle,"sin tarima en nivel dos");
        Acercar(barra,0);
        Ver(lugar==Lugar.Jugos,"entrada de barra");
        while(EnMovimiento)yield return null;
        Tocar(Sabor(2));Tocar(Volver);
        while(EnMovimiento)yield return null;
        Ver(Local.bebida==0 && piezas.BebidaVisible.name=="Lulada","descartar");
        var mallas=new[]{"Lulada","Champus","Cholado"};
        for(int i=0;i<3;i++){
            Acercar(barra,(i-1)*22);
            Ver(lugar==Lugar.Jugos,"toque barra "+i+" en "+press);
            while(EnMovimiento)yield return null;
            Tocar(Sabor(i));
            yield return new WaitForSeconds(.4f);
            Ver(court.cam.cullingMask==1<<EstacionesPatio.Anexos && piezas.BebidaVisible.name==mallas[i],"vista previa "+i);
            yield return Captura("Bebida"+i);
            Tocar(CerrarTerraza);
            while(EnMovimiento)yield return null;
            Ver(!EnDetalle && (court.cam.cullingMask&(1<<EstacionesPatio.Capa))!=0 && Local.bebida==i && LigaSiloe.Cargar().negocio.bebida==i,"guardar bebida "+i);
        }
        Ver(Local.monedas==0 && Local.reputacion==8,"sin alterar saldo");
        Local.etapa=2;Local.reputacion=35;Local.NuevoDia(Negocio.Hoy);
        string antes=JsonUtility.ToJson(liga);
        int nivel=sonido.Nivel(3);
        bool silencio=sonido.Silencio;
        string pista=sonido.musica.Titulo;
        for(int i=-1;i<2;i++){
            Local.ambiente=i+1;
            Acercar(tarima,i*22);
            Ver(lugar==Lugar.Tarima,"toque tarima "+i+" en "+press);
            while(EnMovimiento)yield return null;
            Tocar(Disco(false));
            Ver(sonido.musica.Titulo!=pista,"anterior");
            Tocar(Disco(true));
            Ver(sonido.musica.Titulo==pista,"siguiente");
            if(i==0){
                for(int j=0;j<Rocola.Titulos.Length;j++){
                    Ver(sonido.musica.Pulso(2)>=0,"pulso");
                    Tocar(Disco(true));
                }
                Ver(sonido.musica.Titulo==pista,"ciclo");
            }
            yield return Captura("TarimaPatio"+(i+1));
            Tocar(CerrarTerraza);
            while(EnMovimiento)yield return null;
        }
        for(int i=1;i<=2;i++){
            Tocar(EntradaNegocio);
            AccionNegocio(ElegirObra(i).center,true);
            yield return Captura("AccesoTerraza"+i);
            AccionNegocio(AccionLocal.center,true);
            Ver(mode==Mode.Patio && lugar==(i==1?Lugar.Jugos:Lugar.Tarima),"acceso desde Mi local");
            while(EnMovimiento)yield return null;
            Tocar(Volver);
            while(EnMovimiento)yield return null;
        }
        Local.ambiente=0;
        Ver(nivel==sonido.Nivel(3) && silencio==sonido.Silencio && antes==JsonUtility.ToJson(liga),"volumen y liga");
        orbit=0;VistaPatio();avisoPatio=0;
        yield return Captura("Terraza");
        liga=perfil;orbit=anterior;GuardarLocal();
        Patio();AbrirCiudad();
        while(entrar!=0)yield return null;
        Debug.Log("Terraza OK · niveles, tres bebidas, cancelar, guardar, ocho pistas, tres ángulos y volumen intacto");
    }
}
#endif
