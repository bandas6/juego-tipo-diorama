# El Patio · prototipo táctil (interpretación de Claude)

Prototipo navegable para **probar el diseño con el pulgar**, no el código del juego.
Reinterpreta las [13 vistas de Codex](../../docs/diseno/el-patio-codex/) con la
dirección [Rótulo de barrio](../../docs/DECISIONES.md) llevada a la noche: lomas de
Siloé con las tres cruces, bombillos que titilan, banderines de chiva, tienda con
letrero pintado y un patio en diorama 3D que se gira con el dedo.

> Es un prototipo de diseño, desechable. El juego de verdad (motor, física,
> red) sigue en el [roadmap](../../docs/ROADMAP.md) y lo escribe el dueño del
> proyecto. «El Patio» es un nombre provisional y el mapa es ilustrativo.

## Cómo abrirlo

- **En el celular:** el enlace del artefacto que se compartió en la conversación.
- **En tu computador:** desde esta carpeta, `python3 -m http.server 8000` y abre
  `http://localhost:8000`. Para verlo en el celular por la misma red wifi, abre
  `http://<IP-de-tu-computador>:8000`. Con doble clic sobre `index.html` no funciona,
  porque los módulos de JavaScript necesitan un servidor.

No necesita instalar nada: HTML, CSS y JavaScript sin librerías. Solo carga las
fuentes Bungee y Nunito de Google Fonts; sin internet usa fuentes del sistema.

## Qué probar (los 4 flujos del encargo)

1. **Lanzar.** Inicio → «¡A JUGAR!» → «JUGAR CONTRA LA CPU». Pon el dedo en
   cualquier parte, **jala hacia abajo** y suelta. La barra de la derecha da la
   fuerza: la franja verde es la zona buena. Mover el dedo a un lado apunta al
   lado contrario, como una cauchera. Para **cancelar**, vuelve al círculo punteado
   y suelta. Si te quedas apuntando más de 1,2 s, el pulso empieza a temblar.
   Al apuntar se esconden el marcador y los textos, y la guía es corta; en
   **modo asistido** la guía es completa y un anillo amarillo marca dónde cae.
2. **Puntaje.** Mecha +3, embocinada +6, moñona +9 y, al final de cada ronda,
   mano +1 para el tejo más cercano al bocín, con las distancias en cm. Las
   celebraciones se saltan tocando. Al final, el tablero de tiza ofrece «REVANCHA».
3. **Mapa y editor.** Inicio → Explorar → toca «Club La Moñona» → «JUGAR AQUÍ».
   Inicio → Decorar: arrastra una pieza (encaja sola en la cuadrícula), tócala
   para escogerla, gírala 90°, quítala o deshaz. «Tienda y letrero» cambia el
   nombre y el color. El botón del cubo muestra el patio en 3D. «GUARDAR» pide
   cuenta; con «Ahora no», la decoración se queda y sigues en el editor.
4. **Reto y ajustes.** Inicio → Retar: escoge 5 o 10 tiros y mira el mensaje.
   Ajustes: modo asistido, sensibilidad, sonido, vibración, avisos visuales,
   noche o atardecer.

Teclado (sin ratón): Tab y Enter en todo. En la partida, flechas para apuntar y
dar fuerza, Espacio para lanzar y Escape para cancelar. En el editor, flechas
para mover, R para girar y Suprimir para quitar. Las flechas giran el diorama.

## Qué es simulado

Todo lo de esta lista muestra un aviso con la insignia **PRUEBA**:

- Crear cuenta e iniciar sesión: no se crea nada.
- «Enviar por WhatsApp»: no abre WhatsApp ni envía nada. El enlace es de ejemplo
  (`elpatio.example`). «Copiar enlace» sí copia ese texto.
- Reportar, «Es mío» y «Marcar lugar»: el lugar solo queda en la pantalla.
- La CPU lanza al azar.
- Reglas simplificadas: 5 rondas, y la mano solo cuenta si nadie anotó en la ronda.
  En el reto de 5 tiros se suma +1 si el tejo queda a menos de 30 cm.
