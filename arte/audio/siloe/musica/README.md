# La rocola de Siloé

[Comparar las tres músicas en 30 segundos](Siloe-ABC.mp3)

Los fragmentos empiezan en 0, 10 y 20 segundos. Contienen los primeros cuatro compases de cada tema. Las versiones completas tienen un desarrollo y un cierre propio. Unity reproduce versiones en bucle de las tres piezas. El patio empieza con A y la cancha con B. La rocola recuerda la selección de cada lugar. En el marcador final se escucha un remate de A si ganas, el trombón de C si pierdes y el acorde final de C si empatas.

| Tema | Pulso | Duración | Sonoridad | Pistas editables |
| --- | --- | --- | --- | --- |
| [A · Salsa de esquina](A-Salsa-de-esquina.mp3) | 103 BPM | 39,44 s | −16,1 LUFS | [MIDI](A-Salsa-de-esquina.mid) |
| [B · Verbena de barrio](B-Verbena-de-barrio.mp3) | 96 BPM | 42,08 s | −16,1 LUFS | [MIDI](B-Verbena-de-barrio.mid) |
| [C · Salsa caricaturesca](C-Salsa-caricaturesca.mp3) | 114 BPM | 39,95 s | −16,2 LUFS | [MIDI](C-Salsa-caricaturesca.mid) |

- **A.** El piano anticipa los cambios de acorde. La trompeta presenta la melodía, la flauta responde a partir del segundo 19 y vuelven los metales para el cierre.
- **B.** Cumbia de barrio con acordeón y guitarra a contratiempo. El clarinete toma la melodía en el segundo 20. El raspado de güiro y la percusión imitan el movimiento de la guacharaca.
- **C.** Marimba y clarinete juegan con una llamada de cuatro notas. El trombón responde en los silencios. En el segundo 17 las cuerdas punteadas repiten el gesto.

Las melodías y arreglos son originales. Los MP3 son interpretaciones con instrumentos virtuales del banco [GeneralUser GS de S. Christian Collins](https://schristiancollins.com/generaluser). Cada MIDI tiene las partes por separado. El timbre puede cambiar si se reproduce con otro banco.

## Música y ambientes de los barrios

Siloé abre con *Verbena de barrio*, Alameda con [Son de galería](E-Son-de-galeria.mp3) y San Antonio con [Luna del mirador](F-Luna-del-mirador.mp3). La quinta canción de la rocola se inspira en el pasillo. En sus 32 compases de 3/4 a 144 pulsos por minuto, la guitarra y la flauta se turnan sobre el contrabajo. El [MIDI](F-Luna-del-mirador.mid) conserva el compás y los instrumentos por separado. El bucle de 40 segundos integra la reverberación final en el primer compás.

[Tres ambientes aislados](../Ambientes.mp3) reúne siete segundos de cada lugar en orden de copa. El generador sintetiza los sonidos sin voces ni grabaciones externas. Cada bucle mono dura 24 segundos y se controla desde **Ambiente**.

## Regenerar las maquetas

Se usaron Node 24, FFmpeg, SpessaSynth Core 4.4.16 y [GeneralUser-GS.sf2](https://github.com/mrbumpy409/GeneralUser-GS). Para reproducir la mezcla, guarda el banco en `prototipo/SiloeUnity/Logs/musica`. El SHA-256 del archivo usado es `9575028c7a1f589f5770fccc8cff2734566af40cd26ed836944e9a5152688cfe`. El sintetizador y el banco quedan fuera del juego. Con FFmpeg disponible en el PATH, ejecuta desde la raíz del repositorio lo siguiente.

```powershell
npm.cmd install --prefix prototipo/SiloeUnity/Logs/musica --ignore-scripts spessasynth_core@4.4.16
node arte/audio/siloe/musica/salsa.mjs
node arte/audio/siloe/musica/verbena.mjs
node arte/audio/siloe/musica/caricatura.mjs
node arte/audio/siloe/musica/comparar.mjs
node arte/audio/siloe/musica/juego.mjs
node arte/audio/siloe/musica/mirador.mjs
node arte/audio/siloe/ambientes.mjs
node arte/audio/siloe/musica/gira.mjs
node arte/audio/siloe/ambientes.mjs --gira
```

### Gira

Los tres temas de viaje se generan con el mismo estudio y banco local. Los MIDI y MP3 sirven para revisión. Unity usa cortes Ogg de compases enteros en estéreo. Cada destino conserva su propia selección de rocola.

| Destino | Partitura | Bucle | Ambiente de 24 s |
| --- | --- | --- | --- |
| Medellín | [Flores en el cable](H-Flores-en-el-cable.mp3) | 36 s | Aves y rodadura |
| Bogotá | [Farol del cerro](I-Farol-del-cerro.mp3) | 32 s | Llovizna y bicicleta |
| Cartagena | [Vela en la bahía](J-Vela-en-la-bahia.mp3) | 38,4 s | Olas y madera |

[Escuchar los ambientes aislados](../Viaje-Ambientes.mp3). El parámetro `--gira` genera únicamente los tres ambientes de viaje.

Los valores de posición y duración en las partituras están en semicorcheas. La mezcla usa normalización en dos pasadas. `comparar.mjs` mide los MP3 exportados. `juego.mjs` parte de las tres mezclas estéreo sin comprimir en Logs/musica y exporta los bucles y remates Ogg Vorbis a Assets/Resources/Musica. Usa 16 compases en la A y la B y 18 en la C.
