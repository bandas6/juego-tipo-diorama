# Cali en miniatura

[Cali.blend](Cali.blend) contiene la ciudad de la pantalla inicial del prototipo de Android. Abrir con Blender 5.3 y usar la cámara vertical. La escena es una interpretación libre de Cali para un tablero de juego. Las distancias no son geográficas.

La cámara ortográfica cubre 400 × 580 unidades. Las colecciones separan el cielo, las cuadras, el río, las calles, las tres zonas y el patio. Las mallas tienen color por esquina en el atributo **Tinta**. La propiedad entera **efecto** permite identificar las superficies fijas (0), la iluminación (1), los reflejos del río (2), el camino de copas (3), las franjas del toldo personalizable (4) y los faroles de papel (5).

## Plaza de Alameda

[Alameda.blend](Alameda.blend) contiene la galería de la cancha y la canasta de fruta del taller. En Unity, la plaza sustituye los grupos de la tienda, el mobiliario y el árbol. Se conservan la caja, el suelo, las banderas y los puntos de partida del tejo. La malla de Alameda suma 20.762 triángulos y cada canasta 1.580.

```powershell
& 'C:\Program Files\Blender Foundation\Blender 5.3\blender.exe' -b --factory-startup arte/blender/cali/Alameda.blend --python-exit-code 1 --python arte/blender/cali/crear_alameda.py -- --exportar
```

Las piezas **Alameda** y **Canasta** conservan el atributo **Tinta**. Comparten el exportador [malla.py](malla.py) con las piezas de Siloé. Ejecutar el generador sin `--exportar` reconstruye el archivo de Blender y sustituye las ediciones manuales.

## Mi Patio

[Premios.blend](Premios.blend) contiene la matera de girasoles y los nueve faroles. Para exportar los cambios guardados, ejecutar desde la raíz del repositorio.

```powershell
& 'C:\Program Files\Blender Foundation\Blender 5.3\blender.exe' -b --factory-startup arte/blender/cali/Premios.blend --python-exit-code 1 --python arte/blender/cali/crear_premios.py -- --exportar
```

Conservar los nombres **Matera** y **Faroles**. El generador sin `--exportar` reconstruye el archivo y reemplaza la edición manual. [Decoracion.cs](../../../prototipo/SiloeUnity/Assets/Decoracion.cs) reutiliza las mallas en las dos escalas. La vista `VistasSiloe.RevisarPatio` genera pruebas en `Logs/miPatio`. Los pictogramas del taller se exportan con [taller.cjs](../../../docs/diseno/cali-por-zonas/taller.cjs).

## Exportar cambios hechos en Blender

Con Unity cerrado, guardar el archivo editado y ejecutar desde la raíz del proyecto.

```powershell
& 'C:\Program Files\Blender Foundation\Blender 5.3\blender.exe' -b --factory-startup arte/blender/cali/Cali.blend --python-exit-code 1 --python arte/blender/cali/crear_cali.py -- --exportar
```

Se exportan las mallas visibles para render con sus transformaciones. Conservar **Tinta** y aplicar los modificadores antes de exportar. La salida es `prototipo/SiloeUnity/Assets/Resources/Cali.bytes`. Los centros de toque y las etiquetas están en [Ciudad.cs](../../../prototipo/SiloeUnity/Assets/Ciudad.cs). Si cambia la composición, verificar su encaje con `VistasSiloe.RevisarCali` y los controles en el teléfono.

## Reconstrucción desde el generador

La orden siguiente sustituye el archivo de Blender por la composición original y exporta sus datos. Si hay cambios manuales, guardar antes una copia aparte.

```powershell
& 'C:\Program Files\Blender Foundation\Blender 5.3\blender.exe' -b --factory-startup --python-exit-code 1 --python arte/blender/cali/crear_cali.py -- --vista
```

La vista de cámara sin controles se escribe en `prototipo/SiloeUnity/Logs/Cali.png`. Los rótulos se generan con [rotulos.cjs](../../../docs/diseno/cali-por-zonas/rotulos.cjs) a partir de la maqueta aprobada.
