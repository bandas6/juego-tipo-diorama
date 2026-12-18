using UnityEngine;

public sealed partial class Tejo {
    Rect OpcionPausaAncha(int i)=>new Rect(AnchoVista*.5f+71,64+i*68,192,54);
    Rect CanalAncho(int i,bool mas)=>new Rect(AnchoVista*.5f-(mas?10:184),138+i*57,46,46);
    Rect PistaAncha(bool proxima)=>new Rect(AnchoVista*.5f-(proxima?10:262),66,46,46);
    Rect OpcionFinAncha(int i)=>new Rect(AnchoVista*.5f-270+i*275,330,265,52);
    Rect MostrarCodigoAncho=>CentroAncho(281,370,54);
    void VeloAncho()=>Fill(new Rect(0,0,AnchoVista,400),new Color(.07f,.02f,.1f,.79f));
    void TextoAncho(string texto,float y,int tam,Color color){
        Text(CentroAncho(y,548,tam*2),texto,tam,color);
    }
    bool AccionPanelAncho(Vector2 p,bool down,bool held,bool up){
        bool atras=Input.GetKeyDown(KeyCode.Escape);
        if(paused){
            if(leyendoReglas){
                if(atras || down && OpcionFinAncha(0).Contains(p))leyendoReglas=false;
                else if(down && OpcionFinAncha(1).Contains(p))ContinuarPartida();
                return true;
            }
            if(atras || down && OpcionPausaAncha(0).Contains(p)){ContinuarPartida();return true;}
            if(!down)return true;
            if(OpcionPausaAncha(1).Contains(p))leyendoReglas=true;
            else if(OpcionPausaAncha(2).Contains(p))sonido.Silenciar();
            else if(OpcionPausaAncha(3).Contains(p))SalirDelDuelo();
            else for(int j=0;j<2;j++){
                if(PistaAncha(j==1).Contains(p))sonido.musica.Cambiar(j==1?1:-1);
                for(int i=0;i<4;i++)if(CanalAncho(i,j==1).Contains(p)){
                    if(sonido.Silencio)sonido.Silenciar();
                    sonido.Ajustar(i,j==1?1:-1);
                }
            }
            return true;
        }
        if(entregar){
            if(down && PausaMesa.Contains(p))p=BackButton.center;
            else if(!RecibirCelular.Contains(p))p=Vector2.zero;
            AccionCambio(p,down,held,up);
            return true;
        }
        if(faseBillar!=FaseBillar.Final)return false;
        if(atras || down && OpcionFinAncha(0).Contains(p)){
            if(retoIndividual)SalirRetoIndividual(false);
            else if(leccionBillar)FinEnsayo();
            else Patio();
        }else if(down && OpcionFinAncha(1).Contains(p)){
            if(retoIndividual)RepetirDesafio();
            else JugarBillar(leccionBillar);
        }else if(down && retoIndividual && MostrarCodigoAncho.Contains(p))SalirRetoIndividual(true);
        return true;
    }
    void PausaHorizontal(){
        VeloAncho();
        TextoAncho(leyendoReglas?"CÓMO JUGAR  •  "+NombreBillar:"PAUSA  •  "+NombreBillar,32,20,gold);
        if(leyendoReglas){
            bool nueve=pool!=null && pool.nueve;
            void Paso(int i,string titulo,string texto){
                float y=100+86*i;
                Card(CentroAncho(y,538,75),ink,16);
                TextoAncho(titulo,y-15,16,gold);
                TextoAncho(texto,y+14,13,paper);
            }
            Paso(0,"APUNTA Y BAJA EL TACO","Suelta para tirar. Sube hasta el inicio para cancelar.");
            Paso(1,pool==null?"TOCA LAS OTRAS DOS BOLAS":"SAQUE Y FALTAS",pool==null?
                carambola.Libre?"Puedes sumar sin tocar banda. Cinco tiros por persona.":"Rebota tres veces antes del segundo contacto distinto.":
                "Mete una o lleva cuatro a banda. Con falta, blanca en mano.");
            Paso(2,pool==null?"EFECTO":nueve?"PRIMERO LA MENOR":"LISAS O RAYADAS",pool==null?
                "Arriba para seguir, abajo para volver. Los lados cambian el rebote.":
                nueve?"Ganas con la 9. Si cae con falta, vuelve al paño.":"Tras el saque define tu grupo, mete las tuyas y luego la 8.");
            Button(OpcionFinAncha(0),"VOLVER",uva,16);
            Button(OpcionFinAncha(1),"CONTINUAR",gold,17);
            return;
        }
        float centro=AnchoVista*.5f;
        Card(new Rect(centro-276,55,326,317),ink,17);
        for(int j=0;j<2;j++)Button(PistaAncha(j==1),j==0?"<":">",gold,19);
        Text(new Rect(centro-215,62,203,52),sonido.musica.Titulo,13,paper);
        for(int i=0;i<4;i++){
            var menos=CanalAncho(i,false);
            Button(menos,"-",uva,20);Button(CanalAncho(i,true),"+",uva,20);
            Text(new Rect(centro-271,menos.y,84,46),canales[i],12,paper);
            for(int k=0;k<5;k++)Fill(new Rect(centro-128+k*24,menos.y+13,19,20),!sonido.Silencio && k<sonido.Nivel(i)?gold:uva,3);
        }
        Button(OpcionPausaAncha(0),"CONTINUAR",gold,17);
        Button(OpcionPausaAncha(1),"CÓMO JUGAR",jade,16);
        Button(OpcionPausaAncha(2),sonido.Silencio?"ACTIVAR SONIDO":"SILENCIAR",uva,15);
        Button(OpcionPausaAncha(3),retoIndividual?"VOLVER A RETOS":"VOLVER AL PATIO",red,15);
    }
    void RelevoHorizontal(){
        VeloAncho();
        Button(PausaMesa,"II",uva,19);
        TextoAncho(round==1 && turn==0?"EMPIEZA J1":"PASA EL CELULAR",48,23,gold);
        Dibujo(caras[turn==0?jugador:Rival],CentroAncho(135,118,118),59);
        TextoAncho(TurnoLocal,216,18,paper);
        TextoAncho(pool!=null?ObjetivoPool(turn):turn==0?"JUEGAS CON LA BLANCA":"JUEGAS CON LA AMARILLA",249,14,gold);
        Button(RecibirCelular,"¡A JUGAR!",recibiendo?jade:gold);
        if(serieLocal.Total>0)TextoAncho($"SERIE   •   J1   {serieLocal.uno}    J2   {serieLocal.dos}    EMPATES   {serieLocal.empates}",367,14,paper);
    }
    void FinalHorizontal(){
        VeloAncho();
        if(leccionBillar){
            if(desdeArriba)DibujarRecorrido();
            TextoAncho(MotivoBillar(),29,19,gold);
            TextoAncho(carambola.Punto?"¡LO LOGRASTE!":(dirBillar-RumboLeccion).sqrMagnitude>1e-8f?"PRUEBA TOCAR EL ARO DORADO":"PRUEBA CON EL 91 % DE FUERZA",309,13,paper);
        }else if(retoIndividual){
            TextoAncho("RETO DE BILLAR",55,23,gold);
            TextoAncho(Comparacion,121,18,paper);
            TextoAncho(aceptado?"TÚ  "+marcaReto+"   •   META  "+visita.marca:marcaReto+" CARAMBOLAS EN CINCO TIROS",169,17,gold);
            TextoAncho(mejorMarca>marcaReto?"MEJOR MARCA  "+Puntaje(mejorMarca):"SIN MONEDAS NI COPAS",209,14,paper);
            Button(MostrarCodigoAncho,AccionCodigo,jade,18);
        }else{
            int a=points[0],b=points[1];
            TextoAncho(a==b?"¡EMPATE!":Dos?(a>b?"¡GANÓ J1!":"¡GANÓ J2!"):a>b?"¡GANASTE!":"GANÓ "+Nombres[Rival],43,24,gold);
            for(int i=0;i<=1;i++){
                float x=AnchoVista*.5f+(2*i-1)*166;
                int id=i==0?jugador:Rival;
                RetratoMesa(id,Cuadro(new Vector2(x,126),82),points[i]>points[1-i]);
                Text(new Rect(x-95,169,190,29),Nombres[id],14,paper);
            }
            TextoAncho(a+"  -  "+b,128,29,paper);
            TextoAncho(NombreBillar,166,14,gold);
            if(Dos)TextoAncho($"SERIE   •   J1  {serieLocal.uno}    J2  {serieLocal.dos}    EMPATES  {serieLocal.empates}",243,16,gold);
            else{
                var yo=balance[0];var rival=balance[1];
                TextoAncho(pool==null?$"AMBAS BOLAS  {yo.dosBolas} - {rival.dosBolas}     •     TRES BANDAS  {yo.bandas} - {rival.bandas}":
                    $"EMBOCADAS  {yo.aciertos} - {rival.aciertos}     •     FALTAS  {yo.faltas} - {rival.faltas}",223,14,paper);
                TextoAncho(Recibo,254,15,gold);
            }
            TextoAncho(Dos?"LA SERIE TERMINA AL VOLVER AL PATIO":ConsejoLibre(),291,13,paper);
        }
        Button(OpcionFinAncha(0),leccionBillar?RegresoEnsayo:retoIndividual?"RETOS":"VOLVER AL PATIO",uva,16);
        Button(OpcionFinAncha(1),leccionBillar?"REPETIR TIRO":retoIndividual?"REPETIR":"REVANCHA",gold,18);
    }
}
