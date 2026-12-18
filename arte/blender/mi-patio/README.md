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

La [escena inicial en Unity](../../../prototipo/SiloeUnity/README.md#mi-patio--tejo-y-sapo) permite girar el diorama y tocar la cancha o el sapo. Para exportar de nuevo la geometría guardada en el archivo D, ejecutar desde la raíz del repositorio.

```powershell
& 'C:\Program Files\Blender Foundation\Blender 5.3\blender.exe' -b --factory-startup --python-exit-code 1 --python arte/blender/mi-patio/exportar.py
& 'C:\Program Files\Blender Foundation\Blender 5.3\blender.exe' -b --factory-startup --python-exit-code 1 --python arte/blender/mi-patio/exportar.py -- --alameda
```

El exportador usa la escena 01, hornea luz y oclusión y crea `PatioD.bytes`. Los personajes y los premios se colocan en Unity. Si se mueven los muebles, revisar las posiciones de cámara y los volúmenes táctiles en `EstacionesPatio.cs`, así como los anclajes de `Grada.EnPatio`.

El segundo comando genera `SapoAlameda.bytes` con la mesa de tres bocas en coordenadas del mismo patio. Cada rana conserva sus ojos y patas al cambiar de escala respecto al plano del paño. Las figuras de cobre usan el 56 % del tamaño de Siloé y la central el 72 %. La malla de Alameda se carga al elegirla y sustituye visualmente al mueble original marcado con el identificador 11 de `Barrio.shader`. El resto del patio se comparte.

Para el [duelo de sapo](../../../prototipo/SiloeUnity/README.md#sapo--duelo-de-argollas), `exportar.py` sustituye la tapa de exhibición por una malla con 13 perforaciones de radio 0,092, retira la pila de fichas y recoge las patas y el cuerpo de bronce. Añade paño verde, un marco de pino y la puntuación de cada entrada en el frente. Los ajustes se hacen en memoria y conservan la propuesta original en el archivo D. El patio exportado suma 64.095 triángulos. Si cambian los aros o la figura, actualizar también `Argolla.cs` y ejecutar `PruebasSapo.Ejecutar` en Unity.

## Edición

Los archivos tienen las texturas de los personajes y la fuente Bungee empaquetadas. En Blender, usar la vista renderizada para ver la iluminación y la transparencia de las láminas. Cada estación se mueve desde su objeto raíz. Los personajes son ilustraciones del proyecto orientadas a la cámara. Los muebles son geometría 3D. Los agujeros y las ranuras de la mesa de sapo se representan visualmente en esta fase.

Para regenerar las maquetas desde la raíz del repositorio, ejecutar con Blender cerrado. El comando reemplaza los archivos de escena y sus renders. Guardar los cambios manuales con otro nombre antes de regenerar.

```powershell
& 'C:\Program Files\Blender Foundation\Blender 5.3\blender.exe' -b --factory-startup --python-exit-code 1 --python arte/blender/mi-patio/crear.py -- --patios ABCD
```

La opción `--boceto` guarda pruebas de menor resolución en `prototipo/SiloeUnity/Logs/Patios`. La opción `--guardar` omite el render.
