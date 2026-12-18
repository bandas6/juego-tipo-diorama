# De Patio en Patio · Primera prueba interna

La creación de la aplicación en la cuenta **Bandsoft Group** queda a cargo del titular. La preparación local no crea un borrador remoto, no envía invitaciones ni habilita descargas. La beta USB y la prueba interna tienen paquetes y datos independientes.

## Material que hay que revisar

| Campo | Valor propuesto |
| --- | --- |
| Aplicación y desarrollador | De Patio en Patio · Bandsoft Group |
| Paquete para Play | `com.bandsoft.depatioenpatio` |
| Versión y nombre de la versión interna | 1.0 (3) · Privacidad y primer arranque |
| Idioma, tipo y acceso | Español de Latinoamérica, juego, gratuito, sin cuenta dentro del juego |
| Soporte y comentarios | admin@bandsoft.dev |
| Archivo de carga | `prototipo/SiloeUnity/Build/Play/DePatioEnPatio-3-carga.aab` |
| Textos | [Descripción, notas, contacto e invitaciones](FICHA-Y-PRIVACIDAD.md) |
| Identidad | [Icono](identidad-patio/icono-play-512.png) y [gráfico](identidad-patio/ficha-A.png) |
| Privacidad | [HTML autónomo](privacidad.html) y aviso completo dentro de Juegos y Ajustes. Queda publicar el HTML y comprobar su URL pública. |

## Preparar un borrador

1. En [Play Console](https://play.google.com/console/), comprobar la cuenta. El titular debe [crear la aplicación](https://support.google.com/googleplay/android-developer/answer/9859152?hl=es-419) y revisar las declaraciones y los acuerdos que presente Google. Revisar el nombre de paquete antes de la primera subida.
2. Abrir la pista **Prueba interna**, crear una versión y revisar [Play App Signing](https://developer.android.com/studio/publish/app-signing?hl=es-419). Para una primera publicación, se propone que Google custodie la clave de firma de la aplicación. La clave local corresponde a la carga. No subir el almacén, el archivo DPAPI ni otros secretos.
3. Seleccionar solo el AAB firmado de la tabla. Confirmar que la consola reconoce el paquete, la versión 1.0 y el código 3. Revisar advertencias, dispositivos compatibles, API y bibliotecas. Pegar las notas de la ficha y guardar como borrador. No iniciar el lanzamiento sin autorización.
4. Acordar una lista privada de 3 a 5 personas para empezar. Configurar la dirección de comentarios y revisar elegibilidad y permisos. El límite del segmento es de 100 participantes. El propietario decide cuándo distribuir y compartir el enlace con los invitados. [Ayuda de pruebas internas y cerradas](https://support.google.com/googleplay/android-developer/answer/9845334?hl=es-419).
5. Antes de pasar a la prueba cerrada, completar los apartados de contenido, clasificación, edades, anuncios, acceso, seguridad de los datos y la ficha definitiva. Google exime del formulario de [Seguridad de los datos](https://support.google.com/googleplay/android-developer/answer/10787469?hl=es-419) a las aplicaciones activas exclusivamente en la pista interna. Comprobar también los [requisitos de privacidad](https://support.google.com/googleplay/android-developer/answer/10144311?hl=es-419).

## Prueba de la beta USB

La beta 726C7CBD se instaló en el 2201117TL conservando el nivel 19 y tres partidas en Continuar. Desde Juegos se recorrieron los siete apartados de privacidad y se volvió al catálogo. La entrada desde Ajustes y el botón Atrás se comprobaron en el reproductor de pruebas de Unity para Windows a 480 × 720 y 480 × 1025. [Capturas reales del teléfono](../../prototipo/SiloeUnity/capturas/club/Privacidad-Android.png) · [Prueba de Unity](../../prototipo/SiloeUnity/capturas/club/Privacidad-Unity.png)

## Primera instalación desde Play

- Registrar modelo, Android, código, segundos hasta ver la tienda y segundos hasta poder tocar el mapa. Distinguir instalación limpia, reapertura y regreso desde segundo plano.
- En **Juegos → Privacidad**, avanzar y retroceder por los siete apartados. Comprobar correo y fecha. Cerrar y volver desde **Rocola → Ajustes → Privacidad**. Repetir sin conexión.
- Iniciar un duelo, obtener un premio, salir y volver a entrar. Verificar la rotación donde corresponda y que los controles respetan el recorte de pantalla.
- Probar una actualización desde Play cuando haya otra versión. Confirmar progreso y preferencias sobre **el mismo paquete**. Una instalación nueva de Play no hereda el perfil de la beta USB.
- Revisar el informe previo al lanzamiento y los errores reportados. Registrar resultados anónimos con el [protocolo de pruebas](PRUEBA-JUGADORES.md).
- Al pasar a cerrada, quienes participen en ambas pruebas deben salir de la interna antes de inscribirse en la cerrada. El tiempo de la interna no cuenta para el requisito de producción.
