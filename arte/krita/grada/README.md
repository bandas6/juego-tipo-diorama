# Siloé · caras y brazos de la grada

Abre [Reacciones.kra](Reacciones.kra) en Krita. Se usó la versión 5.3.5. La lámina mide 1536 × 1024 píxeles. De izquierda a derecha aparecen El Flaco, El Mono, Don Gilberto y Doña Marleny. Unity refleja a Marleny al colocarla en la cancha.

## Ver y editar una pose

Mantén visibles **Base**, **Recorte** y **Costuras**. Elige una fila de la tabla y deja visibles únicamente sus dos capas de actuación. El recorte usa el modo de fusión Borrar para retirar la silueta del brazo que estaba en reposo. Las costuras completan la ropa que aparece detrás de la mano.

| Estado | Capas de actuación | Ejemplo de juego |
| --- | --- | --- |
| Fiesta | Fiesta caras y Fiesta brazos | [Moñona](../../../prototipo/SiloeUnity/capturas/gestos/Monona.png) |
| Asombro | Asombro caras y Asombro brazos | [La Caleña gana una mecha](../../../prototipo/SiloeUnity/capturas/gestos/Mecha.png) |
| Lamento | Lamento caras y Lamento brazos | [Tiro corto](../../../prototipo/SiloeUnity/capturas/gestos/Lamento.png) |

Para volver a ver el reposo deja solo **Base**. En el archivo de dibujo los blancos de los ojos están vacíos. El material de Unity dibuja las pupilas y los párpados en las posiciones del atlas. Conserva la posición y el tamaño de los ojos al retocar la cara.

## Llevar un ajuste a Unity

Guarda el archivo de Krita y exporta la pose elegida como PNG transparente en [Resources/Poses](../../../prototipo/SiloeUnity/Assets/Resources/Poses). Usa el nombre exacto de la primera columna y conserva el lienzo completo. El reposo está en el archivo separado `Resources/grada.png`.

En [Grada.cs](../../../prototipo/SiloeUnity/Assets/Grada.cs), `Laminas.Dibujo` controla cuándo entra y sale cada dibujo. Los gestos se activan en tiempo de ejecución. El archivo de Blender contiene los movimientos del esqueleto y la ilustración de reposo.

## Fuentes de dibujo opcionales

Los trazos originales de las capas nuevas se conservan en `tinta.cjs`. Para preparar un OpenRaster a partir de los trazos, usa Node con sharp 0.33.5 y jszip 3.10.1 disponibles y ejecuta `node capas.cjs` desde esta carpeta. El resultado queda en `prototipo/SiloeUnity/Logs/gestos/Grada.ora`. Abrirlo en Krita permite crear otra versión sin modificar el maestro.

Para preparar tres copias temporales de la versión guardada en Krita ejecuta `node capas.cjs --exportar` con jszip disponible. En cada copia se selecciona un par de capas diferente. Abre las copias en Krita para exportarlas. La generación de copias mantiene intactos el maestro y los PNG del juego.
