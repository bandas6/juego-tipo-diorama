# De Patio en Patio · Juegos de casa

Juego para celular que toma las actividades recreativas reales de Colombia
(tejo, sapo, dominó, billar, parqués, canicas y cucunubá) y las lleva a
patios en 3D de barrios, pueblos y ciudades. «Juegos de casa» era el nombre
de trabajo. El nombre visible de la beta es **De Patio en Patio** y lo
publica Bandsoft Group.

**Estado (20 dic 2026):** beta jugable en **Unity 6** para Android, probada
en el teléfono de desarrollo. La versión 1.0 (3) está firmada y quedó **en
revisión en la prueba cerrada Alpha de Google Play** en la última consulta.
No tiene compras, anuncios, cuenta ni conexión a internet.

## Qué hay hoy

| Parte | Qué tiene |
|---|---|
| Cali | Siloé, Alameda y San Antonio. Cada barrio tiene una copa de tejo, una de sapo y una de dominó: 9 copas y 45 duelos. Siloé tiene además el torneo de tejo «El Rey de Siloé» |
| Juegos | Siete mesas que se abren sin recorrer el mapa, cada una con su guía |
| Viajar | Ruta vertical que se desliza: Salento, Altagracia, Caldas, Medellín, Cucunubá y Bogotá. Cartagena se abre directamente. Pasaporte de 9 sellos y luz de día, tarde o noche |
| Mi Patio | Local que se decora con un dedo y se amplía. Exhibe copas, recuerdos 3D y colecciones de fichas de parqués |
| Jugar con otros | Pasando el celular entre turnos o con retos por código de 16 cifras, sin conexión |

Tiene 16 personajes seleccionables y 4 anfitriones de la ruta. Los premios
son cosméticos y las reglas y las físicas son las mismas para todos.

## Dónde está cada cosa

| Carpeta o archivo | Qué es |
|---|---|
| [`prototipo/SiloeUnity/`](prototipo/SiloeUnity/) | **El juego** en Unity. Su [README](prototipo/SiloeUnity/README.md) explica cómo probar cada parte |
| [`arte/`](arte/) | Fuentes originales: Blender (ciudad, canchas, patios, ruta), Krita (personajes) y audio (música de la rocola) |
| [`prototipo/el-patio/`](prototipo/el-patio/) | Prototipo web de diseño hecho por Claude. Se conserva aparte para comparar |
| [`docs/REY-DE-SILOE.md`](docs/REY-DE-SILOE.md) | Bitácora del juego: copas, rivales, sapo, dominó, parqués y pruebas |
| [`docs/RUTA-VERTICAL.md`](docs/RUTA-VERTICAL.md) y [`docs/PATIOS-DE-LA-RUTA.md`](docs/PATIOS-DE-LA-RUTA.md) | La ruta entre ciudades, sus paradas y sus anfitriones |
| [`docs/BETA-OCHO-HORAS.md`](docs/BETA-OCHO-HORAS.md) | Cierre de la beta local del 18 de diciembre y cómo recorrerla |
| [`docs/PLAN-MI-PATIO.md`](docs/PLAN-MI-PATIO.md) | Plan y registro de Mi Patio |
| [`docs/beta/`](docs/beta/) | Google Play, privacidad, identidad, monetización, convocatoria y pruebas con jugadores. Empieza por [`LANZAMIENTO.md`](docs/beta/LANZAMIENTO.md) |
| [`docs/DECISIONES.md`](docs/DECISIONES.md) | Qué se decidió y por qué |
| [`docs/ROADMAP.md`](docs/ROADMAP.md) | Qué está hecho, qué sigue y qué falta decidir |
| [`docs/CONCEPTO.md`](docs/CONCEPTO.md) | La idea original, sus puntos fuertes y sus riesgos |
| [`docs/diseno/`](docs/diseno/) | Lanzamiento, UX y UI, maquetas, las 13 vistas de Codex, la comparación con el prototipo web, la interfaz de Siloé y Cali por zonas |
| [`docs/ux/`](docs/ux/) | Prueba de navegación del mapa |
| [`docs/ejercicios/`](docs/ejercicios/) | Ejercicios de aprendizaje (boceto del lanzamiento) |
| [`AGENTS.md`](AGENTS.md) | Acuerdos de trabajo para los asistentes de IA |

## Forma de trabajo

El dueño del proyecto dirige la parte creativa y aprueba lo que cambia el
rumbo: una nueva dirección visual, modos fuera del plan, gastos, la
monetización, publicar o difundir y los cambios destructivos. Los asistentes
de IA avanzan en arte, código, música, pruebas y documentación, y muestran
capturas reales del juego. Ver [`AGENTS.md`](AGENTS.md).

Al empezar, el proyecto también era para aprender programando: el dueño
escribía el código y la IA lo explicaba. Hoy la IA escribe la mayor parte.
Cómo combinar las dos formas es una decisión pendiente del
[roadmap](docs/ROADMAP.md).
