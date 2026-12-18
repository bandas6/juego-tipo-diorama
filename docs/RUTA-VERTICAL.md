# Una ruta vertical entre ciudades, pueblos y corregimientos

## Ciclo de luz y camino a Bogotá

[Capturas del 2201117TL](../prototipo/SiloeUnity/capturas/club/Sabana-Android.png) · [Día, tarde y noche en Windows](../prototipo/SiloeUnity/capturas/club/Ciclo-Unity.png) · [Recorrido y premio en Windows](../prototipo/SiloeUnity/capturas/club/Sabana-Unity.png)

El mapa hace una vuelta de tres minutos de visita en **Auto**. La hora del teléfono no interviene. En **Viajar → Luz** puedes fijar Día, Tarde o Noche. La elección se guarda en el teléfono. Mi Patio mantiene su propia decoración. El mismo diorama cambia de color, se iluminan las ventanas y los faroles, y aparecen luciérnagas. El volumen de ambiente regula los tres bucles de 18 segundos de [síntesis original](../arte/audio/cielo-ruta.cjs). Desde la raíz se regeneran con `node arte/audio/cielo-ruta.cjs` y FFmpeg.

Desde Medellín desliza hacia abajo para traer la **Finca del Telar** y de nuevo para llegar al Patio del Cerro de **Bogotá**. El desvío por Cucunubá combina la [tradición de tejidos de lana](https://eldoradoradio.cundinamarca.gov.co/noticias/cucunuba-celebra-expolana-el-24-y-25-de-octubre/) con el [juego de hacer rodar canicas por puertas](https://www.tunjatesorosescondidos.com/index.php/juegos-tradicionales-de-la-region/335-el-cucunuba). Es una ruta de ficción. Doña Marleny recibe al visitante y Don Gilberto la sustituye cuando el jugador la elige.

### Reglas de la finca

- Cada participante lanza una vez por ronda desde la misma marca. Tras cinco rondas gana quien más puntos suma. El empate queda registrado como tal en la pantalla y en la revancha se alterna la salida.
- Desde la línea amarilla hala hacia abajo y en dirección opuesta al blanco. Cuanto más largo el gesto, más fuerza. Las bandas desvían la bola. Un tiro corto o un poste valen cero.
- Las siete puertas valen **2, 4, 6, 10, 6, 4 y 2**. La central es más estrecha. El número de tiros, los valores, la salida y los rebotes son reglas de esta adaptación.
- El primer triunfo permite exhibir una ovejita en Mi Patio. Los nueve sellos de las ciudades se mantienen. El resultado se guarda al terminar. Salir de la finca en mitad de la partida descarta los tiros del duelo.

### Pruebas de la beta 969918AA

Unity verificó 400 partidas en parejas de simulaciones, variando quién abre y el tiempo por cuadro. La navegación en Windows pasó a 480 × 720 y 480 × 1025, incluidas la recompensa y la vitrina. En el 2201117TL se comprobó el APK por SHA-256. Se pasó de la finca a Bogotá, se volvió de noche, se hizo un tiro de diez puntos y el rival respondió con un rebote en el poste. Se salió sin completar el duelo ni ganar premios y se restableció Auto.

Unity registró 120 cuadros en 4,010 segundos durante la muestra con movimiento de Cucunubá a 720 × 1600 internos, unos 29,9 FPS con percentil 95 de 34 ms. En el desplazamiento hacia Bogotá midió 26 cuadros en 868 ms. Quedan por probar sesiones prolongadas y la mezcla de los ambientes en diferentes altavoces.

## Tráfico y premios pendientes

[Recorrido en el 2201117TL](../prototipo/SiloeUnity/capturas/club/MapaVivo-Android.mp4) · [Cali, Altagracia y Medellín](../prototipo/SiloeUnity/capturas/club/MapaVivo-Android.png)

La chiva y la camioneta de naranjas bajan por el camino del campero. Los vehículos se apartan al cruzarse y pasan bajo las plazas. En Siloé y Caldas camina un mensajero. En Salento y Altagracia aparece un cafetero. En la terraza, tres pequeños chorros de vapor salen del puesto de tinto. Una florista recorre el Mirador de Flores. Las cabinas de Medellín atraviesan la pantalla y las mariposas amarillas revolotean junto a las plantas. [Piezas y generación en Blender](../arte/blender/ruta-vertical/README.md).

El regalo amarillo en las señales y en **Viajar** indica que queda algo por ganar. La marca verde aparece cuando has completado esa parada. En los pueblos cuenta el primer triunfo local. En Medellín, Bogotá y Cartagena se suman los sellos distintos de tejo, sapo y dominó de cada ciudad. Haber guardado un recuerdo en la colección no lo vuelve a marcar como pendiente.

En el mapa, el cartel del letrero conduce al zaguán de Inés. Los del molino y la matera abren la miniatura 3D. El de Medellín muestra el recuerdo del juego seleccionado si falta su sello o el de otro juego pendiente. Desde la ficha se puede elegir jugar o volver. El cartel confirma el toque al levantar el dedo. Si se arrastra sobre él, tiene prioridad el desplazamiento de la ruta. Los vehículos y los peatones de ambiente carecen de zonas táctiles.

**Cámara fija** detiene el tráfico, las cabinas, el paso de los vecinos y las animaciones ambientales. Se conserva el estado de la partida. Las señales usan los resultados existentes sin crear nuevas claves de guardado.

### Comprobaciones de la beta 9490C747

La prueba de navegación en Windows, en 480 × 720 y 480 × 1025, comprobó el avance de la chiva y un peatón, la inmovilidad con Cámara fija, el arrastre sobre el regalo, el retiro de la señal después de ganar y la vista previa de Medellín. `BuildSiloe.Android` comprobó las mallas, las marcas de las articulaciones y la continuidad de las dos curvas del camino.

En el 2201117TL se verificó el APK por SHA-256 y se grabaron 20 segundos del recorrido sin audio. Unity registró 31, 33, 32 y 32 cuadros en 1041, 1106, 1072 y 1073 ms. Son 128 cuadros en 4292 ms, unos 29,8 FPS durante los cuatro desplazamientos, con resolución interna de 720 × 1600. Cali en reposo conservó su límite de 20 FPS. La medición es breve y no mide el consumo de batería a largo plazo. El perfil mostró la marca verde en Salento y Caldas, el molino pendiente de Altagracia y un sello de tres en Medellín. Al tocar ese contador se abrió la silleta de sapo. Se volvió a Cali con el nivel 19 y los tres duelos pendientes intactos.

## El molino de Mauro y la matera de Vera

En Altagracia, Mauro marca el ritmo de las argollas por parejas. En la segunda tanda, si va perdiendo, busca las bocas laterales de 80 en sus últimos tres lanzamientos. En Caldas, Vera estudia el primer choque desde tres posiciones antes de tirar. Si encuentra una segunda bola en esa dirección, da preferencia a la carambola. Su puntería conserva un margen de error. Ambos usan las mismas colisiones y reglas que quien juega.

**Juegos → Canicas → Practicar** permite repetir un tiro a la roja. La barra lateral mide la fuerza. La línea de puntos termina donde se espera el primer choque o donde se detendría la tiradora si falta fuerza. La flecha indica hacia dónde arranca la primera bola golpeada. Un segundo contacto puede desviar esa trayectoria. La práctica no suma visitas ni altera los récords. En el duelo, los colores que salen del círculo se acumulan al lado de quien anotó.

El primer triunfo en cada patio coloca su miniatura sobre la vitrina de casa. En **Mi Patio → Vitrina → Viajes → Patios** se puede girar cada pieza, guardarla o volver a exhibirla. Si está pendiente, desde ahí se puede visitar al rival. Los modelos se hicieron en [Blender](../arte/blender/mi-patio/Recuerdos-Norte.blend) con [este generador](../arte/blender/mi-patio/recuerdos_norte.py). Los gestos están en [Grada Norte](../arte/blender/cancha-siloe/Grada-Norte.blend).

Se mantienen los contadores de victorias del perfil. Solo se guarda aparte qué objetos se retiraron de la repisa. Los dos premios cuentan para la vitrina de 20 piezas y quedan fuera de las nueve casillas del pasaporte. No modifican las físicas, los puntos ni las probabilidades de acierto.

[Ver los dos recuerdos y la repisa en Unity para Windows](../prototipo/SiloeUnity/capturas/club/Recuerdos-Unity.png). Las capturas se tomaron con una partida de prueba. En 480 × 720 y 480 × 1025 se verificaron la práctica, el giro de una pieza pendiente, los premios de ambos jugadores y la persistencia al retirar y volver a colocar la matera. Se forzaron tiros en los duelos de interfaz para alcanzar los dos desenlaces ganadores. Las pruebas de simulación independientes cubren 400 duelos con turnos invertidos, contacto doble, empate y alcance insuficiente.

[Ver la terraza y ambos premios en el 2201117TL](../prototipo/SiloeUnity/capturas/club/Recuerdos-Android.png). En la beta 35C84C2F se reconoció una victoria previa contra Vera, se giró su matera y se pasó de la vista previa del molino pendiente a la terraza de Mauro. No se completaron duelos en el perfil del teléfono.

[Ver la práctica de canicas en Android](../prototipo/SiloeUnity/capturas/club/Canicas-Android.png). En la beta **43885CCB** se distinguió el tiro corto de un fallo de dirección y se movió la punta de la flecha al extremo. Se comprobó el APK instalado por SHA-256. En el 2201117TL se probaron dos tiros con la misma puntería. El primero quedó corto y el segundo sacó la roja. A 720 × 1600 internos, las dos muestras con movimiento registraron 120 cuadros en 4,010 y 4,009 segundos respectivamente, unos 29,9 FPS con un percentil 95 de 34 ms. Son mediciones breves durante la práctica.

## De Salento al valle de Aburrá

El mapa recorre Cali, Salento, Altagracia, Caldas, Medellín, Cucunubá y Bogotá. Representa un viaje con desvíos. Las distancias son de juego. Cartagena sigue disponible por salto directo desde las señales y el menú **Viajar**. El dedo trae la siguiente parada al deslizar hacia abajo. Se puede volver hacia arriba o usar Cámara estable para cambiar de destino al soltar.

- En el corregimiento de **Altagracia**, Pereira, Mauro recibe al jugador en una terraza con cafetales, alero de zinc y guadua. El mueble de tres bocas conserva las colisiones y la puntuación de Alameda. Hay dos rondas de seis argollas por participante.
- En **Caldas**, Antioquia, Vera invita a jugar canicas bajo el toldo de la tienda de loza. La vista pasa del círculo en el suelo del patio a un tablero cenital táctil. Se alternan lanzamientos con siete objetivos. El primero en sacar cuatro gana. Si se agotan seis tiros por persona, se comparan las puntuaciones. En la revancha empieza el otro participante.
- En **Medellín**, las cabinas cruzan la ladera sobre el Mirador de Flores. Javier recibe al jugador. Si se juega con Javier, lo recibe Nina. El patio abre las tres modalidades de la gira.

El progreso de los dos duelos locales se guarda al terminar. Las visitas conservan las copas de Cali, los nueve sellos de la gira y los dieciséis personajes seleccionables. [Referencias regionales y propuestas pendientes](PATIOS-DE-LA-RUTA.md).

### Prueba en el 2201117TL

[Capturas del mapa en Android](../prototipo/SiloeUnity/capturas/club/Norte-Android.png). En la beta B04DFAA8, cuatro gestos de Cali a Medellín dieron 99 cuadros en 3319 ms según el registro de Unity, una media de 29,8 FPS durante esos movimientos. El viaje conservó el nivel 19, tres duelos pendientes y el récord de Salento. Se volvió desde Medellín a Caldas y Altagracia, se entró a ambos patios y se jugó el primer intercambio de canicas. El marcador quedó 1 a 1 y se salió antes de guardar una victoria o derrota. La tanda completa de sapo con Mauro y el desenlace con Vera se probaron con perfiles temporales de Windows.

[Capturas de los patios y de canicas en Android](../prototipo/SiloeUnity/capturas/club/Patios-Norte-Android.png). La terraza corresponde a B04DFAA8. El pasaje y el tablero corresponden a **156A0D69**, instalada en el mismo equipo. En esta última se corrigió el material de una bola que seguía visible en el decorado al iniciar el duelo. Se comprobó el acceso por **Juegos → Canicas** y el regreso al mapa de Caldas.

### Fuentes y pruebas

[Mapa del norte](../arte/blender/ruta-vertical/RutaNorte.blend) · [Terraza](../arte/blender/mi-patio/ViajeAltagracia.blend) · [Pasaje](../arte/blender/mi-patio/ViajeCaldas.blend) · [Actores articulados](../arte/blender/cancha-siloe/Grada-Norte.blend) · [Lámina de trabajo generada con IA](../arte/krita/grada/Norte.png)

El segundo tramo usa una malla CAL1 de 126 191 vértices y 60 949 triángulos. Cada mitad del diorama se deja de dibujar al salir del encuadre, aunque ambas mallas permanecen en memoria. El campero toma su posición de las curvas exportadas. El pasaje y la terraza comparten el espacio de la cámara de sapo y se cargan de uno en uno.

Desde la raíz, con Blender 5.3, Node, Playwright y Chrome disponibles, se regeneran así.

```powershell
$blender = 'C:\Program Files\Blender Foundation\Blender 5.3\blender.exe'
node arte/krita/grada/alameda.cjs --norte
& $blender -b --factory-startup --python-exit-code 1 --python arte/blender/cancha-siloe/animar_grada.py -- --norte
& $blender -b --factory-startup --python-exit-code 1 --python arte/blender/ruta-vertical/mapas.py -- D --unity --norte
& $blender -b --factory-startup --python-exit-code 1 --python arte/blender/mi-patio/exportar.py -- --gira Altagracia
& $blender -b --factory-startup --python-exit-code 1 --python arte/blender/mi-patio/exportar.py -- --gira Caldas
.\prototipo\SiloeUnity\Verificar.ps1 -Prueba Navegacion
.\prototipo\SiloeUnity\Verificar.ps1 -Prueba Android
```

El ensayo de navegación recorre los patios y comprueba entrada, salida, revancha, cambio de sentido y marcadores en dos tamaños verticales. Las pruebas de canicas incluyen 200 pares de partidas con turnos invertidos, doble choque, cancelación y empate. El contacto comparte el cálculo de billar con radio y transferencia de impulso propios.

## Paradas con personajes

**Beta 9FC3D293 en el 2201117TL** · [Vídeo de 17 segundos sin audio](../prototipo/SiloeUnity/capturas/club/Paradas-Android.mp4) · [Fotogramas de Cali, el puente y Salento](../prototipo/SiloeUnity/capturas/club/Paradas-Android.png)

En el teléfono de 1080 × 2400, el borde superior del panel de Cali pasó del píxel 1484 al 1772. El mapa ganó 288 píxeles de altura, un 19,4 %. En diez trayectos consecutivos entre ambas paradas, Unity registró 323 cuadros en 10,792 segundos de movimiento, unos 29,9 FPS. Hubo gestos adicionales a los enviados por ADB. La muestra describe el movimiento del mapa y no permite comparar tiempos de gestos idénticos. La grabación tiene su propia frecuencia de captura.

En una prueba anterior, al alternar saludos faltaba el gesto de Nico. La tabla exige ahora una entrada por personaje, incluido Nico. La prueba de navegación simula 450 cuadros de estancia en Salento. Los registros de la nueva beta no mostraron excepciones durante los diez trayectos. Los tres duelos pendientes y el récord de Salento siguieron visibles.

En Cali, toca el personaje o el rótulo de un barrio para seleccionarlo. El anfitrión del barrio elegido corresponde al próximo duelo de tejo o sapo, o al primer rival de la pareja de dominó. Si dos barrios coinciden en el mismo rival, la parada secundaria muestra otro personaje de esa copa. El personaje del jugador espera en Mi Patio. En Salento, la fachada azul, Inés y Nico dan acceso al patio.

El mapa presenta una señal de progreso durante el viaje. El panel se aparta mientras el campero cruza el puente y vuelve a su sitio al llegar o al deshacer el gesto. En las dos paradas ocupa 226 puntos en la escala de 400 de ancho. El botón principal conserva 50 de alto. El encuadre deja ver más terreno en las pantallas altas y la detección de toques sigue la proyección de la cámara.

[VecinosRuta.cs](../prototipo/SiloeUnity/Assets/VecinosRuta.cs) coordina la selección de personajes y sus reacciones. La malla, las texturas y los clips proceden de la grada de cada partida. Los huesos y expresiones de las figuras del mapa se animan por separado. Con Cámara estable se omiten los saludos y el viaje animado.

Las pruebas de Unity a 480 × 720 y 480 × 1025 verificaron las tres copas con 16 protagonistas, el desplazamiento del paisaje en el sentido del dedo, los saludos alternos de Inés y Nico durante 15 segundos simulados, el acceso a cada parada, la ausencia de personajes repetidos, el movimiento del panel y el regreso desde el patio de Inés. Para repetirlas, ejecuta `./Verificar.ps1 -Prueba Navegacion` en `prototipo/SiloeUnity`.

## Primera integración del recorrido

**Beta FEE27E6D · De patio en patio.** El tramo de Cali a Salento usa la [propuesta D con el puente de la C](../arte/blender/ruta-vertical/README.md). El campero sigue el dedo por la misma curva con que Blender construye la carretera. El mapa y el vehículo se dibujan en 3D en Unity. Los rótulos de los barrios y las acciones corresponden a la partida local.

![Cali, puente, Salento y patio de Inés en el 2201117TL](../prototipo/SiloeUnity/capturas/club/RutaD-Android.png)

Arrastra hacia abajo en Cali para descubrir Salento. En la calle de Salento, arrastra hacia arriba para volver a Cali. El paisaje sigue al dedo y la cámara recorre la ruta en sentido contrario. Mantén el dedo quieto para observar el paisaje. Si vuelves al punto de partida antes de soltar, la cámara regresa al origen. Tocar la señal **Salento** o el botón **Cali** completa el recorrido. En Salento, toca la fachada azul para pasar al patio de Inés. **Cámara estable** omite los desplazamientos. **Viajar** conserva los saltos directos.

El recorrido continuo cubre el primer tramo. Medellín, Bogotá y Cartagena conservan las transiciones por parada. Las estrellas de la maqueta no añaden niveles ni bloqueos.

## Comprobaciones de la beta

- El reproductor de pruebas de Unity en Windows pasó en 480 × 720 y 480 × 1025. Se probaron el arrastre, la inversión del gesto, la pérdida de foco, los botones de viaje, Cámara estable, el regreso con cada copa, el catálogo y las cinco rondas de Salento con perfiles temporales.
- `BuildSiloe.Android` comprobó la malla del mapa, la del campero y las muestras de la carretera. El terreno tiene 72.640 triángulos y el campero 310. La compilación terminó correctamente.
- La actualización en el 2201117TL a 1080 × 2400 conservó a la vista tres duelos pendientes, el nivel 19 y la marca de Salento de 15 puntos y una victoria. Se abrió el patio desde la casa del pueblo y se volvió a la calle sin empezar un duelo.
- En diez idas y vueltas por ADB, los 20 desplazamientos alternaron correctamente entre los dos destinos. Unity registró 590 cuadros en 19,984 segundos de movimiento, unos 29,5 FPS con objetivo de 30. La memoria PSS del proceso pasó de 241.628 a 242.759 kB entre el inicio y el final de la serie. Esta medición excluye las pausas entre gestos y no mide el rendimiento de los minijuegos.

## Ruta y accesos

La ruta actual es Cali → Salento → Altagracia → Caldas → Medellín → Bogotá → Cartagena. Puedes desplazarte en ambos sentidos o saltar directamente desde **Viajar**. [Primera versión de Salento en Android](../prototipo/SiloeUnity/capturas/club/Salento-Android.png) incorpora el primer pueblo y conserva los nueve sellos de las tres ciudades. Su duelo de tejo tiene un premio propio.

**Juegos** abre las cinco actividades de Mi Patio, da acceso directo a las canicas de Vera y ofrece las copas de Cali por separado. **Continuar** aparece cuando hay duelos guardados. **Ver rivales** abre el recorrido de la copa seleccionada. El botón de juego muestra la actividad y el lugar cuando empieza un duelo nuevo.

[Maqueta interactiva de navegación](ux/ruta.html) · [Diagnóstico y prueba con jugadores](ux/PRUEBA.md) · [Investigación de patios, juegos y personajes](PATIOS-DE-LA-RUTA.md)

## Ampliación propuesta

Desde Cali se ve el letrero del próximo destino. Después de Salento se pasa por Altagracia y Caldas antes de Medellín. Al arrastrar hacia abajo y soltar, la cámara avanza una parada o vuelve al punto de partida. El movimiento se limita al diorama. El panel inferior mantiene el juego, el rival y la acción principal al alcance del pulgar.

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
2. Repetir el recorrido de Cali a Salento con tejo y los tres juegos seleccionados en el mapa. Reutilizar la entrada de `Gira.cs` y conservar las marcas de `Pasaporte.cs`. En Medellín, comprobar la llegada al Mirador de Flores desde las cabinas y la vuelta a Caldas. Medir si conviene dividir las mallas cuando se extienda el viaje. Con Cámara estable cambiar de vista sin desplazamiento.
3. Comparar en el 2201117TL la ruta vertical y el acceso directo. Probar el gesto desde cada barrio, cambios de dirección, desplazamientos cortos y vuelta a la partida pendiente. Verificar que ningún arrastre abra un duelo, que el sello se conserve y que se pueda volver al patio con un toque. Medir los tiempos de cuadro y la memoria al hacer diez viajes de ida y vuelta.
4. Evaluar si alguien que ve el mapa por primera vez encuentra la siguiente parada, identifica el juego destacado y vuelve a Cali sin ayuda. Decidir después si conviene producir el resto de las vistas en Blender.
