# Los primeros del patio

[Reproducir las tres piezas y copiar los mensajes](index.html) · [Textos en formato plano](Textos.txt) · [Registro sin datos personales](seguimiento.csv)

Convocatoria orgánica para reunir **25 personas** con Android y Google Play configurado en Colombia. La invitación es a una prueba gratuita de 14 días. Esta carpeta contiene borradores. Se requiere autorización del titular antes de publicar, contactar a participantes o compartir un enlace.

## Propuesta de salida

| Cuándo | Red y pieza | Conversación que queremos abrir |
| --- | --- | --- |
| Día 1 | [TikTok · ¡Mecha!](publicar/01-tiktok-tejo.mp4) · 15 s · [Portada](publicar/01-tiktok-tejo-portada.jpg) | ¿Al bocín o a otra mecha? El sonido del impacto es la pista. |
| Día 2 | [Instagram Reels · ¿Ni una?](publicar/02-instagram-sapo.mp4) · 20 s · [Portada](publicar/02-instagram-sapo-portada.jpg) | Seis tiros sin puntos y un 0 a 80 contra Lucho. Preguntar cómo mejorarían el tiro. |
| Día 3 | [Facebook Reels · ¿Cuál jugás?](publicar/03-facebook-colombia.mp4) · 23 s · [Portada](publicar/03-facebook-colombia-portada.jpg) | Recordar el juego del domingo. Se ven tejo, sapo, bola 8, la ruta y el catálogo de los siete juegos. |

Antes de subir cada pieza, comprobar que esa cuenta recibe mensajes. Usar el MP4 original junto a su portada, conservar el audio y fijar el comentario con la alternativa de correo. Revisar el encuadre en la vista previa de cada red. No se prometen premios, fechas de lanzamiento ni acceso inmediato.

## De la solicitud al primer duelo

1. **Cuando alguien escriba PATIO**, responder por privado con el borrador de [Textos.txt](Textos.txt). Si publica su correo en comentarios, pedirle que lo retire y siga por privado. La cuenta de Google Play se solicita a través de admin@bandsoft.dev con el permiso del interesado para gestionar la prueba. [Privacidad y contacto](https://bandsoft.dev/de-patio-en-patio/privacidad).
2. **En Play Console**, consultar el estado de Alpha antes de enviar invitaciones. En la última consulta la versión estaba en revisión con una lista de otra convocatoria. Mantener esta campaña separada para evitar cambios en otros juegos. Usar una lista específica de De Patio en Patio con las cuentas autorizadas. No registrar nombres ni correos en Git, en el CSV ni en la hoja pública.
3. **Cuando el acceso funcione**, comprobar el recorrido con una cuenta autorizada. Reemplazar el marcador del mensaje por el enlace de participación que muestra Alpha. El interesado acepta la prueba desde la cuenta inscrita e instala el juego desde Play. La beta USB del equipo de desarrollo es independiente.
4. **Tras 48 horas por publicación**, apuntar en el CSV los totales por canal. Evitar duplicar a quien escribe por varias redes. Comparar solicitudes aptas por cada mil reproducciones. Si falta gente, probar el video que atrajo más solicitudes aptas en otra red. Si llegan mensajes pero pocas inscripciones, revisar el acceso y la cuenta elegida antes de difundir más.
5. **Durante la prueba**, consultar las inscripciones en Play Console. Google pide [12 participantes como mínimo inscritos 14 días consecutivos](https://support.google.com/googleplay/android-developer/answer/14151465?hl=es-419) para esta cuenta. Distinguir el interés en redes de las inscripciones verificadas. El día 3 recoger el primer obstáculo y hacia el cierre preguntar qué repetirían. Resumir incidencias y correcciones con el [protocolo de pruebas](../PRUEBA-JUGADORES.md).

## Procedencia y edición

Grabaciones de pantalla de la beta USB 726C7CBD en el 2201117TL. Cada tiro se reproduce a la velocidad del teléfono. El montaje corta entre intentos. Las portadas combinan fotogramas reales, la mascota y el rótulo de la marca. Se incorporaron en edición los textos, la música de la [rocola](../../../arte/audio/siloe/musica/README.md) y efectos del juego sincronizados con los impactos. No se capturó el micrófono.

| Archivo | Música original | Nivel integrado | Pico verdadero |
| --- | --- | --- | --- |
| 01 | Verbena de barrio | −15,6 LUFS | −1,3 dBTP |
| 02 | Salsa caricaturesca | −16,5 LUFS | −2,5 dBTP |
| 03 | Salsa de esquina | −16,8 LUFS | −2,6 dBTP |

Los MP4 tienen 1080 × 1920, 30 fps, H.264 y AAC estéreo a 48 kHz. Las tres portadas JPG tienen el mismo formato vertical.

El montaje reproducible se encuentra en [montar.cjs](montar.cjs). Requiere Node.js con `@napi-rs/canvas` 0.1.100, FFmpeg y los clips originales de este equipo en `prototipo/SiloeUnity/Logs/PrimerosPatio`. Los originales no se incluyen en Git ni en el paquete de publicación. Se conservan sus [huellas SHA-256](fuentes.sha256). Para rehacer las piezas desde la raíz, ejecutar `node docs/beta/primeros-del-patio/montar.cjs` con el módulo disponible. Se puede añadir `01`, `02` o `03` para rehacer solo una. El proceso vuelve a generar los archivos de salida.
