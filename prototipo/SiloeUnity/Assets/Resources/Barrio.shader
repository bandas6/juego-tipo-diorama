Shader "Tejo/Barrio" {
 SubShader {
  Tags { "RenderType"="Opaque" }
  Pass {
   Cull Off
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma target 3.0
   #include "UnityCG.cginc"
   float4 _ColorToldo, _PasoPatio, _HoraPatio;
   float _CarrilSapo, _MesaAlterna, _TiempoBarrio, _FijarCadena;
   float4 _Peones[4];
   float _FondoPatio;
   struct entrada { float4 p:POSITION; float4 c:COLOR; };
   struct salida { float4 pos:SV_POSITION; half3 c:COLOR; };
   salida vert(entrada v) {
      salida o;
      float t=_Time.y;
      int id=int(round(v.c.a*255.));
      float3 p=v.p.xyz;
      half luz=1;
      if(id==11 && _MesaAlterna>.5)p=float3(0,0,0);
      if(id==10)p.y-=_CarrilSapo;
      if(id==1) luz=.93+.12*sin(p.x*.032+p.z*.11+t*2.2);
      if(id==2){
          p.x+=2.6*sin(t*1.25+p.z*.075);
          luz=.87+.30*sin(p.z*.2+t*2.2);
      }
      if(id==3) luz=.85+.35*pow(.5+.5*sin(p.z*.05-t*4.),3.);
      if(id==4 && _ColorToldo.a>.5) v.c.rgb=_ColorToldo.rgb*v.c.r;
      if(id==5) luz=1.03+.19*sin(t*4.1+p.x*3.1);
      if(id>=6 && id<=9)p.x+=_PasoPatio[id-6];
      if(id==7 || id==8)p.z+=_FondoPatio;
      // El reloj de partida se detiene al pausar. Solo los vértices marcados
      // desde Blender reciben viento o luz variable.
      if(id==35 || id==36){
          // Las cabinas avanzan en sentidos opuestos siguiendo el cable.
          float u=frac(_TiempoBarrio/14.0);
          float dx=(u-.5)*6.8*(id==35?1.:-1.)*1.12;
          p+=float3(.99182,.104,-.12765)*dx;
      }
      if(id==37){
          p.y+=.022*sin(2.4*_TiempoBarrio+3.*p.x);
          luz=.91+.23*sin(2.4*_TiempoBarrio+3.*p.x);
      }
      if(id==38){
          p.xz+=float2(.99182,-.12765)*1.42*sin(_TiempoBarrio*.25);
          p.y+=.057*sin(_TiempoBarrio*1.76);
      }
      if(id==40){
          // El extremo del hilo queda fijo en el techo. La cola ondula con el viento.
          float a=.092*sin(1.71*_TiempoBarrio)+.034*sin(2.92*_TiempoBarrio);
          float2 hilo=p.xy-float2(2.18,3.36);
          p.xy+=float2(-hilo.y,hilo.x)*a-.5*hilo*a*a;
          p.x+=saturate(3.51-p.y)*saturate(p.x-3.1)*.126*sin(3.37*_TiempoBarrio+p.y*4.8);
          luz=1.+.11*sin(p.x*1.4+_TiempoBarrio);
      }
      if(id==39)p.x+=.064*sin(_TiempoBarrio*2.15+p.z*1.4);
      if(id>=41 && id<=44)p+=_Peones[clamp(id-41,0,3)].xyz;
      if(id>=30 && id<=34){
          float n=id-30;
          float fase=_FijarCadena>.5?9.:fmod(_TiempoBarrio,12.0);
          float entrada=smoothstep(0.,.41,fase-n*1.83);
          float recoger=smoothstep(11.1,11.72,fase);
          p.x+=(1.-entrada)*.38*(fmod(n,2.)<1.?-1.:1.);
          p.y+=.43*entrada*(1.-entrada)-.12*recoger;
          if(entrada<.001 || recoger>.99)p=float3(0,0,0);
      }
      if(id>=15 && id<30){
          float u=_TiempoBarrio;
          float brisa=sin(u*1.83+p.x*1.38)+.32*sin(u*3.91+p.z);
          if(id==15)p+=float3(.054,.021*brisa,.109)*brisa;
          if(id==16)p.z+=.032*brisa;
          if(id==17)luz=.88+.19*sin(u*1.12+p.x*13.+p.y*4.);
          if(id==18)p.x+=.028*brisa;
          if(id==19 || id==21){
              // Oscilación alrededor del punto de suspensión en el plano frontal.
              float ang=(id==19?.065:.103)*sin(u*2.28+sign(p.x)*1.7);
              float h=(id==19?(p.z>2.61?3.46:3.03):1.78)-p.y;
              p.xy+=float2(h*ang,.5*h*ang*ang);
          }
          if(id==20)luz=.85+.33*sin(u*5.03+p.y*4.8);
          if(id==22)luz=.98+.08*sin(u*2.7+p.x*2.1);
          if(id==23)p.x+=.044*brisa*saturate(p.y-1.7);
          if(id==24 || id==25){
              // Firulais mira a los jugadores y mueve la cola desde su base.
              float2 apoyo=id==24?float2(-3.384,-3.714):float2(-3.737,-3.33);
              float a=id==24?.24*sin(u*1.66)*saturate(sin(u*.58)+.58):.48*sin(u*9.1);
              float2 d=p.xz-apoyo;
              p.xz=apoyo+float2(d.x*cos(a)-d.y*sin(a),d.x*sin(a)+d.y*cos(a));
          }
      }
      o.pos=UnityObjectToClipPos(float4(p,1));
      if(_HoraPatio.a>0){
          half3 luzLocal=_HoraPatio.rgb;
          float foco=saturate(1.0-length(p.xz-float2(.4,2.4))*.29);
          luzLocal+=half3(.4,.16,.01)*foco*_HoraPatio.a;
          // La luz de las mesas se calcula en el patio, también para mallas
          // cuyo origen es el tablero. Solo de noche y sin luces dinámicas.
          if(_HoraPatio.a>.9){
             float3 lugar=mul(unity_ObjectToWorld,float4(p,1)).xyz;
             float2 d=abs(lugar.xz-float2(2.3,.55));
             d.y=min(d.y,abs(lugar.z+3.57));
             float2 caja=lugar.xz-float2(-1.23,.45);
             float r2=min(dot(d,d),dot(caja,caja));
             half lampara=saturate(1.38-r2*.51)*saturate(lugar.y*2.4);
             luzLocal=lerp(luzLocal,half3(1,.94,.92),lampara);
          }
          v.c.rgb*=id==5?half3(1.25,1.14,1.01):id==40?lerp(luzLocal,half3(1,1,1),.56):luzLocal;
      }
      o.c=v.c.rgb*luz;
      return o;
   }
   half4 frag(salida i):SV_Target{return half4(i.c,1);}
   ENDCG
  }
 }
}
