# Primera prueba de Juegos de Casa

La primera ronda busca entender qué hace una persona sin instrucciones y si quiere repetir. Las metas de [Validación](../VALIDACION.md) son hipótesis. Esta carpeta queda lista para registrar sesiones reales.

## Prueba cerrada de De Patio en Patio

El [plan de tienda](LANZAMIENTO.md) distingue los participantes de Google Play de las 30 sesiones de investigación propuestas abajo. Para probar el último tramo, pide ir de Medellín a Bogotá, encontrar una finca en el camino y ganar un recuerdo. Observa primero sin dar indicaciones. Anota si usó el mapa o Viajar, si localizó la línea para lanzar, si entendió el resultado de un rebote y si supo volver a Mi Patio. Después pide cambiar la luz del mapa y dejarla en Auto. Anota en qué pantalla necesitó ayuda y qué esperaba que pasara.

## Preparación

En el juego abre la rocola de Cali o Mi Patio y toca **Ajustes y práctica**. Bajo el título aparecen las ocho letras o cifras de la compilación y la resolución actual de Unity. Registra ambas después de aplicar el modo gráfico. Si se vuelve a compilar para Android, vuelve a comprobar el código. Las capturas de Windows pertenecen a otra compilación.

Desde la raíz, ejecuta `./docs/beta/ComprobarApk.ps1` para revisar la compilación local antes de preparar las sesiones. Anota `Codigo` en la columna `version` del grupo que reciba ese APK. Son los primeros ocho caracteres del identificador de compilación de Unity. Las compilaciones de prueba pueden tener la misma versión de Android. Puedes comprobar otra copia pasando `-Apk` con la ruta y `-Codigo` con las ocho cifras o letras esperadas. El comando solo lee el archivo en el PC. Confirma por separado qué versión se instaló.

Usa un dispositivo de prueba con un perfil reservado. Anota el commit, el modelo, la resolución y el modo gráfico. Conserva las partidas personales. Pide permiso para observar la sesión. Asigna un número anónimo del 01 al 30. Omite nombres, datos de contacto, ubicaciones precisas, grabaciones y cualquier contenido ajeno al juego.

Busca quince personas familiarizadas con alguno de los juegos tradicionales y quince principiantes. Para reducir el efecto del orden, asigna cinco sesiones a cada permutación de tejo, sapo y dominó. Si hay dos teléfonos, alterna qué dispositivo recibe el primer turno. Anota las ayudas que aparecen en pantalla.

## Guion de 15 minutos

1. Entrega el teléfono en la vista de Cali. Pide que encuentre Mi Patio. Espera hasta un minuto antes de ayudar. Registra la ruta que intenta y cualquier toque sin respuesta.
2. Invita a jugar los tres juegos en el orden asignado. En tejo observa los primeros cinco lanzamientos y pregunta «¿Quién ganó ese punto y por qué?». En sapo comprueba si entiende cuántas argollas quedan y cuándo se recoge la mesa. En dominó observa si reconoce el socio, los extremos y el pase.
3. Al terminar la primera partida completa, espera unos segundos. Anota si busca otra partida voluntariamente. Evita sugerir la revancha.
4. Pide que descubra qué le falta para ampliar el patio. Comprueba si distingue fama y monedas y si sabe cancelar una mejora. Para comparar los niveles basta previsualizarlos.
5. En parejas, juega una ronda compartida y observa si el cambio de turno se entiende al pasar el teléfono. Si terminan una partida rápida de sapo, pide que expliquen por separado el tanteo y la cuenta de victorias de la serie. Si deciden jugar otra vez, comprueba si reconocen el balance en el relevo. Vuelve al mapa y abre el mismo barrio. Comprueba que el marcador de copa previo se conserve.
6. Pregunta «¿Qué fue lo más divertido?», «¿Qué te confundió?» y «¿Qué harías la próxima vez?». Anota problemas concretos y su frecuencia.

### Cómo comprobar si se entiende una jugada

Haz las preguntas después de observar la primera reacción. Evita señalar el botón que resuelve la tarea. Si la situación no aparece de forma natural, deja el indicador correspondiente vacío.

