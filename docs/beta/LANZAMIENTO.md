# De Patio en Patio · prueba cerrada en Google Play

El nombre visible de la beta USB es **De Patio en Patio**. La [tienda de barrio y el sapo de latón](identidad-patio/README.md) identifican la versión de prueba. La carpeta de Unity, el nombre del APK local y el paquete de pruebas se mantienen por compatibilidad. El alcance recomendado para 1.0 termina en la Finca del Telar. El siguiente hito es instalar desde Google Play en un perfil nuevo y actualizarlo sin perder progreso. No hay una publicación ni una prueba cerrada iniciada desde este proyecto.

## Qué recibe el jugador

| Entrada | Experiencia | Qué observar en la prueba |
| --- | --- | --- |
| Cali | Siloé, Alameda y San Antonio. Duelos de tejo, sapo y dominó | Encontrar un juego, entender las reglas y retomar una copa |
| Juegos | Tejo, sapo, dominó, billar, parqués, canicas y cucunubá | Empezar sin conocer el mapa. Encontrar otra mesa después de jugar |
| Viajar | Salento, Altagracia, Caldas, Medellín, Cucunubá, Bogotá y Cartagena | Deslizar o saltar al destino. Cartagena se abre directamente. Probar luz automática y fija |
| Mi Patio | Decoración, ampliaciones, recuerdos y colecciones de fichas | Reconocer el premio, encontrarlo después de cerrar y volver a jugar |

El plantel incluye 16 personajes seleccionables y 4 locales. Hay nueve sellos en tres ciudades. Los cinco juegos del local tienen más modalidades y sistemas de progreso. Canicas y cucunubá son duelos de la ruta. La primera versión puede probarse sin compras, anuncios ni cuenta dentro del juego. Evitar prometer modos en línea, guardado en la nube o que todas las mesas estén disponibles en todos los patios.

**Para después del lanzamiento** dejar el camino continuo a Cartagena, nuevas regiones, más juegos y torneos. Si los jugadores confunden Viajar con Juegos, ajustar los accesos antes de ampliar el mapa. Si no vuelven a Mi Patio, comprobar si entienden qué ganaron y dónde verlo. Evaluar en entrevista la [combinación de decoración permanente y anuncios voluntarios](MONETIZACION.md). La beta sigue sin cobros ni anuncios.

## Estado del paquete

[Candidato de Google Play](CANDIDATO-PLAY.md) · `com.bandsoft.depatioenpatio`, código 3, firmado y en revisión en la última consulta de la prueba cerrada Alpha. La cuenta confirmada es **Bandsoft Group** y el correo de soporte es **admin@bandsoft.dev**.

