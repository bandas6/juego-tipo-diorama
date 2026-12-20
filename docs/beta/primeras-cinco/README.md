# Primeras cinco personas · hoja corta

Bloque 0 de [PLAN-PARA-CLAUDE.md](../PLAN-PARA-CLAUDE.md). Es una versión de
diez minutos del [protocolo completo](../PRUEBA-JUGADORES.md), pensada para
encontrar los problemas más gruesos antes de la prueba cerrada. Con cinco
personas se ven tropiezos de uso; **no** sirve para calcular retención.

Lo que se anota va en [cinco.csv](cinco.csv) **en tu computador, fuera de
Git**: el archivo del repo es solo la plantilla vacía. Nada de nombres,
teléfonos, fotos ni grabaciones. Cada persona es un número: P1 a P5.

## Antes de empezar

- [ ] Teléfono de prueba con un **perfil nuevo**, volumen a tu gusto y
      batería cargada. Tus partidas personales, guardadas aparte.
- [ ] Anota en la fila: código de compilación (Ajustes y práctica, bajo el
      título), si es la beta USB o la Alpha de Play, el modelo y la fecha.
- [ ] Ten un cronómetro a mano (el del reloj del celular sirve).
- [ ] Mezcla: al menos dos personas que hayan jugado tejo o sapo de verdad y
      al menos dos que nunca.
- [ ] Pide permiso para mirar: «Quiero ver cómo usas el juego, no te estoy
      evaluando a ti. Si algo no se entiende, es culpa del juego».

## Durante (unos 10 minutos)

No señales botones, no expliques el gesto y no digas «muy bien». Si la
persona pregunta, responde «¿Tú qué harías?». Solo ayuda si pasa un minuto
completo bloqueada, y anótalo.

1. **Entrega el teléfono en el mapa** y pregunta: **«¿Qué harías aquí?»**.
   Mira en silencio 30 segundos. Anota lo primero que toca.
2. Pide: **«Juega una partida de tejo o sapo»**. Arranca el cronómetro en
   ese momento y páralo en el **primer tiro válido** (el tejo o la argolla
   sale y cae). Anota aparte:
   - cuánto demoró la **carga** inicial, si hubo;
   - **toques equivocados** (tocó algo que no respondió o que llevó a otro
     lado);
   - dónde se **bloqueó**, si le pasó.
3. Deja que termine la partida. Al final pregunta: **«¿Quién ganó y por
   qué?»**. Anota si lo explica bien, a medias o no.
4. **Espera cinco segundos callado.** ¿Busca otra partida por su cuenta?
   ¿Cuál? (revancha, otro juego, sale). No lo sugieras.
5. Pregunta: **«¿Qué le mostrarías a un amigo?»**. Copia sus palabras.
6. Cierre: «¿Qué te confundió?». Una frase basta.

## Cómo leer las cinco filas

| Si… | Entonces… |
|---|---|
| 4 o 5 hacen el primer tiro en menos de 60 s sin ayuda | La entrada funciona; seguir con el bloque 2 (retos). |
| 2 o más tropiezan **en el mismo sitio** | Corregir ese paso primero y probar con personas nuevas. |
| Llegan rápido pero fallan mucho el tiro | Es puntería, no navegación: anotarlo aparte. |
| Nadie busca otra partida solo | Revisar la pantalla de resultado y la revancha (bloque 1). |
| Nadie sabe qué mostrarle a un amigo | El gancho para compartir no está claro: pesa en el bloque 2. |

## Columnas de cinco.csv

| Columna | Qué poner |
|---|---|
| `id` | P1 a P5 |
| `fecha` | AAAA-MM-DD |
| `compilacion` | Código de ocho caracteres de Ajustes y práctica |
| `canal` | `usb` o `alpha` |
| `modelo` | Modelo del teléfono |
| `experiencia` | `si` si ha jugado tejo o sapo de verdad; `no` si no |
| `primer_toque` | Qué tocó primero en el mapa |
| `juego` | `tejo` o `sapo` |
| `carga_s` | Segundos de carga, si hubo |
| `segundos_primer_tiro` | Desde «Juega una partida» hasta el primer tiro válido |
| `toques_equivocados` | Número |
| `bloqueo_en` | Pantalla o paso donde se trabó; vacío si no |
| `ayuda` | `1` si tuviste que ayudar; `0` si no |
| `explica_resultado` | `si`, `parcial` o `no` |
| `repite_solo` | `revancha`, `otro:<juego>`, `sale` o `nada` |
| `mostraria_a_amigo` | Sus palabras, cortas |
| `confusion` | Una frase |
