# Cali en miniatura

[Cali.blend](Cali.blend) contiene la ciudad de la pantalla inicial del prototipo de Android. Abrir con Blender 5.3 y usar la cámara vertical. La escena es una interpretación libre de Cali para un tablero de juego. Las distancias no son geográficas.

La cámara ortográfica cubre 400 × 580 unidades. Las colecciones separan el cielo, las cuadras, el río, las calles, las tres zonas y el patio. Las mallas tienen color por esquina en el atributo **Tinta**. La propiedad entera **efecto** permite identificar las superficies fijas (0), la iluminación (1), los reflejos del río (2) y el camino de copas (3).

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
