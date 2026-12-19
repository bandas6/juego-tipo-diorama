# De Patio en Patio · borradores para revisar

## Ficha de Google Play

**Nombre actual en la consola** · De Patio en Patio

**Título propuesto para la tienda** · De Patio en Patio: Tejo y Sapo

Ocupa 30 caracteres. Conserva la marca y permite reconocer dos juegos tradicionales desde el título. La variante **Tejo y Sapo: De Patio en Patio** también ocupa 30 y da prioridad a quienes buscan un juego concreto si se corta el título en pantalla. Ninguna variante se ha aplicado. Mantener el nombre corto en el teléfono.

Comparar ambas variantes con jugadores distintos antes de elegir. Mostrar el título junto al mismo icono durante cinco segundos. Preguntar qué esperan jugar, si creen que hay más juegos y qué nombre recuerdan después. Comprobar si la descripción y las primeras capturas dejan clara la variedad. La prueba mide comprensión y recuerdo, sin presuponer volumen de búsquedas ni posición en la tienda. [Límites de la ficha](https://support.google.com/googleplay/android-developer/answer/9859152?hl=es-419) · [Política de metadatos](https://support.google.com/googleplay/android-developer/answer/9898842?hl=es-419)

**Desarrollador público** · Bandsoft Group

**Soporte** · admin@bandsoft.dev

**Paquete** · `com.bandsoft.depatioenpatio`

[Icono PNG de 512 × 512](identidad-patio/icono-play-512.png) · [Gráfico de funciones de 1024 × 500](identidad-patio/ficha-A.png) · [Especificaciones de Google Play](https://support.google.com/googleplay/android-developer/answer/9866151?hl=es-419)

**Descripción breve**

Juega tejo, sapo, dominó, billar, parqués, canicas y cucunubá sin conexión.

**Descripción completa**

En Siloé se oye la mecha. En Altagracia, las argollas golpean el mueble de sapo. Y en la Finca del Telar, la puerta más angosta vale diez puntos. ¿Te le mides?

Desliza el mapa desde Cali hasta Bogotá o entra por Juegos para ir directo a la mesa. Elige entre tejo, sapo, dominó, billar, parqués, canicas y cucunubá.

Practica el lanzamiento, juega contra los rivales del barrio y participa en las copas de Cali. Si te gusta el billar, prueba bola 8, bola 9, carambola libre y tres bandas. En dominó puedes elegir Clásico, Cerrado o Puntas de 5.

Gana recuerdos en el camino y ponlos en Mi Patio. Juega sin conexión y conserva el progreso en tu dispositivo.

**Selección de imágenes para la candidata** · Abrir con la cancha durante un tiro. Después incluir el mapa, el sapo con argollas, una mano de dominó, el billar en horizontal, una partida de parqués, la finca y Mi Patio con un premio conseguido. Capturar el juego real con el idioma, identificador y versión finales. [Referencia de la beta USB](../../prototipo/SiloeUnity/capturas/club/Sabana-Android.png).

## Notas de la versión 1.0 para testers

Prueba siete juegos en tu recorrido por Colombia. Al arrancar, el sapo te acompaña mientras carga el mapa. Puedes consultar las reglas con el signo de interrogación en Juegos. Prueba también cerrar y volver a abrir el juego. Si algo falla, cuéntanos en qué pantalla ocurrió y qué modelo de teléfono usaste.

## Invitación a la prueba cerrada

Te invito a probar De Patio en Patio en Android. Son siete juegos de barrio en una ruta por Colombia. Si quieres participar, abre [enlace de participación] con la cuenta invitada, acepta la prueba y descarga el juego desde Google Play. Por favor, mantén la inscripción al menos 14 días y vuelve a jugar en distintos momentos.

La primera vez elige un juego sin pedir pistas. Después cuéntanos qué te costó encontrar, qué repetirías y en qué momento te dieron ganas de salir. Si algo falla, envíanos el modelo de teléfono, la versión de Android, el juego y los pasos para repetirlo a admin@bandsoft.dev. Evita enviar datos personales o imágenes de otras aplicaciones.

## Política de privacidad de De Patio en Patio

[Política pública de Bandsoft Group](https://bandsoft.dev/de-patio-en-patio/privacidad) · [HTML generado](privacidad.html) · [Fuente incluida en el juego](../../prototipo/SiloeUnity/Assets/Resources/Privacidad.json)

En **Juegos → Privacidad** y **Rocola → Ajustes → Privacidad** se puede consultar el texto completo sin red. Está vigente desde el 18 de diciembre de 2026. El soporte autorizado de Bandsoft Group y su proveedor de correo pueden acceder a las consultas. Se eliminan los mensajes y adjuntos dentro de los 90 días siguientes a la resolución, salvo obligación legal. Aplicar este plazo en el buzón y en cualquier sistema que conserve copias de los mensajes.

Para actualizar, editar el JSON, ejecutar `./docs/beta/ExportarPrivacidad.ps1`, comprobar con `./docs/beta/ExportarPrivacidad.ps1 -Comprobar` y generar otra versión del juego. El servicio `depatio-privacidad` de Cloudflare publica ese mismo HTML en una ruta de bandsoft.dev. La URL está guardada en el borrador de Play Console. Para actualizar la web con autorización, ejecutar `wrangler deploy --config docs/beta/sitio/wrangler.toml` desde la raíz y comprobar la respuesta anónima con `./docs/beta/sitio/ComprobarSitio.ps1`. [Política de Datos de Usuario de Google Play](https://support.google.com/googleplay/android-developer/answer/10144311?hl=es-419).

### Flujos observados en la versión 1.0

| Flujo | Dónde se procesa | Comprobación |
| --- | --- | --- |
| Preferencias, progreso, resultados, monedas, retos y recompensas | En la aplicación y su espacio local de Android | `DatosLocales.cs` y `Respaldo.cs`. Revisar las copias habilitadas por el sistema. |
| Preferencia de movimiento al arrancar | SharedPreferences de la aplicación | `EntradaPatio.java.txt` guarda el ajuste de Cámara fija. |
| Portapapeles | Copiar y Pegar a petición del jugador | `Retos.cs` y `TecladoPostal.cs`. El usuario decide si comparte el código fuera de la aplicación. |
| Correo de soporte | Canal externo del usuario a admin@bandsoft.dev | El juego muestra la dirección. No adjunta archivos ni envía mensajes automáticamente. |
| Distribución y comentarios de Play | Google Play y su consola | Administrar las listas de prueba por separado de la partida. No guardar identidades de participantes en el repo. |

## Revisión previa a la publicación

- Comprobar en el AAB final los permisos, las dependencias de Unity, la configuración de copias de Android y el funcionamiento sin conexión. Verificar que la descripción coincide con la compilación distribuida.
- Revisar los flujos de Google Play, la lista de participantes y el canal de soporte por separado. Completar la [declaración de seguridad de datos](https://support.google.com/googleplay/android-developer/answer/10787469?hl=es) a partir de los flujos reales y la audiencia elegida.
- Mantener direcciones y comentarios privados fuera del repositorio. Revisar la política si se incorporan servicios, anuncios o estadísticas en otra versión.
