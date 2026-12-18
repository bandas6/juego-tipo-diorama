# Mi Patio · Plan de trabajo autónomo

Ventana autorizada del 18 de diciembre de 2026, desde la 01:05 hasta las 09:05 de Bogotá. El objetivo es dejar una versión jugable de Mi Patio, conservar el perfil y comprobar el resultado en un Android modesto.

## Orden de entrega

1. **El local.** Modelar una mesa de dominó con sillas, una vitrina de madera y seis trofeos. Mejorar la fachada según los barrios conquistados. Mantener los carriles libres y las vistas del tejo y el sapo.
2. **El taller.** Permitir colocar y mover materas y canastas con un dedo, cancelar, deshacer y guardar. Comprobar que al recuperar datos antiguos se respeten los premios y los objetos guardados.
3. **La colección.** Mostrar las copas de tejo y sapo en la vitrina. Indicar la siguiente meta alcanzable y dar acceso a la ruta que corresponde. No conceder premios de prueba al perfil.
4. **Dominó libre.** Partida local de dos personas contra la CPU con 28 fichas, siete por mano, pozo, robo, pase, cierre, resultado y revancha. Usar una variante de casa explícita. Conservar la estética Verbena y distinguir bien los extremos. El dominó no cambia las copas.
5. **Comprobaciones.** Simular manos y cierres, revisar que la CPU solo use información visible y su mano, probar controles en varios formatos verticales, documentar el rendimiento y corregir fallos reproducibles. Repetir las pruebas de tejo, sapo y migración.
6. **Entrega.** Generar las vistas en Unity y compilar con `BuildSiloe.Android`. Instalar con reemplazo en el 2201117TL, serie `4e4e79f2`, paquete `co.juegosdecasa.siloe.prueba`. Se permite cerrar la partida en esta ventana. Conservar datos y volumen. Si Android exige confirmación manual, dejar el APK y continuar las pruebas locales sin insistir ni anular protecciones.

## Seguimiento

Cada revisión empieza por leer el avance de este documento, la bitácora del juego y el estado de Git. Priorizar el primer bloque sin verificar. Si un bloque ya funciona, centrar la revisión en un caso límite pendiente y registrar evidencia. No repetir instalaciones del mismo APK ni iniciar otra compilación si Unity sigue trabajando. Identificar vistas del editor y capturas de Android por separado. Commits locales limitados al alcance del plan. Sin publicación externa, gastos ni cambios en las partidas del usuario para simular progreso.

Cerrar la automatización al completar y verificar el plan, al volver el usuario con otras indicaciones o al terminar la ventana. Si está pendiente únicamente un aviso de instalación, indicarlo en el informe y cerrar el seguimiento.

## Registro

- 01:05 · Se parte de `8bd6126`. Tejo y sapo tienen tres copas por juego. La parcela de ampliación está libre. El guardado del taller contiene un color, dos posiciones, dos tipos de adorno y tres opciones de luz.
- 01:13 · Blender 5.3 exportó Club.blend y ocho recursos. Se retiró el marcador de ampliación del patio D. Los tres banderines dependen de las victorias reales. La mesa desaparece al preparar sapo.
- 01:17 · La posición de cada objeto se almacena aparte de los colores, luces y premios de la versión anterior. Nueve configuraciones posibles entre ambos lados y hasta dos adornos. Deshacer por pasos, cancelar y guardar por separado.
- 01:24 · El reproductor local de Unity comprobó taller, las seis casillas y el acceso al primer requisito disponible. Las pruebas usan perfiles en memoria. Las capturas de la ventana oculta estaban vacías inicialmente. Se corrigió la lectura mediante una textura de cámara y la misma interfaz IMGUI. Solo se activa con PRUEBA_PATIO en la compilación local para Windows.
- 01:26 · Ensayo completo en 480 × 768 y 480 × 1025. Mano contra la CPU con cierre 6 a 30, revancha, navegación con 15 fichas, cadena de 24 y regreso a las rayas de sapo y tejo. [Patio, taller, vitrina con perfil de prueba y partida](../prototipo/SiloeUnity/capturas/club/Mi-Patio-Unity.jpg) y [pantalla corta](../prototipo/SiloeUnity/capturas/club/Domino-Unity.jpg).
- 01:27 · Pruebas de BuildSiloe.Android superadas. 5.000 manos de dominó con 352 cierres y 17 empates. 15 configuraciones de cámara, 96 combinaciones de decoración, 48.000 duelos simulados de tejo con distintas precisiones y pulso, 400 tandas de sapo, 15 duelos de copa de sapo, 240 parejas y pruebas de sonido.
- 01:28 · BuildSiloe.Android terminó correctamente. APK local de 42.438.231 bytes. El manifiesto confirma arm64-v8a y co.juegosdecasa.siloe.prueba. La versión anterior registraba 29,9 fps en Ready en el 2201117TL antes de cerrar la partida.
- 01:29 · Tras cerrar el juego en el dispositivo autorizado se intentó una instalación con reemplazo. Android devolvió INSTALL_FAILED_USER_RESTRICTED (Install canceled by user). La fecha de la instalación permanece en 00:55:13. No se repite el aviso. El rendimiento de la versión nueva y los gestos físicos en Android quedan por verificar tras una instalación aceptada en el dispositivo.
- Cierre anticipado del seguimiento al quedar pendiente la confirmación física. El APK está en `prototipo/SiloeUnity/Build/Tejo-Siloe.apk`, fuera de Git. No se borraron datos ni se cambió el volumen. No se publicaron cambios.
