# Tejo · Flechas sin guía

**Beta USB 9AEEA0D0 · 2201117TL** · [Dos tiros reales en Siloé](tejo-9aeea0d0.mp4) · [Captura](tiro.jpg)

En el duelo libre contra Lucho se comprobó el giro hacia ambos lados, el retorno a la espera al cancelar un gesto corto sin perder el turno y la desaparición de las flechas en vuelo. El video une dos grabaciones, con un corte entre rondas y resolución de 540 × 1200. El juego renderizó a 720 × 1600. En siete ventanas con movimiento se midieron 840 cuadros en 28,07 s, unos 29,9 FPS con p95 de 34 ms.

La opción D de [sapo](../sapo-apoyo/README.md) comparte el dibujo y el ritmo de luz con tejo. En la cancha, el indicador sigue al disco y prescinde de la marca de la raya. Las tres flechas son más pequeñas para dejar visible la caja durante el acercamiento.

Al arrastrar con **Guía NO** se activan desde el 12 % de fuerza. El ángulo usa las componentes lateral y longitudinal de la velocidad inicial del vuelo, incluido el desvío de la aguja. La cadencia aumenta con la fuerza. La extensión depende del tamaño de pantalla y se mantiene durante el gesto. Al cancelar o lanzar desaparecen. Con **Guía SÍ** se conserva el trazado de puntos.

## Verificación

La compilación Android comprueba el rumbo con dos orígenes de tiro, tres desplazamientos, tres valores de pulso y cuatro potencias. Los 72 casos de tejo se contrastan con el avance del vuelo a los 100 ms. Las 36 combinaciones de sapo se contrastan con el tiro sin asistencia.
