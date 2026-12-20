Shader "Tejo/Argolla" {
 SubShader {
  Tags { "RenderType"="Opaque" }
  Pass {
   Cull Off
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma target 3.0
   #include "UnityCG.cginc"

   struct salida { float4 pos:SV_POSITION; half3 color:COLOR; float4 marca:TEXCOORD0; };
   salida vert(float4 p:POSITION, float4 c:COLOR, float2 uv:TEXCOORD0) {
      salida o;
      o.pos=UnityObjectToClipPos(p);
      o.color=c.rgb;
      o.marca=float4(uv,round(c.a*255.),p.y);
      return o;
   }
   half4 frag(salida i):SV_Target {
      float radio=i.marca.x,sector=i.marca.y,modelo=i.marca.z;
      // La cara plana lleva un único grabado por sector. Los bordes se
      // suavizan al alejarse de la cámara para evitar centelleo en vuelo.
      float v=abs(radio-.76);
      float borde=max(.003,fwidth(radio)*.55);
      float filete=1.-smoothstep(.012-borde,.012+borde,abs(v-.124));
      float centro=v/.091;
      float distancia=modelo<1.5?sector*4.8+centro+sector*centro*13.:
          modelo<2.5?sector*5.4+centro*.24:sector*5.7+centro;
      float ancho=max(fwidth(distancia)*.55,.04);
      float dibujo=1.-smoothstep(1.-ancho,1.+ancho,distancia);
      float sombra=1.-smoothstep(1.31-ancho,1.31+ancho,distancia);
      float mostrar=step(.5,modelo)*step(.0095,i.marca.w);
      float detalle=1.-smoothstep(.045,.21,borde);
      half3 metal=lerp(half3(1,.65,.08),half3(1,1,.77),saturate(1.-sector*1.5));
      half3 esmalte=lerp(i.color,half3(.22,.045,.1),sombra*detalle);
      esmalte=lerp(esmalte,modelo<1.5?half3(1,1,.88):metal,dibujo*detalle);
      esmalte=lerp(esmalte,metal,filete*detalle);
      return half4(lerp(i.color,esmalte,mostrar),1);
   }
   ENDCG
  }
 }
}
