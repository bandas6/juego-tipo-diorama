# Ideas de UX y UI

Ideas para discutir, no decisiones. Cuando se escoja una, pasa a
`DECISIONES.md` con su porqué.

**Fuentes:** la guía de diseño móvil del proyecto (2025–2026) y guías de
juegos móviles. Casi todo lo que hay sobre UX de juegos es **práctica de
estudios y plataformas, no estudios controlados**; la fuente más sólida es la
documentación de Epic para móvil en Fortnite. Lista completa al final.

---

## 1. Para quién diseñamos

| Quién | Qué necesita | Consecuencia de diseño |
|---|---|---|
| Joven que ya juega en el celular | reto, revancha, mostrar su cancha | puntajes, retos, decoración |
| Adulto o persona mayor que juega tejo de verdad | entender sin tutorial largo, ver bien | botones y textos grandes, gesto que ya conoce |
| Niño | jugar con la familia | modo asistido, nada de alcohol ni apuestas |
| Celular de gama baja | que cargue rápido y no se caliente | low-poly, 30 fps estables, descarga pequeña |

**Ojo con el tono cultural:** el tejo real va muy de la mano con la cerveza.
Para "todas las edades" (y para la clasificación en las tiendas), la cancha
se decora con gaseosa, empanadas, banderines y música, **no con marcas de
cerveza ni apuestas**. La pólvora de las mechas sí es parte del encanto.

## 2. Principios

1. **Jugar en el primer minuto.** Abrir y estar lanzando en un toque, sin
   cuenta, sin menús largos. El tutorial es el primer lanzamiento.
2. **Una acción principal por pantalla, abajo, al alcance del pulgar.** En el
   juego, la acción es lanzar; en los menús, "Jugar".
3. **El HUD se adapta a lo que hace el jugador** (recomendación de Epic para
   móvil): al apuntar desaparece todo lo que no sea la guía y la fuerza.
4. **Cada acierto se celebra; cada fallo enseña.** El jugador siempre ve por
   qué ganó o perdió puntos.
5. **Lo local es el diferenciador.** Nombres de canchas reales, el barrio,
   las palabras del tejo (mano, mecha, embocinada, moñona, "¡pa' la mecha!").

## 3. Recorrido principal (cuenta diferida)

```
Abrir ─► Cancha de ejemplo ─► Primer lanzamiento guiado ─► Partida corta (vs. CPU)
                                                              │
                     ┌────────────────────────────────────────┘
                     ▼
               Pantalla de inicio
        ┌──────────┼───────────────┬──────────────────┐
        ▼          ▼               ▼                  ▼
     Jugar       Mapa de       Mi cancha          Retar a un amigo
    (rápido)     lugares       (editor)           (enlace por WhatsApp)
                    │               │                  │
                    └───── aquí se pide la cuenta ─────┘
```

- **Sin cuenta:** jugar contra la CPU, jugar en el mismo celular con otra
  persona, ver el mapa.
- **La cuenta se pide en el momento de valor:** guardar tu cancha, marcar un
  lugar, retar a alguien. Se pide en una hoja inferior que dice qué se guardó
  ("Guardamos tu cancha decorada") y al entrar **se sigue la acción**, sin
  volver al inicio.
- **Retos por WhatsApp:** es como se mueve todo en Colombia. "Harnold te reta
  en la Cancha El Bocín de Siloé. ¿Le ganas?". El enlace abre el juego o la
  tienda.

## 4. Pantalla del lanzamiento: opciones, no respuesta

> Esta parte es tu ejercicio 1. **Haz tu boceto primero** y después compáralo
> con estas opciones. Si tu boceto resolvió algo de otra forma, defiéndelo.

