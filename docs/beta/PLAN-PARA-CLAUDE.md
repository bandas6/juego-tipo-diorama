# De Patio en Patio · Plan de implementación para Claude

**Objetivo de los próximos 90 días** — comprobar si alguien puede empezar solo, vuelve por iniciativa propia y logra que otra persona juegue con él. El primer resultado que queremos ver es una revancha entre dos amigos. La meta económica se evalúa después de observar el uso.

## Encargo de Bandsoft Group

Continúa el desarrollo en Unity. El dueño dirige el producto y la IA implementa, prueba y documenta según la decisión 9. Empieza por el bloque 0 y el primer cambio verificable del bloque 1. Avanza en las tareas independientes aunque falten participantes. Evita otra ronda de investigación general. Entrega avances pequeños, jugables y reversibles.

Lee `AGENTS.md`, `docs/DECISIONES.md` §9, `docs/beta/PROBABILIDADES-DE-EXITO.md` (incluida la segunda lectura) y `prototipo/SiloeUnity/README.md`. Si falta alguno en la rama local, usa la referencia de Git `origin/claude/vibrant-johnson-ghnc9z` en `a04b7a9`. Esa revisión ya incluye el juego de `8ba2bc6`. Conserva los cambios ajenos y el prototipo web separado. El plan se puede aplicar en ambas ramas.

**Límites** — mantener los siete juegos, Verbena, el funcionamiento sin conexión, las físicas, las copas y el perfil. Congelar nuevos mapas, personajes, juegos y Steam en esta fase. El titular decide cambios de dirección visual o modos nuevos, gastos, monetización, envíos, publicaciones y despliegues. No contactar participantes, enviar invitaciones, activar SDK, subir a Play ni comenzar servicios de pago por iniciativa propia. La prueba USB usa el paquete de pruebas y el dispositivo autorizado en AGENTS. Conservar partidas y volumen.

## 0 · Línea de base y primeras cinco personas · Días 1 a 3

- [ ] Ejecutar la verificación de navegación y reconocer con una partida real el camino de primer uso. Registrar versión, dispositivo, resolución y qué se observó. Distinguir el código 3 de Alpha de la beta USB 9AEEA0D0. Comprobar el estado vigente antes de describir lo que ven los testers.
- [ ] Reutilizar [el protocolo](PRUEBA-JUGADORES.md), [sesiones](sesiones.csv) y [la campaña](primeros-del-patio/README.md). Preparar una hoja corta para cinco adultos, con y sin experiencia en juegos tradicionales. Usar perfiles de prueba. No inventar respuestas, completar filas de personas ni almacenar datos personales en Git.
- [ ] Primero preguntar «¿Qué harías aquí?» y observar en silencio. Después pedir «Juega una partida de tejo o sapo». Cronometrar desde el mapa interactivo hasta el primer tiro válido. Anotar por separado la carga inicial, toques equivocados, bloqueos, si explica el resultado y si elige otra partida sin que se lo pidan. Preguntar al final «¿Qué le mostrarías a un amigo?».
- [ ] Guardar la referencia previa a cambios. Si falta gente, entregar el guion y la prueba automatizada del recorrido y dejar los hallazgos humanos pendientes. Con cinco personas se detectan problemas de uso, no se estima la retención poblacional.

## 1 · Llegar al primer tiro y querer repetir · Días 1 a 7

- [ ] **Primera entrega de código.** En `Assets/EnsayoPatio.cs` y las pruebas de navegación, cubrir perfil nuevo → Juegos → tejo o sapo → primer tiro → salida → volver. Incluir perfil con tres copas guardadas. Medir pasos reales y probar el botón Atrás. Si ya hay cobertura, extender los escenarios que falten y reportar el conteo.
- [ ] Revisar la jerarquía en el mapa y Todos los juegos. Mantener acceso directo a los siete. Para un perfil nuevo destacar tejo y sapo. Para quien regresa priorizar continuar o repetir su juego reciente. Si el recorrido ya es claro, evitar agregar otra pantalla. No iniciar un torneo cuando se elige duelo libre.
- [ ] Al terminar, dejar una acción primaria contextual «Revancha» o «Continuar copa» y una salida visible. Para un reto válido, ofrecer «Retar a un amigo». Conservar mensajes de resultado y recompensas. Asegurar que repetir no duplique premios y que cancelar conserve el progreso.
- [ ] **Aceptación propuesta** — al menos 4 de las primeras 5 personas hacen un tiro sin explicación en 60 segundos desde el mapa. Si dos tropiezan en el mismo sitio, corregir primero ese paso y probar con personas nuevas. Separar los errores de puntería de los de navegación.

## 2 · Un reto que viaje por WhatsApp · Días 4 a 14

