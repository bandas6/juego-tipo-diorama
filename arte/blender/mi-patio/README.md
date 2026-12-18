# Mi Patio · Estudios de distribución

[Comparar las cuatro maquetas](index.html) · [Lámina conjunta](Comparativa.jpg)

Las cuatro propuestas usan la misma parcela, cámara ortográfica y caja de tejo híbrida de Siloé. El encuadre vertical de 1200 × 1410 permite comparar el espacio disponible por juego. Son renders de Blender 5.3. Solo el tejo se puede jugar en la versión actual de Unity. Los letreros, las zonas de ampliación y los demás muebles sirven para estudiar la distribución.

| Propuesta | Escenario | Juegos representados | Blender |
|---|---|---|---|
| [A · El patio de la abuela](A-Abuela.png) | Corredor, mangos, veraneras y camino de piedra | Tejo, sapo y dominó | [Abrir A](A-Abuela.blend) |
| [B · La esquina](B-Esquina.png) | Estadero de noche con aviso encendido y rocola | Tejo, sapo, billar y dominó | [Abrir B](B-Esquina.blend) |
| [C · El club del barrio](C-Club.png) | Gradas, copa y espacio para ampliar | Tejo, sapo y billar | [Abrir C](C-Club.blend) |
| [D · Mi Patio](D-Mi-Patio.png) | Jardín de A, tienda de B y módulos de C | Dos etapas en una misma parcela | [Abrir D](D-Mi-Patio.blend) |

## Dos etapas de D

En el selector de escenas de Blender, **01 · Primeros juegos** muestra [el patio con tejo y sapo](D-Inicio.png). **02 · Patio completo** muestra [la ampliación](D-Mi-Patio.png). El billar ocupa la parcela con el signo más y el dominó aprovecha el espacio de descanso. Se conservan la cámara, la tienda, el jardín y ambas estaciones iniciales.

Para probar esta dirección en el teléfono, conviene comprobar primero si se distinguen las dos estaciones y si se pueden tocar sin pulsar a los espectadores. Falta diseñar las cámaras de partida, las colisiones y las reglas del sapo. Las zonas de tiro se representan a escala de diorama.

## Edición

Los archivos tienen las texturas de los personajes y la fuente Bungee empaquetadas. En Blender, usar la vista renderizada para ver la iluminación y la transparencia de las láminas. Cada estación se mueve desde su objeto raíz. Los personajes son ilustraciones del proyecto orientadas a la cámara. Los muebles son geometría 3D. Los agujeros y las ranuras de la mesa de sapo se representan visualmente en esta fase.

Para regenerar las maquetas desde la raíz del repositorio, ejecutar con Blender cerrado. El comando reemplaza los archivos de escena y sus renders. Guardar los cambios manuales con otro nombre antes de regenerar.

```powershell
& 'C:\Program Files\Blender Foundation\Blender 5.3\blender.exe' -b --factory-startup --python-exit-code 1 --python arte/blender/mi-patio/crear.py -- --patios ABCD
```

La opción `--boceto` guarda pruebas de menor resolución en `prototipo/SiloeUnity/Logs/Patios`. La opción `--guardar` omite el render.