| Pregunta | Opción 1 | Opción 2 | Qué hay que vigilar |
|---|---|---|---|
| Cámara | detrás del lanzador, cancha al fondo | primera persona | que el bocín se vea lo bastante grande para apuntar; quizás un acercamiento al apuntar |
| Dónde se jala | en cualquier parte de la mitad de abajo | en un círculo fijo abajo | jalar **hacia abajo** hace que el dedo nunca tape la cancha |
| Mostrar la fuerza | la guía se alarga y engrosa | barra lateral que se llena | una "zona buena" de fuerza que se pueda aprender |
| Mostrar el pulso | la punta de la guía tiembla | círculo de dispersión que crece | que se entienda sin texto |
| Cancelar | devolver el dedo al punto de inicio | botón "x" | evitar lanzamientos por accidente |
| Información fija | marcador arriba, tipo tablero de tiza | marcador en esquina | que nada quede en la zona del pulgar |

## 5. Después de soltar: el momento estrella

- **Cámara que acompaña:** sigue el tejo y hace **cámara lenta** los últimos
  metros si va cerca del bocín. Es la tensión del juego.
- **Mecha:** destello, humo, sonido seco, vibración corta y texto grande
  "¡MECHA! +3". **Moñona:** celebración mayor (+9), confeti de banderines,
  y la gente del público aplaude.
- **Fallo que enseña:** marca dónde cayó y, en las primeras partidas, una
  pista corta ("Te faltó fuerza").
- **Repetición instantánea** de 3 s para compartir las moñonas.
- **Ritmo:** de que cae el tejo al siguiente turno, menos de 3 s. Tocar la
  pantalla salta la celebración.

## 6. Mapa de lugares

- **Mapa estilizado** (pocos colores, sin satélite): carga rápido en gama baja
  y combina con el estilo low-poly.
- **Pines por familia de mecánica** con ícono y texto (no solo color).
- **Ficha del lugar** en hoja inferior: nombre, barrio, foto en 3D de la
  cancha decorada, mejores puntajes y una acción principal: "Jugar aquí".
- **Solo lugares públicos** (canchas, clubes, parques). Botón de reportar y
  "Este lugar es mío" para que el dueño lo reclame (misma lección de App
  Campesinos).

## 7. Editor de decoración ("Mi cancha")

- **Editar desde arriba (vista cenital) y ver el resultado en 3D.** Mover
  cosas en 3D con los dedos frustra; desde arriba es como mover fichas en un
  tablero.
- **Cuadrícula que encaja sola** y rotar en pasos de 90°.
- **Kit cerrado** de ~15 piezas en una bandeja abajo: banderines, bombillos,
  tablero de tiza, nevera de gaseosas, bancas, matas, mural, parlante,
  letrero con el nombre de la cancha, colores de las paredes.
- **Deshacer siempre visible** y "Volver a la plantilla".
- **Presets** ("Cancha de barrio", "Club", "Finca") para quien no quiere
  decorar pieza por pieza.
- **La decoración no cambia el juego** (la cancha mide lo mismo): así las
  partidas siguen siendo justas.

## 8. Identidad visual

> **Decidido el 17 dic 2026: Rótulo de barrio** (ver `DECISIONES.md`, decisión 4).
> Lo de abajo es la comparación inicial de paletas; A y B terminaron siendo
> la misma dirección en modo claro y oscuro.

**Estilo:** low-poly con colores planos e iluminación sencilla. Es bonito,
barato de hacer y rinde en celulares de gama baja.

Tres direcciones para comparar (colores de los menús; el contraste está medido
con el script de la guía):

| Dirección | Armonía | Colores | Carácter | Contraste |
|---|---|---|---|---|
| **A. Greda** | análoga cálida + acento verde | greda `#8F4322`, botón `#B4441C`, verde banderín `#2E7D4F`, fondo `#FBF5EF` | la arcilla de la cancha, tierra, tradición | todo OK (texto blanco sobre el botón: 5,55:1) |
| **B. Noche de barrio** | tema oscuro + ámbar | fondo `#120E0B`, panel `#1C1612`, bombillo `#F2A33A` con texto oscuro, verde `#6FCF97` | el tejo de noche con bombillos, ambiente | todo OK (texto oscuro sobre el ámbar: 8,75:1) |
| **C. Feria** | complementaria | azul `#1F4FA8`, botón `#C8381A`, amarillo `#F5C02E` | colores de la bandera, fiesta, energía | OK salvo el amarillo: **solo como fondo o punto**, nunca como texto (1,69:1) |