Ya existen visitas, código de 16 cifras, cinco tipos de reto y repetición por semilla. Revisar `Invitacion.cs`, `Retos.cs`, `RetosTiro.cs`, `TecladoPostal.cs` y `Editor/PruebasRetos.cs`. Ampliar esa ruta. Empezar con tejo y sapo.

- [ ] Tras una partida normal, «Crear reto» abre la prueba comparable. Nunca convertir el resultado de un duelo normal en un récord de reto. Tejo usa cinco lanzamientos sin mano. Sapo usa seis argollas. Al terminar el reto, formar una invitación con juego, lugar, marca real, código y ruta de entrada.
- [ ] **Ejemplo de texto** — «¡Te reto en Siloé! Hice 180 puntos en sapo con seis argollas. ¿Me ganas? Abre De Patio en Patio → Mi Patio → Retos → Visitar con código. Pega este código de reto: {código}». Sustituir los datos por los de la partida. Verificar etiquetas reales. Omitir enlaces de descarga hasta que el titular confirme un destino accesible para el público correspondiente.
- [ ] Mostrar vista previa. «Compartir» abre el selector del sistema a petición del jugador. «Copiar código» sigue disponible sin aplicaciones externas. Evitar SDK de redes, lectura automática del portapapeles, contactos o destinatarios preseleccionados. Para pruebas usar texto local, cancelar antes de enviar.
- [ ] «Pegar» debe aceptar el código original o el mensaje completo con un único código válido identificado. Conservar ceros iniciales, comprobar integridad y límites. Rechazar códigos truncados, ambiguos y entradas desmesuradas. No ejecutar enlaces ni guardar texto libre.
- [ ] Mostrar patio del anfitrión, condiciones y marca. Aceptar, jugar, comparar y ofrecer «Devolver reto» conservando semilla, equipo y reglas y usando la nueva marca. No sobrescribir la invitación recibida antes de terminar. Los códigos son amistosos, sin premios, sincronización ni clasificación pública. Revisar compatibilidad entre versiones tras los cambios de físicas. Conservar la lectura de los códigos antiguos y advertir cuando no se pueda garantizar equivalencia.
- [ ] **Aceptación** — ida y vuelta reproducible entre dos perfiles de ensayo, con y sin asistencia según reglas existentes, sin alterar las copas. Probar cancelación, aplicación en segundo plano, códigos antiguos de los cinco juegos y errores de pegado. En usuarios, observar cinco parejas con consentimiento y registrar cuántas completan el reto y cuántas devuelven otro espontáneamente. Abrir el selector no demuestra un envío.

## 3 · Un patio al que volver · Semanas 3 y 4

- [ ] Usar `Calendario.cs`, `Negocio.cs`, `Decoracion.cs` y las visitas actuales. Mostrar una sola sugerencia al entrar en Mi Patio según lo pendiente. Ejemplo «Te falta sapo para completar la vuelta». Tocar lleva al juego que cuenta para la meta. No crear un segundo calendario ni premiar modalidades excluidas.
- [ ] Después de ganar un recuerdo, facilitar «Ver en mi patio» y resaltar su ubicación. En la visita, identificar al anfitrión por el nombre predefinido. Verificar que al regresar se recuperan el patio y las decoraciones propias. Evitar incluir identificadores, inventario completo o saldos en la postal.
- [ ] Prototipar sobre las reglas existentes una rotación temática local de cuatro semanas con arte disponible, por ejemplo tejo de Siloé, sapo de Alameda, billar y verbena de cierre. Comprobar que cada combinación sea jugable. Si exige una modalidad nueva, dejarla como propuesta. Sin premios competitivos ni obligación de conexión.
- [ ] Probar lunes, domingo, cambio de año, reloj atrasado, reinstancia, reanudación y cobro único. Si el calendario actual ya resuelve la necesidad, priorizar su visibilidad. Medir descubrimiento espontáneo de Decorar, repetición y regreso, no solo toques.

## 4 · Prueba cerrada y distribución · En paralelo

| Momento | Trabajo | Decisión |
|---|---|---|
| Semana 1 | Preparar convocatoria para 25 personas y revisar las tres piezas reales de Los primeros del patio. Inventariar cobertura por juego y preparar solamente los clips faltantes. | El titular aprueba difusión y acceso. No prometer salas, premios o contenido que falte en la versión distribuida. |
| Semanas 2–4 | Verificar la elegibilidad en Play Console. Para esta cuenta el plan contempla 12 inscritos continuos durante 14 días. Mantener margen de participantes y registrar comentarios y correcciones. | El titular solicita acceso cuando proceda. Inscripción y aprobación de producción son hitos distintos. |
| Días 30–60 | Comparar videos de 10–20 segundos por juego con igual llamada a la acción. Registrar vistas, solicitudes únicas, acceso confirmado y primera partida observada por separado. | Priorizar los juegos que atraen y los que hacen volver. Si hay pocas altas, revisar ficha y campaña antes de construir más contenido. |
| Días 60–90 | Preparar un resumen por versión y canal. Presentar resultados, costes pendientes y el siguiente experimento. | El dueño decide sobre lanzamiento, publicidad, servidores y expansión. Las fechas son ventanas de trabajo, no promesas de aprobación. |

