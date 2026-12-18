# Tejo Siloé · Estudio de interfaz

**Dirección elegida · A, Verbena** para inicio, personajes, partida y resultados.
[Ver las cuatro pantallas juntas](laminas/Verbena.jpg) · [Decisión de diseño](../../DECISIONES.md)

[Los seis retratos y sus miniaturas](laminas/Verbena-retratos.jpg) · [Juego en Unity](../../../prototipo/SiloeUnity/README.md)

Los retratos de El Flaco, El Mono, Don Gilberto y Doña Marleny usan una
[lámina propia](arte/retratos.png) con iris café y brillo blanco. Don Efra
y La Caleña mantienen sus ilustraciones originales. El selector, el marcador
y el resultado comparten estas fuentes. Los cuerpos animados de la grada
usan sus propias láminas y el material de Unity mueve las pupilas.

[Comparador portátil](Tejo-Siloe.html) · [Las doce vistas](laminas/Siloe-12-vistas.jpg)

Para comparar en computador, abre el HTML con un navegador y selecciona una vista en la barra superior. Haz clic en una letra para ampliar una dirección y en **Comparar** para recuperar las tres. En el celular, usa las letras A, B y C para cambiar de propuesta sin perder la pantalla que estás viendo. El archivo portátil incluye todos los recursos y funciona sin conexión.

| Propuesta | Qué probar | Principal ventaja | Punto a revisar |
| --- | --- | --- | --- |
| A · Verbena | Toca la cancha para alternar entre tres ángulos y el retrato para elegir jugador. | El barrio y el tejo se reconocen antes de jugar. | Las seis caras pequeñas exigen más precisión al elegir. |
| B · Cara a cara | Cambia de rival al escoger a La Caleña y prueba el panel de seis personajes. | Muestra a todo el elenco de una vez y da protagonismo al duelo. | El cartel del inicio deja la cancha para el primer tiro. |
| C · Club Siloé | Recorre las fichas con las flechas y revisa la planilla de resultados. | La suma por rondas explica de dónde salen los puntos. | El carrusel lleva más toques para llegar a algunos personajes. |

[Inicio](laminas/01-inicio.jpg) · [Personajes](laminas/02-personajes.jpg) · [Partida](laminas/03-partida.jpg) · [Resultados](laminas/04-resultados.jpg)

## Alcance

Son maquetas para decidir la interfaz. Se pueden probar la selección de seis personajes, la rocola, la pausa, la guía, la reacción al arrastre y la revancha. El atajo de jugar conserva al personaje seleccionado. Las tres propuestas usan la misma [partida de referencia grabada en el 2201117TL](../../../prototipo/SiloeUnity/capturas/sonido/Partida-C.mp4). Al arrastrar y soltar se ilustra el cierre de la quinta ronda con una moñona y el marcador final de 30 a 9. La maqueta omite la simulación física y el último tiro del rival. La elección de personaje cambia los retratos del marcador. La grada sigue siendo la del prototipo actual.

Se revisaron las maquetas de [Rótulo de barrio](../maquetas/README.md) y el prototipo táctil de Claude en `prototipo/el-patio` de la revisión `8261208`. Se conserva la jerarquía del botón de jugar, el espacio de arrastre y el ambiente nocturno. Esta propuesta deja el editor y el mapa para una etapa posterior.

## Recursos y edición

- [VistasSiloe.cs](../../../prototipo/SiloeUnity/Assets/Editor/VistasSiloe.cs) exporta el diorama, la cancha, el tejo y la grada sin interfaz mediante `-executeMethod VistasSiloe.Exportar` en Unity con gráficos activos. Los dos rivales proceden de `Assets/Resources/rivales.png`.
- Las tres [piezas de la rocola](../../../arte/audio/siloe/musica/README.md) son las versiones Ogg del juego. Las licencias de Bungee, Nunito, Anton, Lobster y Barlow Condensed quedan en [arte](arte).
- Edita [index.html](index.html), [estilos.css](estilos.css) e [interfaz.js](interfaz.js). Para regenerar la copia portátil ejecuta `node docs/diseno/siloe-interfaz/empaquetar.cjs` desde la raíz.
- Para regenerar los componentes gráficos de Verbena ejecuta `node docs/diseno/siloe-interfaz/exportar-verbena.cjs` con Playwright y Chrome disponibles. El script extrae las piezas de A en `Assets/Resources/Verbena`. El [juego de Unity](../../../prototipo/SiloeUnity/README.md) las combina con la cancha 3D y los datos de la partida.
