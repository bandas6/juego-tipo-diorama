# Maquetas

Cuatro pantallas (inicio, ¡mecha!, mapa de lugares y editor "Mi cancha") en
tres versiones. **Escogida: Rótulo de barrio** (ver `../../DECISIONES.md`,
decisión 4). La pantalla de apuntar no está a propósito: es el ejercicio 1.

| Versión | Inicio | ¡Mecha! | Mapa | Editor |
|---|---|---|---|---|
| **Rótulo de barrio** ✔ | ![](rotulo-de-barrio/1-inicio.png) | ![](rotulo-de-barrio/2-mecha.png) | ![](rotulo-de-barrio/3-mapa.png) | ![](rotulo-de-barrio/4-editor.png) |
| Greda (claro) | ![](greda-claro/1-inicio.png) | ![](greda-claro/2-mecha.png) | ![](greda-claro/3-mapa.png) | ![](greda-claro/4-editor.png) |
| Greda (oscuro) | ![](greda-oscuro/1-inicio.png) | ![](greda-oscuro/2-mecha.png) | ![](greda-oscuro/3-mapa.png) | ![](greda-oscuro/4-editor.png) |

Las imágenes están a 390 × 844 puntos (el doble en píxeles).

## Versión interactiva
El lienzo navegable vive en Claude (privado):
https://claude.ai/artifact/EP1H5yNYuaEu7p8RP98QFV

## `fuente/`
- `*.dc.html` y `canvas.json`: el código de cada pantalla tal como está en el
  lienzo (`Main` es Greda claro · inicio; `A-` Greda claro, `B-` Greda oscuro,
  `C-` Rótulo de barrio). Necesitan el editor del lienzo para verse
  interactivos.
- `generar_greda.py` y `generar_rotulo.py`: los scripts que generaron esas
  pantallas. Los colores de cada dirección están al principio de cada uno.
- `capturas.js`: saca las imágenes PNG con Playwright.

Esto es una maqueta, no el juego: el juego se hará en el motor que se escoja
(Unity o Godot), y estas pantallas sirven de referencia.
