# El Rey de Siloé

## Fichas de parqués por ganar copas · 18 de diciembre de 2026

La primera copa de cada barrio abre una colección completa para **Mi Patio → Parqués → Mis fichas**. Siloé entrega Fauna colombiana, Alameda entrega Cultura de barrio y San Antonio entrega Gastronomía. El jugador puede ganar la copa en tejo, sapo o dominó por parejas. Las siguientes copas del mismo barrio conservan sus premios habituales. Los sellos de viaje y los duelos libres quedan fuera del conteo.

El juego lee las copas del perfil y del guardado de sapo al cargar. Guarda la colección elegida, el dúo de rápida y qué colecciones se han equipado. La colección inicial sigue disponible. El número, el color de equipo, los tiempos de movimiento y las reglas permanecen iguales para todos.

La beta `512A73E7` mostraba [un aviso de texto en las tres finales de sapo](../prototipo/SiloeUnity/capturas/club/PremiosSapoParques-Unity.png). En la beta `E004F557` las cuatro fichas aparecen una por una en la pantalla de resultado. La celebración dura 3,2 segundos. El recibo queda visible y las acciones siguen disponibles. El aviso de fichas nuevas en Mi Patio permanece hasta equipar la colección. En el 2201117TL se comprobó el botón [Fiesta con Fauna y Cultura de barrio](../prototipo/SiloeUnity/capturas/club/FiestasParques-Android.png). [Grabación de prueba de las tres colecciones en Unity para Windows](../prototipo/SiloeUnity/capturas/club/FiestasParques-Unity.mp4).

La [propuesta de ruta vertical entre ciudades](RUTA-VERTICAL.md) mantiene separados los premios de barrio y los del pasaporte. El mapa actual sigue en uso.

El ensayo `Verificar.ps1 -Prueba Parques` recorre las nueve combinaciones de copa y barrio en memoria. Comprueba la vista previa, el bloqueo, los premios anteriores, las copas repetidas, la vuelta a las fichas originales y el cambio de dúo después de recargar. [Colecciones en Unity para Windows](../prototipo/SiloeUnity/capturas/club/ColeccionesParques-Unity.png) y [fichas en la mesa](../prototipo/SiloeUnity/capturas/club/FichasEnJuego-Unity.png).

## Copa San Antonio y viajes desde Cali · 18 de diciembre de 2026

[Elenco en Unity](../prototipo/SiloeUnity/capturas/mirador/Elenco-Unity.jpg) · [Animaciones de entrada](../prototipo/SiloeUnity/capturas/mirador/Tarima-Unity.mp4) · [Estrellas en el editor](../prototipo/SiloeUnity/capturas/mirador/Estrellas-Unity.jpg) · [Fuentes de los personajes y reproducción del arte](../arte/krita/grada/Mirador.md) · [Guirnalda de Blender](../arte/blender/cali/Estrellas.blend)

Al ganar la copa de tejo de Alameda se abre San Antonio para todo el perfil. Sus cinco duelos tienen cinco rondas cada uno. Se conserva el progreso por personaje. Cada victoria de la ruta suma al rival al selector compartido con sapo. Jugar con un rival ya ganado activa un suplente de Alameda en su lugar. Las derrotas y los empates conservan las victorias anteriores. Los duelos libres quedan fuera de este avance.

| Duelo | Rival | Intención habitual | Victorias del jugador simulado |
| --- | --- | --- | ---: |
| 1 | Meli | Apunta a las mechas de abajo | 73,9 % |
| 2 | Toto | Alterna bocín y moñona | 57,6 % |
| 3 | Doña Luz | Busca el lado opuesto al primer disco | 46,4 % |
| 4 | Beto | Defiende el centro cuando lleva ventaja | 33,0 % |
| 5 | Vicky | Busca la moñona al cerrar o ir perdiendo | 21,5 % |

Resultados de `BalanceSiloe.Mirador` con 800 duelos por etapa, error de puntería de referencia y desfase de 100 ms en el barrido. La prueba completa incluye otros 12.000 duelos con tres precisiones. Son estimaciones de simulación y queda medir la dificultad con personas. La CPU usa los mismos límites de potencia y la física normal de la caja.

**Premio.** En el taller, la opción **Luces → Estrellas** sustituye a los faroles por cinco estrellas doradas y cuatro rombos de vidrio. Se puede previsualizar desde el primer día. Antes de ganar San Antonio, guardar mantiene la luz que ya estaba instalada. Se muestra en la casa de Cali, en el patio y en tejo libre.

**Viajes.** Una sola cámara se desplaza al lugar elegido y amplía el mapa a pantalla completa. Un fundido breve oculta el cambio de escala entre la maqueta y la escena del juego. Un toque adelanta el recorrido. Atrás invierte la salida. El regreso desde el duelo, la ruta o Mi Patio vuelve a encuadrar la ciudad. El viaje no consume tiempo del turno.

**Verificación.** La migración de sapo separa los tres bloques antiguos de once fichas antes de ampliar cada bloque a dieciséis. Las pruebas conservan marcadores en curso, los cruces anteriores de tejo, las copas y los premios. Se revisan las 240 parejas posibles sin duplicar jugadores en la grada. El video de tarima reúne recortes de las cámaras de Unity sin interfaz y una mezcla de las cinco llamadas con *Luna del mirador*.

## Movimiento, sonido y canchas de barrio · 18 de diciembre de 2026

