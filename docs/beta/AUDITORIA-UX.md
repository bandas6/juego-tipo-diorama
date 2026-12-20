# Auditoría móvil · De Patio en Patio

## Maqueta funcional previa

Se mantienen el diorama, la paleta, la tipografía y las posiciones de los siete juegos. Se tomó como referencia la [investigación de diseño de Google de 2025](https://design.google/library/expressive-material-design-google-research) para que la acción principal destaque y las secundarias sigan siendo fáciles de encontrar. Esta revisión usa los componentes reales de Unity en unidades de la interfaz de 400 de ancho.

| Vista | Arriba | Centro | Zona del pulgar |
| --- | --- | --- | --- |
| Juegos | Volver y título | Siete filas con dibujo, objetivo y acceso a las reglas | Copas de Cali |
| Guía rápida | Volver y nombre de la mesa | Dibujo y tres pasos cortos | Botón para abrir el juego |
| Copa | Volver y título | Tres formatos y resumen de progresión | Volver a los juegos |
| Duelo de ruta en curso | Pausa y tanteo | Tablero sin cambios | Pista para el gesto |
| Pausa de ruta | Juego y puntos | Advertencia sobre la pérdida de los tiros actuales | Seguir o abandonar |

## Hallazgos y correcciones

**A** indica riesgo de pérdida de progreso o de no poder completar una acción. **B** identifica una mejora de presentación, orientación o comprensión. La columna de observación señala las preguntas abiertas para las sesiones reales.

| Recorrido | Prioridad | Resultado en la beta 48626C4F | Observar con jugadores |
| --- | --- | --- | --- |
| Primer arranque | B | La portada usa De Patio en Patio, anuncia siete juegos y permite saltar con un toque. Android conserva el nombre de desarrollo | ¿Reconoce que hay más juegos aparte de los tres de Cali? |
| Cali y ruta | B | La barra deja de marcar Juegos cuando se está viajando. Viajar se ilumina en las visitas | ¿Encuentra el gesto de desplazamiento y el selector de luz? |
| Catálogo | A | Cada fila abre la mesa. El signo de interrogación abre una guía voluntaria de tres pasos y permite entrar desde allí | Probar sin indicar el significado del signo |
| Copas | B | Se muestran el orden de los barrios y la condición de avance. Regreso a Juegos también al pie | ¿Distingue una copa de un duelo libre? |
| Tejo | B | El aviso del lanzamiento indica la dirección del arrastre. Se conserva la práctica guiada | ¿Suelta a tiempo sin ayuda? |
| Sapo | A | Nuevo fondo detrás de la indicación de fuerza y puntos para separarla del letrero del escenario | ¿Se pueden leer los huecos del espaldar y el valor de cada boca? |
| Dominó | B | Guía inicial de extremos, robo y cierre. Se revisaron ayudas de mesa, contador y pantalla de resultado | ¿Comprende dónde jugar un doble y cuándo pasar? |
| Billar | B | Guía de modalidades, fuerza y cancelación. Se probó el ensayo de taco y retorno al patio | Repetir giro físico durante una partida larga |
| Parqués | B | Guía de salida, movimiento y llegada. Se probaron la selección de dados, fichas y premios | ¿Comprende pares, seguros y llegada exacta? |
| Canicas y cucunubá | A | Pausa durante el tiro o con marcador. Atrás vuelve a jugar desde la pausa. Solo Abandonar descarta el duelo en curso. Desde Juegos se recupera el catálogo al salir del patio local | Probar la salida al empezar, durante el tiro y con resultado final |
| Mi Patio, tienda de decoraciones con moneda interna y vitrina | B | Se revisaron navegación, colocación de recuerdos, metas y colecciones. Continúa separada la economía del juego de las compras reales | ¿Distingue los objetos ganados de los que aún puede ganar? |
| Ajustes y práctica | B | Se comprobaron controles de presentación y práctica. Siguen disponibles bajo la rocola. La escuela de Mi Patio contiene cinco ejercicios, las siete guías están en Juegos | Medir si se descubre la rocola sin ayuda |
| Retos y códigos | B | Ensayo de teclado propio, pegar, corregir, visitas y revancha. No se envían códigos automáticamente | ¿Identifica cómo compartirlo y volver? |
| Suspensión y recuperación | A | Las copas mantienen sus guardados. La pausa de la ruta conserva el estado en memoria mientras siga abierto el proceso | Comprobar suspensión prolongada. Cerrar el proceso no permite recuperar la partida de canicas o cucunubá |

## Evidencia

- [Android real, catálogo, guía y pausa](../../prototipo/SiloeUnity/capturas/club/Auditoria-Android.png). En el 2201117TL se verificó el APK por SHA-256, se abrió la guía de cucunubá y se entró a jugar. Atrás abrió la pausa con 10 a 0. Tras reanudar, la CPU marcó 6. Se abandonó la prueba sin terminar el duelo y se volvió al catálogo. El perfil conservó nivel 19 y tres duelos pendientes.
- [Unity en Windows, catálogo anterior y actual, guía y pausa](../../prototipo/SiloeUnity/capturas/club/Auditoria-Unity.png). [Tejo y sapo antes y después](../../prototipo/SiloeUnity/capturas/club/Lanzar-Unity.png).
- El reproductor de prueba generó 54 capturas de navegación a 480 × 720 y otras 54 a 480 × 1025. El ensayo general produjo 331 a 480 × 768. Son capturas de estados, con repeticiones entre tamaños. Las pruebas automatizadas verifican las siete guías, las dos pausas, la simulación detenida, la reanudación, el abandono sin premio y el regreso al catálogo.
- Durante las 439 capturas el control de ancho de texto de Rotulo.cs no registró mensajes de exceso mayor a una unidad en las llamadas a Text. Esta medición cubre la anchura del rótulo. Verificar aparte altura, contraste, solapamientos y lectura con usuarios. En Windows buscar `Ancho UI` en Logs tras ejecutar las pruebas de navegación e interfaz.
- `BuildSiloe.Android` generó el APK y un AAB local de ensayo con API 36. El identificador conserva el sufijo de pruebas. Ninguno está preparado para subir a la tienda.

## Riesgos pendientes

Probar con participantes nuevos en dispositivos físicos de distintos tamaños. Están pendientes TalkBack como lector de los elementos dibujados con IMGUI, texto del sistema ampliado al 200 %, sesiones largas y validación de accesibilidad con personas. En la versión anterior en segundo plano Android registró avisos de memoria baja. Repetir viajes, cambios de juego y suspensión en un equipo modesto antes de producción. La revisión en Windows y el recorrido del 2201117TL no permiten dar por probados esos casos.

La siguiente compilación para Play necesita identificador, firma, soporte, privacidad accesible desde la app y revisión de audiencia. Ver [plan de lanzamiento](LANZAMIENTO.md) y [entrevista sobre decoración opcional](MONETIZACION.md).
