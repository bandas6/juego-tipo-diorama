# De Patio en Patio · prueba de Android

La prueba de Unity 6000.3.28f1 reúne siete juegos de **De Patio en Patio**. Se puede jugar tejo, sapo, dominó, billar, parqués, canicas y cucunubá. Incluye tres barrios de Cali, una gira por Salento, Altagracia, Caldas, Medellín, Cucunubá, Bogotá y Cartagena, dieciséis personajes seleccionables, cuatro personajes locales y un patio que se puede ampliar.

**Privacidad** · El aviso de Bandsoft Group está en **Juegos → Privacidad** y **Rocola → Ajustes → Privacidad**. Se puede leer sin conexión. [Pantallas de prueba en Unity](capturas/club/Privacidad-Unity.png) · [Política pública](https://bandsoft.dev/de-patio-en-patio/privacidad) · [Borrador de prueba cerrada](../../docs/beta/PRUEBA-CERRADA.md).

**Bienvenida** · Android presenta la tienda y el sapo mientras carga la ciudad. Cuando aparece el mapa, basta un toque para saltar el último segundo de bienvenida. [Arranque en frío en Android](capturas/club/Arranque-Android.png). El sapo de latón también identifica las guías de los siete juegos. Cámara fija desactiva el salto de la mascota. [Identidad elegida y pruebas](../../docs/beta/identidad-patio/README.md).

**Para probar la finca** · En **Viajar**, toca **Luz** para alternar Auto, Día, Tarde y Noche. Entra a **Cucunubá → Entrar al patio → Jugar cucunubá**. Hala desde la línea amarilla y suelta. La puerta central vale diez. La primera victoria da una ovejita para Mi Patio. También se llega por **Juegos → Cucunubá**. [Capturas reales de Android](capturas/club/Sabana-Android.png) · [Ciclo en Unity para Windows](capturas/club/Ciclo-Unity.png).

**Guías de juego** · Abre **Juegos** y toca el signo de interrogación junto a cualquier mesa. Puedes abrir el juego desde su guía. En canicas y cucunubá, usa **Pausa** o Atrás para detener un duelo en curso. [Auditoría y capturas](../../docs/beta/AUDITORIA-UX.md) · [Plan para evaluar la monetización](../../docs/beta/MONETIZACION.md).

**Prueba cerrada** · [Inventario, ficha y pasos para Google Play](../../docs/beta/LANZAMIENTO.md). El APK y el AAB de ensayo conservan la identidad de pruebas. No subirlos a Play Console.

**Mapa vertical 3D** · En Cali, toca un anfitrión o el nombre de su barrio para elegir la parada. Tu personaje espera en Mi Patio. Arrastra hacia abajo para traer Salento a la vista y el panel se apartará para mostrar el viaje del campero. Puedes detener el dedo, retroceder antes de soltar o tocar la señal de Salento para hacer el recorrido completo. En el pueblo toca a Inés, a Nico o la casa azul. Para volver, toca **Calle** desde el patio y arrastra el mapa hacia arriba. **Viajar** y **Cámara estable** permiten saltar el recorrido. [Mapa en Blender](../../arte/blender/ruta-vertical/README.md) · [Paradas y pruebas en Unity](../../docs/RUTA-VERTICAL.md).

**Premios de la ruta** · Busca el regalo amarillo en el mapa y en **Viajar**. Indica que queda un recuerdo pendiente. La marca verde indica que completaste esa parada. En las ciudades del pasaporte puedes ganar tres sellos, uno por juego. Toca el cartel amarillo para ver el premio o visitar el patio correspondiente. Puedes seguir deslizando sobre él. Activa **Cámara fija** para detener el tráfico y las animaciones del paisaje.

[Ver el mapa animado en Android](capturas/club/MapaVivo-Android.mp4) · [Capturas de la ruta](capturas/club/MapaVivo-Android.png)

![El patio ampliado y los cinco juegos en el reproductor de Unity para Windows](capturas/club/Cinco-Unity.jpg)

Las seis capturas muestran partidas distintas en el reproductor de pruebas de Windows con perfiles temporales. El patio está en nivel 3 y el sapo se juega en Bogotá. Las imágenes y los videos identificados como Android corresponden a las versiones que se probaron entonces en el teléfono. El [registro de la beta](../../docs/BETA-OCHO-HORAS.md) distingue las compilaciones locales de las pruebas en dispositivo.

## Jugar

La aplicación abre **Cali**. Para jugar una copa, elige **Tejo**, **Sapo** o **Dominó** debajo del mapa. Toca un barrio y suelta para seleccionarlo. **Ver rivales** muestra los cinco duelos. El botón amarillo empieza o reanuda el duelo elegido. El retrato superior permite cambiar de personaje y la nota abre la rocola.

- **Juegos** abre el catálogo. Toca tejo, sapo, dominó, billar o parqués para ver sus opciones. La flecha de la mesa te devuelve al catálogo. **Canicas** te lleva al pasaje de Vera en Caldas. **Copas de Cali** vuelve al mapa con el juego elegido.
- **Viajar** permite elegir una parada. También puedes deslizar el dedo hacia abajo sobre el escenario para avanzar una parada, hacia arriba para volver o tocar los letreros con flecha. El recorrido actual es Cali → Salento → Altagracia → Caldas → Medellín → Bogotá → Cartagena. El diorama continuo termina en Medellín.
- **Mi Patio** abre tu diorama con juegos, retos, mejoras y recuerdos. Toca **Cali** para regresar a la ciudad.

Desde esta carpeta, `.\Verificar.ps1 -Prueba Navegacion` compila el reproductor de Windows y comprueba los recorridos en 480 × 720 y 480 × 1025. Las capturas de prueba quedan en `Logs/Club/Ruta*.png`. Al final recorre el primer tiro de tejo y sapo con un perfil nuevo y con uno de tres copas, pulsa Atrás en cada pantalla y cuenta los pasos ([línea de base](../../docs/beta/primeras-cinco/LINEA-BASE.md)).

[Navegación en Android](capturas/club/Navegacion-Android.png) · [Viajes en Android](capturas/club/Destinos-Android.png) · [Pruebas y mediciones](../../docs/ux/PRUEBA.md)

Archivo de la interfaz anterior · [Mapa en Android](capturas/ciudad/Mapa.jpg) · [Ciudad, ruta y cancha](capturas/ciudad/Cali-Android.jpg) · [Recorrido de 20 segundos](capturas/ciudad/Cali-Siloe.mp4) · [Modelo y exportación](../../arte/blender/cali/README.md)

### Duelos en curso

Si dejaste una partida de copa a medias, toca **Continuar** en Cali o en una visita. Si solo tienes una, verás los retratos y **Seguir el duelo**. Cuando hay varias, verás primero las de tu personaje actual. Cada fila muestra el juego, el barrio, el personaje y el avance. Tócala para volver con ese personaje. Puedes salir con la flecha sin cambiar de personaje. Cuando termines la última partida pendiente, el botón desaparece.

![Seguir jugando en el reproductor de Unity para Windows con perfiles temporales](capturas/club/Seguir-Unity.jpg)

Este acceso reúne tejo, sapo y dominó de las copas de Cali en el mismo dispositivo. Los duelos libres, partidas compartidas, viajes y retos mantienen sus propias reglas. El juego guarda cada lanzamiento resuelto y cada jugada de dominó. Si sales durante el vuelo, te tocará repetir ese lanzamiento.

### Rumbo a Medellín

En **Altagracia**, corregimiento de Pereira, toca a Mauro o la terraza y elige **Jugar sapo con Mauro**. Se alternan dos tandas de seis argollas por persona en el mueble de tres bocas.

En **Caldas**, Antioquia, entra al taller de Vera. **Practicar** ofrece un tiro repetible para sacar la roja sin alterar tu récord. **Jugar canicas con Vera** abre el duelo de siete bolas. Pon el dedo en la línea amarilla para ubicar la tiradora, hala hacia abajo y suelta. La barra lateral indica la fuerza. El círculo anticipa el primer contacto y la flecha señala la dirección inicial de la bola golpeada. Si aparece **Falta fuerza**, hala un poco más. Vuelve al inicio del gesto para cancelar. Cada bola que sale por completo vale un punto. Quien saca cuatro gana. Si nadie llega a cuatro en seis tiros por persona, vence quien lleva más puntos o se declara empate. La revancha cambia quién empieza.

Gana a Mauro en sapo para llevarte el molino de café y a Vera en canicas para conseguir la matera esmaltada. Las victorias anteriores también cuentan. En **Mi Patio → Vitrina → Viajes → Patios** puedes ver las miniaturas, girarlas y elegir cuáles quedan en la repisa. Si te falta alguna, toca su botón de juego para visitar al anfitrión.

Al llegar a **Medellín**, toca **Entrar al patio** para escoger tejo, sapo o dominó en el Mirador de Flores. Puedes viajar sin ganar los duelos anteriores. [Escenas y pruebas del tramo norte](../../docs/RUTA-VERTICAL.md).

### Salento · El zaguán de Inés

Arrastra el mapa hacia abajo desde Cali o elige **Viajar → Salento**. Toca la casa azul o **Entrar al patio** y después **Jugar tejo con Inés**. El botón **Calle** vuelve a la fachada. Si tienes Cámara estable activada, el paso por el balcón es inmediato.

El duelo dura cinco rondas. Inés es la rival y Nico anima en la grada. El primer triunfo desbloquea el letrero **El Zaguán** en **Mi Patio → Mi local → Estilo**. Cada duelo terminado guarda el récord y el número de victorias del perfil. Puedes viajar a Medellín aunque pierdas. La visita tiene su propio registro y conserva los nueve sellos de las tres ciudades. Los códigos de reto anteriores admiten nueve nombres y muestran **Mi Patio** si usas el nuevo letrero.

[Capturas del 2201117TL](capturas/club/Salento-Android.png) · [Partida y premio en el reproductor de pruebas de Windows](capturas/club/Salento-Unity.png) · [Archivos de Blender y regeneración](../../arte/blender/mi-patio/Salento.md)

### Pasaporte colombiano

En **Cali → Viajar** toca Medellín, Bogotá o Cartagena y pulsa **Jugar**. Puedes empezar por cualquiera. El selector de arriba arranca con el juego elegido en el mapa. **Tejo** tiene cinco rondas. En **Sapo** tiras seis argollas por turno. Medellín tiene una ronda con el mueble de una boca. Bogotá y Cartagena tienen dos rondas con tres bocas en línea y dos en altura respectivamente. En **Dominó** se juega una mano por parejas con un socio diferente en cada ciudad. Empiezas tú. En una salida gana la pareja del primero en quedarse sin fichas. En un cierre gana la pareja con menos puntos en mano. La marca de dominó es la mayor suma que quedó en manos de los rivales cuando ganaste. Salir durante el duelo lo descarta. La gira deja las copas de Cali como estaban.

Cada primera victoria da un sello por ciudad y juego. Tus nueve recuerdos se guardan junto a las nueve copas de tejo, sapo y dominó. En **Mi Patio → Vitrina → Viajes** toca cualquier puesto para ver la marca o volver al destino. Ganar de nuevo aumenta las victorias. Las miniaturas son cosméticas.

| Destino | Anfitrión habitual | Recuerdo de tejo | Recuerdo de sapo | Recuerdo de dominó |
| --- | --- | --- | --- | --- |
| Medellín | Javier el Paisa | Cabina | Silleta | Orquídea |
| Bogotá | Doña Luz | Santuario | Bicicleta | Chocolate |
| Cartagena | El Coste | Reloj | Velero | Tambor |

Elige a un anfitrión como personaje y otro rival ocupará su lugar. La selección musical se conserva por ciudad.

Antes del duelo toca **Ver premio** o el contador de sellos. Desliza sobre el recuerdo para girarlo, mira el rival y pulsa **Jugar** para entrar. La flecha regresa al escenario. Cuando ganes tu primer sello en esa prueba, toca el recuadro de resultado para ver el premio. Vuelve al resultado para elegir la siguiente ciudad o pedir la revancha.

[Los nueve recuerdos en el reproductor de Unity](capturas/club/Recuerdos3D-Unity.jpg) · [Giro de la cabina, la silleta y premio de dominó](capturas/club/ViajePremio-Unity.jpg) · [Piezas de Blender de tejo y sapo](../../arte/blender/mi-patio/Recuerdos.blend)

[Las mesas, la partida y la vitrina en Unity para Windows](capturas/club/Gira-Domino-Unity.jpg) · [Modelo en Blender](../../arte/blender/mi-patio/GiraDomino.blend) · [Generador de tapetes, insignias y recuerdos](../../arte/blender/mi-patio/gira_domino.py)

[Selección y sello en Unity para Windows](capturas/club/Pasaporte-Unity.jpg) · [Sapo desde la raya](capturas/club/Gira-Unity.jpg) · [Tejo y sello](capturas/club/Tejo-Gira-Unity.jpg) · [Vitrina de recuerdos](capturas/club/Recuerdos-Unity.jpg)

### Retos y visitas sin conexión

En **Mi Patio → Retos** elige un juego y toca **Jugar y crear un reto**. Termina la partida y toca **Ver mi código**. Cada juego conserva su último código, incluidos los códigos de dominó de la versión anterior. **Repetir** vuelve a lanzar la misma prueba. Las partidas de reto no dan monedas, experiencia, copas ni sellos.

| Juego | Lo que se repite | Marca que se compara |
| --- | --- | --- |
| Tejo | Cinco lanzamientos en una de las tres canchas de Cali, con el mismo vaivén de la mira | Suma de mechas, embocinadas y moñonas. Al tirar en solitario no se disputa la mano |
| Sapo | Una tanda de seis argollas, con el mismo mueble, vaivén y colisiones | Puntos de la tanda completa |
| Dominó | Un reparto contra la CPU, con las mismas fichas y el mismo pozo | Puntos que le quedaron al rival menos los tuyos, más uno si ganas o menos uno si pierdes |
| Billar | Cinco tiros con la blanca desde la misma formación de salida | Carambolas de tres bandas |
| Parqués | Una partida contra la CPU con la misma secuencia de dados | Casillas recorridas por tus dos fichas menos las del rival al terminar. En casa o en salida cuentan cero |

Para aceptar una invitación, entra en **Visitar con código**, escribe las 16 cifras o toca **Pegar**. Puedes girar el patio antes de aceptar. El juego, la marca y las condiciones se leen del código. Las decisiones durante la partida pueden cambiar el desenlace. Los dos teléfonos pueden jugar en momentos distintos.

El código incluye el juego, la semilla, la marca, el nombre predefinido del local, el nivel del patio, la hora ambiental y la decoración. Excluye identificadores, contactos, saldos, copas y archivos de guardado. La vitrina y los visitantes quedan fuera de la visita. El control de errores detecta fallos de transcripción. La marca es amistosa y no sirve para clasificaciones competitivas. El juego solo toca el portapapeles al pulsar copiar o pegar. No manda mensajes ni sincroniza resultados.

[Retos de puntería en Unity](capturas/club/Retos-Tiro-Unity.jpg) · [Retos de mesa en Unity](capturas/club/Retos-Mesas-Unity.jpg)

### Dominó para dos en un teléfono

En **Mi Patio → Dominó → 2 local**, pasa el teléfono en cada turno. La siguiente mano se oculta hasta pulsar **¡Estoy listo!**. Cada victoria suma tres puntos en la sala y un empate suma uno para cada persona. Las revanchas alternan la salida. La tabla se borra al cerrar la sala. Tanto las salas como los retos dejan intactos el saldo y las copas.

[Retos y visitas en Unity](capturas/club/Retos-Unity.jpg) · [Dos jugadores en Unity](capturas/club/Sala-Unity.jpg)

La prueba de escritorio usa dos conexiones TCP al propio equipo durante doce manos. Solo el editor incluye ese transporte. El APK permite los códigos y compartir un teléfono. Las salas en vivo entre dispositivos y las tablas públicas quedan pendientes.

### Copa de tejo en San Antonio

**Android 2201117TL** · [Viaje de cámara](capturas/mirador/Viaje-Android.mp4) · [Selector y ruta](capturas/mirador/Ruta-Android.jpg) · [La Caleña contra Meli](capturas/mirador/Duelo-Android.jpg) · [Premio en el taller](capturas/mirador/Premio-Android.jpg)

En **Cali → Tejo → San Antonio**, toca **Ver rivales** para revisar los cinco duelos. Gana la copa de tejo de Alameda para entrar. Se reconocen las copas que ya tenías. El mapa recuerda el último barrio jugado en cada minijuego. Al viajar puedes tocar otra vez para saltar el acercamiento o pulsar Atrás para invertirlo.

Meli prefiere las mechas bajas, Toto alterna el bocín y la moñona, doña Luz busca el lado opuesto, Beto protege su ventaja y Vicky arriesga en el cierre. Cada victoria de torneo habilita al rival en ambos juegos. Si compites con uno de ellos, un suplente de Alameda ocupa su puesto. Las rondas completas y el historial de cada pareja se guardan por barrio.

Completa los cinco duelos para guardar la guirnalda **Cinco estrellas**. Pruébala en **Mi Patio → Decorar → Luces → Estrellas**. Sustituye a los faroles y se puede combinar con las canastas o los girasoles. Durante una prueba sin desbloquear el premio, guardar conserva la iluminación anterior.

[Cinco rivales](capturas/mirador/Elenco-Unity.jpg) · [Tarima en movimiento](capturas/mirador/Tarima-Unity.mp4) · [Premio en el patio y la cancha](capturas/mirador/Estrellas-Unity.jpg) · [Modelos y fuentes](../../arte/krita/grada/Mirador.md)

Las comparaciones muestran las mallas del editor de Unity sin interfaz. El video combina las entradas animadas con la música y las llamadas de percusión del juego.

### Copa de tejo en Alameda

[Selector de once personajes, presentación y grada en Android](capturas/alameda/Elenco.jpg) · [Movimientos en el editor de Unity](capturas/alameda/Animaciones-Editor.mp4)

Vence a cada rival de Alameda en tejo o en sapo para sumarlo al selector de ambos juegos. Las victorias anteriores cuentan. Al tocar una ficha bloqueada puedes ver a quién debes vencer. Cada personaje tiene sus propias rutas, incluso si ya ganaste la copa con otro. Cuando llegas al duelo que normalmente disputaría tu personaje, entra un suplente de Siloé.

Gana la copa de Siloé con cualquier personaje y toca la plaza de **Alameda** en Cali. Las copas anteriores también cuentan. **Ver rivales** muestra los cinco rivales del barrio seleccionado. Puedes volver a Siloé sin perder las rondas completas de Alameda. La copa de tejo de Alameda abre San Antonio para todo el perfil.

La copa de Alameda permite reemplazar los girasoles por canastas de fruta. En **Mi Patio → Decorar → Frutas** puedes probarlas y elegir su posición en **Mover**.

[Prueba en Android](capturas/alameda/Alameda.jpg) · [Pruebas de dificultad y progreso](../../docs/REY-DE-SILOE.md) · [El Coste, El Tureño y Javier el Paisa](capturas/alameda/Invitados.png)

### Copa de sapo por barrios

[Los tres escenarios desde la raya](capturas/sapo/Barrios-Unity.jpg) · [Vista de impacto en el editor](capturas/sapo/Detalle-Unity.jpg) · [Archivos de Blender](../../arte/blender/mi-patio/README.md#escenarios-de-la-copa-de-sapo)

Los escenarios de la copa aparecen tanto en **Ver rivales** como en el duelo. Siloé tiene un estadero en la loma, Alameda una galería de frutas y San Antonio una terraza nocturna. El duelo libre sigue en tu patio personalizado.

En **Cali → Sapo → Ver rivales** puedes reconocer la mesa y los cinco rivales. Gana los cinco duelos de Siloé para abrir Alameda. Su copa abre San Antonio. Los barrios se abren para todo el perfil. Cada personaje lleva su propio marcador y sus victorias en cada zona.

| Barrio | Mueble | Cómo cambia el tiro |
| --- | --- | --- |
| Siloé | Un sapo | Practica la boca del centro y los dos huecos del espaldar |
| Alameda | Tres en línea | Prueba las bocas de cobre, que son más pequeñas |
| San Antonio | Doble | Alterna entre el sapo de abajo y la boca superior del espaldar |

Cada duelo tiene dos rondas y cada final tiene tres. Cada ronda incluye seis argollas tuyas y seis del rival. Puedes salir por **Pausa → Volver a Cali**. Cada argolla resuelta se guarda por personaje y barrio. **Seguir el duelo** devuelve las piezas a la mesa y retoma el siguiente lanzamiento tuyo o del rival. Si sales con una argolla en el aire, vuelves a lanzar esa pieza. Si pierdes o empatas, puedes repetir el duelo. Los resultados de sapo se guardan aparte de los torneos y la experiencia de tejo. En **Mi Patio** siguen disponibles los tres muebles para practicar.

### Parqués de Mi Patio

En la beta `ECC983D3` se verificaron el selector tradicional y la partida de cuatro colores en el 2201117TL. [Mesa inicial en Android](capturas/club/MascotasParques-Android.png) y [vista horizontal de Unity para Windows](capturas/club/FamiliaParques-Unity.png). Durante el movimiento se registraron 120 cuadros en 4,01 s, con 34 ms en el percentil 95. La compilación prueba 3.000 partidas rápidas y 300 tradicionales. El ensayo de interfaz recorre el juego contra la CPU y el relevo local en ambas orientaciones.

En **Mi Patio → Parqués** elige **Rápida** para un duelo de dos fichas o **Tradicional** para una partida de cuatro fichas por color. En la segunda, elige dos, tres o cuatro participantes. El botón inferior izquierdo alterna entre jugar contra la CPU y pasar el celular. El selector de personaje cambia al segundo participante. Los demás puestos se completan con personajes disponibles. La práctica y los retos usan siempre la modalidad rápida.

#### Mis fichas

La beta `512A73E7` se verificó en el 2201117TL. [Capturas de las tres vistas previas en Android](capturas/club/ColeccionesParques-Android.png). El perfil del teléfono ya tenía copas de Siloé y Alameda. Las dos colecciones quedaron disponibles al actualizar, con las fichas de la casa todavía en uso.

En **Mi Patio → Parqués → Mis fichas**, toca una colección para ver sus cuatro diseños. Puedes mirar las bloqueadas. Gana una copa de **tejo, sapo o dominó por parejas** en el barrio indicado para conseguir las cuatro juntas. Cuentan también las copas guardadas antes de la actualización.

| Colección | Se consigue en | Primer dúo | Segundo dúo |
| --- | --- | --- | --- |
| De la casa | Desde el inicio | Tucán y rana | Jaguar y oso de anteojos |
| Fauna colombiana | Siloé | Guacamaya y chigüiro | Tortuga y tití |
| Cultura de barrio | Alameda | Radio y trompo | Cometa y balón |
| Gastronomía | San Antonio | Arepa y tinto | Empanada y aguacate |

En **Rápida**, toca el dúo que quieres llevar al tablero. En **Tradicional** se usan las cuatro fichas. Pulsa **Usar estas fichas** para guardar la selección en el dispositivo. La flecha de regreso descarta la vista previa. La misma colección viste a todos los equipos. El borde indica el color de cada jugador y el número identifica la ficha cuando varias comparten casilla.

[Las tres colecciones](capturas/club/ColeccionesParques-Unity.png) y [partidas rápida y tradicional](capturas/club/FichasEnJuego-Unity.png) en el reproductor de Unity para Windows con perfiles de prueba.

Los tiempos corresponden al puesto en la mesa y se conservan al cambiar el diseño. En rápida, cada dúo usa los tiempos de los dos primeros puestos.

| Ficha | Tiempo por casilla | Seis pasos | Movimiento |
| --- | --- | --- | --- |
| Tucán | 180 ms | 1,08 s | Arco medio |
| Rana | 190 ms | 1,14 s | Salto alto |
| Jaguar | 170 ms | 1,02 s | Salto corto |
| Oso de anteojos | 200 ms | 1,20 s | Balanceo lateral |

Son tiempos propios de Mi Patio. El recorrido anterior tardaba 88 ms por casilla. Las cuatro fichas aplican las mismas reglas. El ajuste **Cámara estable** omite los saltos, el balanceo y los parpadeos. [Comparación de seis pasos por mascota](capturas/club/MascotasParques-Unity.mp4) en el reproductor de Unity para Windows, sin sonido y con tiradas de prueba iguales para comparar.

#### Animaciones y celebración de las colecciones

En la beta `E004F557` la primera copa de cada barrio presenta las cuatro fichas durante 3,2 segundos. Las recompensas del duelo y los botones siguen visibles. En **Mi Patio → Parqués → Mis fichas**, elige una colección ganada y toca **Fiesta** para volver a verla. Puedes cerrar la repetición con un toque o con Atrás. Repetir la fiesta conserva las monedas, las copas y la selección.

Cada diseño tiene un gesto en el álbum y durante su recorrido. La guacamaya aletea, el balón rueda y el pocillo de tinto suelta vapor. El movimiento afecta al dibujo dentro del aro. Se conservan el número, la casilla de destino, la velocidad por puesto y la zona de toque. Con **Cámara estable** el premio se presenta quieto.

[Fiesta en el 2201117TL](capturas/club/FiestasParques-Android.png) · [Las tres finales y los doce movimientos en Unity para Windows](capturas/club/FiestasParques-Unity.mp4)

La prueba `Verificar.ps1 -Prueba Parques -VideoFichas` genera los fotogramas `Premio` y `Ritmo` en `Logs/Club`. Son partidas de prueba con perfiles en memoria, sin sonido, a 30 cuadros por segundo. En sapo el perfil comienza en la última ronda de cada final. En parqués se usan pares de seis para comparar los recorridos.

#### Tradicional con reglas de casa

Las cuatro fichas empiezan en casa. Hay tres intentos cuando no quedan fichas en el recorrido. Con pares salen todas las pendientes, juegas los dos dados y vuelves a tirar. Cada color recorre 68 casillas comunes y después ocho casillas privadas y el centro. Las doce estrellas son seguros. Fuera de los seguros, caer en una casilla ocupada por rivales devuelve a casa todas sus fichas de esa casilla. Las fichas propias pueden juntarse. Gana quien lleve sus cuatro fichas al centro con el número exacto. Esta versión no incluye soplo ni penalización por tres pares. Las partidas compartidas son locales y no conceden premios.

La personalización de [Parchisi STAR](https://play.google.com/store/apps/details?id=com.superking.parchisi.star) fue la referencia para dar identidad a las piezas. Para las reglas colombianas se contrastaron [Iokus](https://iokus.co/blogs/news/reglas-del-parques-juego-de-mesa) y las [variantes de 3D Parqués](https://3dparques.com/es/help/help_rules.html). La modalidad de Mi Patio conserva los dos dados y la llegada exacta del juego rápido.

#### Rápida para dos

La beta `0D8CBE14` se instaló en el 2201117TL. En el [duelo contra Doña Marleny en Android](capturas/club/ParquesArrastre-Android.png), la primera ficha avanzó dos pasos al arrastrarla y el segundo dado quedó activo. Una muestra de 120 cuadros de juego a 720 × 1600 duró 4,01 s, con 34 ms en el percentil 95.

Durante la cuarta tirada se comprobó el giro físico de 720 × 1600 a 1600 × 720 y de vuelta a 720 × 1600. El registro de Unity conservó la tirada y el turno en ambos cambios.

El tablero usa la misma malla de Blender en el patio y en la partida. El paño, las fichas numeradas y los dados se dibujan en Unity. [Antes y después de la misma tirada](capturas/club/ParquesComparacion-Unity.png) y [partida horizontal](capturas/club/ParquesHorizontal-Unity.png) son capturas del reproductor de Unity para Windows.

En vertical, los dados y los botones de cada peón quedan bajo el tablero. Si giras el teléfono, pasan a la derecha. El giro espera a que sueltes el dedo. El resultado y la pausa conservan el formato vertical centrado. Las dos marcas de cada retrato se llenan a medida que coronas.

En **Mi Patio → Parqués**, puedes enfrentarte a la CPU o compartir un celular. Esta variante de la casa usa dos fichas por persona. Empiezas con una en la salida y otra en casa. Gana quien lleve las dos al centro con el número exacto.

1. Pulsa **Tirar dados** o toca uno de los dados para lanzar ambos. Si sacas pares, las fichas en casa salen al tablero. Usa los dados y repite el turno. Si todas tus fichas pendientes están en casa, tienes hasta tres intentos para sacar pares.
2. Elige un dado. El activo se ilumina y el usado lleva una marca. Toca la ficha, el destino o el botón numerado. También puedes arrastrar el peón hasta su destino. Si lo sueltas fuera, conservas el dado. Puedes mover la misma ficha dos veces o repartir los dados entre las dos. Los dados que ya no caben se descartan.
3. Si caes sobre un rival lo devuelves a casa, salvo en las estrellas. Dos fichas pueden compartir una casilla. El recorrido tiene 44 casillas comunes y un pasillo de cinco pasos hasta el centro.

El duelo libre contra la CPU cuenta para la meta diaria. Los duelos compartidos dejan intacto el progreso. Salir abandona la partida libre.

Los puntos muestran los pasos intermedios. **Juntar** indica que ya hay una ficha propia en el destino. Para juntarlas, arrastra la que quieres mover o pulsa su botón. Si las dos llegan al mismo sitio, elige una por número. **Captura** señala cuándo puedes devolver un peón rival a casa. **Cámara estable** evita los saltos de los peones y los giros de los dados.

Como referencias de Google Play se revisaron el tablero clásico y el juego local de [Ludo King](https://play.google.com/store/apps/details?id=com.ludo.king), los dos dados y los recorridos de [Parchisi STAR](https://play.google.com/store/apps/details?id=com.superking.parchisi.star) y la adaptación colombiana para jugar sin conexión de [3D Parqués](https://play.google.com/store/apps/details?id=air.com.A3dlogical.A3dparques). Se mantienen las reglas de la casa, la progresión y el arte de Verbena.

Desde esta carpeta, `.\Verificar.ps1 -Prueba Parques` comprueba el tablero en 480 × 720 y 480 × 1025 y en los dos formatos horizontales equivalentes. Incluye la alineación de la salida con la malla, el arrastre, la cancelación, la captura, la pausa y los destinos de un paso. También se juegan partidas completas contra la CPU y en el mismo teléfono en vertical.

[Parqués en el reproductor de Windows](capturas/club/Parques-Unity.jpg) · [Tablero original y peones de Blender](../../arte/blender/mi-patio/README.md#tablero-de-parqués)

### Rivales en las mesas

En billar y parqués, toca el retrato de abajo para cambiar de rival antes de jugar. El Flaco corre a la meta. La Caleña busca capturas. El Tureño estudia qué puede pasar con los dos dados. En billar la CPU compara 8, 24 o 36 tiros y aplica un margen de error antes del golpe. Durante la jugada no cambia la física. El nivel se anuncia junto a la mesa.

En dominó el rival puede preferir dobles, soltar puntos altos, cerrar las puntas o conservar enlaces. En las copas influye también el avance por los barrios. Los rivales más atentos recuerdan los pases públicos cuando ya no queda pozo. Las postales de dominó y parqués conservan la estrategia neutral para que cambiar de personaje no cambie el reto. En la sala local los retratos no hacen señas. **Cámara fija** elimina los movimientos de los retratos.

[Gestos y estilos en Unity para Windows](capturas/club/Rivales-Unity.jpg) · [Retrato de tejo, grada y rocola en pantalla alta](capturas/club/Rotulos-Unity.jpg)

### Billar en los tres barrios

El escenario se dibuja hasta los bordes. El marcador y los controles dejan libre el recorte de la cámara frontal. En Android puedes deslizar desde el borde para consultar las barras del sistema.

La beta `73BBE91E` se verificó en el 2201117TL con Android 13. [Bola 8 en Siloé](capturas/club/BillarCompleto-Android.png) y [Cali y Mi Patio](capturas/club/PatioCompleto-Android.png) muestran la pantalla completa, reducida sin recortar. Unity dibujó a 1600 × 720 en horizontal y 720 × 1600 en vertical sobre el panel de 2400 × 1080. En el saque, antes de tirar, se midieron 120 cuadros en 4,01 s.

Desde la beta `EB0EEE84` puedes pasar de vertical a horizontal y volver a vertical sin salir del duelo. Android usa el sensor para elegir el formato y el lado. El juego fija la orientación mientras tocas la pantalla o las bolas siguen en movimiento y vuelve a permitir el giro 0,45 segundos después. La dirección del taco, la mano elegida, el efecto y la cámara se mantienen al girar.

[Mismo saque de bola 8 en las dos orientaciones](capturas/club/BillarGiro-Android.png). Capturas completas del 2201117TL, reducidas a la misma altura. En la beta `EB0EEE84` se comprobó el paso de 1600 × 720 a 720 × 1600 y de vuelta a 1600 × 720 en la primera ronda, con el mismo turno y la vista 3D.

Para verificar el giro en el teléfono, abre bola 8, elige el efecto y gira el teléfono sin tocar el paño. Comprueba que la blanca y el indicador de efecto siguen siendo redondos, que la mesa conserva el saque y que el taco apunta al mismo punto. Vuelve a la orientación inicial y repite desde la vista superior. El registro de Unity identifica cada cambio con `Siloe formato billar`, dimensiones, ronda, turno y cámara.

[Tiro de práctica en el 2201117TL](capturas/club/BillarHorizontal-Android.png) · Beta anterior `E73A9D4E`. Las dos capturas del mismo tiro muestran la puntería y las bolas en movimiento. La cámara se aleja en 3D para incluir la mesa completa. En el teléfono también se comprobó el regreso a Mi Patio en vertical y la entrada a bola 8 en horizontal. El registro de Unity pasó de 720 × 1538 en el patio a 1538 × 720 en la mesa.

[Capturas horizontales en San Antonio](capturas/club/BillarHorizontal-Unity.png) · [Saque de bola 8 en perspectiva](capturas/club/TiroHorizontal-Unity.mp4). Son pruebas en Unity para Windows. La imagen inferior derecha muestra la vista superior seleccionada por el jugador en otro momento.

En **Mi Patio → Billar** elige salón, modalidad y rival en vertical. Durante la partida se adaptan el marcador, los controles, la pausa, las reglas, el relevo y los resultados. Al salir se recupera el formato vertical. Puedes jugar contra la CPU o con otra persona en el mismo teléfono. El taco, la cámara y la sensibilidad se conservan al cambiar de modalidad. El botón **Ensayar** está en tres bandas. La escuela y las postales mantienen esa variante.

| Modalidad | Objetivo | Mesa |
| --- | --- | --- |
| Tres bandas | Toca ambas bolas con tres o más rebotes antes del segundo contacto. | Cerrada, cinco tiros por persona |
| Carambola libre | Toca ambas bolas en cualquier orden. Puedes sumar sin tocar banda. | Cerrada, cinco tiros por persona |
| Bola 8 | Completa tus lisas o rayadas y mete la negra en un tiro posterior. | Seis troneras, triángulo de quince |
| Bola 9 | Toca primero la menor. Emboca la 9 legalmente, incluso por combinación. | Seis troneras, rombo de nueve |

En carambola J1 tira con la blanca y J2 con la amarilla. En bola 8 y bola 9 ambos usan la blanca. El marcador amplía la bola que vas a tocar. Su aro verde indica que es válida y el rojo avisa de un primer contacto incorrecto. Una falta permite al rival tocar el paño para colocar la blanca y confirmar con **Apuntar**.

**Reglas de casa** inspiradas en las [reglas de pool de la WPA](https://www.wpapool.com/wp-content/uploads/2026/01/2026.01.02-WPA-Rules.pdf#page=20) y las [reglas de carambola de la RFEB](https://fab.es/wp-content/uploads/2018/01/Reglas-del-Juego-de-Carambola.pdf#page=10). En el saque debe entrar alguna bola de color o cuatro distintas deben llegar a banda. Un saque corto deja la blanca en mano y se conservan las posiciones. Luego hay que embocar o tocar banda tras el primer contacto. En bola 8 el saque deja la mesa abierta. La primera bola embocada en un tiro válido posterior define los grupos. Meter una propia permite repetir. La negra vuelve al paño si entra en el saque. Después del saque, adelantarla o meterla con falta da la victoria al rival. En bola 9 cualquier bola embocada legalmente da otro tiro. Si la 9 cae con falta, vuelve al paño. Se juega a una partida sin anunciar tronera, sin tiro de empuje ni eliminación por tres faltas consecutivas.

Los [insertos de las troneras](../../arte/blender/mi-patio/Troneras.blend) se generan con [Blender](../../arte/blender/mi-patio/troneras.py). Las seis bocas se abren en las mismas mesas que usa la carambola. Los centros y radios de recorte de `SalonBillar.shader` corresponden a `PoolBarrio.Boca` y `Apertura`. El contacto entre bolas usa la misma transferencia de impulso en los cuatro juegos.

| Salón | Paño y sello | Detalles al girar |
| --- | --- | --- |
| Siloé | Verde jade con la loma y la estrella | Ventanas a las casas del cerro |
| Alameda | Azul con una naranja cortada | Toldo y puesto de frutas |
| San Antonio | Violeta con la capilla | Balcones con flores |

[Los tres salones en Unity para Windows](capturas/club/Salones3D-Unity.png) · [Carga, cambio de mano, vista superior y tiro](capturas/club/TacoVertical-Unity.png).

[Carambola libre en Siloé, bola 8 en Alameda y bola 9 en San Antonio, capturadas en el reproductor de Windows](capturas/club/Modalidades-Unity.png). Las tres vistas corresponden a pruebas de juego local.

La beta `5D51120D` se instaló en el 2201117TL. [Selector y saque de bola 8 en el teléfono](capturas/club/Pool-Android.png), con la barra de estado recortada. Unity registró 360 cuadros en 12,03 segundos de billar, unos 29,93 fps con tope de 30. De ellos, 106 correspondieron a impulso o rodaje. El percentil 95 fue de 34 ms en los tres bloques de 120 cuadros. Es una muestra breve de una partida.

La beta `91FF2FEE` se instaló en el 2201117TL. [Capturas reales del selector, la práctica de Siloé y la consulta de otro tiro](capturas/club/Billar3D-Android.png), reducidas y sin la barra de estado. SurfaceFlinger registró 29,93 fps en una muestra de 127 cuadros durante la sesión de práctica. La muestra incluye una vista de resultado y no permite estimar por separado el rendimiento de la cámara en movimiento.

1. **Apunta** tocando el paño. En 3D puedes deslizar el dedo a los lados para girar alrededor de la bola. La rueda **Afinar** permite ajustes pequeños. Cada toque en los botones de menos y más gira el taco 0,2 grados. Mantén el botón pulsado para seguir girando.
2. **Elige la vista** con **Arriba** o **3D**. Conservas la dirección. En carambola la guía anticipa el primer contacto o el final del alcance. En pool muestra la dirección hacia la primera bola o banda, independientemente de la fuerza.
3. **Elige el efecto** con la bola sobre la barra de fuerza. Arrastra el punto hacia arriba para que la tiradora siga después del choque o hacia abajo para que retroceda. Desplázalo a izquierda o derecha para variar el rebote en banda. Puedes combinar los ejes. **Listo** confirma, **Centrar** devuelve el punto al medio y tocar fuera descarta los cambios. La selección dura un tiro, incluso si cambias de vista. El ensayo guiado conserva su golpe centrado.
4. **Baja el taco lateral y suelta** para tirar. La fuerza depende del recorrido del dedo. Para cancelar, regresa al inicio antes de soltar o aparta el dedo hacia el centro. Un toque accidental, una segunda pulsación simultánea o perder el foco cancelan el golpe. **Taco der.** y **Taco izq.** cambian la barra de lado. El juego recuerda la mano y la vista en el teléfono.
5. **Practica** tocando el aro dorado y bajando el taco hasta la marca del 91 %. Solo en el ensayo se facilita acertar esas dos marcas.
6. **Sigue el tiro en la vista elegida**. Si apuntas en 3D, la cámara se aleja en la misma dirección para mostrar el paño y mantiene la perspectiva hasta el resultado. Con cámara estable pasa directamente al encuadre 3D abierto. Si apuntas desde arriba, el tiro completo se ve desde arriba. En carambola puedes abrir el plano **Ver recorrido** para consultar los rebotes numerados. En pool la colocación de la blanca tras una falta usa el plano superior y recupera la vista elegida al tocar **Apuntar**.

El gesto lateral sigue la [guía de controles móviles de Miniclip](https://support.miniclip.com/hc/en-us/articles/35451942766865-Basic-Controls-Improving-your-skills-8-Ball-Pool). La separación visual de paño, bandas y marco toma como referencia las [capturas de 8 Ball Pool](https://play.google.com/store/apps/details?id=com.miniclip.eightballpool). Los salones y los muebles son modelos originales de Blender. La rueda también se inspira en [3 Cushion Billiards: Systems](https://play.google.com/store/apps/details?id=com.fntuna.ucbant).

Para probar el billar por separado, ejecuta `.\Verificar.ps1 -Prueba Billar` desde esta carpeta. Comprueba las cuatro modalidades, las seis troneras, la blanca en mano, las cámaras, la carga, la cancelación, la coincidencia del primer rebote, la revancha y la CPU en 480 × 720 y 480 × 1025. Los recorridos en horizontal usan 720 × 480 y 1025 × 480, verifican los extremos de la mesa en doce direcciones y comprueban que la perspectiva se mantiene hasta el resultado. Los perfiles de ensayo de Windows viven en memoria.

En carambola se alternan cinco tiros por persona y se conservan las posiciones entre tiros. La tiradora debe tocar las otras dos. En tres bandas cuentan los rebotes anteriores al segundo contacto distinto. La CPU emplea golpes centrados con la misma simulación. El duelo individual da monedas, fama y experiencia. Las partidas compartidas dejan intactas las ligas.

#### Efecto y caída en las troneras

En la beta `53CF88BA` instalada en el 2201117TL se verificaron [el saque y el selector de efecto en Android](capturas/club/Efecto-Android.png). Durante la preparación del tiro, Unity registró 960 cuadros en 32,08 segundos, unos 29,93 fps. Esta muestra cubre el apuntado y el selector. Las trayectorias y la animación se verificaron por separado en Windows.

[Selector de efecto y tiro en perspectiva](capturas/club/Efecto-Unity.png) · [Comparación del retroceso, centro y seguimiento](capturas/club/Efectos-Unity.mp4). La prueba usa una posición preparada con dos bolas en el reproductor de Unity para Windows. El video muestra el centro del paño a un tercio de la velocidad del juego. Los rótulos identifican cada toma.

El modelo de giro es una aproximación para móvil. Un golpe descentrado reparte la fuerza entre velocidad de avance y giro. El giro va decayendo mientras la bola viaja. El retroceso y el seguimiento dependen de cuánto movimiento se transfiere en el primer choque. Un contacto muy fino produce menos cambio. El efecto lateral actúa en las bandas. La guía de pool estima la salida inicial sin resolver las colisiones siguientes.

Al cruzar el labio, cada bola sale de la simulación de contactos y cuenta una sola vez. La malla se desplaza hacia el fondo de la tronera según la velocidad y el ángulo de entrada. El sonido se dispara durante el descenso y el turno espera a que terminen todas las caídas. La blanca se repone después de la animación si hay falta.

En el ensayo controlado de Windows, con la misma bola y el mismo tiro frontal al 36 %, la blanca terminó 18 cm detrás del golpe centrado con retroceso máximo y 24 cm por delante con seguimiento máximo. Las distancias dependen de la jugada.

[Historial del diseño cenital en Android](capturas/club/MesaSiloe-Android.png) · [Mesa y piezas originales en Blender](../../arte/blender/mi-patio/README.md#mesa-de-tres-bandas)

### Cometas de la semana

Completa los cinco juegos contra la CPU en al menos tres días de la misma semana, de lunes a domingo. Cada vuelta da 40 monedas. Las tres primeras vueltas también desbloquean las cometas Tricolor, Mariposa y Guacamaya, en ese orden. Las semanas pueden ser seguidas o separadas. En **Mi local → Estilo**, las flechas de la tercera fila permiten probarlas sobre el techo de la casa. Toca **Guardar estilo** para elegir una que hayas ganado o quitarla. La cometa queda fuera de las postales y de las mesas de juego.

[Cometas en Unity para Windows](capturas/club/Cometas-Unity.jpg) · [Modelo original de Blender](../../arte/blender/mi-patio/Cometas.blend)

### Mi Patio · Tejo y sapo

[Recorrido en el 2201117TL](capturas/patio-d/Recorrido.mp4) · [Capturas de las tres vistas](capturas/patio-d/Patio-D.jpg) · [Escena de Blender y exportador](../../arte/blender/mi-patio/README.md)

En **Cali → Mi Patio**, toca la caja de tejo, el mueble de sapo o la mesa que hayas elegido para acercarte. Los cinco botones debajo del diorama abren tejo, sapo, dominó, billar y parqués. Deslizar gira la cámara. La flecha y el botón Atrás de Android recuperan el ángulo general.

[Mi Patio en Unity](capturas/club/Mi-Patio-Unity.jpg) · [Dominó en una pantalla corta](capturas/club/Domino-Unity.jpg)

Las dos tiras son capturas del reproductor de pruebas de Unity en Windows. Muestran distintos estados. La vitrina llena usa un perfil temporal de prueba. El teléfono conserva sus propios premios.

### Práctica, gráficos y recuperación

En **Mi Patio → Practicar** puedes elegir cualquiera de los cinco juegos. El botón amarillo propone el primer ejercicio que falta. La marca aparece al resolver el ejercicio, incluso si llegaste desde Ajustes o al entrar al juego por primera vez. Saltar conserva las marcas que ya tenías. El registro de las cinco prácticas se guarda en el dispositivo, separado de monedas, XP, partidas y copas. Las versiones anteriores solo registraban si la práctica ya había aparecido. Por eso los ejercicios antiguos se pueden repetir para obtener la marca.

[Progreso en las cinco prácticas y acceso desde Mi Patio en Unity para Windows](capturas/club/Practicar-Unity.jpg)

[La pausa y los cinco ejemplos en Unity para Windows](capturas/club/Reglas-Unity.jpg)

En una partida, pulsa pausa y luego **Cómo jugar** para ver las reglas del juego actual. Los dibujos son ejemplos fijos. En sapo se explica el mueble que elegiste. En dominó la ayuda distingue la partida individual, la pareja y la copa. La flecha vuelve a la pausa y **Continuar partida** regresa al mismo turno. No hace falta abandonar la mesa ni tocar el volumen.

La bienvenida muestra el símbolo de la tienda y el tejo sobre Cali. Toca la pantalla para omitirla. El nombre **Juegos de Casa** sigue siendo provisional. La primera vez que abras tejo, sapo o dominó puedes hacer una práctica sin puntaje, saltarla o repetirla desde la rocola en **Ajustes y práctica**. En el ejercicio de lanzamiento empieza en el círculo y suelta cerca del 68 % en tejo o del 65 % en sapo. Puedes repetir el gesto en la misma pantalla. El ensayo calcula qué habría pasado con la caja o el mueble despejado y muestra la jugada. Si aparece la aguja, espera a que cruce el centro verde antes de soltar. Al comenzar la primera copa de tejo en Siloé tienes dos rondas guiadas y la aguja aparece en la tercera. La práctica de dominó te pide elegir la ficha y después el extremo compatible. [Ver los tres ejercicios en Unity para Windows](capturas/club/Primer-Gesto-Unity.jpg).

En **Ajustes y práctica** también puedes ensayar las dos mesas nuevas y volver al mismo menú con **Saltar**. En billar toca el aro, ajusta la fuerza al 91 % y golpea con la blanca. En parqués los dados de práctica dan dos treses para liberar la ficha 2. Elige un dado y usa ambos en esa ficha hasta llegar a la estrella. En las partidas los dados se lanzan al azar. Los dos ejercicios se pueden abrir desde la propia mesa y repetir sin gastar turnos ni ganar premios.

[Prácticas de mesa en el reproductor de Unity](capturas/club/Escuela-Unity.jpg)

En Android, **Ahorro**, **Normal** y **Nítido** limitan el ancho de imagen a 540, 720 y 900 píxeles respectivamente, dentro de la resolución disponible. El ancho predeterminado sigue en 720. Los controles mantienen sus proporciones.

En **Rocola → Ajustes y práctica** aparecen el código de esta compilación y la resolución actual de Unity. Al cambiar de calidad, espera a que se aplique el cambio para anotar la resolución. La cifra bajo los tres botones es el límite de ancho elegido. [Ejemplo en el reproductor de Windows](capturas/club/Version-Unity.jpg). Cada compilación de Windows o de Android tiene su propio código.

El progreso de las ligas se guarda en el almacenamiento de la aplicación. Se conserva una copia de los últimos datos y una generación anterior para recuperarse de archivos de perfil ilegibles. Cuando el original y su copia difieren, una suma de control permite reconocer también un cambio accidental de cifras aunque ambos textos sean legibles. Si hay que recurrir a una copia, se lee al arrancar y se repara el original en el siguiente guardado. Los perfiles antiguos conservan su formato. Este mecanismo local no impide la manipulación intencional. La recuperación se indica en los ajustes. Estas copias comparten dispositivo y almacenamiento con el perfil, y se pierden al borrar los datos de la aplicación o desinstalarla. Los ajustes y la decoración se conservan por separado.

En **Ajustes → Ayudas** puedes fijar la cámara de lanzamiento, poner un fondo oscuro a los avisos y desactivar la vibración del tejo. Los ajustes se guardan en el teléfono. La cámara fija mantiene la misma física y suprime las sacudidas al impactar. [Capturas de las ayudas en Unity](capturas/club/Ayudas-Unity.jpg).

La opción `./Verificar.ps1 -Prueba Interfaz -RecorridoLargo` añade al ensayo en Windows una toma de tiempos a velocidad normal en Cali, el patio y los cinco juegos seguida de cuarenta ciclos de cambio de escena. [Cómo leer la fluidez](../../docs/beta/PRUEBA-JUGADORES.md#fluidez-en-el-dispositivo). El reproductor de ensayo usa un almacén en memoria para el perfil y las preferencias. Se reinicia en cada ejecución y prueba la recuperación tras dañar primero el original y luego la copia de cada liga. Los registros y las capturas quedan en `Logs`. El APK conserva las claves de guardado de Unity de las versiones anteriores. [Capturas de bienvenida y práctica](capturas/club/Practicas-Unity.jpg).

Para medir solo lectura y escritura local, ejecuta `./Verificar.ps1 -Prueba Perfiles` desde esta carpeta. Crea un reproductor de Windows con almacenamiento temporal en memoria. En `Logs/perfiles.log` quedan las medianas y los percentiles 95 de 120 operaciones para tres y 144 duelos en curso. El ensayo reconstruye las tres partidas por personaje y barrio y comprueba que una copia dañada se pueda reparar. Los tiempos excluyen el almacenamiento físico de Android.

### La mano y la repetición de tejo

Cuando ninguno hizo mecha ni embocinada, la mano vale un punto. La vista superior mide desde el centro del bocín hasta cada tejo después de los rebotes. Si ambos salen de la caja nadie suma. En igualdad exacta prevalece quien lanzó primero. La distancia mostrada se redondea a un milímetro y la decisión usa las posiciones completas.

Durante el resultado toca **Ver jugada** para repetir ese tiro en tres segundos o **Seguir** para saltar al siguiente turno. La repetición reconstruye el vuelo, el choque y las mechas disponibles al soltar. Conserva el marcador y el guardado originales. Si el tiro falla, la pista indica cómo corregir la puntería o avisa si el bocín está ocupado.

[Capturas de la jugada en el reproductor de Unity para Windows](capturas/club/Jugada-Unity.jpg)

### Mejorar Mi Patio y jugar de a dos

En **Mi Patio → Mi local** puedes comparar la casa, la barra de jugos y la tarima. El nivel 2 requiere 75 monedas y 5 de fama. El nivel 3 requiere otras 220 monedas y 25 de fama. Solo gastas monedas. La vista previa no cambia los adornos ni el saldo. En **Estilo** elige entre nueve nombres y tres momentos del día. El letrero cambia en la fachada.

Cuando termines una ampliación, toca el puesto o la tarima en el diorama. También puedes abrirlos desde **Mi local → Ampliar** eligiendo el nivel construido.

- **Puesto de jugos**. Prueba la lulada, el champús o el cholado. Pulsa **Servir** para conservar el vaso en el patio o vuelve con la flecha para descartar el cambio. Es un adorno local gratuito.
- **Tarima de salsa**. Las flechas cambian la canción de Mi Patio entre las ocho pistas de la rocola. El personaje sigue el pulso de la pista. El control de volumen sigue en la nota musical.

[El puesto y la tarima en Unity para Windows](capturas/club/Terraza-Unity.jpg) · [Modelos de los refrescos en Blender](../../arte/blender/mi-patio/Refrescos.blend)

Cada duelo individual ordinario terminado contra la CPU paga 10, 14 o 20 monedas por derrota, empate o victoria, respectivamente. En **Metas**, la primera partida de cada juego del día suma 10 más, el primer triunfo de cada juego suma 15 una vez y completar una copa aporta 30. Las copas previas de tejo se reconocen una vez al migrar el perfil. La fama atrae visitantes. Ninguna mejora altera las físicas.

En **Mi local → Metas → Hoy**, la primera partida de tejo del día en la que explotes una mecha suma otras 5 monedas. Una moñona también cuenta. En **Semana** consigues 40 monedas si completas al menos una partida de cada uno de los cinco juegos y juegas en tres días distintos entre el lunes y el domingo. Puedes tocar el nombre del juego para ir a la mesa. El premio llega con el resultado que completa la vuelta. El recibo final ya incluye los bonos. Las prácticas, el juego entre dos personas y los códigos amistosos quedan fuera de estas metas.

El calendario usa la fecha local del dispositivo al terminar la partida. Si el reloj retrocede, los bonos por fecha quedan pendientes hasta que se recupere la última fecha registrada. [Progreso de ejemplo en el reproductor de Unity con perfil de prueba](capturas/club/Calendario-Unity.jpg).

En el duelo libre de tejo o sapo pulsa **VS. CPU** para cambiar a **2 personas**. El botón contiguo cambia el personaje de J2. Pasa el celular después de cada tejo o cada seis argollas y confirma con **¡Estoy listo!**. La revancha conserva el modo. Al salir vuelve a la CPU. Los duelos compartidos dejan intacta la carrera individual.

[Los tres niveles en Unity](capturas/club/Crecimiento-Unity.jpg) · [Turnos en un celular](capturas/club/Dos-Unity.jpg). Pruebas locales con datos temporales y tiros reproducibles. En Windows, `./Verificar.ps1` ejecuta ambas alturas de pantalla y la compilación de Android. También se puede elegir `-Prueba Interfaz` o `-Prueba Android`.

### Dominó libre

En la beta `D6778CD5` del 2201117TL se abrió Puntas de 5 arrastrando el doble uno. Doña Marleny respondió con el 0–1. [Captura del teléfono con el 0–5 seleccionado](capturas/club/Doble-Android.png). Durante la jugada, una muestra de 120 cuadros a 720 × 1600 duró 4,01 s, con 34 ms en el percentil 95.

En la beta `D833FC10` se comprobó el [selector de reglas en el 2201117TL](capturas/club/DominoReglas-Android.png). El [ensayo de parqués en el mismo teléfono](capturas/club/ParquesRecorte-Android.png) muestra el ajuste de posición de los peones en una pantalla con recorte superior.

En **Mi Patio → Dominó → 1 vs. CPU** puedes elegir el rival y una de tres reglas de casa. Se reparten siete fichas a cada participante. Abres tú y se alterna la salida en las revanchas.

Arrastra una ficha clara al paño para abrir o a una punta válida para pegar. Si la sueltas fuera de la zona válida, vuelve a la mano. También puedes tocar la ficha y confirmar con el botón, la etiqueta dorada o la ficha del extremo. Con una sola ficha en el paño, toca la mitad correspondiente. Los dobles se cruzan y el seis se lee en dos columnas de tres, incluso en las fichas acostadas. La cadena usa fichas sencillas para doblar la esquina.

Puedes girar el teléfono durante la partida. El giro espera a que levantes el dedo. La selección, la mano, el turno y los puntos se conservan. En vertical ves hasta siete fichas por página. En horizontal los botones pasan a la derecha y caben hasta catorce según el ancho disponible. La pausa, las reglas, el relevo y el resultado conservan su formato vertical centrado. **Cámara estable** desactiva el reparto animado y el movimiento de las fichas de los rivales.

| Regla | Si no puedes jugar | Cómo se gana |
| --- | --- | --- |
| Clásico | Roba del pozo de 14 hasta poder jugar. Si se agota, pasa. | Sal primero. Si ambos pasan, gana la menor suma en mano. |
| Cerrado | Las otras 14 fichas quedan fuera. Pasa sin robar. | Sal primero o conserva menos puntos al cierre. |
| Puntas de 5 | Roba como en Clásico. | Gana el mayor total tras descontar la mano. |

**Puntas de 5** usa una sola mano y dos extremos, sin ramales. Al abrir se suma la ficha una vez. Después se suman las puntas abiertas y cada doble expuesto aporta sus dos mitades. Los múltiplos positivos de cinco se anotan completos. Si quedan un 3 y un 2 sumas 5. Un doble cuatro y un 2 dan 10. Al seleccionar una ficha, cada botón muestra los puntos que ganarías por ese lado. La CPU evalúa los mismos puntos con su propia mano y las jugadas públicas.

Salir o pasar ambos termina la mano. Cada participante resta sus puntos restantes redondeados al múltiplo de cinco más cercano. Con 8 se descuentan 10 y con 7 se descuentan 5. Puedes terminar en negativo. Si sumaste 20 y te quedaron 8 en mano, tu total es 10. Un empate en la cuenta final es empate. La revancha conserva la regla y reinicia el marcador. Salir al patio descarta el duelo individual. La sala local, los retos, las parejas y las copas conservan sus reglas.

[Dobles en vertical](capturas/club/Dobles-Unity.png) · [Puntas de 5 en horizontal](capturas/club/DominoHorizontal-Unity.png). Son partidas de prueba del reproductor de Unity para Windows. La mesa mantiene la cámara cenital y simula el relieve del marfil con luces, bordes y sombras. [Selector y conteo de la beta anterior](capturas/club/Puntas-Unity.png).

Para probar las tres reglas ejecuta `.\Verificar.ps1 -Prueba Domino`. Se revisan toque, arrastre, cancelación, pausa, conteo y revancha en 480 × 720, 480 × 1025 y ambas resoluciones invertidas. La prueba de trazado recorre las mismas 100 manos en cada formato. Comprueba que los dobles queden atravesados, que las fichas no se solapen y que la cadena quepa en el paño. Las 2.400 simulaciones de reglas individuales también se ejecutan al compilar Android.

Referencias de Google Play para las tres modalidades tradicionales y el formato por parejas. [Loop Games](https://play.google.com/store/apps/details?id=com.LoopGames.Domino), [Jogatina](https://play.google.com/store/apps/details?id=air.com.jogatina.domino.android) y [NewPubCo](https://play.google.com/store/apps/details?id=loppipoppi.dominoes). Para puntuar una cadena de dos extremos se tomó como base [Muggins en Pagat](https://www.pagat.com/domino/line/muggins.html).

#### Orientación de los minijuegos

| Juego | Decisión propuesta | Prueba que vale la pena hacer |
| --- | --- | --- |
| Dominó | Giro automático durante la partida. | Comprobar la selección al girar con varias páginas y la privacidad del relevo. El ensayo de dominó recorre 100 manos de parejas por formato y revisa el encaje de las fichas después de cada jugada. |
| Parqués | Giro automático durante el juego. | Girar tras seleccionar el dado, comprobar el destino de dos peones juntos y volver a vertical antes de usar el segundo dado. |
| Tejo y sapo | Mantener vertical. | Los dos usan hasta el 24 % de la altura para cargar el tiro. Una vista apaisada acorta el recorrido físico y reduce el espacio entre el gesto y el blanco. |

#### Conteo de dominó

Al terminar, toca **Ver conteo**. En Puntas de 5 se muestran los puntos anotados, el descuento y el resultado. En las demás reglas, una salida muestra quién se quedó sin fichas y en un cierre se comparan los puntos restantes. En parejas puedes ver cuánto aportó cada integrante al total. Al compartir el teléfono se ven los totales y las cantidades, con las fichas de cada persona ocultas. [Ejemplos del conteo en una versión anterior de Unity para Windows](capturas/club/Conteo-Unity.jpg).

### Parejas y copa de dominó

En **Cali → Dominó** se puede abrir la copa directamente. El mapa muestra al socio, los dos rivales y el marcador del duelo. **Ver rivales** permite consultar las parejas de los cinco duelos antes de empezar. Cada modalidad recuerda su propio barrio. Desde la pausa o el resultado vuelves a Cali si entraste por el mapa, o a Mi Patio si elegiste allí la mesa. Los dos accesos usan la misma partida. En **Viajar** puedes disputar una mano por parejas fuera de la copa.

[Las nueve copas en el mapa, la ruta y una mano de dominó en Unity para Windows](capturas/club/NueveCopas-Unity.jpg)

En **Mi Patio → Dominó**, selecciona **Individual**, **Parejas** o **Copa**. En parejas juegas con un socio controlado por el teléfono contra otros dos personajes. Cada puesto recibe siete fichas. Juega en orden rival, socio y rival después de ti. Cada casilla muestra cuántas fichas quedan. El dorado marca el turno. La persona que sale da la victoria a su pareja. Cuatro pases consecutivos cierran la mano. Se suman los puntos de las dos manos de cada equipo y gana la suma menor. Los empates se repiten.

Cada barrio tiene cinco duelos de copa. Para llevarte un duelo gana dos manos. Las victorias del duelo se conservan al salir. En las copas, **Seguir la mano** restaura cada ficha colocada, los pases, los extremos, las fichas de las cuatro personas y el turno. Puedes salir desde Cali y regresar por Mi Patio o al revés. Si el registro de movimientos es incompatible, se repite la mano con el reparto original. [La copa al reanudar en Unity para Windows](capturas/club/Retomar-Domino-Unity.jpg). El marcador de la ruta corresponde al personaje seleccionado. El acceso al siguiente barrio y los paños vinotinto, azul y violeta se comparten en el dispositivo. Las tres copas de dominó se suman a las seis de tejo y sapo en la vitrina. En la pestaña **Dominó** se exhiben sus trofeos y paños.

[Capturas de dominó por parejas en Unity](capturas/club/Parejas-Unity.jpg)

### La vitrina

En **Mi Patio → Vitrina** hay dieciocho puestos de colección. Nueve son copas y nueve son recuerdos de la gira. En **Viajes → Dominó** el recuerdo y la insignia de cada ciudad corresponden a un mismo sello. Las nuevas victorias en un puesto ya ocupado se suman a su historial.

La pestaña **Dominó** muestra una copa y un paño por barrio. Toca el trofeo para ir a la mesa de la copa. Si el barrio sigue cerrado, el botón te lleva al torneo que debes completar. Al ganar puedes tocar el paño debajo del trofeo para usarlo o volver al verde. [Vitrina y acceso a la copa en Unity](capturas/club/Vitrina-Domino-Unity.jpg).

En **Copas** se ve tejo arriba y sapo abajo. Cada columna corresponde a un barrio. Las repeticiones suman en el contador del premio. La primera copa de cada barrio, en cualquiera de los dos juegos, pone un banderín en el techo. El taller y los objetos de premio de tejo conservan sus requisitos originales.

Elige un puesto para ver las victorias de tu personaje y entrar en la ruta. Si falta una copa previa, el botón conduce al primer barrio pendiente de ese mismo juego.

**Tejo** y **Sapo** permiten elegir rival y jugar un duelo libre. El selector de personaje confirma la elección y vuelve al patio. Para cambiar el toldo y las piezas decorativas, abre el taller desde la vista general.

En **Mi Patio → Tejo**, elige **Siloé**, **Alameda** o **San Antonio** antes de tocar **¡A jugar!**. La cámara sigue en tu patio hasta la presentación del duelo. Puedes probar las tres canchas desde el inicio. El duelo libre deja intactos los marcadores de las tres copas. [Comparar los tres barrios en tejo y la copa de sapo](capturas/sapo/Vida-Barrios.mp4) en el editor de Unity, sin interfaz y con una mezcla de los audios del juego.

### Sapo · duelo de argollas

En **Mi Patio → Sapo → Argollas** puedes girar los cuatro acabados y elegir uno para las seis argollas. Las copas de Siloé, Alameda y San Antonio desbloquean Lucero, Lulada y Farol respectivamente. Cuenta cualquier copa anterior. También puedes ver la recompensa al ganar una final o volver al latón inicial. Se conserva el tamaño, la física y la puntuación. [Los tres premios y la gira en Unity para Windows](capturas/club/Argollas-Unity.jpg) con perfiles de prueba.

Toca **Puntajes** antes de lanzar o mientras se muestra tu resultado para consultar el valor de cada entrada del mueble. El turno queda en pausa. Abajo se ven las seis argollas con sus puntos actuales. Si una argolla empuja a otra hacia un hueco, se actualiza el valor de la que entró. **Volver a la raya** conserva el turno. [Los tres muebles y una tanda en Unity para Windows](capturas/club/Puntajes-Unity.jpg).

[Las tres mesas en Android](capturas/sapo/Proporcion.jpg) · [Doble desde la raya](capturas/sapo/Doble.jpg)

En **Mi Patio → Sapo** puedes elegir una de tres mesas antes de decidir la duración del duelo libre. La selección se mantiene durante la sesión. Las tres están disponibles desde el inicio.

| Mesa | Paño | Huecos del paño | Bocas y fuerza de referencia |
| --- | --- | --- | --- |
| Siloé | Verde | 13 | Centro de 50 al 65 % |
| Doble | Azul | 13 | Inferior de 50 al 65 % y superior de 80 al 92 % |
| Alameda | Vinotinto | 11 | Tres en línea al 65 %. Centro de 50 y laterales de 80 |

En todas las mesas hay **dos huecos en la pared**. Cada uno da 40 puntos. Apunta al costado con un 94 % de fuerza y sigue la marca verde de la barra. Para buscar la boca derecha en Alameda, jala hacia abajo y a la izquierda. Invierte el gesto para la izquierda. En Doble, apunta al centro y usa la segunda marca blanca para la boca superior.

[Tanda en el 2201117TL](capturas/sapo/Tanda.mp4) · [Capturas del juego](capturas/sapo/Seis.jpg) · [Prueba de carambola en Unity a un tercio de velocidad](capturas/sapo/Carambola-Unity.mp4)

En **Mi Patio → Sapo** elige una ronda rápida o cinco rondas y pulsa **¡A jugar!** Cada jugador tiene **seis argollas consecutivas por turno**. Lanzas primero desde la raya situada a 3,50 m y después juega tu rival con la mesa despejada. Puedes acelerar sus tiros con **Rival ×2**. Gana quien acumule más puntos. El duelo libre deja intactas las copas. Frente a la CPU puedes ganar experiencia y monedas. Las [referencias colombianas y las adaptaciones para móvil](../../docs/REY-DE-SILOE.md) están en la bitácora.

1. Toca la mitad inferior de la pantalla y jala hacia abajo. Mueve el dedo hacia el lado contrario al que quieres lanzar.
2. La guía muestra el efecto del pulso sobre la mira y suaviza las correcciones pequeñas. Suelta cuando la aguja cruce el centro de la franja verde. Para cancelar, baja la fuerza a menos del 12 % antes de soltar.
3. La fila cercana da 10 puntos, la intermedia 20 y la del fondo 30. Para los 50 de la boca, apunta al medio con un 65 % de fuerza. La marca blanca en la barra superior indica esa fuerza.
4. Espera a que las piezas dejen de moverse. Las que queden sobre el paño siguen en juego. Puedes empujarlas a un hueco con tus siguientes argollas. Cada entrada suma una sola vez, incluso si dos fichas entran en el mismo lanzamiento. Los seis círculos bajo el marcador indican el estado de la tanda y el número a la derecha muestra sus puntos.

En pausa se puede ajustar la rocola, continuar o volver al patio. La guía se puede apagar en el botón inferior derecho. La preferencia del tejo es independiente.

### Decorar Mi Patio

En **Decorar → Mesa** elige dominó, billar o parqués. Alterna entre **Ver patio** y **Ver mesa**. Pulsa **Guardar patio** y toca el mueble para abrir ese juego. La elección es gratuita y local. Los otros juegos siguen disponibles con sus botones. Cuando llegan los primeros clientes, la mesa de billar muestra una exhibición con las físicas del duelo, sin puntuación. [El taller y los tres niveles de Mi Patio en Unity para Windows](capturas/club/MesaDeCasa-Unity.jpg).

[Capturas del taller, Cali y un duelo libre en el 2201117TL](capturas/mi-patio/Mi-Patio.jpg)

1. En Cali, toca **Mi Patio** y **Decorar**. Desliza el dedo sobre la cancha para girarla.
2. Escoge el color del toldo. En **Mover**, toca un signo más o arrastra una matera o canasta. Hay tres posiciones por lado y cabe un adorno en cada lado. En **Luces** puedes probar los faroles antes de ganar la primera copa de Siloé. Si ya ganaste una, también puedes instalarlos desde **Mis copas**.
3. En las pestañas de adornos, toca **Ver desde la raya** para mirar la cancha desde el punto de lanzamiento. Toca la pantalla para volver. **Deshacer** revierte el último cambio y la flecha sale sin guardar.
4. **Guardar patio** aplica el diseño a la casita de Cali y al duelo libre de cualquier personaje. Si estás probando un premio bloqueado, **Guardar sin faroles** conserva el toldo y las materas. El torneo se juega en la cancha original del barrio.

### Patio y partida rápida

[Seis retratos y miniaturas de Verbena](../../docs/diseno/siloe-interfaz/laminas/Verbena-retratos.jpg)

[Selector con la proporción de ojos de Don Efra y La Caleña en el 2201117TL](capturas/verbena/Proporciones-Android.jpg)

Para comparar con la versión de ojos grandes, ver el [selector anterior](capturas/verbena/Retratos-Android.jpg) y la [cancha anterior](capturas/verbena/Cancha-Actual.png).

La [primera prueba de las cuatro vistas en Android](capturas/verbena/Verbena-Android.jpg)
y la [grabación de las reacciones](capturas/verbena/Reacciones.mp4) corresponden
a la versión anterior al retoque de los ojos. El video empieza 9 a 0, termina
24 a 12 y se grabó sin audio en el 2201117TL.

La interfaz sigue la [propuesta A, Verbena](../../docs/diseno/siloe-interfaz/laminas/Verbena.jpg).
Toca **Tu personaje** para elegir entre los seis iniciales, los cinco de Alameda y los cinco de San Antonio.
La selección se guarda en el teléfono. Toca **5 rondas · VS.** debajo del botón de jugar para recorrer
los rivales disponibles. Si escoges al rival como tu personaje, ambos intercambian
el puesto. La grada cambia según el nivel, el barrio y el duelo.
Todos lanzan en igualdad de condiciones.

Gira el patio arrastrando a los lados, toca la cancha de tejo y pulsa **¡A jugar!**. Toca el tejo, desliza hacia abajo y suelta. En las dos primeras rondas del primer duelo de Siloé si aún no terminaste una partida de tejo contra la CPU, la guía completa y una marca al 68 % ayudan a conocer el centro. Después, mantén el dedo abajo y suelta cuando la aguja pase por el centro verde. La barra superior muestra la fuerza y la inferior el desvío lateral. En Alameda el barrido es más rápido. El tejo se inclina al tensar y gana giro con la fuerza. Mueve el dedo a la izquierda para lanzar hacia la derecha. Vuelve al punto de inicio y suelta por debajo del 12 % para cancelar. El botón **Guía** alterna la línea de dirección. Fuera del aprendizaje se ve solo el inicio de la trayectoria. La pausa permite volver al patio.

La partida dura cinco rondas, con un tiro por persona en cada una. Cada rival decide dónde apuntar según su estilo, el marcador y la posición de los tejos. En estas reglas de prueba una mecha vale 3, una embocinada 6 y la combinación de ambas 9. Si nadie puntúa por esas vías, gana 1 quien termine más cerca del centro dentro de la caja. El segundo tiro puede desplazar al primero. La mano se decide al detenerse ambos discos. Una mecha consumida no vuelve a puntuar en esa ronda.

Al terminar, el marcador muestra tus puntos a la izquierda y los del rival a la derecha.
El resumen cuenta solo tus cinco lanzamientos. **Revancha** conserva el personaje
y comienza con ambos marcadores en cero.

## El Rey de Siloé

Toca **Siloé** en la ciudad y elige **Ver rivales**. Gana cinco duelos para obtener la copa. La dificultad aumenta con cada rival. Si pierdes o empatas, puedes volver a intentarlo desde ese duelo. La copa guarda los lanzamientos resueltos de cada personaje por separado. Si sales tras tu tiro, **Seguir el duelo** devuelve el tejo y las mechas a su estado al terminar ese lanzamiento. El rival mantiene su respuesta. Si sales durante el vuelo, se repite el tiro en curso. El último tejo de la quinta ronda confirma el resultado al detenerse. [Volver a tejo](capturas/club/Retomar-Tejo-Unity.jpg) y [volver a sapo](capturas/club/Retomar-Sapo-Unity.jpg) en el reproductor de Windows con perfiles de ensayo.

En **Ver copas** puedes consultar los campeones. La experiencia desbloquea los acabados Pacífico y Guayaba. La primera copa desbloquea Oro. Toca la fila del tejo para cambiar entre los acabados disponibles sin alterar el lanzamiento.

[Reglas y pruebas](../../docs/REY-DE-SILOE.md) · [Capturas del teléfono](capturas/torneo/El-Rey-de-Siloe.jpg) · [Primer duelo desde la segunda ronda, sin audio](capturas/torneo/El-Rey-de-Siloe.mp4)

### Cancha y rivales

Cada rival prepara el tiro a su propio ritmo. El rótulo muestra su intención. En la primera y la última ronda suena una llamada de percusión. [Escuchar los seis motivos](../../arte/audio/siloe/musica/D-Rivales.mp3). Se regeneran con `node arte/audio/siloe/musica/rivales.mjs` desde la raíz y las [herramientas de la rocola](../../arte/audio/siloe/musica/README.md).

El [exportador de Blender](exportar.py) marca las puntas de los banderines, los bombillos y las hojas en las UV de la malla Patio. [VerbenaViva](Assets/VerbenaViva.cs) lee las posiciones para ubicar el alumbrado y el papel picado. La pausa detiene los efectos. La grada responde también a la mano, después de resolver los rebotes.

Al generar el APK, [BalanceSiloe](Assets/Editor/BalanceSiloe.cs) simula 24.000 duelos de control y 8.000 con error de sincronización, con semilla fija. La [comparación con la versión inicial](../../docs/REY-DE-SILOE.md#comparación-de-las-dos-versiones) incluye los empates como duelos sin victoria.

## Sonido

[Ver las cinco rondas con la versión C en el 2201117TL](capturas/sonido/Partida-C.mp4) · [Escuchar las 24 reacciones humanas](capturas/sonido/Personajes-C.mp3) · [Comparar la versión animal con la humana](capturas/sonido/Comparacion-BC.mp3)

[Prueba anterior de la rocola con reacciones B](capturas/sonido/Rocola.mp4) · [Rocola durante la pausa](capturas/sonido/Rocola.png)

[Prueba anterior de la versión B en el 2201117TL](capturas/sonido/Partida.mp4) · [Comparar A y B](capturas/sonido/Comparacion-AB.mp3) · [Oír las doce reacciones](capturas/sonido/Personajes.mp3) · [Banco de sonido y guía de edición](../../arte/audio/siloe/README.md)

[Escuchar los once personajes](capturas/pulso/Once.mp3). Cada uno tiene dos reacciones por gesto, un paso de victoria y una llamada de percusión. En el torneo cada pareja recuerda sus resultados por barrio. Las partidas libres se excluyen del historial.

La versión C cubría al Flaco, el Mono, Don Gilberto y Marleny. La muestra C reproduce festejo, sorpresa y lamento en ese orden para cada personaje y vuelve a empezar con las segundas tomas. Las risas, inhalaciones y suspiros provienen de grabaciones humanas sin diálogo. Los golpes y el ambiente se generan por síntesis.

Las comparaciones alternan la versión anterior y la siguiente de cada personaje. Se oyen el festejo del Flaco, la sorpresa del Mono, el lamento de Don Gilberto y el festejo de Marleny. La partida de 26 segundos se grabó directamente en Android con la versión B y su audio de juego.

La nota musical del patio abre **La rocola**. En la cancha se abre con **Pausa**. Usa las flechas para elegir entre ocho canciones. [Los tres temas y ambientes de la gira](../../arte/audio/siloe/musica/README.md#gira) se estrenan al viajar. El patio comienza con *Salsa de esquina*, Siloé con *Verbena de barrio*, Alameda con [Son de galería](../../arte/audio/siloe/musica/E-Son-de-galeria.mp3) y San Antonio con [Luna del mirador](../../arte/audio/siloe/musica/F-Luna-del-mirador.mp3). También puedes poner *Salsa caricaturesca*. [Escuchar los temas de Siloé](../../arte/audio/siloe/musica/README.md).

La elección se recuerda por barrio y se comparte entre juegos. En sapo libre la mesa selecciona el ambiente y la música del barrio correspondiente, mientras conservas la vista de tu patio. [Escuchar los tres ambientes sin música](../../arte/audio/siloe/Ambientes.mp3).

La música baja al apuntar y durante el vuelo, los golpes y las reacciones. Al terminar las cinco rondas suena un remate distinto para victoria, derrota o empate. [Escucha los tres remates en ese orden](capturas/sonido/Remates.mp3). En la pausa puedes preescuchar la música mientras los efectos y la partida siguen detenidos.

Ajusta **Golpes**, **Grada**, **Ambiente** y **Música** por separado. **Silenciar todo** conserva los niveles de cada canal. Al reanudar o regresar al patio se guardan en el dispositivo. El juego conserva el volumen del sistema.

## Animación de la grada

[Don Efra y La Caleña en Blender](../../arte/blender/cancha-siloe/Pareja-Siloe.blend) · [Lámina de cuerpo entero](Assets/Resources/Pareja.png)

Los dieciséis personajes tienen 13 huesos cada uno. Se animan los dos contrincantes
en la tarima y los cuatro espectadores en la cancha. Don Efra y La Caleña ocupan los lugares libres
y miran hacia el centro. La sombra pertenece al puesto. Los dos nuevos cuerpos
usan las pupilas de su dibujo y el material anima los párpados. Sus gestos
corporales usan los seis movimientos de Blender. Cada personaje dispone de dos variantes por reacción y una entrada de percusión.

Para exportar las poses guardadas de la pareja desde la raíz del repositorio usa

```powershell
& 'C:\Program Files\Blender Foundation\Blender 5.3\blender.exe' -b --factory-startup arte/blender/cancha-siloe/Pareja-Siloe.blend --python-exit-code 1 --python arte/blender/cancha-siloe/animar_grada.py -- --pareja --exportar
```

### Cuatro espectadores originales

[Escena articulada en Blender](../../arte/blender/cancha-siloe/Grada-Siloe.blend) · [Reproductor en Unity](Assets/Grada.cs)

[Ver los gestos en el teléfono](capturas/gestos/Gestos-Siloe.mp4) · [Editar las capas en Krita](../../arte/krita/grada/README.md)

La versión actual añade tres poses por espectador. Se sustituye la lámina completa durante un intervalo del movimiento del esqueleto. Las manos y los gestos de la boca son dibujos por pose. Los párpados y la mirada se controlan en el material.

| Momento aproximado | Reacción |
| --- | --- |
| 4 s | [El Flaco y Don Gilberto celebran una embocinada](capturas/gestos/Embocinada.png) |
| 6,5 s | [El Mono y Doña Marleny festejan la mecha de La Caleña](capturas/gestos/Mecha.png) |
| 10,5 s | [Se lamenta un tiro corto](capturas/gestos/Lamento.png) |
| 17 s | [Los cuatro celebran una moñona](capturas/gestos/Monona.png) |

Los fotogramas proceden de la grabación sin audio del 2201117TL. Durante la prueba se enviaron gestos de lanzamiento por ADB para reproducir los tiros en el juego instalado.

[Ver la primera versión de la grada](capturas/grada/Reacciones.mp4) · [Fotograma de la moñona](capturas/grada/Monona.png)

La grabación del 2201117TL incluye una embocinada y una moñona. Se conservó el vídeo que entregó Android, sin audio ni retoques. El fotograma procede de ese vídeo.

Las ilustraciones originales se apoyan en cuatro mallas con relieve, cada una con 13 huesos. Se animan las rodillas, el torso, la cabeza y los brazos. Unity reproduce las poses a partir de las muestras de Blender a 24 FPS, interpola los movimientos y añade parpadeos y mirada. La orientación de las ilustraciones está pensada para las cámaras del patio y de tiro.

| Momento | Qué hace la grada |
| --- | --- |
| Espera y puntería | Respira a distintos ritmos, se inclina y sigue el vuelo. |
| Mecha o embocinada | Festeja la pareja del tirador y se sorprende la otra. |
| Moñona | Celebran los cuatro con distinta altura y retraso. |
| Tiro corto o lateral fuera de la caja | Los seguidores del tirador se lamentan y los otros asienten. |
| Choque, madera o borde sin puntuar | Se alternan sorpresa y lamento. |
| Greda | Los seguidores asienten. La mano se decide tras el segundo tiro. |

Los puestos de El Flaco y Don Gilberto apoyan al jugador. Los de El Mono y Doña Marleny apoyan al rival. El retrato de quien suma puntos se agranda brevemente. El juego mantiene el primer plano del impacto antes de abrir el encuadre. La pausa congela la actuación.

Para ajustar las animaciones en Blender selecciona la escena **02 · Vista de tiro** y usa los marcadores de la línea de tiempo para localizar los seis movimientos. Conserva los nombres de los huesos, la topología y los intervalos de los clips. Para volver a exportar las poses guardadas, ejecuta desde la raíz del repositorio con Unity cerrado.

```powershell
& 'C:\Program Files\Blender Foundation\Blender 5.3\blender.exe' -b --factory-startup arte/blender/cancha-siloe/Grada-Siloe.blend --python-exit-code 1 --python arte/blender/cancha-siloe/animar_grada.py -- --exportar
```

El comando actualiza `GradaAnimada.bytes`. Para reconstruir los esqueletos desde cero se usa el archivo fuente `Cancha-Siloe.blend` y se omite `-- --exportar`. Ese proceso reemplaza la copia articulada. Conviene guardar antes los ajustes manuales por separado.

## Lanzamiento y colisiones

[Vista de apuntado](capturas/colisiones/guia.png) · [Entrada al bocín](capturas/colisiones/bocin.png) · [Rebote y mecha](capturas/colisiones/mecha.png) · [Final tras el choque](capturas/colisiones/final.png)

La guía marca el destino en el plano de greda antes de los rebotes. El punto rojo avisa que parte del disco saldría de la zona útil. La trayectoria inicial usa la misma parábola para la guía y el lanzamiento. Tras soltar, la simulación avanza en pasos de 1/240 s. La greda frena por fricción, la madera devuelve el disco hacia la caja y el borde metálico lo desvía hacia fuera. Los choques reparten el impulso entre los discos. La cámara, las partículas y los sonidos sintetizados responden al primer contacto.

La simulación es de estilo arcade. Usa un radio de 66,4 mm y el plano de 30° del modelo de Blender. Para ayudar a embocinar se centra un tiro a 43 mm o menos del centro del bocín libre. La mecha se evalúa al contacto inicial comparando el disco con los triángulos de papel. La ayuda de centrado sigue activa al apagar la guía. Los discos se mantienen paralelos a la caja al aterrizar. Las salidas se retiran y un disco encajado permanece dentro del bocín.

### Verificación

La compilación ejecuta [PruebasTiro](Assets/Editor/PruebasTiro.cs) antes de generar el APK. Verifica los cuatro papeles, la moñona, el bocín ocupado, el marco, el respaldo, los tiros cortos y la separación final de 1.500 pares de lanzamientos reproducibles. Repite un choque a 15, 20, 30, 60 y 120 FPS y exige que cada disco termine a menos de 0,1 mm de su posición a 30 FPS.

[PruebasGrada](Assets/Editor/PruebasGrada.cs) comprueba el reparto de reacciones según el resultado y el tirador. Carga los once esqueletos, revisa las parejas de la tarima y verifica la rotación de la grada en ambos barrios. También mide el salto de El Flaco y comprueba el regreso al reposo del grupo original.

En el 2201117TL, la partida de prueba con colisiones terminó 15 a 9. En la segunda ronda el disco rebotó desde la madera hacia la greda. En la quinta se canceló un arrastre corto y luego la rival golpeó el disco del jugador. El registro de Unity identificó el choque y el marcador conservó los puntos de la mecha anterior. La batería marcó 43 °C durante la prueba. Queda por evaluar el sonido por oído en el teléfono.

## Prueba del 17 de diciembre de 2026

Capturas anteriores del 2201117TL con Android 13, sin retoque. En esa versión Android guardaba la pantalla completa a 1080 × 2400, incluida la barra de estado. La resolución de la tabla corresponde a la superficie que dibuja Unity.

| Variante | Resolución interna | FPS observados en partida | Capturas del teléfono |
| --- | --- | --- | --- |
| Primera | 1080 × 2307 | 20–21 aprox. | [Patio](capturas/1080/inicio.png) · [Tiro](capturas/1080/listo.png) · [Embocinada](capturas/1080/tiro.png) |
| Optimizada | 720 × 1538 | 29,8–29,9 en los primeros intervalos estables | [Tiro](capturas/tiro-720.png) |
| Con colisiones | 720 × 1538 | 29,6–29,9 en muestras de vuelo e impacto tras el arranque | [Guía](capturas/colisiones/guia.png) · [Final](capturas/colisiones/final.png) |
| Grada animada | 720 × 1538 | 28,2–28,9 mientras Android grababa y 29,9 en muestras posteriores de vuelo e impacto | [Vídeo](capturas/grada/Reacciones.mp4) |
| Caras y brazos de Krita | 720 × 1538 | 29,6–29,9 en las muestras de partida grabadas | [Vídeo](capturas/gestos/Gestos-Siloe.mp4) |

En la primera versión de la grada aparecieron excepciones repetidas en `GUI.DoSetSkin` aunque el marcador se veía. La compilación siguiente conserva los tipos de IMGUI y desactiva la eliminación de código nativo del motor, con un coste de unos 6,5 MB en el APK. En la prueba con las nuevas poses, el registro de Unity del proceso del juego no mostró errores ni excepciones. La medición corresponde a una sesión corta en el mismo dispositivo.

En estas versiones anteriores, el registro de Unity promediaba intervalos de unos cuatro segundos e indicaba el estado al final de cada intervalo. Se excluyó el arranque. El menú tiene un límite de 20 FPS y la partida de 30. En la primera prueba se completaron cinco rondas con marcador 15 a 9. Tras actualizar se registraron una embocinada y una mecha en la primera ronda. La batería marcaba 46 °C antes de abrir el primer APK y 44 °C durante la segunda prueba. Son muestras breves de un solo equipo conectado por USB.

La segunda versión limita el ancho de dibujo a 720 en Android, prescinde del suavizado multisample y usa una textura de ruido compartida para arena, greda y madera. Los cambios se probaron juntos. El contorno de los personajes pierde nitidez. La barra de fuerza ahora queda arriba del dedo y las mechas emiten chispas al activarse.

## Editar y compilar

Abre esta carpeta con Unity Hub y el módulo Android Build Support. Abre `Assets/Patio.unity` y pulsa Play con una vista vertical. La escena se monta al iniciar desde `Tejo.Boot`. Para editar la geometría usa [el archivo de Blender](../../arte/blender/cancha-siloe/Cancha-Siloe.blend). El binario de mallas ya viene incluido.

Para regenerar las mallas tras editar la escena **02 · Vista de tiro**, ejecuta el primer comando desde la raíz del repositorio. El exportador reduce biseles durante la exportación sin guardar cambios en el archivo fuente. El segundo comando compila el [APK local](Build/Tejo-Siloe.apk) con Unity cerrado.

```powershell
& 'C:\Program Files\Blender Foundation\Blender 5.3\blender.exe' -b --factory-startup arte/blender/cancha-siloe/Cancha-Siloe.blend --python-exit-code 1 --python prototipo/SiloeUnity/exportar.py
& 'C:\Program Files\Unity\Hub\Editor\6000.3.28f1\Editor\Unity.exe' -batchmode -nographics -quit -buildTarget Android -projectPath "$PWD/prototipo/SiloeUnity" -executeMethod BuildSiloe.Android -logFile "$PWD/prototipo/SiloeUnity/compilar.log"
```

El paquete `co.juegosdecasa.siloe.prueba` usa ARM64, IL2CPP y OpenGL ES 3. El APK se genera localmente y queda fuera de Git. [Bungee](LICENSE-Bungee.txt) se distribuye con licencia OFL.

Para revisar un APK ya generado, ejecuta `./docs/beta/ComprobarApk.ps1` desde la raíz. Usa el SDK de Unity 6000.3.28f1 en Windows. Si está instalado en otro lugar, pasa la ruta de `aapt.exe` con `-Aapt`. Revisa el paquete, los SDK mínimo y objetivo, las bibliotecas ARM64, la actividad de arranque, la orientación, el icono adaptativo y la ausencia de permiso de Internet. Devuelve el código corto de la compilación para el [protocolo de pruebas](../../docs/beta/PRUEBA-JUGADORES.md). No requiere teléfono.

## Alcance y siguiente prueba

La portada y la partida comparten las mallas. La cámara cambia de ortográfica a perspectiva y aparece el fondo pintado. La iluminación se aproxima en el material de Unity. Para presentar el juego usa capturas de la versión correspondiente. Los renders de Blender documentan el estudio de arte.

Los dos jugadores aparecen en el marcador. Los ojos de la grada se completan en el material con coordenadas del atlas original. Si pintas las pupilas en Krita, retira las correspondientes del material para evitar duplicarlas. Los jugadores del marcador conservan los retratos originales.

Antes de ampliar la cancha, probar diez lanzamientos con guía y diez sin ella. Registrar cuántos se salen por exceso de fuerza, si se puede cancelar a tiempo y si se distingue qué mecha se activó. Repetir la medición de fluidez en una sesión prolongada.
