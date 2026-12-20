# De Patio en Patio · Primera prueba cerrada

Bandsoft Group creó la aplicación gratuita en español de Latinoamérica. El canal elegido es **Prueba cerrada – Alpha**. En la última consulta a Play Console el código 3 figuraba en revisión con una lista de correo ya seleccionada. Confirmar el estado actual y el acceso antes de compartir el enlace. La prueba interna queda fuera del plan.

## Material para Alpha

| Campo | Valor |
| --- | --- |
| Aplicación y desarrollador | De Patio en Patio: Tejo y Sapo · Bandsoft Group |
| Paquete para Play | `com.bandsoft.depatioenpatio` |
| Nombre de la versión en Play Console | 1.0 (3) · Primera prueba cerrada |
| Idioma, tipo y acceso | Español de Latinoamérica, juego, gratuito, sin cuenta dentro del juego |
| Soporte y comentarios | admin@bandsoft.dev |
| Archivo de carga | `prototipo/SiloeUnity/Build/Play/DePatioEnPatio-3-carga.aab` |
| Textos | [Descripción, notas, contacto e invitaciones](FICHA-Y-PRIVACIDAD.md) |
| Identidad | [Icono](identidad-patio/icono-play-512.png) y [gráfico](identidad-patio/ficha-A.png) |
| Privacidad | [Política pública](https://bandsoft.dev/de-patio-en-patio/privacidad) guardada en Play Console. Los siete apartados coinciden con el aviso disponible sin conexión desde Juegos y Ajustes. |

Play reconoció el código 3, la versión 1.0, la API mínima 26, el SDK objetivo 36 y la arquitectura arm64-v8a. La firma de distribución corresponde a Google Play. La clave de carga permanece en Windows. Consultar [firma y verificación](CANDIDATO-PLAY.md) antes de preparar otra versión.

## Galería de Google Play

| 1 · Tejo | 2 · Sapo | 3 · Mi Patio | 4 · Billar |
| --- | --- | --- | --- |
| ![Cancha de tejo](capturas-play/01-TejoCancha.png) | ![Tiro al sapo](capturas-play/02-SapoTiro.png) | ![Mi Patio](capturas-play/03-Patio.png) | ![Bola 8](capturas-play/04-Billar8.png) |
| **5 · Parqués** | **6 · Dominó** | **7 · Canicas** | **8 · Cucunubá** |
| ![Parqués](capturas-play/05-ParquesDados.png) | ![Dominó](capturas-play/06-Domino4.png) | ![Menú de canicas](capturas-play/07-CanicasMenu.png) | ![Cucunubá](capturas-play/08-Cucunuba.png) |

Las ocho imágenes guardadas en la ficha provienen de la beta USB en el 2201117TL. Son PNG verticales de 1080 × 1920 sin recortes, composiciones ni retoques. Al terminar se restauraron los 1080 × 2400 y se comprobó el nivel 19 con tres partidas en Continuar. Falta comparar la presentación con una instalación desde Play.

## Configuración guardada

- Público objetivo de 13 a 15 años, de 16 a 17 y desde 18 años. El resumen de [IARC](https://web.iarcservices.com/terms) mostró 3+ en «Resto del mundo». Esta valoración clasifica el contenido y puede cambiar tras la revisión.
- Categoría Casuales. Etiquetas Billar, Casuales, Deportes, Mesa y Minijuegos. Se aplica el estado de comerciante de Bandsoft Group.
- Juego sin anuncios, cuentas ni acceso restringido. Declaraciones de gobierno, salud y servicios financieros completadas. En [Seguridad de los datos](https://support.google.com/googleplay/android-developer/answer/10787469?hl=es-419) se declaró que el juego no recopila datos ni los comparte con terceros. Revisar si cambia el manifiesto o se integran servicios.
- Alpha se limita a Colombia. La vista previa inicial del código 3 estimó una descarga de 55,6 MB. Mostró tres advertencias y ningún error. La primera fue anterior a la selección de la lista de prueba. Gradle tiene desactivada la ofuscación, por lo que no hay archivo de asignación de ProGuard. Para el tercer aviso se prepararon [símbolos nativos](CANDIDATO-PLAY.md#símbolos-para-diagnóstico). Falta confirmar su carga.

## Antes de abrir Alpha

1. La campaña [Los primeros del patio](primeros-del-patio/README.md) busca reunir a 25 personas. Registrar en una lista privada específica para este juego las cuentas autorizadas para la prueba en Colombia. Mantener los correos fuera del repositorio.
2. En **Probar y publicar → Pruebas → Prueba cerrada → Alpha**, revisar la versión y verificar la lista. El resumen también muestra Google Play Games en PC habilitado. La prueba se diseñó para Android móvil y falta verificar el alcance de esa opción antes de distribuir. Solicitar autorización antes de enviar a revisión, distribuir o compartir el enlace.
3. Cuando se habilite la participación, comprobar las inscripciones reales. El borrador no inicia el plazo. Se necesitan al menos 12 participantes inscritos durante 14 días consecutivos. Seguir el [plan de la prueba cerrada](LANZAMIENTO.md).

## Prueba de la beta USB

La beta 726C7CBD se instaló en el 2201117TL conservando el nivel 19 y tres partidas en Continuar. Desde Juegos se recorrieron los siete apartados de privacidad y se volvió al catálogo. La entrada desde Ajustes y el botón Atrás se comprobaron en el reproductor de pruebas de Unity para Windows a 480 × 720 y 480 × 1025. [Capturas reales del teléfono](../../prototipo/SiloeUnity/capturas/club/Privacidad-Android.png) · [Prueba de Unity](../../prototipo/SiloeUnity/capturas/club/Privacidad-Unity.png)

## Primera instalación desde Play

- Registrar modelo, Android, código, segundos hasta ver la tienda y segundos hasta poder tocar el mapa. Distinguir instalación limpia, reapertura y regreso desde segundo plano.
- En **Juegos → Privacidad**, avanzar y retroceder por los siete apartados. Comprobar correo y fecha. Cerrar y volver desde **Rocola → Ajustes → Privacidad**. Repetir sin conexión.
- Iniciar un duelo, obtener un premio, salir y volver a entrar. Verificar la rotación donde corresponda y que los controles respetan el recorte de pantalla.
- Probar una actualización desde Play cuando haya otra versión. Confirmar progreso y preferencias sobre **el mismo paquete**. Una instalación nueva de Play no hereda el perfil de la beta USB.
- Revisar el informe previo al lanzamiento y los errores reportados. Registrar resultados anónimos con el [protocolo de pruebas](PRUEBA-JUGADORES.md).
