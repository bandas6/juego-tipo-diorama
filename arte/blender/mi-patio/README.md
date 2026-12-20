# Mi Patio · Estudios de distribución

[Comparar las cuatro maquetas](index.html) · [Lámina conjunta](Comparativa.jpg)

Las cuatro propuestas usan la misma parcela, cámara ortográfica y caja de tejo híbrida de Siloé. El encuadre vertical de 1200 × 1410 permite comparar el espacio disponible por juego. Son renders de Blender 5.3. En Unity se pueden jugar el tejo y el sapo.

## Escenarios de la copa de sapo

[Vista desde la raya en Unity](../../../prototipo/SiloeUnity/capturas/sapo/Barrios-Unity.jpg) · [Detalle de los muebles en Unity](../../../prototipo/SiloeUnity/capturas/sapo/Detalle-Unity.jpg)

| Archivo editable de Blender 5.3 | Escenario | Mueble |
| --- | --- | --- |
| [CopaSiloe.blend](CopaSiloe.blend) | Estadero, rocola, escalera y ladera al atardecer | Clásico |
| [CopaAlameda.blend](CopaAlameda.blend) | Galería con cerchas, toldos y cajones de fruta | Tres en línea |
| [CopaSanAntonio.blend](CopaSanAntonio.blend) | Balcones, veraneras, faroles y campanario sobre la ciudad | Doble |

Las colecciones separan mueble, piso, horizonte, arquitectura y cámara. La cámara **Desde la raya** reproduce el ángulo inicial en vertical. Unity añade los espectadores animados, los dos paños del carril, la raya, el marcador y la argolla. La luz de trabajo de Blender y el cielo del visor son referencias. La exportación hornea el color y la oclusión en los vértices y el material de Unity anima las luces.

Para regenerar las tres escenas desde la raíz del proyecto, usar estos comandos. Cada uno reemplaza el archivo de Blender generado y su recurso de Unity. Guardar las variaciones manuales con otro nombre. Para cambios reproducibles editar [escenarios.py](escenarios.py) o [exportar.py](exportar.py). El origen de los tres escenarios es el anclaje del sapo de D.

```powershell
$blender = 'C:\Program Files\Blender Foundation\Blender 5.3\blender.exe'
& $blender -b --factory-startup --python-exit-code 1 --python arte/blender/mi-patio/exportar.py -- --copa
& $blender -b --factory-startup --python-exit-code 1 --python arte/blender/mi-patio/exportar.py -- --copa --alameda
& $blender -b --factory-startup --python-exit-code 1 --python arte/blender/mi-patio/exportar.py -- --copa --doble
```

## Canchas de tejo y movimiento

Los tres archivos de tejo se suman a la cancha base en Unity. [Siloé](EntornoTejoSiloe.blend) aporta la rocola y las estrellas, [Alameda](EntornoTejoAlameda.blend) los racimos y las baldosas, y [San Antonio](EntornoTejoSanAntonio.blend) la terraza, el horizonte y los balcones. [Comparar las seis vistas de Unity en movimiento](../../../prototipo/SiloeUnity/capturas/sapo/Vida-Barrios.mp4).

Añade `--tejo` después de `--copa` en los tres comandos anteriores para generar estos complementos. La opción `--solo-malla` regenera el recurso de Unity desde el código sin guardar el archivo de Blender. El canal alfa de cada vértice identifica qué partes mueve o ilumina `Barrio.shader`. Las marcas 15 a 22 corresponden a banderines, toldos, ventanas, hojas, faroles, rocola, racimos y bombillas. Las pruebas de Unity comprueban que siga presente la animación principal de cada escena.

## Estudios iniciales

| Propuesta | Escenario | Juegos representados | Blender |
|---|---|---|---|
| [A · El patio de la abuela](A-Abuela.png) | Corredor, mangos, veraneras y camino de piedra | Tejo, sapo y dominó | [Abrir A](A-Abuela.blend) |
| [B · La esquina](B-Esquina.png) | Estadero de noche con aviso encendido y rocola | Tejo, sapo, billar y dominó | [Abrir B](B-Esquina.blend) |
| [C · El club del barrio](C-Club.png) | Gradas, copa y espacio para ampliar | Tejo, sapo y billar | [Abrir C](C-Club.blend) |
| [D · Mi Patio](D-Mi-Patio.png) | Jardín de A, tienda de B y módulos de C | Dos etapas en una misma parcela | [Abrir D](D-Mi-Patio.blend) |

## Dos etapas de D

En el selector de escenas de Blender, **01 · Primeros juegos** muestra [el patio con tejo y sapo](D-Inicio.png). **02 · Patio completo** muestra [la ampliación](D-Mi-Patio.png). El billar ocupa la parcela con el signo más y el dominó aprovecha el espacio de descanso. Se conservan la cámara, la tienda, el jardín y ambas estaciones iniciales.

