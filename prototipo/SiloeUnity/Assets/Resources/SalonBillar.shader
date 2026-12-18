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
   float _Pieza;
   struct entrada { float4 pos:POSITION; half4 col:COLOR; };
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
       return o;
   }
   half4 frag(salida i):SV_Target{
       float2 p=float2(-i.p.z,i.p.x);
       half3 c=i.col.rgb;
       if(_Pieza<.5){
           float2 borde=float2(.71,1.42)-abs(p);
           float d=min(borde.x,borde.y);
           if(abs(i.p.y-.8)<.00008 && d>=0){
               float2 uv=p*float2(1.08,.60)+float2(.09,-.16);
               half luz=saturate(1-dot(uv,uv)*.70);
               half grano=frac(52.982*frac(dot(i.pos.xy,float2(.06711,.005837))))-.5;
               c=lerp(half3(.025,.24,.445),half3(.045,.565,.766),luz);
               c*=.63+.37*smoothstep(0,.048,d);
               c+=grano*.034;
           }else if(i.p.y>.84){
               float2 veta=borde.x<borde.y?p:p.yx;
               if(i.p.y>.868)c=half3(1,.91,.55);
               else if(i.p.y>.864)c*=.82+.27*sin(60*p.x+25*p.y);
               else if(c.r>.21 && c.g<.26){
                   float ancho=abs(veta.x);
                   half brillo=.5+.5*sin(320*ancho+sin(veta.y*13)+sin(87*ancho));
                   c*=.80+.17*brillo+.20*cos(5*veta.y);
                   c+=half3(.14,.06,.018)*smoothstep(-.14,-.065,d);
               }else if(c.b>c.r){
                   c*=.72+.31*smoothstep(-.056,-.004,d);
                   c+=.11*smoothstep(-.008,-.002,d);
               }
           }
       }else if(_Pieza<3.5){
           half3 n=normalize(i.p);
           half3 color=_Pieza<1.5?half3(1,.985,.88):_Pieza<2.5?half3(1,.77,.045):half3(1,.1,.15);
           half l=saturate(dot(n,half3(-.43,.54,.72)));
           half reflejo=saturate(dot(n,half3(-.34,.42,.84)));
           c=color*(.53+.62*l)+.15*pow(1-saturate(n.z),3);
           c=lerp(c,i.col.rgb,i.col.a*.78)+.89*pow(reflejo,33);
       }else if(_Pieza<4.5){
           c*=1.12-.35*saturate(abs(i.p.x)/(.006-.007*i.p.z));
       }else if(_Pieza<5.5){
           // Tablillas escalonadas y sombra de la mesa, solo en la vista cenital.
           float fila=floor(p.x*7);
           float2 tabla=float2(p.x*7,p.y*1.46+fila*.43);
           float2 junta=abs(frac(tabla)-.5);
           half madera=frac(17.37*frac(dot(floor(tabla),float2(.215,.646))));
           half veta=sin(147*p.x+sin(6*p.y+fila));
           half sombra=smoothstep(0,.22,max(abs(p.x)-.86,abs(p.y+.04)-1.58));
           c=lerp(half3(.175,.088,.14),half3(.33,.155,.155),madera*.7+.1*veta);
           c*=.61+.39*sombra;
           c*=1-.35*step(.48,junta.x)-.25*step(.495,junta.y);
       }
       return half4(c,1);
   }
   ENDCG
  }
 }
}