- En tejo espera una mano sin mecha ni embocinada y pregunta cómo se decidió el punto. Para `entiende_mano`, acepta la explicación de qué tejo quedó más cerca del bocín o cuál quedó en la caja. Registra si alcanzó a abrir la repetición y si necesitó más tiempo.
- En sapo pregunta cuánto vale una boca, una entrada del espaldar y un hueco del frente. Observa si encuentra el detalle de su tanda y entiende que otra argolla puede entrar tras un choque.
- En dominó pide explicar el resultado. En una salida importa quién se quedó sin fichas y en un cierre se comparan los puntos de las manos. En parejas comprueba si sumó las fichas del socio.
- En la segunda visita, en billar pide identificar qué contactos contaron. En parqués observa cómo elige la segunda ficha cuando ambas comparten la salida. Registra cualquier movimiento involuntario. Si terminan un duelo libre contra la CPU, pregunta qué acción creen que inclinó el marcador. Observa si distinguen los tiros que tocaron dos bolas de los que puntuaron en billar, o las capturas de las fichas en meta en parqués.

## Práctica después de la sesión

Si la persona quiere seguir después de registrar la prueba, elige **una** de estas tareas y guarda el comentario aparte. Una repetición solicitada aquí queda fuera del indicador de repetición voluntaria. Evita demostrar el gesto o anticipar lo que significan los colores.

- En Mi Patio pide practicar una mecha de la izquierda o una ventana de la derecha en sapo. Antes de repetir, pregunta «¿Dónde terminó el lanzamiento y qué cambiarías?». Observa si distingue el lado al que apunta del lado hacia el que debe jalar. Si da en el otro blanco, anota si entiende por qué el juego muestra puntos y aún le sugiere ajustar el tiro.
- En dominó pide colocar la misma ficha de dos maneras en **Dos lados**. Pregunta qué números quedaron libres después de cada jugada y cómo interpretó la mitad sin puntos.
- En billar pide identificar los contactos de la blanca en el recorrido final. En parqués pide señalar dónde acabó cada uno de los dos movimientos y explicar por qué allí la segunda ficha está protegida.

## Comparación opcional de rivales

En una sesión separada usa [rivales.csv](rivales.csv) para observar dos partidas libres del mismo juego con Don Efra. Reserva tiempo para dos partidas completas o registra la interrupción. En la columna de juego, B indica billar, P parqués y D dominó individual. En el orden, F corresponde a El Flaco, C a La Caleña y G a Don Gilberto. Por ejemplo, CF empieza con La Caleña y termina con El Flaco. Toca el selector de rival antes de cada partida. Cambia de rival volviendo al patio. Mantén el mismo dispositivo y los mismos ajustes.

1. Anota si termina ambas partidas. Observa si reconoce alguna reacción de los retratos y si puede explicar una decisión concreta del rival. Marca estos indicadores solo si hubo ocasión de observarlos.
2. Después de las dos partidas pregunta «¿Las sentiste igual de difíciles?». Anota si percibe alguna diferencia. Solo si la percibe, pregunta «¿Cuál te costó más y por qué?». En `mayor_mas_dificil` marca 1 si señala a C al comparar F y C, o a G al comparar C y G. Marca 0 si señala al otro. En caso de empate percibido deja el campo vacío. Deja ambas comparaciones vacías si falta una partida.
3. Pregunta si querría repetir. Distingue en las notas el efecto del azar, una jugada específica y lo que la persona leyó en el selector. Los nombres de los niveles quedan visibles. Cinco observaciones posibles por pareja y juego sirven para localizar problemas. No bastan para estimar la probabilidad de ganar.

Como tarea adicional de navegación, pide encontrar la pareja actual de la copa de dominó y regresar a Cali desde la pausa. En el patio pide probar una cometa, explicar cuándo se consigue y cancelar. Deja cualquier incidencia en `problema`. Conserva la duración de la sesión inicial.

## Segunda visita opcional

Reserva una segunda sesión de hasta diez minutos para los juegos y retos nuevos. Usa la misma clave anónima y [mesas.csv](mesas.csv). Hay diez plazas por tarea. Conserva la primera sesión de quince minutos para poder comparar los resultados iniciales.

- **B · Billar.** Pide completar el ensayo y explicar cuándo cuenta el tercer rebote. Después de un tiro libre observa si ajusta la fuerza y las décimas de grado sin ayuda.
- **P · Parqués.** Pide completar un turno usando dos dados, señalar una casilla segura y explicar cómo sacar una ficha de casa. Observa si distingue la selección del dado y la de la ficha.
- **R · Retos.** Proporciona un código de prueba creado en el otro equipo, escrito en papel. Para las sesiones 03 y 30 usa tejo, 06 y 27 sapo, 09 y 24 dominó, 12 y 21 billar y 15 y 18 parqués. Pide visitar el patio, jugar el reto y comparar las marcas. Observa si entiende qué se mantiene igual entre intentos. Comprueba que al volver se conservan la decoración y el saldo propios. En una sala local comprueba que nadie ve la mano ajena al pasar el teléfono.

