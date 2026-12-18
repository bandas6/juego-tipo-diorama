# De Cali a Bogotá

## Finca del Telar y Patio del Cerro

[Sabana.blend](Sabana.blend) reúne la ladera, los telares, las ovejas, el bus articulado y los cerros, con faroles y puntos de luz para la noche. Para generar el archivo y exportar sus mallas, ejecuta desde la raíz del repositorio lo siguiente.

```powershell
& 'C:/Program Files/Blender Foundation/Blender 5.3/blender.exe' -b --factory-startup --python-exit-code 1 -t 8 --python arte/blender/ruta-vertical/mapas.py -- D --unity --vida --sabana
```

[sabana.py](sabana.py) comparte los materiales y el sistema de coordenadas de la ruta. Genera RutaSabana, CaminoSabana, RutaOvejita y RutaFaroles. Unity identifica las ventanas por el color y la altura, y las lámparas y luciérnagas por el canal alfa. El relieve conserva una sola malla en los tres momentos del día. [Prueba en Android](../../../prototipo/SiloeUnity/capturas/club/Sabana-Android.png).

## Tráfico, plazas y cable

[VidaRuta.blend](VidaRuta.blend) reúne la chiva, una camioneta de naranjas, el mensajero, el cafetero, la florista, el puesto de tinto y la mariposa. El archivo sirve para editar las piezas. Los recorridos y el paso de los vecinos se animan en Unity. La cabina se extrae de la primera de las tres de [RutaNorte.blend](RutaNorte.blend). El pivote está en el punto de suspensión para que pueda balancearse sin separarse del cable.

Desde la raíz, la primera orden regenera el inventario y sus siete mallas. La segunda exporta el relieve del norte, la curva y la cabina. Al omitir `--solo-malla` también se regenera el archivo de Blender de la zona norte.

```powershell
& 'C:/Program Files/Blender Foundation/Blender 5.3/blender.exe' -b --factory-startup --python-exit-code 1 -t 8 --python arte/blender/ruta-vertical/mapas.py -- D --unity --vida
& 'C:/Program Files/Blender Foundation/Blender 5.3/blender.exe' -b --factory-startup --python-exit-code 1 -t 8 --python arte/blender/ruta-vertical/mapas.py -- D --unity --norte --solo-malla
```

En [vida.py](vida.py), el color guarda la luz pintada y el canal alfa identifica piernas (11 y 12), brazos (17 y 18), vapor (13 a 15) y alas (16). [VidaRuta.shader](../../../prototipo/SiloeUnity/Assets/Resources/VidaRuta.shader) mueve esos grupos en coordenadas locales. [VidaRuta.cs](../../../prototipo/SiloeUnity/Assets/VidaRuta.cs) sitúa los elementos en la misma maqueta que los anfitriones. Las ocho mallas ocupan 203 036 bytes antes de la compresión de Unity, incluida la cabina que se retiró de la malla común.

## Mapa elegido para Unity

[De patio en patio con el puente rojo](RutaD.blend) combina el terreno de D y la estructura de C. Los originales A a D siguen disponibles para comparar. La cámara del juego recorre la misma carretera que el campero, con un encuadre adaptado al espacio sobre los controles. Las señales táctiles se dibujan en Unity. El puente, el río, los cafetales y el pueblo son geometría 3D.

Para regenerar la variante jugable desde la raíz del repositorio, ejecuta el comando siguiente. Se sobrescriben `RutaD.blend` y los tres recursos `RutaD.bytes`, `CamperoD.bytes` y `CaminoD.bytes`. Las cuatro propuestas y sus vídeos quedan intactos.

```powershell
& 'C:/Program Files/Blender Foundation/Blender 5.3/blender.exe' -b --factory-startup --python-exit-code 1 -t 8 --python arte/blender/ruta-vertical/mapas.py -- D --unity
```

[Implementación y pruebas de navegación](../../../docs/RUTA-VERTICAL.md)

## Comparador original

[Deslizar el mapa](Comparar.html) · [Comparar los recorridos en vídeo](Recorrido.mp4) · [Ver las cuatro vistas generales](Comparacion.png)

Estas cuatro maquetas de Blender exploran cómo elegir dónde jugar mientras se viaja por Colombia. Reutilizan la ciudad de Cali y la plaza de Salento del proyecto. Las distancias son ilustrativas. El comparador reproduce fotogramas renderizados. Las estrellas y los números ensayan posibles accesos y no representan partidas, premios ni desbloqueos de la beta.

En el navegador, arrastra hacia abajo para salir de Cali y hacia arriba para volver. También puedes usar la barra o reproducir el recorrido. En pantallas pequeñas, cambia de letra durante el viaje para comparar el mismo punto de la animación. En escritorio se ven las cuatro a la vez.

| Propuesta | Qué observar | Archivos |
| --- | --- | --- |
| A · Colombia en miniatura | La carretera sigue el río entre los barrios y los cafetales. ¿Se entiende dónde parar sin más señales? | [Vista](A.png) · [Viaje](A.mp4) · [Blender](A.blend) |
| B · La ruta de los juegos | El camino amarillo une las islas. ¿Los números ayudan a elegir o sugieren un orden obligatorio? | [Vista](B.png) · [Viaje](B.mp4) · [Blender](B.blend) |
| C · Colombia viva | El puente, la cascada y el movimiento lateral de cámara dan profundidad. ¿Es fácil orientarse durante el giro? | [Vista](C.png) · [Viaje](C.mp4) · [Blender](C.blend) |
| D · De patio en patio | Sobre el terreno continuo de A se ven las paradas de B y el atardecer, las aves y las nubes de C. ¿Se distingue Mi Patio de las paradas de barrio? | [Vista](D.png) · [Viaje](D.mp4) · [Blender](D.blend) |

Probaría primero D. Para evaluar la navegación, pediría encontrar Siloé, subir hasta Salento y regresar a Mi Patio sin dar instrucciones sobre el gesto. Antes de convertir las estrellas en botones, reservaría cada una para una parada con un juego real.

## Edición y reproducción

Los archivos de Blender 5.3 incluyen la fuente Bungee. Abren en el fotograma 97. La cámara recorre el mapa del 1 al 193 a 24 fps. Para renderizar la vista general, escribe 217 en el campo de fotograma y pulsa F12. Está fuera del intervalo para que el viaje termine en Salento.

Para reconstruir las maquetas desde la raíz del repositorio, usa PowerShell con Blender 5.3, Node.js y FFmpeg con libx264 y drawtext. Estos comandos **sobrescriben los archivos de las propuestas**. Guarda por separado cualquier edición manual.

```powershell
& 'C:/Program Files/Blender Foundation/Blender 5.3/blender.exe' -b --factory-startup --python-exit-code 1 -t 8 --python arte/blender/ruta-vertical/mapas.py -- ABCD --video
node arte/blender/ruta-vertical/presentar.cjs
```

Sin `--video`, Blender genera los cuatro archivos editables y las imágenes individuales. Para preparar solo el comparador portátil a partir de los vídeos e imágenes existentes, ejecuta `node arte/blender/ruta-vertical/presentar.cjs --solo-html`. La copia autónoma queda en `prototipo/SiloeUnity/Logs/RutaVertical/Cali-Salento.html` junto a los archivos temporales, fuera de Git.

Con Playwright y Chrome disponibles, `node arte/blender/ruta-vertical/verificar.cjs` comprueba la interacción en cuatro tamaños de navegador. Estas pruebas no miden el rendimiento de Unity en un teléfono.
