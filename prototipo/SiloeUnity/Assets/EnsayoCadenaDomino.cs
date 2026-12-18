#if PRUEBA_PATIO && UNITY_STANDALONE_WIN
using UnityEngine;
using System.Collections;

public sealed partial class Tejo {
    IEnumerator ProbarTrazado(){
        Rect[] cajas=new Rect[28];
        int dobles=0;
        bool foto=false;
        for(int semilla=0;semilla<100;semilla++){
            domino=new Domino(semilla,4,0);
            while(domino.Estado==Domino.Fin.EnJuego){
                int indice=domino.Elegir(out bool izq);
                if(indice<0){domino.RobarOPasar();continue;}
                domino.Poner(indice,izq);
                var zona=PanoDomino;
                int cantidad=0;
                bool verticalAnterior=false;
                for(int i=0;i<domino.Mesa.Count;i++){
                    var f=domino.Mesa[i];
                    var pos=PosicionMesa(i,out float l,out bool vertical,out _);
                    if(vertical && verticalAnterior)throw new System.Exception("Doble prolongado en un codo");
                    verticalAnterior=vertical;
                    if(f.a==f.b){
                        if(!vertical)throw new System.Exception("Doble sin cruzar");
                        cantidad++;dobles++;
                    }
                    var tam=vertical?new Vector2(l,l*2):new Vector2(l*2,l);
                    cajas[i]=new Rect(pos-tam*.5f,tam);
                    if(!zona.Contains(cajas[i].min) || !zona.Contains(cajas[i].max))throw new System.Exception("Cadena fuera del paño");
                    for(int j=0;j<i;j++)if(cajas[i].Overlaps(cajas[j]))throw new System.Exception("Fichas superpuestas");
                }
                if(!foto && cantidad>=3 && domino.Mesa.Count>=11 && domino.Turno==0 && domino.PuedeJugar){
                    foto=true;reparto=golpeFicha=-100;mensajeMesa="POR PAREJAS";
                    elegida=domino.Elegir(out _);
                    yield return Captura("Dobles");
                }
            }
        }
        Debug.Log("Trazado OK · "+dobles+" dobles revisados");
    }
}
#endif