Marca la tarea como terminada cuando la persona complete la acción pedida sin que el observador explique los controles. El indicador de progreso exige comprobar antes y después los datos del perfil. Registra una repetición solo si la elige sin sugerencia. Evita pedir que comparta códigos reales. Si falta una segunda visita deja esa fila sin rellenar.

### Después de registrar la tarea de retos

Si queda tiempo, comprueba estas tres situaciones con perfiles de prueba. Apunta lo que suceda por separado para que las pistas del observador no influyan en las métricas de la tarea R.

1. En el teclado, cambia una cifra de un código de prueba ya escrito. Entrega la tarjeta original y observa si la persona encuentra cómo corregir el grupo sin borrar los demás. Pregunta qué juego espera encontrar y qué resultado debe superar.
2. Pide ver de cerca la mesa del anfitrión antes de aceptar. Observa si toca el mueble o usa **Acercar**. Al volver a su patio comprueba que mantenga el ángulo y la mesa anteriores. Después de jugar, pregunta cómo intentaría mejorar su marca. Si repite desde **Mi código y mi marca**, verifica que la marca más alta se conserva.
3. En una mano local de dominó, pausa el juego y consulta las reglas. Al regresar, entrega el teléfono entre dos personas. Comprueba que al arrastrar el dedo fuera de **Ver mis fichas** y soltarlo, la mano siga tapada. Al tocar y soltar dentro, solo debe verse la mano de quien tiene el turno. En Android comprueba también qué pasa al enviar el juego al fondo y volver. Evita exponer notificaciones o abrir otras aplicaciones personales.

## Recorrido opcional por Mi Patio

Una vez terminada la primera sesión, pide repetir una práctica de su elección sin darle la ruta. Observa si encuentra **Practicar** junto al personaje. Con un ejercicio pendiente, comprueba qué sucede al saltarlo, resolverlo y volver a entrar en el patio. Pregunta qué representa el contador y si reconoce la siguiente sugerencia. Mantén los resultados de este recorrido separados de las prácticas en la primera partida.

Haz esta observación al terminar las tareas de la sesión. Usa un perfil de prueba que ya tenga los dos anexos y alguna copa de sapo. Si falta un desbloqueo, omite esa tarea. Conserva las preferencias iniciales y el volumen. Anota lo observado aparte de los indicadores de primera partida.

1. Pide que dejen la mesa de parqués en el patio. Observa si encuentran cómo cambiar el mueble, guardarlo y entrar tocándolo. Después pide abrir dominó. Comprueba si identifican que los cinco botones siguen funcionando.
2. Pide elegir una bebida y cambiar la canción del patio. Observa si tocan el puesto y la tarima o si les resulta más fácil entrar por Mi local. Comprueba que entienden cómo cancelar un cambio de bebida y que el saldo se mantiene.
3. Pide que reconozcan su premio de sapo, lo equipen y lancen una argolla. Pregunta qué creen que cambia al equiparlo. Anota si esperan una ventaja y si distinguen la pieza en la mesa de su barrio.
4. Vuelve al patio y restaura las preferencias del perfil de prueba. Si la música estaba silenciada, respeta esa elección durante todo el recorrido.

### Monedas y metas

Usa una sesión aparte y un perfil de prueba. Pregunta «¿Cómo podrías conseguir monedas?» antes de dar instrucciones. Observa si la persona encuentra la cifra de monedas en la cabecera de **Mi local** y si distingue lo que recibe por terminar una partida de los bonos por juego o victoria.

1. Anota el saldo y pide elegir una meta del día. Observa si toca una fila o usa el botón del juego sugerido. Jueguen contra la CPU hasta terminar. Al volver al patio, pregunta cuánto recibió y por qué.
2. Pide buscar el detalle del último abono en la misma sesión. Compara el cambio del saldo con el total y anota si se entiende la diferencia. Vuelve a abrir la pantalla y comprueba que la cifra se mantenga. Una partida local compartida, una práctica o un reto no reemplazan el último abono.
3. En **Semana**, pregunta qué juegos y cuántos días faltan. Si el perfil ya completó una vuelta con cometa, pide verla y regresar sin equiparla. Si la semana está terminando, observa si reconoce cuándo podrá volver a intentarlo. Conserva la fecha y la hora del dispositivo.

