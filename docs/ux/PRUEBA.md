# ¿Encuentran el juego sin que les expliquemos el mapa?

**Evaluación inicial.** El botón amarillo de Cali deja claro cómo empezar el duelo seleccionado. La pantalla funciona mejor para quien quiere jugar de inmediato que para quien busca una modalidad específica. Es una hipótesis basada en las vistas y el código. Todavía no hemos observado a jugadores nuevos realizando estas tareas.

[Abrir la maqueta interactiva](ruta.html) · [Patios y personajes de la ruta](../PATIOS-DE-LA-RUTA.md) · [Comparar la beta y la propuesta](navegacion.png)

![A la izquierda la beta Android E004F557. En el centro y a la derecha, la maqueta web del mapa y el catálogo.](navegacion.png)

## Qué comprobamos en la beta

Se revisaron las capturas de Cali, Mi Patio, el selector de parqués, la lista de duelos y el pasaporte. Se trazaron los caminos en [Ciudad.cs](../../prototipo/SiloeUnity/Assets/Ciudad.cs), [Paseo.cs](../../prototipo/SiloeUnity/Assets/Paseo.cs), [DuelosEnCurso.cs](../../prototipo/SiloeUnity/Assets/DuelosEnCurso.cs) y [Gira.cs](../../prototipo/SiloeUnity/Assets/Gira.cs). Se cuentan pulsaciones desde Cali con Siloé y tejo seleccionados, tras la bienvenida. Se excluyen gestos del juego.

| Intención | Beta actual | Propuesta para probar |
| --- | --- | --- |
| Empezar el primer duelo de tejo | 1 toque en Jugar en Siloé | 1 en Jugar tejo en Siloé. Añadir el nombre del juego al botón. |
| Jugar una copa de sapo o dominó | 2 toques si la zona está abierta | Mantener los 2 toques y los tres accesos de copa sobre el botón amarillo. |
| Encontrar el selector de billar o parqués | 2 toques, Mi Patio y juego | 2 toques, Juegos y nombre. La mejora esperada es que la primera elección se entienda. |
| Elegir Bola 9 desde otro modo y jugar | 4 toques por Mi Patio | 4 por Juegos. Mostrar las modalidades bajo Billar antes de abrirlo. |
| Reanudar un duelo que no está seleccionado | 2 toques si aparece en la primera página, desde el contador de duelos | Mantener 2 desde Continuar y la fila con juego, barrio, personaje y progreso. |
| Saber a quién hay que vencer | Ver ruta o tocar otra vez el barrio activo | Mostrar Ver rivales junto al nombre del contrincante. Reservar Viajar para destinos. |
| Encontrar el reto de un corregimiento | Sin parada propia en la beta | Viajar, elegir Altagracia y jugar sapo. El gesto vertical permite explorar sin ser obligatorio. |

### Prioridades

1. **Hacer visibles los cinco juegos.** La franja de tres copas parece un catálogo completo. Probar el botón Juegos siempre en la misma posición de la pantalla de exploración. Mi Patio sigue siendo el local propio con juego libre, personalización y recuerdos.
2. **Distinguir avanzar, viajar y continuar.** Una copa guarda progreso por personaje. Un reto de visita es una partida breve. Mostrar esa diferencia antes de empezar. El duelo que está a medias debe indicar dónde se quedó. En el juego final, ocultar el acceso Continuar cuando el perfil esté vacío.
3. **Evitar entradas involuntarias.** En el mapa actual el primer toque selecciona una zona y tocar la activa puede abrir su ruta al presionar. La maqueta selecciona al soltar, descarta el movimiento corto que superó el umbral de toque y usa el botón grande para jugar. En la zona del diorama se puede deslizar una parada a la vez. Mantener flechas y lista equivalentes. La rotación horizontal de Mi Patio y los controles durante una partida quedan separados.
4. **Proteger el carácter del juego.** No añadir una fila por cada actividad o parada al mapa. La escena aporta orientación y contexto. En el prototipo de Unity probar que el mismo color, anfitrión y letrero acompañen el acercamiento a cada cancha.

## Prueba moderada de diez minutos

Probar primero con cinco personas que no conozcan el proyecto, en el mismo teléfono. Alternar qué versión se enseña primero. A dos personas darles primero la beta y a tres la maqueta, e invertir el orden en otra ronda. No explicar botones. Preparar un perfil de prueba sin datos personales para comparar tareas equivalentes. Las dos partidas pendientes de la maqueta son ejemplos.

| Consigna para leer | Qué observar |
| --- | --- |
| «Llegaste por primera vez. Juega una partida de tejo.» | Primer toque y si sabe que empieza una copa. |
| «Quieres jugar bola 9. Muéstrame dónde empezarías.» | Si busca billar en el mapa, en Mi Patio o en Juegos. |
| «Ahora quieres jugar parqués con cuatro personas.» | Detener el cronómetro al identificar Tradicional. En la beta observar también cómo configura los cuatro puestos. |
| «Dejaste un duelo de sapo a medias. Vuelve a él.» | Si identifica la partida guardada antes de iniciar otra. |
| «Un amigo te invitó a Altagracia. Encuentra el reto y vuelve a tu patio.» | Solo en la propuesta. Anotar si usa el gesto, la lista o las flechas, y dónde espera encontrar sus mejoras. |
| «¿Qué crees que pasa si pierdes aquí? ¿Dónde verías a tus próximos rivales?» | Si entiende la diferencia entre la copa y la visita. |

Anotar por tarea el primer toque, tiempo hasta el objetivo, retrocesos, errores, ayuda y palabras exactas de la persona. Si se atasca, esperar 20 segundos antes de ayudar. Registrar aparte lo que consiga tras recibir ayuda. No confundir el tiempo que tarda en apuntar con el que tarda en encontrar el juego.

**Criterios propuestos para pasar a Unity.** Al menos cuatro de cinco personas encuentran el primer duelo en diez segundos y cada juego libre en quince sin pistas. Al menos cuatro retoman su duelo correcto. Ningún arrastre debe iniciar una partida. Si dos personas cometen el mismo error, probar otro nombre o ubicación. La muestra sirve para detectar dificultades, sin pretender estimar porcentajes de toda la audiencia.

## Límites de la maqueta

La versión portátil pasó las pruebas automáticas de navegación en Chrome con ventanas de 320 × 568, 360 × 740, 390 × 844 y 430 × 932. Se probaron toques y arrastres simulados, visitas a Altagracia y Medellín, cambio de modalidad, selección de copas, barrio cerrado y vuelta a una partida de ejemplo. En los cuatro tamaños la portada cupo completa. Falta contrastar la propuesta con usuarios y comprobarla en el teléfono físico.

Es una prueba local de navegación. La vista de Cali se proyectó desde la malla del proyecto. Los textos de las nuevas paradas ocupan el lugar de los futuros dioramas. Los rivales y partidas son ilustrativos. Se simplificaron los ajustes, la rocola, la selección de personaje y los modos de partida para probar las elecciones principales. No hay física, pagos, persistencia, estadísticas externas ni interacción con los datos del teléfono.

Abrir `ruta.html` en el repositorio. Para generar un único archivo sin dependencias de red, ejecutar `node docs/ux/portatil.cjs` desde la raíz. El resultado queda en `prototipo/SiloeUnity/Logs/De-patio-en-patio.html`.
