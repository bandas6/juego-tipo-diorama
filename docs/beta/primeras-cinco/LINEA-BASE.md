# Línea de base del primer tiro · bloque 0 y primera entrega del bloque 1

Parte automatizada del bloque 0 de [PLAN-PARA-CLAUDE.md](../PLAN-PARA-CLAUDE.md).
La parte con personas está en la [hoja corta](README.md).

## Qué compilación ve cada quien

| Canal | Paquete | Identificador | Contenido |
|---|---|---|---|
| Alpha de Play | `com.bandsoft.depatioenpatio` | código de versión 3, versión 1.0 | Su borrador se documentó en `490f674`, antes de `3465233` (apoyo de las argollas del sapo) y de `8ba2bc6` (rumbo del tejo sin guía). Lo más probable es que no tenga esos dos cambios. Confirmar en Play Console el estado de revisión antes de describir lo que ven los testers. |
| Beta USB | `co.juegosdecasa.siloe.prueba` | compilación 9AEEA0D0 | Probada en el 2201117TL ([tiros de tejo](../tejo-rumbo/README.md)). Es una instalación independiente de la Alpha. |

El código de ocho caracteres aparece en **Ajustes y práctica**, bajo el título.
En la hoja de cinco personas va en la columna `compilacion`, y el canal en `canal`.

## Registro de la ejecución

Cada vez que se ejecute, completar una fila. No se inventan resultados: si no se ha
ejecutado, la fila queda pendiente.

| Fecha | Compilación | Dispositivo | Resolución | Prueba | Resultado | Observado |
|---|---|---|---|---|---|---|
| 2026-12-20 | — | — | — | `Verificar.ps1 -Prueba Navegacion` | **Pendiente.** No se ejecutó. | La sesión corrió en un contenedor Linux sin Unity 6000.3.28f1, sin Windows y sin el 2201117TL. Los servidores de descarga de Unity estaban bloqueados y Unity pide una licencia con cuenta. Solo se comprobó que el C# modificado no tiene errores de sintaxis (analizador tree-sitter vía ast-grep). |

Para ejecutarla en Windows, desde `prototipo/SiloeUnity`:

```powershell
.\Verificar.ps1 -Prueba Navegacion
```

Revisa los recorridos en 480 × 720 y 480 × 1025. Debe terminar con
`Completado navegacion720` y `Completado navegacion1025`. La línea
`Primer tiro OK · …` de `Logs/navegacion*.log` trae el conteo de pasos.
Las capturas quedan en `Logs/Club/PrimerTiro*.png`. Son del reproductor de
pruebas de Windows, no del teléfono.

## Qué cubre el ensayo nuevo

`EnsayarPrimerTiro()` en `Assets/EnsayoNavegacion.cs`, al final de la prueba de
navegación. Usa perfiles temporales en memoria y al final restaura el perfil anterior.

1. **Perfil nuevo · tejo.** Mapa → Juegos → Atrás cierra Juegos → Juegos → Tejo → Jugar →
   presentación automática → lección → cerrar lección → primer tiro → Atrás pausa →
   Atrás reanuda → Atrás pausa → Volver al patio, que deja en la mesa de tejo → Atrás a Juegos.
2. **Perfil nuevo · sapo.** Juegos → Sapo → Jugar → Atrás cierra la lección → primera
   argolla → Atrás pausa → Volver al patio (mesa de sapo) → Atrás a Juegos → Atrás al mapa.
   Sin copas ganadas.
3. **Perfil con tres copas guardadas** (Siloé, Alameda y San Antonio en tejo, leídas de un
   guardado). Juegos → Tejo → Jugar → Atrás salta la presentación, sin lección → duelo
   completo → Atrás salta la celebración → resultado. **Revancha**: no cambia el guardado.
   Primer tiro de la revancha → salir a la mesa. Conserva la experiencia y las tres copas.

El botón Atrás se prueba de verdad: `Atras` reúne las 38 lecturas de Escape del juego y
el ensayo la activa durante un cuadro, así que `Update` la recibe como en Android. En la
compilación de Android `Atras` es exactamente `Input.GetKeyDown(KeyCode.Escape)`.

### Pasos que exige el código (por confirmar al ejecutar)

| Recorrido | Acciones |
|---|---|
| Perfil nuevo, mapa → primer tejo | 4 toques (Juegos, Tejo, Jugar, cerrar lección) + el tiro. Además, unos 2,5 s de presentación. |
| Perfil nuevo, mapa → primera argolla | 3 toques + Atrás o un toque para cerrar la lección + el tiro |
| Salir del tejo y volver a Juegos | 3 (Atrás, Volver al patio, Atrás). Antes eran 4. |
| Perfil con tres copas, mapa → primer tejo | 3 toques + el tiro |

El ensayo falla si el primer tiro pide más de 4 pasos o si volver a Juegos pide más de 3.

## Hallazgos de la lectura del código

- **La salida ahora regresa a donde se entró** (aprobado por el dueño el 2026-12-20). Antes,
  al salir de un duelo libre abierto desde Juegos, `Patio()` limpiaba `desdeJuegos` y dejaba
  a la persona en la vista general de Mi Patio. Ahora `SalirDelDuelo()` vuelve a la mesa del
  mismo juego, y Atrás lleva a Juegos. Vale para los cinco juegos del catálogo y para el
  duelo en un mismo teléfono. Si se entró desde el patio, todo sigue igual. En dominó, la
  mesa vuelve a mostrar la modalidad inicial, igual que al entrar desde Juegos.
- **La acción primaria ya existe.** En duelo libre el resultado muestra «REVANCHA» como
  botón principal y «VOLVER AL PATIO» como salida. En las copas muestra «SIGUIENTE DUELO»,
  «REINTENTAR» o «VER MI COPA». El sapo de copa ofrece «SIGUIENTE DUELO», «REVANCHA» o
  «IR A …». No se agregó otro botón. El ensayo comprueba que la revancha no repite premios.
- **Lección en el primer duelo.** Un perfil nuevo ve una lección de tejo o de sapo antes de
  su primer tiro. Atrás la cierra sin salir del juego. Medir con personas si esa lección
  ayuda o retrasa el primer tiro.

## Riesgo para el bloque 2

`3465233` y `8ba2bc6` cambiaron el apoyo de las argollas del sapo y el rumbo del tejo. Un
código de reto creado con una compilación anterior, como la Alpha de código 3, podría no
reproducir la misma marca en la compilación actual. Hay que probarlo con códigos antiguos
de tejo y sapo antes de compartir retos, y advertir cuando no se pueda garantizar la
equivalencia.
