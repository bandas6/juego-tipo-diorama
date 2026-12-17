# Concepto

## La idea
1. El usuario agrega su ciudad.
2. Marca un lugar real: una cancha de tejo, un billar, una cancha de
   microfútbol, un parque de patinaje, unos bolos.
3. Escoge el tipo de actividad y el sistema arma un escenario 3D con
   plantillas de ese tipo.
4. En un **modo editor** decora el escenario a su gusto.
5. Juega la actividad en ese escenario, solo o con amigos.

## Puntos fuertes
- **Identidad local.** "Mi cancha de tejo del barrio en 3D" engancha mucho más
  que un escenario genérico. El tejo, la rana, el billar de esquina y el
  microfútbol son muy colombianos y casi nadie los ha llevado bien a un juego.
- **El contenido lo hace la gente.** Con un buen editor, los usuarios llenan el
  mapa sin que haya que modelar cada ciudad.
- **Conexión con lugares reales.** Un escenario de una cancha real puede llevar
  a reservarla de verdad (sinergia con la app de canchas). Posible negocio:
  los dueños pagan por su réplica "oficial", torneos o promociones.

## Riesgos y problemas de fondo

### 1. ¿Juego o editor de maquetas?
Son dos productos distintos:
- **Diorama:** recreo mi lugar y lo comparto. Más barato, pero no da motivo
  para volver.
- **Juego:** lanzo el tejo, juego billar contra amigos. Cada actividad es un
  minijuego con su física y sus reglas, y eso es caro.

→ Decidido: el centro es el **juego** (ver `DECISIONES.md`).

### 2. "Según el tipo" esconde mucho trabajo
Lo viable es agrupar las actividades en **familias de mecánica**:

| Familia | Actividades | Qué comparten |
|---|---|---|
| Lanzamiento | tejo, rana, bolos, dardos | física de proyectil, apuntar |
| Pelota en cancha | microfútbol, baloncesto, voleibol | pelota, jugadores, porterías |
| Mesa | billar, ping-pong | vista cenital, golpes |
| Recorrido | skate, ciclovía | movimiento por un trazado |

Una familia bien hecha da tres o cuatro actividades con poco trabajo extra.

### 3. Un editor 3D en celular es difícil
Mover cosas en 3D con los dedos frustra rápido. Lo que funciona: kit cerrado
de piezas, cuadrícula que encaja sola, rotar en pasos de 90°, escenarios
prearmados que solo se ajustan. Primero **decorar**, no construir desde cero.

### 4. ¿Qué gana el jugador que no tenga yendo al sitio real?
Hay que poder responderlo en una frase. Candidatos:
- jugar con los amigos del barrio cuando no se puede ir;
- descubrir lugares reales;
- torneos que mezclen lo real y lo virtual;
- orgullo de mostrar "mi lugar".

### 5. Lugares reales: datos, legalidad y moderación
- **OpenStreetMap:** se puede usar con atribución.
- **Google Places:** sus términos limitan guardar los datos y usarlos fuera
  de un mapa de Google; revisarlos antes de depender de él.
- **Moderación:** lugares falsos, casas particulares, nombres o logos de
  negocios sin permiso. Solo lugares públicos, con forma de reportar y de
  reclamar el lugar.
- **Competencia indirecta:** Roblox, Fortnite Creative y Rec Room ya son
  plataformas de "crea y juega". La diferencia tiene que ser lo **local y real**.

## Tecnología (sin decidir)
- Con bases de C#, lo natural para aprender es **Unity** o **Godot con C#**.
- Celulares de gama baja: estilo **low-poly** desde el principio.
