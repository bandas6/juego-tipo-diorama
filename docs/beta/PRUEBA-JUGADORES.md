# Primera prueba de Juegos de Casa

La primera ronda busca entender qué hace una persona sin instrucciones y si quiere repetir. Las metas de [Validación](../VALIDACION.md) son hipótesis. Esta carpeta queda lista para registrar sesiones reales.

## Preparación

Usa un dispositivo de prueba con un perfil reservado. Anota el commit, el modelo, la resolución y el modo gráfico. Conserva las partidas personales. Pide permiso para observar la sesión. Asigna un número anónimo del 01 al 30. Omite nombres, datos de contacto, ubicaciones precisas, grabaciones y cualquier contenido ajeno al juego.

Busca quince personas familiarizadas con alguno de los juegos tradicionales y quince principiantes. Para reducir el efecto del orden, asigna cinco sesiones a cada permutación de tejo, sapo y dominó. Si hay dos teléfonos, alterna qué dispositivo recibe el primer turno. Anota las ayudas que aparecen en pantalla.

## Guion de 15 minutos

1. Entrega el teléfono en la vista de Cali. Pide que encuentre Mi Patio. Espera hasta un minuto antes de ayudar. Registra la ruta que intenta y cualquier toque sin respuesta.
2. Invita a jugar los tres juegos en el orden asignado. En tejo observa los primeros cinco lanzamientos y pregunta «¿Quién ganó ese punto y por qué?». En sapo comprueba si entiende cuántas argollas quedan y cuándo se recoge la mesa. En dominó observa si reconoce el socio, los extremos y el pase.
3. Al terminar la primera partida completa, espera unos segundos. Anota si busca otra partida voluntariamente. Evita sugerir la revancha.
4. Pide que descubra qué le falta para ampliar el patio. Comprueba si distingue fama y monedas y si sabe cancelar una mejora. Para comparar los niveles basta previsualizarlos.
5. En parejas, juega una ronda compartida y observa si el cambio de turno se entiende al pasar el teléfono. Vuelve al mapa y abre el mismo barrio. Comprueba que el marcador de copa previo se conserve.
6. Pregunta «¿Qué fue lo más divertido?», «¿Qué te confundió?» y «¿Qué harías la próxima vez?». Anota problemas concretos y su frecuencia.

## Registro y decisión

Usa [sesiones.csv](sesiones.csv). Los órdenes usan T para tejo, S para sapo y D para dominó. En cada indicador escribe 1 si ocurrió, 0 si falló y deja vacío si no fue posible observarlo. Una celda vacía nunca cuenta como un fallo. Registra la vuelta al día siguiente y al séptimo día solo para quienes pudieron quedarse con el juego. Si un comentario empieza con un símbolo que una hoja de cálculo pueda interpretar como fórmula, antepón una comilla simple.

Calcula por indicador los éxitos divididos por las observaciones válidas. Con treinta sesiones observables se espera que al menos veinticuatro logren lanzar sin ayuda externa y dieciocho repitan voluntariamente. Separar por dispositivo y experiencia antes de interpretar diferencias. Si hay un bloqueo, se pierden datos o una compra se descuenta dos veces, detener esa prueba y guardar la secuencia reproducible.

En los casos con mala fluidez, registrar escena, movimiento, tiempo desde el arranque, calentamiento apreciable y FPS del registro del juego. No comparar el pico de un PC con una sesión larga de teléfono. No asumir demanda comercial a partir de esta prueba.