El APK local 726C7CBD de 58 498 201 bytes actualizó la beta del 2201117TL. [Ver el aviso de privacidad del teléfono](../../prototipo/SiloeUnity/capturas/club/Privacidad-Android.png). [Ver arranque en frío de la beta previa](../../prototipo/SiloeUnity/capturas/club/Arranque-Android.png). La beta USB usa `co.juegosdecasa.siloe.prueba`, código de versión 1, ARM64, OpenGL ES 3, Android mínimo 8.0 y [API objetivo 36](https://support.google.com/googleplay/android-developer/answer/11926878?hl=es). La compilación no declara permiso de Internet. El AAB candidato pasó bundletool, la configuración de alineación de 16 KB y la revisión de segmentos ELF de las seis bibliotecas ARM64. El APK pasó zipalign. Falta ejecutar en un [sistema con páginas de 16 KB](https://developer.android.com/guide/practices/page-sizes) y probar los APK entregados por Play. [Auditoría y capturas de la beta](AUDITORIA-UX.md).

Desde la raíz del repositorio, con Unity cerrado, se reproduce el ensayo local con estos comandos.

```powershell
./prototipo/SiloeUnity/Verificar.ps1 -Prueba Navegacion
./prototipo/SiloeUnity/Verificar.ps1 -Prueba Interfaz
./prototipo/SiloeUnity/Verificar.ps1 -Prueba Android
./docs/beta/ComprobarApk.ps1
./prototipo/SiloeUnity/Verificar.ps1 -Prueba Android -EnsayoBundle
./docs/beta/ComprobarBundle.ps1
```

El código de Unity cambia con cada compilación. **No subir Ensayo-local.aab ni el APK USB.** El verificador comprueba el contenido local, no la titularidad, la clave ni la aprobación de Play. Una instalación con otro identificador tendrá datos separados. Conservar la beta USB sin desinstalarla.

## Antes de abrir la prueba

1. Verificar la cuenta personal y el dispositivo si lo solicita la consola. La prueba cerrada se ha configurado para Colombia. El público objetivo son adolescentes desde los 13 años y adultos. Incluir tanto principiantes como jugadores que conozcan los juegos tradicionales.
2. Bandsoft Group creó el juego gratuito en español de Latinoamérica con el identificador `com.bandsoft.depatioenpatio`. El perfil de BuildSiloe.Android prepara el AAB con el código indicado y restablece la beta USB. La clave de carga está protegida en el perfil local de Windows. Guardar claves y contraseñas fuera del repositorio. Usar [Play App Signing](https://developer.android.com/studio/publish/app-signing?hl=es-419). En futuras actualizaciones, validar el AAB y su certificado antes de cargarlo.
3. Revisar el manifiesto y las dependencias finales. Comprobar que los cambios futuros sigan reflejados en [Seguridad de los datos](https://support.google.com/googleplay/android-developer/answer/10787469?hl=es) y revisar los [requisitos de privacidad](https://support.google.com/googleplay/android-developer/answer/10144311?hl=es-es). El enlace a la [política pública](https://bandsoft.dev/de-patio-en-patio/privacidad) ya se guardó en Play Console y queda pendiente de revisión. Confirmar almacenamiento, copias de Android y tratamiento de comentarios. Ver el [texto integrado](privacidad.html) y la [guía de la prueba cerrada](PRUEBA-CERRADA.md).
4. La ficha, la clasificación IARC, los grupos de edad y las declaraciones están guardados. Revisar las licencias de fuentes, música, sonido y arte y contrastar la [galería](PRUEBA-CERRADA.md#galería-de-google-play) con el juego instalado desde Play.
5. Agregar la lista autorizada de participantes y pedir permiso al titular antes de [enviar la versión a revisión](https://support.google.com/googleplay/android-developer/answer/9845334?hl=es). Usar directamente la prueba cerrada Alpha. Cuando esté disponible, probar la descarga de Play, el primer arranque sin permiso de red, la suspensión, una actualización de versión y la conservación de premios en un perfil de prueba. Revisar el informe previo al lanzamiento.

## Prueba cerrada con la cuenta personal indicada

Para una cuenta personal creada después del 13 de noviembre de 2023, Google exige **12 participantes como mínimo inscritos de forma continua durante los 14 días anteriores a la solicitud**. Las pruebas por USB y la pista interna quedan fuera de ese plazo. Una invitación enviada no equivale a una inscripción. [Requisitos y solicitud de acceso a producción](https://support.google.com/googleplay/android-developer/answer/14151465?hl=es-us).

- **Antes del día 1** buscar 25 participantes con [Los primeros del patio](primeros-del-patio/README.md). Con autorización y acceso habilitado, compartir el enlace de participación y comprobar en la consola que hay margen sobre el mínimo. Mantener la lista de correos fuera de Git. Pedir que permanezcan inscritos y jueguen en varias ocasiones. Usar varios tamaños de pantalla, equipos modestos y Android recientes.
- **Días 1 a 3** observar la primera partida sin explicar los controles. Registrar el primer toque, tiempo hasta jugar y dónde se pidió ayuda. Alternar el juego inicial. Preguntar qué esperaban encontrar en Mi Patio.
- **Días 4 a 7** cubrir los siete juegos, rotación donde corresponda, pausa, recuperación de copas, colecciones, ruta de la finca, audio y lectura de noche. Medir calentamiento y estabilidad en sesiones de 20 minutos. [Protocolo de observación](PRUEBA-JUGADORES.md).
- **Días 8 a 14** corregir fallos, repetir los casos afectados al actualizar y recoger motivos de regreso o abandono. Mantener la pista y comprobar la continuidad de los inscritos. Si faltan participantes elegibles, esperar hasta cumplir el mínimo efectivo.
- **Al habilitarse la solicitud** describir en Play Console el reclutamiento y uso reales, comentarios recibidos, cambios hechos y por qué se considera estable. Documentar incidentes pendientes. Esperar la decisión de Google. Obtener la autorización del titular antes de lanzar al público.

### Criterios internos para recomendar la salida

Los siguientes umbrales son metas de producto. Google evalúa la solicitud por separado.

- Cero fallos reproducibles que cierren o bloqueen el juego, borren progreso, impidan salir de una mesa o alteren la puntuación. Actualización probada desde la pista de Play. Solucionar las alertas críticas del informe previo.
- Al menos 8 de cada 10 principiantes comienzan una partida sin ayuda en el primer minuto. Al menos 8 de cada 10 encuentran un segundo juego y saben regresar a Cali. Registrar los denominadores reales.
- Dos personas distintas completan cada juego. Validar el tiro con ambos pulgares, el giro del billar y la legibilidad en pantallas pequeñas. Si una mesa falla, corregirla y repetir antes de ampliar el catálogo.
- Revisar sesiones repetidas, respuesta al audio y rendimiento sostenido. Priorizar los dos problemas más repetidos. Verificar otra vez la ficha, privacidad y datos en la candidata final.

Para cada hallazgo anotar identificador anónimo, compilación, dispositivo y Android, juego, pasos, resultado esperado, resultado obtenido, impacto, corrección y repetición del caso. Separar invitaciones, comentarios reales y ensayos automáticos.