La [escena inicial en Unity](../../../prototipo/SiloeUnity/README.md#mi-patio--tejo-y-sapo) permite girar el diorama y tocar la cancha o el sapo. Para exportar de nuevo la geometría guardada en el archivo D, ejecutar desde la raíz del repositorio.

```powershell
& 'C:\Program Files\Blender Foundation\Blender 5.3\blender.exe' -b --factory-startup --python-exit-code 1 --python arte/blender/mi-patio/exportar.py
& 'C:\Program Files\Blender Foundation\Blender 5.3\blender.exe' -b --factory-startup --python-exit-code 1 --python arte/blender/mi-patio/exportar.py -- --alameda
& 'C:\Program Files\Blender Foundation\Blender 5.3\blender.exe' -b --factory-startup --python-exit-code 1 --python arte/blender/mi-patio/exportar.py -- --doble
```

El exportador usa la escena 01, hornea luz y oclusión y crea `PatioD.bytes`. Los personajes y los premios se colocan en Unity. Si se mueven los muebles, revisar las posiciones de cámara y los volúmenes táctiles en `EstacionesPatio.cs`, así como los anclajes de `Grada.EnPatio`.

El segundo comando genera `SapoAlameda.bytes` con tres figuras en línea. El tercero genera `SapoDoble.bytes` con una figura sobre el paño y una cabeza empotrada. Las escalas del modelo original son 0,50 para el sapo de Siloé y el inferior de Doble, 0,46 para el centro de Alameda y 0,40 para los de cobre. Las dos mallas alternativas se cargan al seleccionarlas. El identificador 11 de `Barrio.shader` oculta la mesa de Siloé. El resto del patio se comparte.

Para el [duelo de sapo](../../../prototipo/SiloeUnity/README.md#sapo--duelo-de-argollas), `exportar.py` sustituye la tapa de exhibición por una malla con 13 perforaciones de radio 0,092 (11 en Alameda) y perfora dos entradas más en el espaldar, retira la pila de fichas y recoge las patas y el cuerpo de bronce. Añade paño verde, un marco de pino y la puntuación de cada entrada en el frente. Los ajustes se hacen en memoria y conservan la propuesta original en el archivo D. El patio exportado suma 64.791 triángulos. Si cambian los aros o la figura, actualizar también `Argolla.cs` y ejecutar `PruebasSapo.Ejecutar` en Unity.

## Edición

Los archivos tienen las texturas de los personajes y la fuente Bungee empaquetadas. En Blender, usar la vista renderizada para ver la iluminación y la transparencia de las láminas. Cada estación se mueve desde su objeto raíz. Los personajes son ilustraciones del proyecto orientadas a la cámara. Los muebles son geometría 3D. Los agujeros y las ranuras de la mesa de sapo se representan visualmente en esta fase.

Para regenerar las maquetas desde la raíz del repositorio, ejecutar con Blender cerrado. El comando reemplaza los archivos de escena y sus renders. Guardar los cambios manuales con otro nombre antes de regenerar.

```powershell
& 'C:\Program Files\Blender Foundation\Blender 5.3\blender.exe' -b --factory-startup --python-exit-code 1 --python arte/blender/mi-patio/crear.py -- --patios ABCD
```

La opción `--boceto` guarda pruebas de menor resolución en `prototipo/SiloeUnity/Logs/Patios`. La opción `--guardar` omite el render.

## Tablero de parqués

El segundo tablero, `ParquesTradicional.blend`, tiene una cuadrícula de 19 × 19. Las 68 casillas comunes se reparten en cuatro tramos de 17. Cada color tiene cuatro huecos de casa y ocho casillas privadas antes del centro. Los índices 1, 8 y 13 de cada tramo llevan estrella y son seguros. La salida es la primera estrella. En el duelo de dos se usan las esquinas opuestas. El recurso `ParquesTradicional.bytes` tiene 4.414 vértices y 3.050 triángulos.

Para generar solo el tablero tradicional desde la raíz del proyecto, ejecuta `blender -b --factory-startup --python-exit-code 1 --python arte/blender/mi-patio/parques.py -- --tradicional`. En partida, Unity añade las cuatro mascotas desde `Assets/MascotasParques.cs` a los centros de la malla. Los peones de muestra del patio siguen siendo las figuras de madera del tablero rápido.

El generador `parques.py` crea los biseles, los seguros con estrella, las rosetas y los huecos de casa con geometría y color de vértice. El tablero exportado tiene 3.014 vértices y 2.042 triángulos. Los peones de muestra usan las mismas posiciones de salida y de casa que las fichas numeradas de la partida.

`Parques.blend` contiene el tablero pintado y los cuatro peones de muestra. La placa se monta sobre la mesa de Club. En la vista cenital se conserva esa placa de Blender y se proyectan los indicadores y las fichas numeradas desde el motor. La cuadrícula de 13 × 13 ocupa 1,26 m. El primer cuadrante se prolonga por rotación hasta formar el circuito de 44 casillas. Las entradas de cada persona están separadas por 22 posiciones.

Para volver a exportar desde la raíz del proyecto, guarda antes los retoques manuales.

```powershell
blender -b --factory-startup --python-exit-code 1 --python arte/blender/mi-patio/parques.py
```

## Mesa de tres bandas

[`Billar.blend`](Billar.blend) contiene la mesa de Siloé sin troneras, el taco, las tres bolas y una sombra para la vista de Blender. El posible recorrido de las bolas queda dentro del rectángulo de 2,84 × 1,42 m. El paño está a 0,80 m del suelo y la arista interior de la banda a 0,831 m. Las molduras redondeadas llevan el exterior a 3,16 × 1,74 m. El origen queda centrado en el piso y el eje largo es X.

El script [billar.py](billar.py) construye las bandas, las esquinas con estrellas, los rombos de referencia y el sello central. Unity lee la misma malla en el patio y en la partida. El sombreado de [SalonBillar.shader](../../../prototipo/SiloeUnity/Assets/Resources/SalonBillar.shader) distingue el sello a 0,80045 m del paño a 0,80 m. Si cambian esas alturas hay que actualizar el intervalo del material. Las sombras de contacto se calculan con las tres posiciones reales que envía `MuebleBillar`.

[Comparación de los salones en Unity para Windows](../../../prototipo/SiloeUnity/capturas/club/Salones3D-Unity.png). Las tres mesas de [Billar.blend](Billar.blend) comparten el mueble y los puntos de salida. Alameda lleva una naranja y San Antonio una capilla. Cada mesa se exporta con el origen en el centro del piso antes de separarlas para editarlas en Blender.

[Salones.blend](Salones.blend) reúne los interiores de Siloé, Alameda y San Antonio. Cada interior sale de Blender como una malla independiente que se carga al entrar. El público se coloca y anima en Unity. La vista superior oculta a los espectadores y al salón para mantener despejada la mesa.

Para regenerar las mallas y los archivos locales desde la raíz del repositorio, guarda antes cualquier retoque manual del modelo.

```powershell
blender -b --factory-startup --python-exit-code 1 --python arte/blender/mi-patio/billar.py
blender -b --factory-startup --python-exit-code 1 --python arte/blender/mi-patio/salones.py
```

## El local jugable

`Club.blend` contiene las piezas desmontables. `club.py` escribe ocho recursos de Unity y guarda el archivo de Blender. Las fichas y los vasos de muestra se retiran al jugar. Los dos tipos de premio se instancian por barrio. El juego activa los tres banderines según el perfil. En la exportación de la planta D se omite el marcador de ampliación y se deja espacio para la matera junto al perro.

Desde la raíz del repositorio, con Blender 5.3 disponible en la terminal, ejecuta los dos pasos. Vuelven a generar los recursos locales. Guarda aparte cualquier retoque manual a Club antes de regenerarlo.

```powershell
blender -b --factory-startup --python-exit-code 1 --python arte/blender/mi-patio/exportar.py
blender -b --factory-startup --python-exit-code 1 --python arte/blender/mi-patio/club.py
```

El script `ampliaciones.py` genera `Ampliaciones.blend`, el puesto de jugos y la tarima en coordenadas de la planta D. El exportador de la base escribe también las nueve variantes del letrero y marca la copa del árbol, la cabeza y la cola de Firulais para el material animado. Los escenarios de copa conservan sus rótulos propios.

### Pasaporte

Para regenerar cada escenario de viaje en Blender 5.3 se usa el mismo mueble de la copa correspondiente. La ciudad se genera en `viajes.py`. La posición de la cámara de juego se conserva y la presentación se realiza en tiempo real con la misma malla. El cielo y las partes móviles se identifican por vértice en el material Barrio de Unity.

```powershell
foreach ($ciudad in 'Medellin','Bogota','Cartagena') {
    blender -b --factory-startup --python-exit-code 1 --python arte/blender/mi-patio/exportar.py -- --gira $ciudad
    blender -b --factory-startup --python-exit-code 1 --python arte/blender/mi-patio/exportar.py -- --tejo --gira $ciudad
}
blender -b --factory-startup --python-exit-code 1 --python arte/blender/mi-patio/recuerdos.py
blender -b --factory-startup --python-exit-code 1 --python arte/blender/mi-patio/premios_domino.py
```

El entorno de tejo deja libre el carril para la caja y las mechas de la cancha. En el archivo `Recuerdos.blend` la fila superior corresponde al tejo y la inferior al sapo. Se exportan seis mallas independientes para cargarlas solo al abrir la vitrina con el sello obtenido.

En `PremiosDomino.blend` se guardan tres copas de doble seis y tres muestras de paño a escala de la vitrina. Coinciden con los colores de la partida de cada barrio. El selector de Unity sustituye las mallas en los seis soportes existentes y conserva los premios obtenidos al cambiar de pestaña.

La colocación de la mesa, el mueble y los premios está en `PiezasPatio` dentro de `Decoracion.cs`. Las cámaras y las áreas táctiles se definen en `EstacionesPatio.cs`. Las reglas se pueden probar sin representar la escena mediante `PruebasDomino.Ejecutar` en Unity.
