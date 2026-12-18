# Cali por zonas · tres maquetas para comparar

[Explorar en este repositorio](index.html) · [Vista conjunta](Cali.jpg) · [Bocetos de los barrios y el patio](Barrios.jpg)

El HTML se abre localmente. Para llevar un único archivo al teléfono, ejecutar `node docs/diseno/cali-por-zonas/empacar.cjs` desde la raíz. Genera `Cali.html` con las fuentes locales, los recursos de Verbena y la grabación de Android. La copia generada se excluye de Git.

Las tres maquetas empiezan en puntos diferentes del mismo recorrido. Cada columna mantiene su estado de prueba en memoria. En el teléfono se cambia de propuesta con las pestañas. Tocar **Seguir el duelo** y **Simular victoria de zona** permite ensayar la entrega del premio y abrir el siguiente barrio. Recargar reinicia la prueba. La partida de ejemplo es el video de El Flaco contra Marleny en el 2201117TL. Las zonas nuevas son ilustraciones de concepto y las piezas se superponen sobre tres vistas del patio de Unity. Los personajes nuevos son bocetos vectoriales. No se modifica la aplicación ni su guardado.

## Qué tomé del prototipo de Claude

Revisión del commit `8261208` en la rama `claude/vibrant-johnson-ghnc9z`. En `prototipo/el-patio/js/pantallas/explorar.js`, Claude dibujó en SVG las lomas, el río, las calles y seis lugares ficticios. Al elegir un lugar de tejo se muestra su diorama. En `editor.js` y `piezas.js` el jugador mueve piezas en una cuadrícula, cambia el nombre y color de la tienda y puede girar la vista 3D. La franja de lanzamiento queda protegida.

Conservaría la separación entre los espacios de juego de la comunidad y el patio personal. El mapa de campaña tendría barrios ilustrados y el recorrido de las copas. Explorar lugares reales y visitar patios de otras personas serían acciones opcionales posteriores. Una persona solo necesita escoger un barrio de referencia para su patio. La ruta funciona sin GPS, sin cuenta ni ubicación de una vivienda.

## Propuesta para probar

- **A · Ciudad.** Entrada principal. Tocar una zona muestra rival, recompensa y progreso. La próxima partida se puede reanudar directamente desde el pie del mapa en la versión jugable.
- **B · Ruta.** Se abre desde una zona. Los carteles presentan a los rivales, el ambiente y los requisitos para avanzar. Permitir mirar una zona antes de desbloquearla.
- **C · Patio.** Lugar propio para jugar amistosos y exhibir recuerdos. Colocar las piezas en posiciones compatibles con la cámara, dejar libre el tiro y permitir deshacer. Un mismo puesto de frutas o árbol se debe ver en la partida y en la vista de ciudad cuando se juega en casa.

| Zona | Rivales de ejemplo con El Flaco | Dificultad propuesta | Pieza |
|---|---|---|---|
| Siloé | El Mono, Don Gilberto, Doña Marleny, La Caleña, Don Efra | Conservar los cinco duelos y el guardado actual. Enseñar el gesto de arrastre en el primero. | Luces de verbena |
| Alameda | Doña Marleny, El Mono, Lucho | Dar un respiro después de Don Efra. Probar rivales que eligen entre mechas libres y choques. Lucho alterna costados. | Puesto de frutas |
| San Antonio | La Caleña, Don Efra, Vicky | Aumentar la presión con el marcador y las decisiones del último tiro. Vicky busca nueve si el bocín está libre. | Árbol de flores |

Dos conocidos y un anfitrión nuevo permiten probar cada escenario adicional con tres duelos. Si el jugador elige un personaje del cartel, entra un suplente. Propongo que la primera copa de Siloé con cualquier personaje abra Alameda en el perfil. Los avances parciales por personaje y los coleccionables actuales se conservan. Al perder, se repite únicamente ese duelo.

En las zonas siguientes ensayaría con el perfil intermedio un 60 %, 50 % y 40 % de victorias en Alameda y un 55 %, 45 % y 35 % en San Antonio. Son objetivos de prueba. El dato medido en la final actual de Siloé es 43,3 %. Cada nueva zona empieza por debajo de la dificultad de la final anterior para que se pueda conocer el lugar. Usar la misma física y retirar cualquier decoración que tape el blanco. Probar tanto puntería al centro como búsqueda de mechas y validar con jugadores reales.

## Próxima entrega si se elige esta dirección

Introducir el primer lanzamiento guiado dentro de Siloé y enlazar el torneo actual a la ciudad. Antes de construir la tercera zona, probar un duelo en Alameda con Lucho, entregar un puesto de frutas y comprobar que aparece en el patio al volver a abrir. Medir si el jugador sabe cómo continuar, si distingue el nuevo escenario y si quiere probar el premio.
