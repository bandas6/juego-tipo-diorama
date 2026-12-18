# El Patio · Siloé

[Comparar cámaras](index.html) · [Abrir archivo en Blender](Cancha-Siloe.blend)

## Público animado

La copia [Grada-Siloe.blend](Grada-Siloe.blend) añade un esqueleto por
espectador. Selecciona la escena **02 · Vista de tiro** y reproduce la línea
de tiempo. Sus marcadores separan los movimientos. En Unity cada personaje
reproduce una secuencia distinta según el tiro, con parpadeo y mirada en
el material. El archivo base conserva las poses originales.

[Exportación y pruebas en Unity](../../../prototipo/SiloeUnity/README.md#animación-de-la-grada)

## Estudio de composición

Estudio de composición con la caja C. Los renders sirven para revisar el
escenario antes de integrarlo en el prototipo. El tamaño del patio y las
distancias se ajustaron para una maqueta. No se diseñaron a escala reglamentaria.

## Abrir y editar

En Blender 5.3, usa el selector de escenas de la barra superior. Pulsa F12
para ver los materiales, las ilustraciones transparentes y las líneas de tinta.
El modo sólido solo sirve para colocar objetos.

- **01 · Patio de Siloé** muestra el diorama completo y el piso de estudio.
- **02 · Vista de tiro** usa una cámara vertical de 960 × 1920 y el fondo
  pintado de Cali. El disco está en el piso para estudiar el encuadre.

Las escenas comparten los objetos del patio. Si mueves la tienda o un personaje,
comprueba ambas vistas. Las imágenes quedan empaquetadas en el archivo.
En la colección 11, cada espectador es un plano independiente con transparencia
y pupilas dibujadas en el material. Los planos tienen orientación fija.
La cámara libre y las reacciones del público requieren trabajo adicional.

## Reproducir

El generador usa el código de la caja en la carpeta hermana y las ilustraciones
del prototipo. Desde esta carpeta, en PowerShell, puedes crear vistas de prueba
sin reemplazar el archivo de Blender.

```powershell
& 'C:\Program Files\Blender Foundation\Blender 5.3\blender.exe' -b --factory-startup --python-exit-code 1 --python crear_cancha.py -- --prueba
```

Para regenerar el archivo y los dos PNG finales, sustituye `--prueba` por
`--final`. Guarda los cambios manuales en otra copia antes de regenerar.
