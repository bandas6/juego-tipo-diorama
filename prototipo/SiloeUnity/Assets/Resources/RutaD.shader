Shader "Tejo/RutaD" {
 SubShader {
  Tags { "RenderType"="Opaque" }
  Pass {
   Cull Off
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "UnityCG.cginc"
   float4 _ColorToldo;
   float _RelojRuta;
   float4 _LuzRuta;
   struct salida { float4 pos:SV_POSITION; half3 c:COLOR; };
   salida vert(float4 p:POSITION, float4 c:COLOR){
     salida o;
     float t=_RelojRuta;
     int id=int(c.a*255+.5);
     if(id==1)c.rgb*=.93+.12*sin(p.x*.032+p.z*.11+t*2.2);
     if(id==4 && _ColorToldo.a>.5)c.rgb=_ColorToldo.rgb*c.r;
     if(id==6){
       p.x+=92*sin(.28*t);
       p.y+=3*sin(t+p.z*.18);
     }
     if(id==7)p.x+=25*sin(.25*t+p.z*.04);
     if(id==8)c.rgb*=.96+.10*sin(p.y*.53+t*6);
     if(id==9)c.rgb*=.93+.17*sin(p.z*.33+t*2);
     float tarde=_LuzRuta.x,noche=_LuzRuta.y;
     float3 original=c.rgb;
     c.rgb=original*(1-tarde-noche)+tarde*(original*float3(1.12,.69,.59)+float3(.07,.016,.043))
         +noche*(original*float3(.34,.44,.73)+float3(.021,.022,.091));
     float encendido=.55*tarde+noche;
     // El azul petróleo en los vanos de las fachadas, con variación por hilera.
     if(original.r<.1 && original.g>.145 && original.g<.25 && original.b>.223 && original.b<.37 && p.y>6)
       c.rgb=lerp(c.rgb,float3(1,.70,.29),encendido*.87);
     if(id==22)c.rgb=lerp(c.rgb,float3(1,.94,.53),encendido);
     if(id==23){
       if(encendido<.12)p.xyz=0;
       else{
         p.x+=8*sin(t*1.3+p.z*.027);
         p.y+=5*cos(t*1.75+p.x*.023);
         c.rgb=float3(1,.97,.36)*(.67+.32*sin(3*t+p.z*.1));
       }
     }
     o.pos=UnityObjectToClipPos(p);
     o.c=c.rgb;
     return o;
   }
   half4 frag(salida i):SV_Target{return half4(i.c,1);}
   ENDCG
  }
 }
}
