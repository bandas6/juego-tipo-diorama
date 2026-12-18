# Una ruta vertical entre ciudades, pueblos y corregimientos

**Beta FEE27E6D · De patio en patio.** El tramo de Cali a Salento usa la [propuesta D con el puente de la C](../arte/blender/ruta-vertical/README.md). El campero sigue el dedo por la misma curva con que Blender construye la carretera. El mapa y el vehículo se dibujan en 3D en Unity. Los rótulos de los barrios y las acciones corresponden a la partida local.

![Cali, puente, Salento y patio de Inés en el 2201117TL](../prototipo/SiloeUnity/capturas/club/RutaD-Android.png)

Desliza hacia arriba en Cali o hacia abajo en la calle de Salento. Mantén el dedo quieto para observar el paisaje. Si vuelves al punto de partida antes de soltar, la cámara regresa al origen. Tocar la señal **Salento** o el botón **Cali** completa el recorrido. En Salento, toca la fachada azul para pasar al patio de Inés. **Cámara estable** omite los desplazamientos. **Viajar** conserva los saltos directos.

El recorrido continuo cubre el primer tramo. Medellín, Bogotá y Cartagena conservan las transiciones por parada. Las estrellas de la maqueta no añaden niveles ni bloqueos.

## Comprobaciones de la beta

- El reproductor de pruebas de Unity en Windows pasó en 480 × 720 y 480 × 1025. Se probaron el arrastre, la inversión del gesto, la pérdida de foco, los botones de viaje, Cámara estable, el regreso con cada copa, el catálogo y las cinco rondas de Salento con perfiles temporales.
- `BuildSiloe.Android` comprobó la malla del mapa, la del campero y las muestras de la carretera. El terreno tiene 72.640 triángulos y el campero 310. La compilación terminó correctamente.
- La actualización en el 2201117TL a 1080 × 2400 conservó a la vista tres duelos pendientes, el nivel 19 y la marca de Salento de 15 puntos y una victoria. Se abrió el patio desde la casa del pueblo y se volvió a la calle sin empezar un duelo.
- En diez idas y vueltas por ADB, los 20 desplazamientos alternaron correctamente entre los dos destinos. Unity registró 590 cuadros en 19,984 segundos de movimiento, unos 29,5 FPS con objetivo de 30. La memoria PSS del proceso pasó de 241.628 a 242.759 kB entre el inicio y el final de la serie. Esta medición excluye las pausas entre gestos y no mide el rendimiento de los minijuegos.

## Ruta y accesos

La ruta actual es Cali → Salento → Medellín → Bogotá → Cartagena. Puedes desplazarte en ambos sentidos o saltar directamente desde **Viajar**. [Primera versión de Salento en Android](../prototipo/SiloeUnity/capturas/club/Salento-Android.png) incorpora el primer pueblo y conserva los nueve sellos de las tres ciudades. Su duelo de tejo tiene un premio propio.

**Juegos** abre las cinco actividades de Mi Patio y ofrece las copas de Cali por separado. **Continuar** aparece cuando hay duelos guardados. **Ver rivales** abre el recorrido de la copa seleccionada. El botón de juego muestra la actividad y el lugar cuando empieza un duelo nuevo.

[Maqueta interactiva de navegación](ux/ruta.html) · [Diagnóstico y prueba con jugadores](ux/PRUEBA.md) · [Investigación de patios, juegos y personajes](PATIOS-DE-LA-RUTA.md)

## Ampliación propuesta

Desde Cali se ve el letrero del próximo destino. Después de Salento se propone añadir Altagracia y Caldas antes de Medellín. Al deslizar hacia arriba y soltar, la cámara avanza una parada o vuelve al punto de partida. El movimiento se limita al diorama. El panel inferior mantiene el juego, el rival y la acción principal al alcance del pulgar.

En Medellín, el cable lleva la vista hasta Javier el Paisa y el Mirador de Flores. El anfitrión invita al reto local. Quien prefiera tejo o dominó puede cambiar de juego antes de entrar. De vuelta de la partida se conserva el destino, con el sello ganado y la próxima parada a la vista. Mi Patio y los duelos pendientes siguen accesibles desde cualquier parada.

## Dos escalas de dificultad

La ruta propone una especialidad por ciudad. La intensidad aumenta entre destinos y cada juego conserva una curva propia. Un jugador que acaba de llegar a Cartagena puede estar aprendiendo dominó aunque ya domine el tejo.

| Parada | Juego destacado propuesto | Qué aprender o dominar |
| --- | --- | --- |
| Cali | Tejo y las copas de barrio | Aprender la salida y medir la fuerza. Conservar Siloé, Alameda y San Antonio y sus cinco duelos por copa. |
| Medellín | Sapo con Javier el Paisa | Afinar la puntería con una boca y una tanda de seis argollas. |
| Bogotá | Tejo con Doña Luz | Decidir entre asegurar el punto o buscar la mecha ante una rival más precisa. |
| Cartagena | Dominó por parejas con El Coste | Aprender a interpretar los pases y anticipar un cierre con el compañero. |

Son retos propuestos para el juego. El orden representa la gira, sin pretender mostrar la posición geográfica de las ciudades. Las especialidades sirven de invitación. Se conservan las tres pruebas por destino, el acceso libre del pasaporte y los nueve sellos ya ganados. Las copas siguen premiando con colecciones y los sellos con recuerdos. Billar y parqués siguen disponibles en Mi Patio.

La dificultad puede subir por decisiones del rival, precisión o formato de mesa. Mantener las mismas físicas y la misma información visible para los dos equipos. Medir por ciudad y juego cuántas personas empiezan, terminan, ganan a la primera y repiten. Si la gente abandona antes de intentar el segundo duelo, revisar primero cómo se entiende el reto.

## Criterios de prueba y próximos pasos

1. En Unity, comprobar el gesto sobre los rótulos. Una pulsación de barrio se confirma al soltar en el mismo objetivo. Si el dedo se aleja más de 10 unidades de interfaz se descarta el toque. A partir de 52 unidades en vertical y con predominio vertical, la vista cambia una sola parada. Perder el foco o detectar otro dedo cancela el gesto. Los controles fuera del diorama conservan el toque directo.
2. Repetir el recorrido de Cali a Salento con tejo y los tres juegos seleccionados en el mapa. Reutilizar la entrada de `Gira.cs` y conservar las marcas de `Pasaporte.cs`. Para Medellín hacen falta una vista de llegada y el enlace visual con el escenario existente. Usar una transición corta entre ambas vistas, con solo el destino actual y el vecino cargados. Con Cámara estable cambiar de vista sin desplazamiento.
3. Comparar en el 2201117TL la ruta vertical y el acceso directo. Probar el gesto desde cada barrio, cambios de dirección, desplazamientos cortos y vuelta a la partida pendiente. Verificar que ningún arrastre abra un duelo, que el sello se conserve y que se pueda volver al patio con un toque. Medir los tiempos de cuadro y la memoria al hacer diez viajes de ida y vuelta.
4. Evaluar si alguien que ve el mapa por primera vez encuentra la siguiente parada, identifica el juego destacado y vuelve a Cali sin ayuda. Decidir después si conviene producir el resto de las vistas en Blender.
