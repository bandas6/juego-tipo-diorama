# De Patio en Patio · Identidad en prueba

[Comparar las propuestas](index.html) · [Portadas](comparativa.png) · [Iconos](iconos.png) · [Borrador de ficha A](ficha-A.png)

Estas tres propuestas propias siguen en evaluación. Los rótulos y los iconos son ilustraciones originales generadas para esta comparación. Los escenarios y los vecinos proceden del juego. Las seis portadas son maquetas renderizadas en el reproductor de Unity para Windows con los controles del mapa ocultos. La beta Android conserva su presentación.

| Propuesta | Qué cuenta | Qué conviene comprobar |
| --- | --- | --- |
| A · La tienda | Una parada de barrio reúne el dado, el dominó y la argolla. | Si se entiende que hay varios juegos y se reconoce el toldo al reducir el icono. |
| B · Rótulo caleño | La letra inclinada y el tejo en vuelo evocan los letreros de verbena. | Si se lee el nombre completo y se identifica el tejo. |
| C · El sapo | Los ojos y la argolla le dan una cara al juego. | Si se recuerda mejor y si la gente espera encontrar solo sapo. |

Probaría primero A como portada. Para la ficha de 1024 × 500 usé los mismos retratos de Don Efra y la Caleña que aparecen en el juego. [La composición](ficha.html) usa los archivos de Verbena del repositorio. Es un borrador de identidad, separado de las capturas de partidas. Los iconos de la galería se simulan con máscaras a 64, 48 y 32 píxeles. El icono adaptativo y la prueba en el lanzador físico quedan para la opción elegida.

## Cómo revisar

Abrir `index.html` localmente y alternar entre Alta, Compacta e Iconos. Tocar el nombre abre el rótulo transparente. Para comparar con jugadores, mostrar una sola variante por vez, alternar el orden y preguntar qué creen que podrán jugar. Después de una partida pedirles que identifiquen el icono entre los tres a 32 píxeles.

Para repetir las capturas desde `prototipo/SiloeUnity` en Windows, ejecutar `.\Verificar.ps1 -Prueba Portadas`. Se generan tres vistas de 480 × 720 y tres de 480 × 1025 en `Logs/Club`, con prefijo `PortadaPatio` y sufijos de altura virtual 600 y 854. La prueba comprueba la carga y la captura, la revisión visual es manual. Los archivos de esta carpeta quedan fuera del APK.