Recomendación inicial: **A o B**. A es la más propia del tejo; B queda muy
bien con las explosiones de las mechas. Probar las dos con 5 a 8 personas
antes de decidir.

**Tipografía:** una sola familia redondeada y gruesa para títulos y puntajes
(se lee bien de lejos y en pantallas pequeñas). Texto mínimo de 16.

## 9. Accesibilidad

- **Modo asistido:** guía más larga y pulso menor, para niños, personas
  mayores o quien tenga temblor. Se activa en una pregunta del inicio, no
  escondido en ajustes.
- **Sensibilidad del jalón ajustable** (las guías de Xbox recomiendan un rango
  amplio, de ±50 % o más).
- **Una sola mano:** todo el juego se puede jugar solo con el pulgar.
- **Nunca solo color:** cada jugada se anuncia con ícono y texto.
- **Vibración y sonido con interruptor**; los sonidos importantes tienen
  aviso visual.
- Toques de 44 × 44 como mínimo (48 recomendado) en todos los menús.

## 10. Rendimiento en gama baja

- **30 fps estables** antes que 60 inestables; calidad automática según el
  celular.
- Modelos low-poly, pocas luces en tiempo real, sombras falsas (una mancha
  oscura bajo el tejo).
- Descarga inicial pequeña; las canchas decoradas de otros se bajan al
  abrirlas.
- Medir en un celular barato real desde el primer prototipo.

## 11. Localización (Colombia)

| Tema | Formato |
|---|---|
| Moneda (si hay tienda) | `$5.000`: punto para miles, sin decimales |
| Hora | `3:00 p. m.` |
| Fecha | `martes 17 de diciembre`, abreviada `mar 17 dic`; la semana empieza el lunes |
| Teléfono | `+57 300 123 4567` |
| Lugares | ciudad, barrio y referencia ("Cancha El Bocín, Siloé, Cali") |
| Vocabulario | mano, mecha, embocinada, moñona, bocín, cancha, tejo; tutear con calidez |
| Fechas especiales | torneos en temporada de ferias (Feria de Cali, 25–30 dic) |

## Fuentes

- [Designing for mobile in Fortnite — Epic Games](https://dev.epicgames.com/documentation/fortnite/designing-for-mobile-in-fortnite)
- [Mobile UI design best practices — Unity](https://blog.unity.com/en/games/mobile-ui-design-best-practices-part-1)
- [Best practices from successful mobile indies — Unity](https://unity.com/vn/resources/best-practices-from-successful-mobile-indies)
- [How mobile game UX drives retention in 2026 — EJAW](https://ejaw.net/how-mobile-game-ux-interface-design-drives-player-retention-in-2026)
- [5 mobile UX mistakes that will cost you players — GDevelop](https://gdevelop.io/blog/mobile-ux-mistakes)
- [UX in 3D mobile game development — The Mind Studios](https://themindstudios.com/post/ux-in-3d-mobile-game-development)
- [Game Accessibility Guidelines](https://gameaccessibilityguidelines.com/basic/)
- [Xbox Accessibility Guideline 107: Input — Microsoft](https://learn.microsoft.com/en-us/gaming/accessibility/xbox-accessibility-guidelines/107)
- [Accessibility heuristics for mobile games — Game Developer](https://www.gamedeveloper.com/game-platforms/accessibility-heuristics-and-evaluation-criteria-for-mobile-games)
- [Video game accessibility basics — Unity](https://unity.com/blog/video-game-accessibility-basics)
- Experiencias de desarrolladores con guías de trayectoria que vuelven el juego demasiado fácil: [itch.io](https://itch.io/post/6515596), [Construct](https://construct.net/en/forum/construct-3/how-do-i-8/create-dotted-preview-ball-182760)