## Interrumpir el gesto en Android

Prueba técnica del equipo, fuera de las treinta sesiones. Usa un perfil de prueba en un teléfono autorizado. No registres notificaciones, la pantalla del sistema ni datos personales. Anota la versión que ves en Ajustes, la resolución, el juego y si se conservó el estado.

1. Empieza una práctica de puntería, mueve el dedo hasta la marca y envía el juego al fondo sin soltar sobre el blanco. Al volver, comprueba que la barra está vacía y que puedes empezar inmediatamente otro gesto.
2. Repite durante la puntería de un duelo libre en tejo y sapo. Comprueba que el marcador, el turno y las argollas disponibles siguen iguales. En otro intento suelta **antes** de cambiar de aplicación. Ese tiro debe resolverse una sola vez.
3. Mantén el ajuste de ángulo del billar y cambia de aplicación. Al volver el ángulo debe quedarse quieto hasta tocar el control otra vez.
4. Abre **Pausa → Cómo jugar** y regresa al duelo. Comprueba que se reanuda el mismo turno y que los niveles de audio no cambiaron. No modifiques el volumen del teléfono.

El ensayo de escritorio llama a las funciones de pérdida de foco y pausa de Unity. Falta verificar en un teléfono el orden efectivo de los eventos y el retorno desde el sistema.

## Interrupción de una copa

En una sesión opcional usa [reanudacion.csv](reanudacion.csv). T, S y D indican tejo, sapo y dominó. Para U prepara un perfil de prueba con un único duelo en curso. Para V deja al menos dos duelos a medias con personajes distintos. Si falta una condición, omite esa prueba. Hay cinco plazas por combinación. Trabaja solo en las copas de Cali.

Anota el personaje, el barrio, la ronda y el marcador. Pide volver a Cali con la pausa. Para V selecciona otro personaje antes de cerrar. Cierra el juego normalmente y vuelve a abrirlo sin borrar datos. Deja que la persona busque cómo seguir la partida con el personaje original.

Registra si la recupera sin ayuda en el primer minuto. En `usa_acceso_duelos` indica 1 si usó el número de duelos junto a la rocola y 0 si siguió otra ruta. Si necesitó ayuda, muéstrale el acceso al cumplirse el minuto y continúa con las demás comprobaciones. Mantén vacíos los indicadores sin observar. Comprueba el estado de la mesa y el marcador al reanudar, antes de que cambie el turno. En `conserva_perfil` comprueba personaje, saldo, fama y copas. `Analizar.ps1` separa cada grupo con el nombre «Continuar» seguido de sus dos letras.

- En tejo interrumpe tras la caída del primer tejo, antes de que termine el rival. Comprueba que quedan las mismas mechas y que la persona reconoce a quién le toca.
- En sapo sal después de la quinta argolla asentada. Al volver, compara los puntos de cada pieza con **Puntajes**. Comprueba que sigue la sexta argolla.
- En dominó por parejas sal después de una ficha o un pase. Revisa ambos extremos, el turno, los tamaños de las cuatro manos y las fichas propias visibles. Basta comparar la pantalla con lo observado antes de salir.

Si el tiro todavía estaba en vuelo, espera que se repita. Una reanudación sin terminar el duelo debe dejar intactos el saldo, la fama y las copas. Si aparece una diferencia, registra la secuencia sin recoger datos personales ni copias del perfil.

## Comprobación opcional de las ayudas

Después de observar el primer intento, pide encontrar las reglas sin salir de una partida. Observa si la persona las localiza en la pausa, si vuelve al mismo turno y si puede poner en práctica uno de los consejos. Comprueba que conserva marcador y volumen. En dominó compartido verifica que la ayuda nunca desvele fichas privadas. Anota la dificultad concreta en el campo de incidencias de esa sesión.

Usa [ayudas.csv](ayudas.csv) en una visita posterior, con tejo (T) o sapo (S). Anota la versión, el modelo y las preferencias iniciales para restaurarlas al terminar. Deja la vibración y el volumen como estaban. Si alguien prefiere evitar una cámara en movimiento, omite esa comparación.

