# El zaguán de Inés en Blender 5.3

[Escena de la calle y el patio](TejoViajeSalento.blend) · [Inés y Nico articulados](../cancha-siloe/Grada-Salento.blend) · [Lámina original](../../krita/grada/Salento.png) · [Diseño y referencias regionales](../../../docs/PATIOS-DE-LA-RUTA.md)

La calle es una interpretación de Salento. El taller azul, la panadería, la cafetería y el campero se construyeron para el juego. La escena tiene dos cámaras, **Calle de los balcones** y **Desde la raya**. La caja, las mechas, la arena y los personajes se incorporan en Unity. El archivo de Blender contiene el entorno del duelo. Las capturas de Unity permiten juzgar la escena completa.

El eje central del taller queda libre para el paso de la cámara. La fachada está a 5,64 m detrás del centro de la caja. La cámara arranca en la calle a 15 m y llega a la raya a 4,65 m. En Unity, `Salento.cs` adapta el encuadre a la altura útil. Con Cámara estable el jugador cambia de vista al tocar la puerta. Los dos encuadres comparten la misma malla con iluminación de vértices y 30 563 triángulos.

## Regenerar desde la raíz del repositorio

Usar Blender 5.3 y Node con Playwright y Chrome disponibles. La fuente de las dos figuras es una lámina original generada con la herramienta de imágenes a partir de la referencia de estilo del proyecto. El recorte de cada figura ocupa una mitad de 627 × 1254. Cada cuerpo tiene 13 huesos. Los anclajes de los ojos están en `Grada.cs`.

```powershell
$blender = 'C:\Program Files\Blender Foundation\Blender 5.3\blender.exe'
node arte/krita/grada/alameda.cjs --salento
& $blender -b --factory-startup --python-exit-code 1 --python arte/blender/cancha-siloe/animar_grada.py -- --salento
& $blender -b --factory-startup --python-exit-code 1 --python arte/blender/mi-patio/exportar.py -- --tejo --gira Salento
& $blender -b --factory-startup --python-exit-code 1 --python arte/blender/mi-patio/exportar.py -- --rotulo-salento
.\prototipo\SiloeUnity\Verificar.ps1 -Prueba Navegacion
```

El exportador parte de `D-Mi-Patio.blend` para compartir tipografía y materiales. Las geometrías generadas se guardan en `Assets/Resources` como `TejoViajeSalento.bytes`, `SalentoAnimado.bytes` y `AvisoPatio9.bytes`. La campana se sintetiza en el canal de efectos. Las reacciones sin palabras reutilizan los bancos de Doña Luz y Toto. Inés y Nico están reservados para esta visita. Los dieciséis personajes seleccionables conservan sus índices.
