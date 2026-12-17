# Diseño: el lanzamiento del tejo

## Lo que el juego respeta del tejo real
- Se lanza desde lejos (en cancha reglamentaria, unos 18 m) hacia una caja de
  arcilla inclinada.
- En el centro está el **bocín** (aro metálico) y sobre él las **mechas** con
  pólvora.
- Puntaje:

| Jugada | Qué pasa | Puntos |
|---|---|---|
| Mano | el tejo más cerca del bocín | 1 |
| Mecha | hace explotar una mecha | 3 |
| Embocinada | cae dentro del bocín | 6 |
| Moñona | mecha y embocinada a la vez | 9 |

**Consecuencia de diseño:** el gesto tiene que dejar apuntar con precisión
(la gracia está en atinarle al bocín), pero sin que acertar sea seguro.

## Opciones que se compararon

| Opción | A favor | En contra |
|---|---|---|
| **A. Deslizar (flick):** velocidad del gesto = fuerza | se siente físico | poco preciso; varía según la pantalla del celular |
| **B. Jalar y soltar (tirachinas)** | preciso, fácil, conocido | demasiado fácil si la guía muestra toda la curva |
| **C. Medidores por tiempo (tipo golf)** | lo más simple | se siente como tocar botones |

## Escogida: B, con dos ajustes
1. **Guía corta:** solo se ve el inicio de la curva; el jugador calcula dónde cae.
2. **Pulso:** temblor leve en la puntería que crece si se demora apuntando.

## Cómo se va a convertir en código
1. **Entrada:** leer dónde tocó el dedo, hasta dónde jaló y cuándo soltó.
2. **Conversión:** pasar el jalón a un **vector** (dirección + largo; largo = fuerza).
3. **Física:** entregar ese vector al motor para lanzar el tejo; la gravedad
   hace la curva.

## Pendiente
Definir la pantalla con el boceto en papel
([`../ejercicios/01-boceto-lanzamiento.md`](../ejercicios/01-boceto-lanzamiento.md)).
