# Decisiones

Cada decisión con su porqué. Antes de cambiar una, leer su razón.

## 1. El centro es jugar la actividad, no el diorama (17 dic 2026)
El editor/diorama queda como una capa ligera de **decoración**.

**Por qué:**
- Un diorama se termina: se arma, se comparte y no hay motivo para volver.
  El juego da revancha, puntajes y torneos.
- El juego le da sentido al editor: decorar tu cancha importa cuando ahí
  juegas y otros la ven.
- Valida más rápido ("¿juegan más de una partida?") que un editor, que es lo
  más difícil de hacer bien en celular.
- Conecta con el lugar real ("te reto en la cancha de don Jorge").
- Enseña más fundamentos: física, cámara, controles táctiles, puntaje.

**Riesgo aceptado:** cada actividad nueva cuesta trabajo de juego. Se mitiga
con las familias de mecánica.

## 2. Primera actividad: tejo, en Cali (17 dic 2026)
**Por qué:** es muy colombiano, su física es simple (parábola, impacto, mecha
que explota, puntaje) y abre la familia "lanzamiento" (después rana y bolos).

## 3. Lanzamiento: jalar y soltar, con guía corta y "pulso" (17 dic 2026)
Detalle en [`diseno/LANZAMIENTO.md`](diseno/LANZAMIENTO.md).

**Por qué:** es justo en cualquier celular (deslizar varía según la pantalla
del equipo), lo entiende alguien mayor sin explicación y la dificultad se
ajusta con dos controles: el largo de la guía y el pulso.

**Probado (17 dic 2026):** el dueño del proyecto lo probó en su celular con el
[prototipo táctil](../prototipo/el-patio/) y el jalón se sintió bien con la
sensibilidad al 100 %. Queda como punto de partida para el juego real.

## 4. Dirección visual: Rótulo de barrio (17 dic 2026)
Se compararon maquetas de cuatro pantallas (inicio, ¡mecha!, mapa y editor)
en tres versiones: Greda clara, Greda oscura y Rótulo de barrio.
Maquetas (privadas, en Claude): https://claude.ai/artifact/EP1H5yNYuaEu7p8RP98QFV

**Cómo es:** inspirada en los letreros pintados a mano de tiendas y canchas y
en los colores de la chiva.
- Letra de títulos: **Bungee** (letrero), en mayúsculas. Texto: **Nunito**
  grueso, mínimo 16.
- Formas: contorno negro de 3 px, sombra dura de 4 px sin difuminar
  (calcomanía), etiquetas inclinadas de 4° a 8°, cenefa de triángulos.
- Ilustración plana con contorno negro.
- Voz: "¡A JUGAR!", "¡Uy! Te faltó poquito pa' la moñona".

| Token | Color | Uso |
|---|---|---|
| tinta | `#141414` | contornos, sombras, texto |
| papel | `#FFF4DC` | fondo |
| papel oscuro | `#F7E3B5` | paneles, mapa |
| rojo | `#D21F1B` | acción principal (texto blanco: 5,31:1) |
| amarillo | `#FFC72C` | estado activo, marcador (texto negro: 11,81:1); nunca texto sobre claro |
| azul | `#1C4FA0` | títulos de sección, puntaje (sobre papel: 7,19:1) |
| verde | `#17804A` | etiquetas de lugar (texto blanco: 4,97:1) |
| texto secundario | `#5A4636` | sobre papel: 8,13:1 |

**Por qué:** refuerza lo que hace único al juego (lo local y lo real), se
reconoce como colombiano a primera vista y se diferencia de otros juegos.
Greda era más calmada pero más genérica.

**Riesgo a vigilar:** con tantos contornos todo pide atención. La acción
principal tiene que seguir siendo la única roja y grande de cada pantalla.

**Pendiente:** un modo noche de Rótulo de barrio (la idea de los bombillos de
Greda oscura se puede reutilizar).

**Después (18 dic 2026):** el prototipo web llevó Rótulo a la noche. El juego
en Unity conserva la noche con bombillos, los letreros y los contornos, pero
usa la ilustración Verbena: personajes caricaturizados y escenarios 3D de
Blender. Falta decidir si la dirección oficial es Rótulo, Verbena o una
mezcla (ver el [roadmap](ROADMAP.md)).

---

Las decisiones 5 a 8 se tomaron durante el trabajo con Codex del 17 y 18 de
diciembre. Aquí se registran a partir de su bitácora, sus commits y
[`AGENTS.md`](../AGENTS.md).

## 5. Motor: Unity 6 para Android (17 dic 2026)
El juego está en [`prototipo/SiloeUnity/`](../prototipo/SiloeUnity/), con Unity
6000.3. Se compila con `BuildSiloe.Android` y su recorrido se prueba con
`Verificar.ps1`. El arte se modela en Blender y Krita.

**Por qué:** era una de las dos opciones del roadmap (Unity o Godot con C#).
Con Unity se llegó en dos días a una beta en Android que corre estable a unos
30 FPS en un teléfono modesto (el 2201117TL).

**A vigilar:** la carpeta, el APK de pruebas y el paquete de pruebas
`co.juegosdecasa.siloe.prueba` conservan nombres antiguos por compatibilidad.

## 6. Identidad: «A · La tienda» con el sapo de latón (18 dic 2026)
Se compararon tres identidades en el mapa de Unity
([`beta/identidad-patio/`](beta/identidad-patio/README.md)). La tienda es el
rótulo y el ícono de Android. El sapo de la propuesta C saluda en la portada
y acompaña las guías de los siete juegos.

## 7. Nombre visible: De Patio en Patio, de Bandsoft Group (18 dic 2026)
El juego se presenta como **De Patio en Patio: Tejo y Sapo** y lo publica
**Bandsoft Group**, que tiene su política de privacidad en bandsoft.dev.
«Juegos de casa» queda como nombre de trabajo del proyecto.

## 8. Primera salida: prueba cerrada Alpha en Google Play, sin cobros (18 dic 2026)
Paquete `com.bandsoft.depatioenpatio`, versión 1.0 (3), gratuito y en español
de Latinoamérica ([`beta/PRUEBA-CERRADA.md`](beta/PRUEBA-CERRADA.md)).
No tiene compras, anuncios, cuenta, permiso de internet ni seguimiento. La
progresión solo da recompensas cosméticas.

**Por qué:** primero hay que saber si la gente entiende el juego y vuelve.
Cobrar se decide después, con entrevistas
([`beta/MONETIZACION.md`](beta/MONETIZACION.md)). Nunca se venden tiros,
precisión, progreso ni acceso a las ciudades.

**Requiere autorización del titular:** publicar, difundir la convocatoria,
gastar e integrar cualquier forma de cobro.

## 9. Forma de trabajo: la IA avanza, el dueño dirige (20 dic 2026)
Los asistentes de IA escriben el código, el arte, las pruebas y la
documentación. El dueño dirige la parte creativa, prueba en su teléfono y
aprueba lo que cambia el rumbo, como dice [`AGENTS.md`](../AGENTS.md).

**Por qué:** el plan original era aprender programando por pasos pequeños.
Con la beta de Unity hecha en dos días, el dueño prefirió mantener ese ritmo.

**Se conserva:** explicar en lenguaje sencillo el porqué de cada cambio
importante, y pedir autorización para publicar, difundir, gastar, cobrar o
cambiar la dirección visual.

