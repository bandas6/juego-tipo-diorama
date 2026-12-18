using UnityEngine;
using Lugar=EstacionesPatio.Lugar;

// Los dos anexos se tocan directamente en la maqueta y usan la misma cámara que la mesa.
public sealed partial class Tejo {
    bool EnTerraza=>lugar==Lugar.Jugos || lugar==Lugar.Tarima;
    int bebidaVista;
    float servirHasta;
    static readonly string[] refrescos={"LULADA","CHAMPÚS","CHOLADO"};
    Rect Sabor(int id)=>new Rect(16+125*id,H-182,118,54);
    Rect Disco(bool siguiente)=>new Rect(siguiente?326:21,H-183,53,54);
    Rect CerrarTerraza=>Centrar(H-59,348,61);
    void TocarTerraza(Vector2 p){
        if(CerrarTerraza.Contains(p)){
            if(lugar==Lugar.Jugos && bebidaVista!=Local.bebida){
                Local.bebida=bebidaVista;
                GuardarLocal();avisoPatio=Time.time+1.7f;
            }
            Visitar(Lugar.Patio);
            return;
        }
        if(lugar==Lugar.Jugos){
            for(int i=0;i<refrescos.Length;i++){
                if(!Sabor(i).Contains(p))continue;
                bebidaVista=i;
                piezas.Servir(i);
                court.grada.Brindar();
                servirHasta=relojBarrio+.33f;
                return;
            }
        }else if(Disco(false).Contains(p) || Disco(true).Contains(p)){
            sonido.musica.Cambiar(p.x<200?-1:1);
            DatosLocales.Save();
        }
    }
    void PintarTerraza(){
        bool barra=lugar==Lugar.Jugos;
        Card(Centrar(49,230,55),ink,15);
        Title(barra?"PUESTO DE JUGOS":"TARIMA DE SALSA",49,20,gold);
        Fill(new Rect(0,H-232,400,250),gold,23);
        Fill(new Rect(0,H-229,400,250),ink,23);
        if(barra){
            Title("LA ESPECIALIDAD DE LA CASA",H-207,15,gold);
            for(int i=0;i<refrescos.Length;i++)
                Button(Sabor(i),refrescos[i],i==bebidaVista?gold:uva,15);
            Title("Elige el vaso que se verá en tu patio",H-106,13,paper);
        }else{
            Title("MÚSICA DE MI PATIO",H-207,15,gold);
            for(int i=0;i<2;i++){
                var r=Disco(i==1);
                Fill(r,gold,14);
                Punta(r.center,i==1);
            }
            Text(Centrar(H-157,240,46),sonido.musica.Titulo,sonido.musica.Titulo.Length>17?14:17,paper);
            if(sonido.Silencio || sonido.Nivel(3)==0)
                Title("Música en silencio • Ajusta en la rocola",H-106,13,gold);
            else{
                float pulso=sonido.musica.Pulso(relojBarrio);
                for(int i=0;i<9;i++){
                    float h=CamaraEstable?11:6+16*Mathf.Pow(.5f+.5f*Mathf.Cos(2*Mathf.PI*pulso-.56f*Mathf.Abs(i-4)),2);
                    Fill(new Rect(125+i*18,H-106-h/2,7,h),i%2==0?gold:jade,3);
                }
            }
        }
        Button(CerrarTerraza,barra && bebidaVista!=Local.bebida?"SERVIR "+refrescos[bebidaVista]:"VOLVER AL PATIO",gold,19);
    }
}
