Shader "Tejo/SalonBillar" {
 Properties { _Pieza ("Pieza",Float) = 0 }
 SubShader {
  Tags { "RenderType"="Opaque" "DisableBatching"="True" }
  Pass {
   Cull Off
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma target 3.0
   #include "UnityCG.cginc"
   float _Pieza, _Pool, _Numero, _Hundida;
   sampler2D _Cifras;
   half4 _Tinte;
   float4 _Blanca, _Amarilla, _Roja;
   half4 _PanoOscuro, _PanoClaro;
   half sombraBola(float2 delta){
       float2 desplazada=delta-float2(.008,-.009);
       half apoyo=saturate(1-dot(delta,delta)*745);
       half suave=saturate(1-dot(desplazada,desplazada)*355);
       return 1-.42*apoyo-.51*suave*suave;
   }
   struct entrada { float4 pos:POSITION; half4 col:COLOR; float2 uv:TEXCOORD0; };
   struct salida { float4 pos:SV_POSITION; float3 p:TEXCOORD0; half4 col:COLOR; };
   salida vert(entrada v){
       salida o;
       o.pos=UnityObjectToClipPos(v.pos);
       o.p=v.pos.xyz;
       o.col=v.col;
       if(_Pieza>.5 && _Pieza<3.5){
           o.p=mul((float3x3)UNITY_MATRIX_MV,v.pos.xyz);
           o.col.a=step(.03085,length(v.pos.xyz));
       }
       if(_Pieza>6.5)o.p.xy=v.uv;
       return o;
   }
   half4 frag(salida i):SV_Target{
       float2 p=float2(-i.p.z,i.p.x);
       half3 c=i.col.rgb;
       if(_Pieza<.5){
           float2 borde=float2(.71,1.42)-abs(p);
           float d=min(borde.x,borde.y);
           if(_Pool>.5){
               float2 lateral=float2(borde.x,p.y);
               clip(min(dot(borde,borde)-.098*.098,dot(lateral,lateral)-.09*.09));
           }
           // La tinta del sello procede de una segunda superficie del paño.
           if(i.p.y>=.79998 && i.p.y<.80055 && d>=0){
               float2 uv=p*float2(1.16,.59);
               half luz=saturate(1-dot(uv,uv)*.64);
               half grano=frac(52.982*frac(dot(i.pos.xy,float2(.06711,.005837))))-.5;
               c=lerp(_PanoOscuro.rgb,_PanoClaro.rgb,luz);
               c*=.60+.27*smoothstep(0,.036,d)+.13*smoothstep(0,.15,d);
               if(i.p.y>.8002)c*=.835;
               c+=grano*.038;
               if(_Pool<.5)c*=sombraBola(p-_Blanca.xy)*sombraBola(p-_Amarilla.xy)*sombraBola(p-_Roja.xy);
           }else if(i.p.y>.82){
               float2 rail=borde.x<borde.y?p:p.yx;
               float ancho=-d;
               if(ancho>.074 && ancho<.142 && abs(i.p.y-.854)<.0001){
                   float veta=ancho*495+1.6*sin(rail.y*8+ancho*94)+.6*sin(rail.y*19);
                   c*=.83+.109*sin(veta)+.044*sin(veta*2.5)+.096*cos(rail.y*6);
                   c+=half3(.14,.09,.055)*smoothstep(.115,.142,ancho);
               }else if(c.r>.65 && c.g>.35 && c.b<.69){
                   half reflejo=.5+.5*sin(21*p.x+17*p.y);
                   c=lerp(c*.74,half3(1,.9,.61),reflejo);
               }else if(c.g>c.r && ancho<.061){
                   c=lerp(_PanoOscuro.rgb,_PanoClaro.rgb,saturate((c.g-.26)*2.8));
                   c*=.81+.32*smoothstep(.007,.05,ancho);
                   c*=.72+.28*smoothstep(0,.007,abs(borde.x-borde.y));
               }
           }
       }else if(_Pieza<3.5){
           half3 n=normalize(i.p);
           half3 color=_Pieza<1.5?half3(1,.985,.88):_Pieza<2.5?half3(1,.77,.045):half3(1,.1,.15);
           if(_Numero>.5){
               color=_Tinte.rgb;
               if(_Numero>8.5 && abs(n.y)>.58)color=half3(1,.99,.9);
               if(dot(n.xy,n.xy)<.25){
                   float2 uv=clamp(n.xy*.88+.56,.01,.99);
                   uv.x=(uv.x+_Numero)/16;
                   color=lerp(half3(1,.99,.93),half3(.045,.026,.09),tex2D(_Cifras,uv).a);
               }
           }
           half l=saturate(dot(n,half3(-.43,.54,.72)));
           half reflejo=saturate(dot(n,half3(-.34,.42,.84)));
           c=color*(.41+.68*l)+.14*pow(1-saturate(n.z),3);
           if(_Numero<.5)c=lerp(c,i.col.rgb,i.col.a*.78);
           c+=.90*pow(reflejo,45);
           c+=half3(.14,.28,.26)*pow(saturate(dot(n,half3(.51,-.72,.47))),9);
           c*=1-.94*smoothstep(.06,.90,_Hundida);
       }else if(_Pieza<4.5){
           c*=1.12-.35*saturate(abs(i.p.x)/(.006-.007*i.p.z));
       }else if(_Pieza<5.5){
           // Tablillas escalonadas y sombra de la mesa.
           float fila=floor(p.x*7);
           float2 tabla=float2(p.x*7,p.y*1.46+fila*.43);
           float2 junta=abs(frac(tabla)-.5);
           half madera=frac(17.37*frac(dot(floor(tabla),float2(.215,.646))));
           half veta=sin(147*p.x+sin(6*p.y+fila));
           half sombra=smoothstep(0,.22,max(abs(p.x)-.86,abs(p.y+.04)-1.58));
           c=lerp(half3(.175,.088,.14),half3(.33,.155,.155),madera*.7+.1*veta);
           c*=.61+.39*sombra;
           c*=1-.35*step(.48,junta.x)-.25*step(.495,junta.y);
       }else if(_Pieza>6.5){
           clip(.82-dot(i.p.xy,i.p.xy));
           c=_PanoOscuro.rgb*(.24+.76*dot(i.p.xy,i.p.xy));
       }
       return half4(c,1);
   }
   ENDCG
  }
 }
}
