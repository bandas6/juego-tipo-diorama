using UnityEngine;

public sealed partial class Tejo {
    bool puntosAbiertos;
    Rect AbrirPuntos=>new Rect(76,H-68,177,48);
    Rect CerrarPuntos=>Centrar(H-46,335,55);
    bool PuedeConsultar=>Humano && (faseSapo==FaseSapo.Listo || faseSapo==FaseSapo.Resultado);
    bool ConsultarPuntos(Vector2 p,bool down,bool atras){
        if(puntosAbiertos){
            if(atras || (down && CerrarPuntos.Contains(p))){
                puntosAbiertos=false;
                VistaSapo(true);
            }
            return true;
        }
        if(!PuedeConsultar || !down || !AbrirPuntos.Contains(p))return false;
        puntosAbiertos=true;
        VistaSapo(true);
        return true;
    }
    void EtiquetaMesa(Vector3 pos,int valor){
        var centro=PantallaMesa(pos);
        Color fondo=valor>=50?gold:valor==40?jade:ink;
        var r=Cuadro(centro,23);
        Fill(Cuadro(centro,26),valor<50?paper:ink,12);
        Fill(r,fondo,10);
        Text(r,valor.ToString(),12,valor>=50?ink:paper);
    }
    void PuntosDeMesa(){
        // Misma proyección y coordenadas que los huecos físicos. Sin introducir
        // blancos alternativos ni cambiar el origen de lanzamiento.
        for(int i=0;i<Argolla.NumeroHuecos(tipoMesa);i++){
            var p=Argolla.Hueco(i,tipoMesa);
            EtiquetaMesa(new Vector3(p.x,Argolla.Tabla,p.y),Argolla.Valor(i));
        }
        for(int lado=-1;lado<=1;lado+=2)EtiquetaMesa(Argolla.Pared(lado),Argolla.PuntosPared);
        for(int i=0;i<Argolla.NumeroFiguras(tipoMesa);i++){
            var sapo=Argolla.FiguraEn(tipoMesa,i);
            EtiquetaMesa(sapo.boca,sapo.valor);
        }
        var cabecera=Centrar(Mathf.Max(155,H*.243f),308,42);
        Card(cabecera,ink,14);
        Text(cabecera,"PUNTAJES • "+nombresMesa[(int)tipoMesa],17,gold);
        float y=H-164;
        Card(Centrar(y,366,148),ink,16);
        Text(Centrar(y-50,350,25),"TUS ARGOLLAS   •   "+tanda.Puntos+" PUNTOS",16,gold);
        for(int i=0;i<TandaSapo.Capacidad;i++){
            var r=new Rect(31+i*57,y-31,52,56);
            var ficha=tanda[i];
            Fill(r,ficha!=null && ficha.puntos>0?jade:uva,10);
            Text(new Rect(r.x,r.y+3,r.width,20), "N° "+(i+1),11,paper);
            Text(new Rect(r.x,r.y+20,r.width,32),ficha==null?"-":ficha.puntos.ToString(),19,ficha==null?paper:gold);
        }
        Text(Centrar(y+46,348,36),"UN CHOQUE PUEDE METER OTRA ARGOLLA",12,paper);
        Button(CerrarPuntos,"VOLVER A LA RAYA",gold,17);
    }
}