[Selector y primer turno en el 2201117TL](../prototipo/SiloeUnity/capturas/sapo/Terraza-Android.jpg) · [Video de los seis escenarios en Unity](../prototipo/SiloeUnity/capturas/sapo/Vida-Barrios.mp4) · [Fuentes de Blender](../arte/blender/mi-patio/README.md#canchas-de-tejo-y-movimiento)

En **Mi Patio → Tejo** se puede elegir una de las tres canchas para un duelo libre. Se conserva la decoración ganada y la presentación indica el barrio elegido. El torneo de tejo mantiene las copas de Siloé y Alameda. En sapo las tres sedes aparecen en la copa y el duelo libre conserva el patio personal.

| Lugar | Movimiento y sonido | Música inicial |
| --- | --- | --- |
| Siloé | Luces de rocola, puntas de banderines, aves y pasos | Verbena de barrio |
| Alameda | Toldos y racimos en movimiento, madera, ruedas y timbre de bicicleta | Son de galería |
| San Antonio | Faroles que se balancean, ventanas, grillos y campanas lejanas | [Luna del mirador](../arte/audio/siloe/musica/F-Luna-del-mirador.mp3) |

Los [ambientes](../arte/audio/siloe/Ambientes.mp3) se funden al cambiar de lugar y bajan al apuntar o al sonar una reacción. La música elegida se guarda por barrio. La malla de cada complemento de tejo se carga al visitarlo y se reutiliza. El material mueve únicamente los vértices marcados en la exportación. Las piezas de puntería y colisión permanecen fijas.

**Pruebas.** Unity comprobó las marcas de movimiento, las cinco canciones, los tres ambientes, la geometría de las mesas y la progresión. Los 400 turnos simulados de sapo produjeron 1.001 choques. En el 2201117TL se verificaron la selección libre, la entrada de la música de San Antonio y el primer turno a 720 × 1538. Se midieron entre 29,6 y 29,9 FPS a la espera del lanzamiento. No se efectuó el tiro de la persona que juega.

**Video.** `VistasSiloe.RevisarBarrios` captura en el editor cinco segundos por zona a 24 cuadros por segundo, con tejo a la izquierda y copa de sapo a la derecha. Omite interfaz y ficha en mano. La pista sonora combina por separado la música y el ambiente de cada lugar. Las dos capturas del teléfono sí incluyen la interfaz y la decoración del perfil.

**Android 2201117TL.** El perfil de nivel 18 conservó los once personajes iniciales y de Alameda, así como el acceso al mirador por su copa anterior. Se comprobó el selector, la ruta, la previsualización bloqueada de las estrellas y el primer duelo entre La Caleña y Meli. A 720 × 1538, Unity registró 29,6 FPS esperando el lanzamiento y 29,9 FPS al apuntar. Los siguientes cuatro duelos y la entrega del premio se verificaron en simulación. La grabación del viaje es de Android, sin audio, con el área del sistema recortada y cadencia media de 23,2 cuadros por segundo.

[Viaje en Android](../prototipo/SiloeUnity/capturas/mirador/Viaje-Android.mp4) · [Ruta y selector](../prototipo/SiloeUnity/capturas/mirador/Ruta-Android.jpg) · [Primer duelo](../prototipo/SiloeUnity/capturas/mirador/Duelo-Android.jpg) · [Prueba del premio](../prototipo/SiloeUnity/capturas/mirador/Premio-Android.jpg)

## Escenarios de la copa de sapo · 18 de diciembre de 2026

[Siloé en Android](../prototipo/SiloeUnity/capturas/sapo/Estadero-Android.jpg) · [Comparación en el editor de Unity](../prototipo/SiloeUnity/capturas/sapo/Barrios-Unity.jpg) · [Acercamiento del editor](../prototipo/SiloeUnity/capturas/sapo/Detalle-Unity.jpg) · [Escenas editables en Blender](../arte/blender/mi-patio/README.md#escenarios-de-la-copa-de-sapo)

Las tres escenas de la copa sustituyen al patio compartido durante la ruta y el duelo. En cada una, el color y el dibujo del piso permiten distinguir el lugar incluso cuando la cámara sube a la mesa. Las vistas del editor muestran la geometría del juego sin interfaz ni argolla en mano. Son interpretaciones de cada barrio.

| Barrio | Identidad | Vértices | Triángulos |
| --- | --- | ---: | ---: |
| Siloé | Estadero de ladera, rocola, escalera, tapete rojo y estrellas | 56.389 | 36.501 |
| Alameda | Galería, toldos, cajones de fruta y cenefa de baldosas turquesa | 92.122 | 60.106 |
| San Antonio | Terraza nocturna, balcones floridos, faroles, campanario y piso azul | 82.516 | 49.862 |

El escenario y el mueble de cada barrio comparten una malla con iluminación horneada. Unity conserva en memoria la última malla de copa y la sustituye al cambiar de zona. Los duelos libres recuperan el patio personal, sus adornos y la mesa elegida. En la copa se ve un vecino a cada lado para evitar superposiciones.

**Verificación en Blender y Unity.** Se reabrieron las tres escenas con sus cámaras y la fuente empaquetada. Se revisaron la vista de ruta, la raya, el apunte y la llegada a cada mesa. Las pruebas contrastan los vértices de los huecos del tablero y del espaldar con la física. Se mantuvieron las medias de dificultad de los 15 duelos.

**Verificación en el 2201117TL.** Tras instalar el APK se conservó el segundo duelo contra El Mono. Se revisaron la ruta y el primer turno en Siloé a 720 × 1538. El registro marcó 29,9 FPS en reposo. Alameda y San Antonio seguían bloqueados en ese perfil y se verificaron en el editor.

## Copa de sapo por barrios · 18 de diciembre de 2026

[Cali, ruta y primer lanzamiento](../prototipo/SiloeUnity/capturas/sapo/Copa.jpg) · [San Antonio cerrado](../prototipo/SiloeUnity/capturas/sapo/SanAntonio.jpg). Capturas del APK en el 2201117TL. El selector de juego del mapa cambia la ruta del barrio. **Ver ruta** muestra el mueble que se usará, los cinco rivales, las copas y el próximo duelo. **Mi Patio** conserva los tres muebles y la elección de rival para practicar. Las tres zonas usan el mismo patio de lanzamiento, con cambios de mueble, público y rival.

### Reglas y guardado

- Cada uno de los tres barrios tiene cuatro duelos de dos rondas y una final de tres. En cada ronda cada jugador tira seis argollas. Gana el mayor acumulado. Un empate o derrota conserva las victorias previas de esa ruta.
- La primera copa de Siloé abre Alameda y la de Alameda abre San Antonio para todos los personajes. Cada personaje conserva sus propios duelos por barrio. Al ganar una copa se puede repetir el circuito. El número de copas se conserva.
- Las victorias de Alameda desbloquean a los mismos invitados en ambos juegos. El orden coincide con el de tejo. Se toma el mayor avance entre juegos para evitar contar dos veces a una persona. San Antonio enfrenta a una selección de rivales de los barrios anteriores. Cuando el jugador está en esa lista se usa un suplente.
- El progreso se escribe en `siloe.sapo.liga.v1` cuando se detienen las piezas de cada lanzamiento. Al reanudar se reconstruye la ronda con las mismas coordenadas y se verifica el marcador. Los puntos de las rondas completas se conservan por separado. La sexta argolla del rival cierra la ronda. Los resultados del sapo no conceden XP de tejo ni modifican el historial, las copas o las rondas de ese torneo.

### Dificultad medida

La precisión del rival aumenta en cada duelo. El pulso del jugador acelera cada tres duelos. El tamaño de la argolla, los puntos y las colisiones son iguales para ambos jugadores. La guía sigue siendo opcional. En la primera prueba el cambio de mesa hacía que el rival bajara de 60,3 a 45,8 puntos por tanda al llegar a Alameda. Se ajustó la dispersión por rival y mueble antes de lanzar.

| Barrio y mueble | Duelo 1 | Duelo 2 | Duelo 3 | Duelo 4 | Final |
| --- | ---: | ---: | ---: | ---: | ---: |
| Siloé · clásico | 42,1 | 43,7 | 47,7 | 50,9 | 56,6 |
| Alameda · tres en línea | 60,0 | 61,7 | 67,7 | 86,4 | 92,6 |
| San Antonio · doble | 103,0 | 109,9 | 121,3 | 121,8 | 132,8 |

Medias de puntos de la CPU en 180 tandas de seis por duelo, semilla 957, con un objetivo de 70 puntos y alternando los once personajes. Es una prueba controlada de puntería, con 16.200 lanzamientos simulados. Faltan partidas humanas para medir la tasa de victorias y ajustar el salto entre barrios.

[PruebasLigaSapo](../prototipo/SiloeUnity/Assets/Editor/PruebasLigaSapo.cs) se ejecuta antes de compilar y verifica los 15 duelos, suplentes, guardado y recuperación, reintentos, desbloqueos y dificultad. En Android se verificaron el mapa, la vista de San Antonio bloqueado y la entrada al primer duelo de Siloé contra El Flaco a 29,9 FPS en espera del tiro. La progresión completa se comprobó por simulación en Unity.

## Sapo · tres muebles y dos huecos de pared · 17 de diciembre de 2026

[Las tres mesas del selector](../prototipo/SiloeUnity/capturas/sapo/Proporcion.jpg) · [Doble desde la raya](../prototipo/SiloeUnity/capturas/sapo/Doble.jpg). Capturas del 2201117TL tras instalar el APK. En Doble, Unity registró 29,9 FPS en espera del lanzamiento. Falta contrastar la dificultad con partidas manuales.

**Proporciones.** En la [ficha del SENA, página 23](https://contratacion.sena.edu.co/_file/solicitudes/4254_1.pdf#page=23), la mesa mide 50 cm de ancho, la figura 10 cm y la abertura 6 cm. Las proporciones del 20 % y del 12 % son una referencia para un modelo con fichas. Conservamos las argollas de la versión de barrio. En la malla de Siloé la figura pasó del 42,4 % del ancho del tablero al 21,2 %. La boca ocupa cerca del 15 % para facilitar el aprendizaje. En Alameda el centro ocupa el 19,5 % y las laterales el 17 %, con bocas del 13,7 % y del 12 % respectivamente.

**Distribución.** Siloé tiene un sapo. Doble tiene un sapo abajo y una cabeza de cobre en el espaldar, alineados en vertical. En Alameda las tres figuras están a la misma profundidad. El 65 % de fuerza alcanza las bocas del paño, el 92 % la superior. El dorado vale 50 puntos y cada boca de cobre vale 80. Los dos huecos del espaldar dan 40 puntos cada uno al 94 % de fuerza. Estas puntuaciones son decisiones del juego. Se conserva la raya a 3,50 m, las seis piezas y el alcance del gesto hasta la última fila del paño.

**Dificultad.** La abertura útil descuenta el radio y el espesor de la argolla. El límite de corrección previa al tiro pasa del 44 % al 30 % en las bocas. Se mantiene el 44 % para los huecos. La guía se puede apagar. El vuelo y los rebotes usan la misma física para ambos jugadores.

| Boca buscada | Antes con guía | Ahora con guía | Ahora sin guía |
| --- | ---: | ---: | ---: |
| Siloé | 421 | 225 | 102 |
| Alameda central | 324 | 178 | 81 |
| Alameda derecha | 246 | 118 | 55 |
| Doble superior | Sin versión anterior | 95 | 34 |

Cada columna cuenta aciertos en 500 gestos simulados por blanco, semilla 337. Se aplican los mismos errores de dirección (±12 unidades), fuerza (±4 puntos porcentuales) y pulso (±24) alrededor de la referencia de cada versión. La lateral antes se buscaba al 72 %. Las cifras sirven para comparar cambios del control, sin predecir el rendimiento de una persona.

**Verificación.** Unity contrastó los aros del paño y la pared con los vértices exportados, verificó los tiros directos, los fallos junto al aro y la carambola de 30 + 30. Las pruebas de 400 tandas en Siloé y 240 en Alameda dieron resultados reproducibles a 20 y 60 FPS. Las muestras de CPU promediaron 14,20 puntos por tiro en Siloé y 14,26 en Alameda.

## Primera versión de Alameda · tres bocas escalonadas · 17 de diciembre de 2026

[Selector y vista de lanzamiento en el 2201117TL](../prototipo/SiloeUnity/capturas/sapo/Alameda.jpg). Se comprobó la entrada desde Mi Patio, el cambio a la música de Galería y el encuadre desde la raya. El registro de Unity indicó 29,8 a 29,9 FPS a la espera del primer lanzamiento.

En **Mi Patio → Sapo** el jugador cambia de mueble antes del duelo libre. La elección de mesa es independiente de la ruta del torneo. La primera mesa sigue siendo Siloé. Alameda usa el mismo carril, el rival elegido y las seis argollas. Cambian la superficie, las posiciones de las entradas, las figuras y la música. La tanda se recoge en cada cambio de jugador.

| Objetivo de Alameda | Puntos por entrada | Referencia de tiro |
| --- | ---: | --- |
| 5 perforaciones cercanas | 10 | Delante de las figuras |
| 4 perforaciones intermedias | 20 | A cada lado del sapo central |
| 2 perforaciones del fondo | 30 | Detrás de las figuras |
| Sapo dorado | 50 | Al medio con 65 % de fuerza |
| Sapos de cobre | 80 cada uno | Hacia un lateral con 72 % de fuerza |

Las dos figuras pequeñas están retrasadas y dejan menos espacio para la argolla. La ayuda calcula el alcance de cada boca con la trayectoria de descenso. Solo corrige la mira antes de soltar. La marca blanca corresponde al centro y la verde a los costados. Se conserva el puntaje de los rebotes y de las argollas que entran tras un empujón.

**Comprobaciones.** El editor contrasta las posiciones de los 11 aros con la geometría exportada y comprueba tiros directos a los 14 blancos con el control real. En 240 tandas de seis tiros simuladas a 20 y 60 FPS coincidieron puntos y choques. Con la dispersión original la CPU obtuvo 11,79 puntos por tiro en Alameda. Se redujo el margen de error al apuntar en esa mesa y obtuvo 16,25 con la misma semilla, con 79 bocas centrales, 108 laterales y 63 choques. El conjunto de pruebas de Siloé mantuvo su media de 17,34. Las dos muestras corresponden a simulaciones distintas.

**Criterio de dificultad.** Los tres primeros duelos manuales registrados en Siloé terminaron 30 a 160, 20 a 60 y 250 a 140. En el último el jugador anotó cinco bocas. Se conserva el comportamiento de Siloé hasta disponer de una muestra más amplia.

## Sapo en Mi Patio · tandas de seis · 17 de diciembre de 2026

[Mesa, puntería y caída en Android](../prototipo/SiloeUnity/capturas/sapo/Seis.jpg) · [Vídeo del cambio de turno](../prototipo/SiloeUnity/capturas/sapo/Tanda.mp4) · [Carambola en el editor a un tercio de velocidad](../prototipo/SiloeUnity/capturas/sapo/Carambola-Unity.mp4)

**Mueble.** Se tomó como referencia la [rana de piso tapizada de Tejos La Moñona](https://www.tejoslamonona.com.co/producto/rana-de-piso-tapizada-y-bocelada/), que combina pino, paño, dos ranas y un sapo. La [rana bogotana de Billares Excalibur](https://billaresexcalibur.com/collections/juegos-de-sapo-juegos-de-sapo-pequenos/products/juego-de-rana-bogotana-en-pino-de-lujo) ofrece varios colores y seis argollas. En Siloé se conserva la figura central grande para distinguir la boca desde la raya. La tapa verde separa el dorado del bronce y las argollas del fondo. Los cajones de pino indican los puntos. Una mesa de tres figuras queda como opción para otro barrio.

**Duelo.** Una ronda por defecto o cinco a elección. Cada participante dispone de seis lanzamientos consecutivos por ronda. Se recogen las argollas al pasar al rival. El botón de velocidad permite ver sus seis tiros al doble de velocidad. Los aros verdes del marcador indican entradas, el amarillo señala la argolla actual y el subtotal corresponde al turno activo.

**Física y cámara.** `TandaSapo` comparte el reloj de simulación entre las seis piezas. Los cantos intercambian impulso cuando se acercan y coinciden en altura. Las piezas sobre el paño se pueden desplazar y anotar más tarde. Se contabiliza la diferencia del total de la tanda una vez al detenerse todas. Al alejarse la cámara vuelven a verse los vecinos, que siguen el vuelo, festejan, lamentan los fallos y se sorprenden con las carambolas.

**Ayuda.** Con la guía activada, la cámara se acerca un poco al apuntar. Se amortigua el pulso cerca del centro y se facilita el ajuste fino alrededor de los blancos. Desactivar la guía recupera la respuesta directa. Después de soltar se aplican las mismas físicas a ambos lados. El ajuste de la guía del tejo es independiente.

**Pruebas.** En 400 tandas con semilla fija hubo 607 choques y 67 tiros que anotaron con argollas anteriores, incluidos 12 en los que también entró la recién lanzada. A 20 y 60 FPS coincidieron posiciones, choques y puntos. Con 600 gestos simulados cerca de los blancos hubo 235 aciertos sin guía y 450 con guía. Estas cifras sirven para controlar la sensibilidad y no representan la precisión de jugadores reales.

**Android.** En el 2201117TL se comprobaron dos duelos completos y una tercera tanda manual. Los marcadores de los dos primeros fueron 30 a 160 y 20 a 60. En la tercera tanda el jugador acertó cinco bocas y sumó 250. La muestra es pequeña para decidir cambios de dificultad. Unity registró 29,9 FPS durante el juego. Los choques entre piezas se comprobaron en Unity. Para reproducir el vídeo del editor se puede ejecutar `VistasSiloe.RevisarPatioD` con `-verCarambola`. La cámara queda fija sobre el mueble, sin interfaz. La segunda ficha empuja a la primera y ambas caen en la fila de 30. Se guardan imágenes a 90 Hz en `Logs/Patios/Choque*.png` para reproducir a 30 FPS.

## Sapo en Mi Patio · primera versión de una argolla · 17 de diciembre de 2026

[Vídeo de Android](../prototipo/SiloeUnity/capturas/sapo/Partida.mp4) · [Tres momentos del duelo](../prototipo/SiloeUnity/capturas/sapo/Sapo.jpg) · [Cómo lanzar](../prototipo/SiloeUnity/README.md#sapo--duelo-de-argollas)

El sapo pasa de vista previa a segundo duelo libre. Se conserva la mesa de D, con 13 perforaciones y un sapo de bronce. La primera prueba usa cinco rondas y una argolla por jugador en cada ronda. Las filas dan 10, 20 o 30 puntos y la boca vale 50. El empate queda registrado en pantalla y se puede pedir revancha. El duelo deja intactos los premios y el progreso de la liga.

La primera cámara hacía sentir que se lanzaba al pie del mueble. La revisión sitúa una raya a 3,50 m del frente de la mesa, con la salida detrás de ella. La perspectiva muestra el recorrido desde el carril y se eleva durante el vuelo para ver los rebotes. Al regresar al patio se recuperan el signo de ampliación y la matera.

El [reglamento nacional comunal de 2021, artículo 3](https://comunal.mininterior.gov.co/documentos/Bot%C3%B3n%20Juegos%20Comunales/REGLAMENTOS/10%20RANA.pdf) y el [reglamento de rana del IDRD](https://www.idrd.gov.co/sites/default/files/documentos/deportes/jugada/tradicionales/reglamento_rana_0.pdf) describen la raya de 3,50 m y seis argollas sucesivas por turno. El [reglamento comunal de 2024, numerales 14 y 15](https://imdri.gov.co/web/images/2024/PRENSA-2024/REGLAMENTOSJUEGOSCOMUNALES-2024/Reglamento_RANA_-_ok.pdf) excluye contactos externos y entradas directas por los cajones frontales. La puntuación depende de la mesa y del formato. Por ejemplo, la [Universidad de Antioquia, artículos 26 a 29](https://www.udea.edu.co/wps/wcm/connect/udea/76696d8a-2e40-4227-a414-637e8a0d2459/Reglamento%2BSAPO%2B2020.pdf?CVID=n0cxI1n&MOD=AJPERES) contempla varios sapos y bonificaciones. Queda como propuesta ensayar tandas de seis por jugador y comparar la duración con el duelo corto.

La argolla gira en 3D. La física usa una envolvente de radio fijo, superficies simplificadas para el bronce y un paso de 1/360 s. La boca evalúa el cruce del plano frontal y los aros comprueban la holgura de la ficha. La entrada consume la argolla y el marcador se actualiza una vez al terminar el tiro. La CPU elige un blanco y suma error al apuntar. Cuando necesita remontar en las últimas dos rondas arriesga más tiros a la boca. Ambos jugadores usan la misma simulación.

`PruebasSapo` verifica la distancia, el encuadre en cinco proporciones, las 13 posiciones contra la malla exportada, las entradas directas, los fallos y las superficies de contacto en 1.935 tiros. En 1.800 lanzamientos de CPU con semilla fija, 979 tuvieron rebotes y 127 terminaron en puntos después del rebote. Promedio de 16,56 puntos por tiro. A 20 y 60 FPS coincidieron el resultado, la posición final y la cantidad de rebotes.

En el 2201117TL, el primer duelo mostró las cinco rondas, una entrada de 30 tras cuatro rebotes, entradas de 50 para ambos lados y el inicio de una revancha. Dos gestos automáticos coincidieron con la prueba manual de esa primera versión. Con la nueva raya, la partida y la grabación de arriba se hicieron sin lanzamientos automáticos del lado del jugador. Unity registró 29,9 FPS a 720 × 1538. En el primer duelo desde la raya, el jugador quedó sin anotar en sus cinco intentos. Conviene comparar más partidas y probar indicaciones de fuerza tras cada fallo antes de modificar la CPU.

## Mi Patio D · 17 de diciembre de 2026

[Recorrido de cámara en Android](../prototipo/SiloeUnity/capturas/patio-d/Recorrido.mp4) · [Tres vistas del 2201117TL](../prototipo/SiloeUnity/capturas/patio-d/Patio-D.jpg) · [Modelo aprobado](../arte/blender/mi-patio/D-Mi-Patio.blend)

Mi Patio usa la primera etapa de D. La caja, el carril y la mesa de sapo admiten toques desde el diorama giratorio. Al soltar sin arrastrar, la cámara se acerca durante 0,76 s. La vuelta dura 0,55 s y conserva el giro inicial. En el tejo se puede escoger rival y entrar en el duelo libre de Siloé. El sapo permite inspeccionar la mesa. El signo más señala la reserva para una ampliación futura. El taller sigue aplicando los colores y premios del perfil.

La geometría estática tiene 58.609 triángulos en una malla. Los vecinos usan las animaciones de la grada y se apartan de la vista de detalle. La prueba de Unity cubre cinco proporciones de pantalla y tres ángulos por proporción. En el 2201117TL se comprobaron los toques sobre los objetos, los accesos inferiores, el giro del sapo, el taller y la entrada y salida de un duelo libre. El registro indica 20 fps en la vista general y 29,8 a 29,9 fps al quedar listo para lanzar. Los registros de cuatro segundos durante las transiciones mezclan ambos límites de fotogramas.

## Pulso, festejos y revanchas · 17 de diciembre de 2026

[Capturas de tres rondas en Android](../prototipo/SiloeUnity/capturas/pulso/Pulso.jpg) · [Festejos en el editor de Unity](../prototipo/SiloeUnity/capturas/pulso/Festejos-Unity.mp4) · [Reacciones sin diálogo](../prototipo/SiloeUnity/capturas/pulso/Once.mp3)

### Aprender a soltar

En las primeras dos rondas del primer duelo de Siloé con 0 XP se conserva el 68 % marcado y se puede ver la parábola completa. Después se mantiene un solo gesto de arrastre. La barra de arriba indica la fuerza. El punto de abajo recorre la banda y al soltar aplica el desvío lateral de la última posición mostrada. El centro verde se estrecha con el avance por la copa. La guía indica la dirección inicial del dedo y el resultado de un tiro sin puntos muestra el error dominante. Volver por debajo del 12 % permite cancelar. En Mi Patio se practica con el ritmo del tercer duelo de Siloé.

La referencia para coordinar el arrastre y la aguja fue [Golf Clash](https://playdemic.helpshift.com/hc/en/6-golf-clash/faq/1287-golf-tip-adding-power/?p=android). La línea parcial toma como referencia el ajuste de arco corto de [EA SPORTS PGA TOUR](https://www.ea.com/able/resources/ea-sports-pga-tour/ea-sports-pga-tour/ps5/gameplay). La trayectoria, la tolerancia de 4,3 cm en el contacto y la puntuación se mantienen compartidas. El Mono evita ir al choque si va perdiendo en el último tiro y necesita más que la mano.

### Pruebas repetibles

[BalanceSiloe.Medir](../prototipo/SiloeUnity/Assets/Editor/BalanceSiloe.cs) compara el mismo arrastre vertical al 68 % en cinco rondas. Cada ronda muestrea 60 instantes de los primeros dos segundos a intervalos de 1/30 s. Se evalúa la entrada al bocín, incluidas las moñonas, antes de que lance el rival. Con el sistema anterior entraban 300 de 300. Las cuatro pruebas se ejecutan fuera del aprendizaje. Los tantos directos incluyen también mechas y excluyen la mano.

| Etapa | Entradas al bocín | Tantos directos por tiro | Primer instante en verde con fuerza y dirección ideales |
|---|---:|---:|---:|
| Siloé 1 | 104/300 | 4,79 | 20/20 |
| Siloé 5 | 69/300 | 3,58 | 20/20 |
| Alameda 1 | 75/300 | 4,28 | 20/20 |
| Alameda 5 | 56/300 | 2,63 | 20/20 |

La última columna corresponde a cinco rondas a 20, 30, 60 y 120 fps. Para separar la dificultad del pulso y la CPU hay 24.000 duelos de control y otros 8.000 con la misma puntería media y un error de sincronización de 100 ms de desviación estándar. Con ese error, las victorias simuladas por etapa fueron 94,8 %, 86,6 %, 73,4 %, 57,9 % y 41,1 % en Siloé. En Alameda fueron 81,1 %, 74,4 %, 57,3 %, 43,0 % y 29,4 %. Falta medir la experiencia de jugadores reales.

En el 2201117TL, tres arrastres automatizados en duelo libre dieron mecha, embocinada y greda corta en ese orden. Los registros durante el tiro marcaron 29,8 a 29,9 fps a 720 × 1538. La prueba terminó al volver al patio antes de adjudicar XP.

### Rivalidades

Cada pareja de personaje y contrincante tiene su propio historial por barrio. Al terminar un duelo de copa se guardan victorias, derrotas, empates y racha. La ficha de liga muestra la serie. El siguiente encuentro invita al desquite, al desempate o a defender la racha. El modo libre queda fuera. Los perfiles anteriores conservan su progreso y empiezan sin resultados inventados.

Los once ganadores tienen un paso de victoria sobre su animación de Blender y una llamada de percusión. Hay dos versiones de cada festejo, susto y lamento a partir de las tomas humanas del patio. El vídeo de revisión muestra los personajes de Unity sin la interfaz de partida, con sus llamadas y primeras risas montadas para la comparación. Se genera la secuencia con `VistasSiloe.RevisarVictorias`.

## Once personajes jugables · 17 de diciembre de 2026

[Capturas del 2201117TL](../prototipo/SiloeUnity/capturas/alameda/Elenco.jpg) · [Vídeo de las animaciones en el editor de Unity](../prototipo/SiloeUnity/capturas/alameda/Animaciones-Editor.mp4) · [Escena de Blender](../arte/blender/cancha-siloe/Grada-Alameda.blend)

Cada victoria de la Copa Alameda habilita al rival de esa etapa en todo el perfil. El orden es Nina, El Coste, El Tureño, Javier el Paisa y Lucho. El juego toma el mayor número de victorias de las rutas de Alameda o los cinco si ya hay una copa. Las partidas libres, derrotas y empates conservan lo conseguido. Los perfiles anteriores mantienen sus seis rutas por barrio y reciben cinco espacios nuevos. La vitrina registra los campeones de los once personajes por barrio.

Los personajes desbloqueados se pueden elegir en Cali y Mi Patio. También entran en la rotación de rivales libres. Si uno juega en su propia etapa de Alameda, el rival será El Flaco, El Mono, Don Gilberto, Doña Marleny o Don Efra, respectivamente. La física es la misma para todos.

En cada duelo se eligen cuatro espectadores según el nivel del perfil y la etapa. En Alameda tres puestos son para invitados de la plaza. En Siloé y el patio el elenco inicial cede uno o dos puestos a partir del segundo nivel o del segundo duelo. Ver a un personaje en la grada no lo desbloquea. El reparto excluye a los dos contrincantes y se mantiene durante la partida. Cada invitado tiene seis secuencias de Blender a 24 FPS, párpados animados y un ritmo propio. La grada reutiliza el banco de reacciones sin diálogo.

Se probaron 110 parejas, los dos barrios, cinco etapas y 20 niveles. Unity comprobó la migración de los marcadores, el desbloqueo individual, las copas y la recarga. El 2201117TL conservó el nivel 13 y mostró 11 de 11 personajes disponibles. Se eligió a Javier contra Nina. El Tureño, Lucho, El Coste y Doña Marleny ocuparon la grada. Unity registró 29,9 FPS en espera del lanzamiento a 720 × 1538. Se salió sin lanzar y se restauró a La Caleña.

## Copa Alameda · 17 de diciembre de 2026

La primera copa de Siloé abre Alameda para todo el perfil, incluidas las copas anteriores a esta actualización. En Cali, el primer toque sobre la plaza selecciona el barrio. El segundo abre la ruta. El botón amarillo inicia el duelo o lo reanuda. Cada personaje tiene su propio marcador en cada barrio. Se comparten el nivel y los acabados. Las copas y la lista de campeones se llevan por separado.

[Ruta, presentación y primer tiro en Android](../prototipo/SiloeUnity/capturas/alameda/Alameda.jpg) · [Comparación entre el patio libre y la plaza](../prototipo/SiloeUnity/capturas/alameda/Comparacion.jpg) · [Fichas de los invitados](../arte/krita/grada/Alameda.md)

| Duelo | Rival | Procedencia | Forma de jugar | Victoria del jugador simulado |
|---|---|---|---|---:|
| 1 | Nina | Alameda | Alterna mecha y bocín | 80,9 % |
| 2 | El Coste | Costa Caribe | Prefiere las mechas superiores libres | 77,5 % |
| 3 | El Tureño | Buenaventura | Asegura la mano cuando el contrario falla | 60,1 % |
| 4 | Javier el Paisa | Medellín | Busca moñona en las dos últimas rondas | 47,6 % |
| 5 | Lucho | Alameda | Busca el centro cuando va perdiendo | 32,0 % |

Los cinco invitados tienen retratos, fichas de cuerpo entero, preparación de muñeca y percusión propia. La [música de la galería](../arte/audio/siloe/musica/E-Son-de-galeria.mp3) tiene 16 compases a 108 BPM. La rocola guarda una preferencia independiente para la plaza.

La primera copa de Alameda desbloquea las canastas con piña para Mi Patio. En **Frutas** se cambia entre girasoles y canastas. **Lados** controla la posición. Los faroles se pueden combinar con ambos. El bit 5 de `siloe.patio.v1` registra la elección de frutas. Ganar una copa conserva los demás premios y el marcador del otro barrio.

### Pruebas de Alameda

Unity simuló 12.000 duelos por barrio. La tabla usa la precisión intermedia del [ensayo](../prototipo/SiloeUnity/Assets/Editor/BalanceSiloe.cs), con 800 duelos por rival. Es una referencia para ajustar dificultad. Queda observar cómo funciona con personas. También se probaron la migración de un perfil anterior, los seis recorridos de Alameda, los reintentos, los premios y las 64 combinaciones del taller.

El APK se instaló en el 2201117TL. La Caleña conservó el nivel 5 y el acceso por la copa de Siloé. Se abrió la ruta y el primer duelo con Nina. Unity registró 20 FPS en la ruta y 29,8 FPS en espera del tiro a 720 × 1476. Se dejó libre el primer lanzamiento. La entrega de la copa de Alameda se verificó en simulación.

## Mi Patio · 17 de diciembre de 2026

La primera copa de Siloé de cualquier personaje entrega el tejo Oro y una guirnalda de nueve faroles de papel. Las copas anteriores cuentan. La vitrina permite abrir el taller con el premio puesto para probarlo. El jugador decide si lo guarda.

Desde **Cali → Mi Patio → Decorar mi patio** se puede cambiar el toldo entre coral, turquesa, guayaba y mango. Las materas de girasoles pueden ir a la izquierda, a la derecha o a ambos lados. También se pueden quitar. Son posiciones fijas para dejar libre el carril. **Ver desde la raya** utiliza la cámara de lanzamiento sin empezar un duelo.

El [taller](../prototipo/SiloeUnity/Assets/MiPatio.cs) separa la prueba del diseño guardado. [Decoracion.cs](../prototipo/SiloeUnity/Assets/Decoracion.cs) usa una preferencia local, `siloe.patio.v1`, con dos bits para el toldo, dos para las materas y uno para los faroles. Al leer y guardar se valida el premio contra las copas. La casa en Cali y las partidas libres comparten el diseño para todos los personajes. El torneo conserva su escenario, su física y su progreso.

En Unity se simularon las cinco victorias y la recarga del perfil. Se verificaron 32 combinaciones, la protección del premio, los valores inválidos y el espacio libre de las mallas. Las dos piezas de [Premios.blend](../arte/blender/cali/Premios.blend) suman 872 triángulos por matera y 3.348 por guirnalda. Reexportar el archivo guardado produjo los mismos datos. Las imágenes de `VistasSiloe.RevisarPatio` son pruebas de editor con una copa simulada.

### Prueba en Android

[Taller, ciudad tras reiniciar y duelo libre en el 2201117TL](../prototipo/SiloeUnity/capturas/mi-patio/Mi-Patio.jpg)

Con la recompensa disponible en el perfil, se guardó el toldo turquesa con dos materas y los faroles. La casa y el duelo libre conservaron las tres decisiones después de cerrar y abrir la aplicación. Se salió por pausa sin lanzar y se restauró el patio original. A 720 × 1538, Unity registró 20 FPS en el taller y 29,9 FPS en espera del primer lanzamiento. La prueba del bloqueo y del momento de entrega se hizo con un perfil simulado.

## Ciudad de Cali · entrada actual

El inicio es la [ciudad modelada en Blender](../arte/blender/cali/README.md), basada en la [propuesta A](diseno/cali-por-zonas/Cali.jpg). Tocar la cancha de Siloé o **Ver ruta** abre el torneo. El botón amarillo inicia o reanuda el duelo directamente. El retrato superior cambia el personaje activo y consulta su propia ruta. El marcador y los premios siguen en la clave local original. **Mi patio** conserva el diorama con la partida rápida. Al salir desde la pausa del torneo se vuelve a Cali. Al salir de una partida libre se vuelve al patio.

La plaza de Alameda indica la condición de acceso hasta conseguir la primera copa. San Antonio sigue como adelanto. La malla actual de la ciudad, con las franjas del toldo que se pueden cambiar de color, tiene 41.293 vértices y 22.608 triángulos. Las piezas del patio se comparten con la cancha.

### Verificación en el 2201117TL antes del taller

[Recorrido grabado sin audio](../prototipo/SiloeUnity/capturas/ciudad/Cali-Siloe.mp4) · [Capturas reales](../prototipo/SiloeUnity/capturas/ciudad/Cali-Android.jpg)

El perfil de El Flaco conservó 70 XP, una victoria y la tercera ronda del duelo con Don Gilberto, 6 a 6. Se abrieron los dos adelantos, el patio, la ruta, el selector y la rocola. Se reanudó la ronda y se salió por pausa sin lanzar. Unity marcó 20 FPS en la ciudad y 29,9 FPS en espera de tiro a 720 × 1476. Son muestras de navegación en un solo dispositivo.

El exportador agrupa 41.233 vértices y 22.568 triángulos en una malla para el escenario de ciudad. Los rótulos se pintan aparte. [PruebasVerbena](../prototipo/SiloeUnity/Assets/Editor/PruebasVerbena.cs) comprueba los recursos, índices, efectos y cuatro zonas táctiles en cuatro alturas. El encuadre sin interfaz se puede revisar con `VistasSiloe.RevisarCali`. Reexportar desde el archivo guardado produjo los mismos bytes que la compilación instalada.

## Primera etapa · 17 de diciembre de 2026

En la primera versión se accedía al torneo desde el patio. Cada personaje tiene su propia ruta. El juego recuerda tu rival de partida rápida por separado.

Cinco victorias dan la copa. Cada duelo dura cinco rondas. En caso de empate o derrota puedes reintentar el duelo y conservar los anteriores. Cambiar de personaje deja la ruta guardada. Al volver a un torneo sin terminar se recuperan las rondas completas y el primer tejo si ya se había detenido. Se reconstruye su trayectoria con la posición de salida y el blanco originales. La respuesta del rival conserva su semilla. Salir durante un vuelo repite solo ese lanzamiento. Tras la final se puede jugar otra edición.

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

## Segunda etapa · Cancha y equilibrio

[Ver dos rondas en el 2201117TL](../prototipo/SiloeUnity/capturas/verbena-viva/El-Flaco-y-Marleny.mp4) · [Fotogramas de la partida](../prototipo/SiloeUnity/capturas/verbena-viva/Cancha-Android.jpg) · [Prueba de la grada en el editor](../prototipo/SiloeUnity/capturas/verbena-viva/Grada-Editor.jpg)

La grabación dura 17,5 segundos, sin audio ni barra del sistema. En partida rápida El Flaco abrió con una moñona. Doña Marleny hizo dos mechas y dejó el marcador 9 a 6. Unity registró 29,3 y 29,9 FPS en las dos muestras de vuelo a 720 × 1538 durante la grabación. No se midieron sesiones prolongadas ni se evaluó la mezcla por oído en el teléfono. Tras abandonar la prueba, el torneo conservó los 70 XP y la tercera ronda del segundo duelo contra Don Gilberto, empatado 6 a 6.

Los banderines y el mango se mueven con la brisa. En la guirnalda aparecen polillas y una onda de luz al anotar. El papel picado sale de los costados con una moñona o al pasar de ir perdiendo a ir ganando. Las luces y el papel comparten una malla. Al pausar se detiene el reloj de los efectos y de la grada.

Los hinchas se responden durante las esperas y reaccionan al punto por mano cuando se detiene el segundo tejo. El letrero de la última ronda aparece si la diferencia es de nueve puntos o menos.

### Cómo reconocer al rival

| Personaje | Preparación | Percusión |
|---|---|---|
| Don Efra | Pausa larga, levanta el tejo con calma. | Congas |
| La Caleña | Balancea el tejo de lado a lado. | Clave y campana |
| El Flaco | Eleva y suelta de golpe. | Bongó |
| El Mono | Amaga hacia un lado. Solo busca choque cuando aún se puede disputar la mano. | Timbales |
| Don Gilberto | Hace dos ajustes cortos. Descarta la mano si ya se quemó una mecha. | Bloques de madera |
| Doña Marleny | Toma impulso en dos tiempos. | Güiro y conga |

La percusión suena al preparar el primer y el último lanzamiento del rival. Se controla con **Grada**. [Escuchar las seis llamadas en el orden de la tabla](../arte/audio/siloe/musica/D-Rivales.mp3). La [partitura](../arte/audio/siloe/musica/rivales.mjs) se genera con el mismo banco de la rocola. Cada gesto termina en la posición prevista para soltar. Cuando el bocín está libre en el último tiro, perder por tres exige intentar una embocinada para ganar y perder por seis exige buscar la moñona.

### Comparación de las dos versiones

[BalanceSiloe.Medir](../prototipo/SiloeUnity/Assets/Editor/BalanceSiloe.cs) simula 12.000 duelos completos por versión. Se repiten las mismas secuencias de arrastre hacia el centro, con tres niveles de error. Por cada nivel se prueban los dos posibles rivales de cada etapa, 400 veces cada uno. El jugador lanza primero. Se descuentan las mechas quemadas y se resuelven las colisiones, el bocín ocupado, la mano y los empates. Los porcentajes son victorias del jugador simulado. Un empate requiere repetir el duelo.

| Puntería | Versión | Duelo 1 | Duelo 2 | Duelo 3 | Duelo 4 | Final |
|---|---|---:|---:|---:|---:|---:|
| Imprecisa | Inicial | 87,8 % | 67,0 % | 43,1 % | 20,3 % | 3,3 % |
| Imprecisa | Actual | 76,6 % | 59,8 % | 44,9 % | 25,4 % | 15,9 % |
| Media | Inicial | 98,5 % | 89,5 % | 75,8 % | 54,0 % | 19,5 % |
| Media | Actual | 95,4 % | 86,8 % | 77,8 % | 61,3 % | 43,3 % |
| Precisa | Inicial | 99,6 % | 98,8 % | 94,4 % | 86,6 % | 53,4 % |
| Precisa | Actual | 99,3 % | 97,9 % | 94,4 % | 88,9 % | 78,1 % |

El primer duelo ofrece más resistencia y el salto a la final es menor. En el segundo duelo, la diferencia entre enfrentar al Mono o a Don Gilberto bajó de 14,5 a 2,5 puntos porcentuales con puntería media. La prueba automática avisa si los rivales de la misma etapa se separan más de diez puntos o si la victoria media en la final sale del intervalo de prueba del 32 al 55 %. Estos límites son criterios de diseño provisionales. La simulación se centra en tiros al bocín y pondera ambas rutas por igual. Queda medir a jugadores reales, especialmente a quienes apuntan a las mechas.
