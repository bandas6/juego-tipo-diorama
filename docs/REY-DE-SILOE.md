# El Rey de Siloé

## Primera etapa · 17 de diciembre de 2026

La partida rápida se conserva en **¡A jugar!**. Para competir, elige un personaje en el patio, vuelve con la flecha y pulsa **Torneo**. Cada personaje tiene su propia ruta. El juego recuerda tu rival de partida rápida por separado.

Cinco victorias dan la copa. Cada duelo dura cinco rondas. En caso de empate o derrota puedes reintentar el duelo y conservar los anteriores. Cambiar de personaje deja la ruta guardada. Al volver a un torneo sin terminar se recuperan las rondas completas. Si se sale en mitad de un turno se repite esa ronda. Tras la final se puede jugar otra edición.

## Los rivales

El orden base es El Flaco, El Mono, Don Gilberto, Doña Marleny, La Caleña y Don Efra. Se omite a quien escogiste. La precisión aumenta en cada etapa. El duelo libre usa la precisión intermedia.

| Personaje | Plan de juego | Gesto |
|---|---|---|
| El Flaco | Tira largo hacia una mecha y se dispersa más. | Se ríe dando saltos. |
| El Mono | Busca el choque si tiene ángulo y el otro disco se puede mover. | Levanta la barbilla. |
| Don Gilberto | Busca la mano si tiene espacio. Si hay presión, apunta al centro. | Asiente dos veces. |
| Doña Marleny | Prioriza el papel encendido más despejado. | Ladea la cabeza. |
| La Caleña | Apunta al borde interior de la mecha para buscar nueve. | Se balancea al celebrar. |
| Don Efra | Prioriza el centro y tiene menos dispersión. | Inclina la cabeza bajo el sombrero. |

La estrategia considera el marcador, los turnos que quedan, el disco en la greda y las mechas activas. El rival elige dirección y potencia antes de lanzar. Ambos jugadores usan la misma curva de apuntado y el mismo simulador de vuelo y contactos. Los puntos no se corrigen después del tiro.

## Recompensas

- Cada duelo completo da 10 XP más los puntos que anotaste. Una victoria suma 15 XP adicionales y el empate, 5. En torneo se añaden 15 por ganar y 50 por levantar la copa.
- Cada 100 XP se sube de nivel. Pacífico se desbloquea a los 100 XP, Guayaba a los 200 y Oro con la primera copa. Toca la fila **Tejo** en el torneo para cambiar el acabado. El color es cosmético.
- Las copas, las victorias por ruta, los personajes campeones, la experiencia y el acabado se guardan en el dispositivo bajo `siloe.liga.v1`. No hay sincronización remota. Eliminar los datos de la aplicación borra el progreso.

## Verificación

[Pruebas de liga](../prototipo/SiloeUnity/Assets/Editor/PruebasLiga.cs) usa una semilla fija. Comprueba seis rutas, guardado y reanudación, reintentos, copas, desbloqueos, recuperación ante datos inconsistentes y 12.000 lanzamientos con el simulador. También se ejecutan las pruebas de contactos, grada y sonido en cada compilación Android.

En la simulación de 2.400 tiros por etapa, el promedio de puntos directos fue 1,19 / 1,59 / 1,89 / 2,57 / 3,32. Es una prueba de la precisión con estados controlados de la cancha. Falta medir la dificultad percibida con personas que jueguen por primera vez.

Los archivos principales son [Rivales.cs](../prototipo/SiloeUnity/Assets/Rivales.cs), [LigaSiloe.cs](../prototipo/SiloeUnity/Assets/LigaSiloe.cs) y [Torneo.cs](../prototipo/SiloeUnity/Assets/Torneo.cs). Para revisar las parejas en el editor, usar `VistasSiloe.RevisarTarima` con gráficos activos. Las capturas temporales se guardan en `Logs/tarima`.

### Prueba en el 2201117TL

Con El Flaco se completó la primera ronda contra El Mono, se salió al patio y se cerró la aplicación. Al abrirla de nuevo, el torneo ofreció [seguir desde el 9 a 0](../prototipo/SiloeUnity/capturas/torneo/Reanudar.jpg). El duelo terminó 30 a 4 y otorgó 70 XP. Después de instalar la revisión de la interfaz, se conservaron el segundo duelo contra Don Gilberto, el nivel 1 y los 70 XP. Se abrió la vitrina y se volvió al torneo.

La cancha registró entre 29,6 y 29,8 FPS en las muestras de lanzamientos e impactos y el menú alrededor de 20 FPS a 720 × 1538. Se verificó un duelo en el dispositivo. Los seis recorridos completos y sus copas se comprobaron mediante pruebas de código. Queda por evaluar en mano la vibración y jugar la final en el teléfono.

[Grabación del duelo desde la segunda ronda](../prototipo/SiloeUnity/capturas/torneo/El-Rey-de-Siloe.mp4) · [Cinco capturas reales](../prototipo/SiloeUnity/capturas/torneo/El-Rey-de-Siloe.jpg)

El video dura 45 segundos y se grabó sin sonido. La presentación y la cancha de la lámina pertenecen a esa partida, antes de retocar la cámara, el marcador y la legibilidad de los XP. El patio, el torneo y la vitrina corresponden al APK actualizado.
