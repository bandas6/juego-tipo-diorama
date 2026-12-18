# Beta de Juegos de Casa · Jornada del 18 de diciembre de 2026

Inicio 01:41 y límite 09:41 de Bogotá, o antes si el usuario regresa. Este plan sustituye el cierre de la jornada previa. Base 5915da7, instalada previamente en el S22 Ultra. El usuario pidió avanzar en **todo** el plan mientras está fuera. Revisión cada 30 minutos en este hilo si el equipo y Codex siguen activos. El objetivo es entregar incrementos jugables verificables en cada revisión.

## Cola de trabajo

Continuar con los siguientes puntos pendientes en orden. Los horarios son orientativos. Aprovechar cualquier tiempo libre para adelantar el siguiente punto. Conservar los tres juegos, las seis copas y el progreso. Registrar cada bloque con pruebas y limitaciones.

1. Crecimiento y economía. Tres versiones de Mi Patio con módulos originales de Blender. Monedas locales por terminar partidas, reputación, XP, objetivos del día, logros y mejoras visibles. Sin compras reales. Personalizar el nombre y el ambiente, proteger perfiles anteriores. Comprobar las tres etapas en Unity.
2. Vida del patio. Visitantes según reputación y protagonistas en movimiento, conversación por gestos, ambiente de día, tarde y noche, animaciones de perro y árboles, clientes alrededor de la mesa. No tapar zonas de tiro ni duplicar personajes. Medir y reducir el coste de las animaciones.
3. Juego local. Dos personas en el mismo teléfono en tejo y sapo, marcador y aviso de cambio de turno. Mantener modo CPU, resultados, tono y físicas. Sin manipular copas. Probar ida, vuelta, empate y revancha.
4. Dominó. Completar variante por parejas de cuatro, visibilidad de turnos y manos privadas, salida, cierre, animaciones de colocación, reacciones, muebles, estilos de IA y copas por barrio con reanudación y premios cosméticos. Validar por simulación y partidas con controles reales.
5. Preparación de beta. Tutoriales interactivos cortos y omitibles en cada juego, ayuda accesible, calidad ajustable, icono y arranque originales, copia de respaldo local y recuperación comprobada. Mantener el nombre provisional. Probar en varias alturas y comprobar sesiones largas en el reproductor.
6. Retos y visitas. Primero códigos locales de reto reproducibles con semilla, validación e importación de una vista del patio de un amigo sin datos privados. Después prototipo local de salas, partidas y clasificación con pruebas de dos clientes si hay tiempo. No publicar ni enviar códigos. Diferenciar lo que funciona sin servidor de lo que requeriría infraestructura.
7. Expansión. Priorizar un primer billar de tres bandas jugable en el patio con física y pruebas, seguido por parqués si queda tiempo. Para otras ciudades y juegos avanzar en contenido modular real dentro del alcance y documentar lo pendiente. Evitar accesos ficticios o botones de relleno.
8. Verificación final desde las 09:05. Compilar APK definitivo, revisar límites y regresiones, guardar capturas reales de Unity o Android identificadas, documentar qué se puede jugar y qué queda pendiente. Preparar protocolo de prueba para 30 personas sin contactar a nadie. No simular resultados humanos ni publicar nada.

## Criterios de cada entrega

- Revisar Git y este registro. No tocar README.md raíz, documentos de concepto y roadmap ya modificados, prototipo web ni archivos ajenos. Trabajar en la rama local. No hacer push.
- En prototipo/SiloeUnity, usar BuildSiloe.Android con Unity 6000.3.28f1. Para pruebas de interfaz usar VistasSiloe.PruebaEscritorio en Win64 y Logs/Ensayo/Patio.exe oculto con -batchmode -force-d3d11 -noaudio -screen-fullscreen 0 -screen-width 480 -screen-height 1025 y 768. Las capturas quedan en Logs/Club. Comprobar los logs y no ejecutar dos Unity simultáneamente. No guardar binarios de compilación, regeneraciones de espacios en metadatos ni perfiles de prueba en Git.
- El S22 Ultra de la última instalación no está conectado al inicio. No sustituirlo por otro teléfono ni insistir con avisos de instalación. Dejar el APK local preparado aunque no haya dispositivo. No afectar partidas, ajustes ni volumen.
- Si un servicio, aprobación o dispositivo bloquea un bloque, avanzar en los demás. No inventar resultados ni afirmar que se ha lanzado la beta.

## Registro

- 01:41 · Inicio en 5915da7. La versión anterior del S22 contiene el dominó individual y las seis copas. Se trabaja primero en la economía y los tres niveles.
- 01:47 · Economía y ampliaciones integradas. 10/14/20 monedas al perder, empatar o ganar, +10 por la primera partida diaria en cada juego, +15 por el primer triunfo de cada juego, +30 por una copa. Fama de 1 al terminar o 3 al ganar, más 5 por una copa. Las ampliaciones cuestan 75 y 220 monedas y requieren 5 y 25 de fama. Precios provisionales. La fama se conserva. Se corrigió la migración de perfiles antiguos y se comprobó que recargar la liga conserva el saldo gastado.
- 01:49 · Se probaron los tres niveles y los cambios de nombre y ambiente. Hay nueve letreros de Blender y tres ambientes. El mango, Firulais, la barra y el escenario tienen animación. Los clientes aparecen desde 2 de fama y con las ampliaciones. Los dos vecinos junto al dominó gesticulan entre ellos. Queda animar una partida de exhibición moviendo las fichas. Se comprobó en Unity a 480 × 768 y 480 × 1025.
- 01:53 · Bloques 1 a 3 jugables. El modo de dos personas se selecciona en el duelo libre de tejo y sapo. Verificado en ambas alturas con diez tiros, doce argollas, empate 300 a 300, revancha y comparación del perfil antes y después. BuildSiloe.Android correcto, 42.609.053 bytes. [Crecimiento en Unity](../prototipo/SiloeUnity/capturas/club/Crecimiento-Unity.jpg) y [juego compartido en Unity](../prototipo/SiloeUnity/capturas/club/Dos-Unity.jpg). El comando local `./prototipo/SiloeUnity/Verificar.ps1` automatiza reproductor, capturas y compilación. Siguiente bloque, dominó por parejas y sus copas.