1. Pide encontrar cómo ajustar la cámara y el texto. Anota si llega sin instrucciones. Si necesita ayuda, muestra la ruta desde la rocola.
2. Mantén la cámara fija. En la misma cancha y con el mismo personaje, realiza un tiro por condición en el orden de la plantilla. A corresponde al texto normal y B al fondo oscuro. Después de cada impacto pide leer el aviso. Marca 1 si identifica correctamente lo ocurrido y los puntos, 0 si lo interpreta mal. Pregunta qué texto prefiere.
3. Con el texto elegido, prueba un tiro con cada cámara. Empieza por la automática en AB y por la fija en BA. Pregunta cuál usaría para jugar otra vez. En ambas preferencias registra 1 si elige el ajuste indicado en la columna, 0 si elige el otro y deja vacío si no hay preferencia o no se compararon.
4. Si la persona desea comparar el ritmo, mantén la cámara y el texto elegidos. Repite en la misma cancha con **Pausa tras el tiro** desactivada y luego activada en AB. Invierte el orden en BA. Anota en `lee_auto` y `lee_pausa` si interpreta el aviso y el puntaje en cada caso. En `sigue_sin_ayuda` marca 1 si reanuda por su cuenta con la pausa activada o 0 si necesita ayuda. En `prefiere_pausa` marca 1 si prefiere tomarse su tiempo y 0 si prefiere el avance automático. Deja en blanco si no puede comparar o no tiene preferencia.
5. Vuelve al menú con la configuración elegida. Cierra y abre el juego de prueba y comprueba si los ajustes se conservaron. Restaura las preferencias iniciales.

El resumen agrupa las observaciones por juego y orden. Compara la lectura de los avisos por separado de la preferencia personal.

## Prueba opcional del pasaporte

Si hay tiempo en una visita posterior, usa [viajes.csv](viajes.csv) con el mismo identificador anónimo. La plantilla reparte diez plazas por ciudad y diez por juego. Hay tres o cuatro plazas por combinación de Medellín (M), Bogotá (B) y Cartagena (C) con tejo (T), sapo (S) o dominó (D). Comprueba que el perfil de prueba aún no tiene el sello asignado y registra las copas de Cali antes de empezar.

1. Desde Cali pide «Encuentra cómo jugar en otra ciudad». Observa si descubre Viajar. Después señala la ciudad y el juego asignados. Pregunta quién será el rival. En dominó pide identificar al socio y los dos rivales antes de empezar.
2. Deja jugar el duelo. Registra si llega al resultado. En `gana_duelo` escribe 1 si ganó, 0 si perdió o empató. Deja esa casilla en blanco si abandonó.
3. Solo si gana, pregunta dónde guardaría el recuerdo y observa si encuentra la miniatura en Mi Patio. Si pierde o empata deja `encuentra_recuerdo` en blanco.
4. Pide abrir ese destino desde la vitrina, incluso si su puesto está vacío. Comprueba que vuelve al juego correcto y que las copas de Cali se conservan al regresar.

Con tres o cuatro observaciones por combinación solo buscamos problemas puntuales. Antes de ajustar la dificultad, comprueba si la persona entendió el objetivo y el marcador. En dominó pide que explique el conteo al final.

## Registro y decisión

Usa [sesiones.csv](sesiones.csv). Los órdenes usan T para tejo, S para sapo y D para dominó. En cada indicador escribe 1 si ocurrió, 0 si falló y deja vacío si no fue posible observarlo. Una celda vacía nunca cuenta como un fallo. Registra la vuelta al día siguiente y al séptimo día solo para quienes pudieron quedarse con el juego. Si un comentario empieza con un símbolo que una hoja de cálculo pueda interpretar como fórmula, antepón una comilla simple.

Calcula por indicador los éxitos divididos por las observaciones válidas. Con treinta sesiones observables se espera que al menos veinticuatro logren lanzar sin ayuda externa y dieciocho repitan voluntariamente. Separar por dispositivo y experiencia antes de interpretar diferencias. Si hay un bloqueo, se pierden datos o una ampliación descuenta monedas dos veces, detener esa prueba y guardar la secuencia reproducible.

Desde la raíz del proyecto, ejecuta `./docs/beta/Analizar.ps1` para resumir los indicadores. El script separa las tareas opcionales y los destinos del pasaporte, y deja el porcentaje vacío cuando faltan observaciones. Añade `-Desglosar` para agrupar los indicadores iniciales por modelo, experiencia y calidad gráfica. Acepta `-Directorio` para usar copias locales de los registros. Mantén en el repositorio únicamente las plantillas vacías.

