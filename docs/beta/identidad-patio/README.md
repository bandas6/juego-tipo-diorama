# De Patio en Patio · La tienda y el sapo

[Comparar las propuestas](index.html) · [Portadas](comparativa.png) · [Iconos](iconos.png) · [Borrador de ficha A](ficha-A.png)

Se eligió **A · La tienda** para el rótulo y el icono de Android. El sapo de **C** saluda desde la franja inferior de la portada y acompaña las siete guías. Con Cámara fija permanece quieto. El primer toque omite la bienvenida y, si se espera, esta termina en 2,15 segundos.

## Prueba de la beta 42EEC70E

[Capturas reales del 2201117TL](../../../prototipo/SiloeUnity/capturas/club/Identidad-Android.png) · Bienvenida, mapa y guía de sapo. Se comprobó que el APK instalado coincide con el compilado por SHA-256. El perfil mostraba nivel 19 y tres partidas en Continuar. Sin errores de Unity ni AndroidRuntime en el registro de la sesión comprobada.

En el arranque en frío se observaron varios segundos de fondo oscuro antes del primer cuadro de la tienda. Conviene medir por separado el inicio de Unity y la carga del mapa antes de publicar. La revisión del icono incluyó el manifiesto y las capas generadas. Falta comprobar el recorte en la pantalla de inicio del dispositivo.

## Comparación original

Los rótulos y los iconos son ilustraciones originales generadas para esta comparación. Los escenarios y los vecinos proceden del juego. Las seis portadas son maquetas renderizadas en el reproductor de Unity para Windows con los controles del mapa ocultos. La beta utiliza solo los elementos elegidos.

| Propuesta | Qué cuenta | Qué conviene comprobar |
| --- | --- | --- |
| A · La tienda | Una parada de barrio reúne el dado, el dominó y la argolla. | Si se entiende que hay varios juegos y se reconoce el toldo al reducir el icono. |
| B · Rótulo caleño | La letra inclinada y el tejo en vuelo evocan los letreros de verbena. | Si se lee el nombre completo y se identifica el tejo. |
| C · El sapo | Los ojos y la argolla le dan una cara al juego. | Si se recuerda mejor y si la gente espera encontrar solo sapo. |

Para la ficha de 1024 × 500 usé los mismos retratos de Don Efra y la Caleña que aparecen en el juego. [La composición](ficha.html) usa los archivos de Verbena del repositorio. Es un borrador de identidad, separado de las capturas de partidas. Los iconos de la galería se simulan con máscaras a 64, 48 y 32 píxeles. El icono adaptativo de la beta usa el original A sobre un fondo turquesa.

## Cómo revisar

Para probar la integración real, ejecutar `.\Verificar.ps1 -Prueba Navegacion` desde `prototipo/SiloeUnity`. Revisar `RutaPortada`, `RutaInicio` y `GuiaJuego0` a `GuiaJuego6` en `Logs/Club`. La prueba cubre la salida con un toque y por tiempo, el encuadre del mapa y la apertura y cierre de las guías.

Abrir `index.html` localmente y alternar entre Alta, Compacta e Iconos. Tocar el nombre abre el rótulo transparente. Para comparar con jugadores, mostrar una sola variante por vez, alternar el orden y preguntar qué creen que podrán jugar. Después de una partida pedirles que identifiquen el icono entre los tres a 32 píxeles.

Para repetir las capturas desde `prototipo/SiloeUnity` en Windows, ejecutar `.\Verificar.ps1 -Prueba Portadas`. Se generan tres vistas de 480 × 720 y tres de 480 × 1025 en `Logs/Club`, con prefijo `PortadaPatio` y sufijos de altura virtual 600 y 854. La prueba comprueba la carga y la captura, la revisión visual es manual. Los archivos de esta carpeta quedan fuera del APK.