### Cómo contar sin añadir seguimiento a la beta

- [ ] Ampliar el informe local de [Analizar.ps1](Analizar.ps1) o crear un resumen complementario compatible. Separar cohortes por compilación y procedencia. Registrar las sesiones reales fuera de Git, sin nombres ni contactos. Probar el resumen con datos sintéticos marcados, incluido el caso sin datos.
- [ ] Registrar por observación o diario voluntario el primer juego, tiempo al primer tiro, repetición espontánea, reto creado, recibido, jugado y devuelto, y visita a Decorar. Diferenciar uso espontáneo, tarea solicitada y recordatorio. Preguntar retrospectivamente después de la ventana de medición para no provocar el regreso.
- [ ] D1 y D7 significan jugar en el día calendario 1 o 7 después del primer juego, con la misma zona horaria. Mostrar regresos confirmados, ausencias confirmadas y desconocidos sobre el total elegible. Excluir a quienes aún no llegaron al día. Informar intervalo mínimo y máximo si faltan respuestas. No mezclar testers dirigidos con descargas orgánicas.
- [ ] Hipótesis para una cohorte amplia de al menos 300 primeras partidas independientes con seguimiento suficiente: D1 al 30 % y D7 al 8 %. Informar tamaño e incertidumbre. Con 25 personas dos regresos ya equivalen al 8 %. No decidir inversiones por ese dato aislado.
- [ ] Si la entrada falla, corregir el primer minuto. Si entienden pero no repiten, revisar resultados y revancha. Si repiten pero no vuelven, probar metas y recuerdos. Si crean retos y nadie juega, observar la recepción del código. Cambiar una variable por ronda.

## 5 · Inversiones condicionadas a evidencia

**Salas privadas.** Si las parejas completan y repiten retos y piden jugar simultáneamente, plantear al dueño un piloto de dos jugadores de tejo y después sapo. Evaluar primero en local la sala de dominó existente, sin exponer el transporte de prueba. Diseñar turnos, validación de marcador, desconexión, reconexión, salida y revancha. Antes de desplegar, presentar coste mensual, privacidad, moderación y pruebas. Cuatro jugadores, rankings, chat e infraestructura pública quedan fuera del primer piloto.

**Ingresos.** Usar [MONETIZACION.md](MONETIZACION.md), [interes-patio.csv](interes-patio.csv) y el [simulador](simulador-patio.html). Entrevistar a adultos después de jugar. Comparar conservar lo gratis, probar guirnaldas 24 horas con anuncio voluntario o adquirir un conjunto permanente. Alternar 4.900 y 9.900 COP como hipótesis. Separar intención de compra y pago real. Si no descubren el patio, probar interés por cosméticos de mesa. No activar cobros, anuncios ni ventajas. Para estimar ingresos, separar impresiones remuneradas y compradores únicos, descontar costes y evitar contar la misma compra permanente todos los meses.

**Establecimientos.** Preparar cinco entrevistas a dueños sobre visitas, torneos y valor de un patio patrocinado. Solo contactar con autorización. No ofrecer resultados garantizados ni usar marcas sin permiso. Validar Colombia antes de probar diáspora, localizaciones regionales o Steam.

## Entrega de cada bloque

1. Registrar cambio, razón, archivos y decisión pendiente. Mantener una lista breve de lo ejecutado y de lo que requiere jugadores.
2. Probar lo afectado con las verificaciones disponibles en `prototipo/SiloeUnity/Verificar.ps1`. Para Android usar `-Prueba Android` con `BuildSiloe.Android`, revisar el log y verificar el APK con `docs/beta/ComprobarApk.ps1`. Probar aspecto vertical, atrás, pausa, reanudación y perfiles existentes. Medir fluidez contra la referencia de 30 FPS en el equipo modesto.
3. Entregar commit local acotado, pasos reproducibles y captura real de lo implementado. Identificar pruebas de editor y maquetas. Conservar las partidas en curso y el volumen. Sin binarios, cachés, registro de participantes ni credenciales en Git.
4. Si falta una decisión, explicar qué parte se detiene y continuar las tareas independientes. La primera respuesta de implementación debe traer una prueba ejecutada o un bloqueo verificable.