En los casos con mala fluidez, registrar escena, movimiento, tiempo desde el arranque, calentamiento apreciable y FPS del registro del juego. No comparar el pico de un PC con una sesión larga de teléfono. No asumir demanda comercial a partir de esta prueba.

### Cómo interpretar las prácticas y los retornos

En [sesiones.csv](sesiones.csv) registra la resolución interna como ancho × alto. Para cada práctica usa **R** si resolvió el ejercicio, **S** si salió sin resolverlo y **N** si la práctica no apareció. Si no se observó ese momento, deja la casilla vacía. La ayuda del juego forma parte de la experiencia. En `lanza_tejo_sin_ayuda` marca 1 si pudo lanzar sin intervención de otra persona, incluso si siguió la práctica. En el primer fallo anota si reguló la fuerza, si esperó la aguja o si se desvió hacia un lado. En dominó distingue si le costó elegir la ficha o el extremo. No prolongues la prueba para completar un campo.

Para comparar esos grupos usa `./docs/beta/Analizar.ps1 -Desglosar`. Con `-Metas` se muestran cuatro objetivos exploratorios para el lanzamiento sin ayuda externa (80 %), la repetición voluntaria (60 %), el regreso al día siguiente (30 %) y al séptimo día (10 %). `MinimoConEseN` redondea hacia arriba el número de éxitos necesario entre las observaciones disponibles. `Diferencia` resta ese mínimo de los éxitos observados. Con cero observaciones, ambos campos y el porcentaje quedan vacíos. Consulta siempre el denominador. Con grupos pequeños, observa los motivos antes de cambiar la dificultad.

## Fluidez en el dispositivo

Mide por separado la pantalla de Cali, la vista general de Mi Patio y las cinco partidas. En cada una permanece al menos veinte segundos. Durante las partidas alterna acciones y esperas. Haz una segunda pasada tras diez minutos de juego. Anota modelo, tamaño de imagen y ajuste gráfico para cada pasada. Al cambiar de teléfono o de versión, inicia una medición independiente.

Con el S22 de prueba conectado y el juego abierto, ejecuta desde la raíz `./docs/beta/Fluidez.ps1 -S22`. Lee los intervalos disponibles en el registro local del proceso de Juegos de Casa. La lectura no inicia la app, ni borra el registro, ni cambia el volumen. Ejecuta el comando antes de cerrar el juego. Cada lectura puede contener intervalos ya leídos. Evita sumar lecturas superpuestas. El parámetro `-Detalle` devuelve las muestras en orden para comparar el comienzo con el final. Si la versión instalada es anterior a este medidor faltarán las muestras.

Para analizar el ensayo largo de Windows, usa `./docs/beta/Fluidez.ps1 -Archivo prototipo/SiloeUnity/Logs/prueba854.log`. Es una comprobación del instrumento y del reproductor de escritorio. Reporta las cifras del teléfono por separado.

- Cada muestra cubre al menos cuatro segundos consecutivos de la misma vista, resolución y límite de cuadros por segundo. Tras un cambio se deja estabilizar la vista durante 350 ms. Se descartan intervalos incompletos, suspensiones, pausas, tutoriales y cambios de turno con la pantalla de entrega. Por eso una partida breve puede quedar fuera.
- **FPS** divide los cuadros totales por los segundos observados. **Tope** es el límite solicitado por el juego. El objetivo de los menús es 20 y el de las partidas es 30.
- **P95ms** es el tiempo por debajo del cual terminó al menos el 95 % de los cuadros, redondeado hacia arriba al milisegundo. El valor 1001 significa más de un segundo. **PeorP95ms** conserva el mayor de esos percentiles entre las ventanas de cada grupo. **MaxMs** es el cuadro más largo.
- **Lentos** cuenta los cuadros que tardaron más de una vez y media el tiempo objetivo. A 30 FPS el umbral es 50 ms. A 20 FPS es 75 ms.
- **Activos** indica los cuadros con tiro, apunte, reacción al impacto, colocación de una ficha, movimiento de las bolas, dados o peones según el juego. Sirve para distinguir una prueba con actividad de otra en espera. Los tiempos incluyen la ventana completa. No permiten aislar el coste de la GPU ni inferir por sí solos la causa de una caída.

Si hay tirones, anota la acción y la pantalla que los precedió. Conserva únicamente los agregados necesarios. No compartas registros completos del dispositivo.