- Lo guardado (patio, ajustes, marca) vive en este navegador. Ajustes →
  «Borrar datos de prueba» lo deja como nuevo.

## Cómo está hecho (componentes reutilizables)

| Archivo | Qué es |
|---|---|
| `js/ui.js` | Componentes: `Letrero`, `Boton`, `BotonIcono`, `Encabezado`, `Etiqueta`, `Interruptor`, `Deslizador`, `Segmentado`, hoja inferior (`abrirHoja`), `avisar` y `Celebracion` |
| `js/diorama.js` | Diorama 3D hecho con CSS: cajas con caras y figuras que miran a la cámara, sin WebGL para que corra en gama baja. Se usa en Inicio, el editor, el mapa y Retar |
| `js/tejo.js` | La cancha en canvas: perspectiva, gesto de jalar y soltar, pulso, vuelo con cámara lenta cerca del bocín, mechas que explotan y reglas (`evaluarCaida`) |
| `js/piezas.js` | Catálogo de piezas, plantilla del patio y reglas de la cuadrícula (`cabe`, `huella`). La cancha no se decora |
| `js/fondo.js` | Cielo de noche con las lomas y las cruces |
| `js/app.js` | Rutas `#inicio`, `#jugar`, `#partida`, `#resultado`, `#explorar`, `#editor`, `#retar` y `#ajustes`, con transición hacia adelante, hacia atrás y fundido |
| `js/cuenta.js` | Cuenta diferida: la pide solo al guardar o marcar un lugar, y siempre vuelve a lo que estabas haciendo |
| `js/estado.js`, `js/sonido.js`, `js/iconos.js` | Lo guardado en el navegador; sonidos sintetizados y vibración; íconos de trazo |
| `css/base.css`, `css/diorama.css` | Tokens de Rótulo de barrio más los de la noche (`--noche`, `--luz`…) y los estilos |

## Qué tomé de Codex y qué cambié

- **Tomé:** la noche con bombillos, la tienda turquesa, el palo de mango, las
  lomas de Siloé, el tablero de tiza para el resultado, la mano con distancias
  en cm, el interruptor de modo asistido en el primer tiro y la ficha del lugar
  con «Jugar aquí», Reportar y Reclamar.
- **Cambié:**
  - Cambié los botones amarillos en cápsula sobre azul petróleo por la gramática
    de Rótulo: contorno negro, sombra dura, letreros inclinados y una sola acción
    roja por pantalla.
  - El diorama es interactivo: se gira y es el mismo que se decora, no una imagen.
  - El editor es un plano visto desde arriba, más claro para el pulgar, con un
    botón para ver el resultado en 3D.
  - El mapa usa letreros en vez de pines genéricos.
  - No uso el logo de WhatsApp: el botón lleva un ícono genérico de mensaje.

## Qué se verificó y qué falta

Verificado con un navegador automático (Chromium), en vertical a **360×800** y
**390×844**:

- Las 8 pantallas cargan sin errores en la consola.
- Partida completa contra la CPU, de punta a punta, lanzando con arrastre.
- Cancelar volviendo al origen, el modo asistido y el lanzamiento con teclado.
- Flujos 3 y 4. El editor mueve, gira, deshace, renombra y conserva la
  decoración al responder «Ahora no».
- Botones de al menos 44 px. Las piezas del plano miden 35 px, pero su zona
  de toque llega a 45 px.
- Texto de 16 px en lo que se lee. Hay excepciones decorativas de 12 a 15 px:
  subtítulo de letreros, etiquetas de tipo en el mapa, nombres en la bandeja y
  el letrero dentro del diorama.
- También carga dentro del visor de artefactos de Claude.

**Probado en el celular del dueño del proyecto (17 dic 2026):** el jalón para
lanzar se sintió bien con la sensibilidad al 100 %.

**Falta probar en un celular de verdad:**

- Rendimiento del diorama en gama baja.
- Vibración y sonido: el navegador de prueba no los reproduce.
- Áreas seguras con muesca.
- VoiceOver y TalkBack.
- Contraste medido con herramienta en las pantallas nuevas de noche. Los pares
  de colores de Rótulo ya están medidos en la decisión 4.
