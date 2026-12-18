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

## Segunda visita opcional

Reserva una segunda sesión de hasta diez minutos para los juegos y retos nuevos. Usa la misma clave anónima y [mesas.csv](mesas.csv). Hay diez plazas por tarea. Conserva la primera sesión de quince minutos para poder comparar los resultados iniciales.

- **B · Billar.** Pide completar el ensayo y explicar cuándo cuenta el tercer rebote. Después de un tiro libre observa si ajusta la fuerza y las décimas de grado sin ayuda.
- **P · Parqués.** Pide completar un turno usando dos dados, señalar una casilla segura y explicar cómo sacar una ficha de casa. Observa si distingue la selección del dado y la de la ficha.
- **R · Retos.** Proporciona un código de prueba creado en el otro equipo, escrito en papel. Pide visitar el patio, repetir el reparto y comparar las marcas. Comprueba que al volver se conservan la decoración y el saldo propios. En una sala local comprueba que nadie ve la mano ajena al pasar el teléfono.

Marca la tarea como terminada cuando la persona complete la acción pedida sin que el observador explique los controles. El indicador de progreso exige comprobar antes y después los datos del perfil. Registra una repetición solo si la elige sin sugerencia. Evita pedir que comparta códigos reales. Si falta una segunda visita deja esa fila sin rellenar.

## Prueba opcional del pasaporte

Si hay tiempo en una visita posterior, usa [viajes.csv](viajes.csv) con el mismo identificador anónimo. La plantilla reparte cinco plazas por combinación de Medellín (M), Bogotá (B) y Cartagena (C) con tejo (T) o sapo (S). Comprueba que el perfil de prueba aún no tiene el sello asignado y registra las copas de Cali antes de empezar.

1. Desde Cali pide «Encuentra cómo jugar en otra ciudad». Observa si descubre Viajar. Después señala la ciudad y el juego asignados. Pregunta quién será el rival.
2. Deja jugar el duelo. Registra si llega al resultado. En `gana_duelo` escribe 1 si ganó, 0 si perdió o empató. Deja esa casilla en blanco si abandonó.
3. Solo si gana, pregunta dónde guardaría el recuerdo y observa si encuentra la miniatura en Mi Patio. Si pierde o empata deja `encuentra_recuerdo` en blanco.
4. Pide abrir ese destino desde la vitrina, incluso si su puesto está vacío. Comprueba que vuelve al juego correcto y que las copas de Cali se conservan al regresar.

Las cinco observaciones posibles por combinación ayudan a descubrir problemas. Antes de ajustar la dificultad, comprueba si la persona entendió la puntería y el marcador.

## Registro y decisión

Usa [sesiones.csv](sesiones.csv). Los órdenes usan T para tejo, S para sapo y D para dominó. En cada indicador escribe 1 si ocurrió, 0 si falló y deja vacío si no fue posible observarlo. Una celda vacía nunca cuenta como un fallo. Registra la vuelta al día siguiente y al séptimo día solo para quienes pudieron quedarse con el juego. Si un comentario empieza con un símbolo que una hoja de cálculo pueda interpretar como fórmula, antepón una comilla simple.

Calcula por indicador los éxitos divididos por las observaciones válidas. Con treinta sesiones observables se espera que al menos veinticuatro logren lanzar sin ayuda externa y dieciocho repitan voluntariamente. Separar por dispositivo y experiencia antes de interpretar diferencias. Si hay un bloqueo, se pierden datos o una compra se descuenta dos veces, detener esa prueba y guardar la secuencia reproducible.

Desde la raíz del proyecto, ejecuta `./docs/beta/Analizar.ps1` para resumir los indicadores. El script separa las tareas opcionales y los destinos del pasaporte, y deja el porcentaje vacío cuando faltan observaciones. Añade `-Desglosar` para agrupar los indicadores iniciales por modelo, experiencia y calidad gráfica. Acepta `-Directorio` para usar copias locales de los registros. Mantén en el repositorio únicamente las plantillas vacías.

En los casos con mala fluidez, registrar escena, movimiento, tiempo desde el arranque, calentamiento apreciable y FPS del registro del juego. No comparar el pico de un PC con una sesión larga de teléfono. No asumir demanda comercial a partir de esta prueba.
