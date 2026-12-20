# Sonido del patio de Siloé

El [banco de Unity](../../../prototipo/SiloeUnity/Assets/Resources/Audio) contiene 12 efectos, 11 llamadas y 66 reacciones humanas, estas últimas en mono a 24 kHz. El juego funciona sin conexión. Ni la grada ni la tienda tienen diálogos.

## Música y rocola

[Comparar las tres propuestas para Siloé](musica/README.md) · [Escuchar 30 segundos](musica/Siloe-ABC.mp3)

## Reacciones de los personajes

[Escuchar los once personajes](../../../prototipo/SiloeUnity/capturas/pulso/Once.mp3). Cada grupo dura 3,24 segundos y contiene el primer festejo, sorpresa y lamento. En orden se oyen Don Efra, La Caleña, El Flaco, El Mono, Don Gilberto, Doña Marleny, Nina, Lucho, El Coste, El Tureño y Javier. Son montajes distintos de las tomas humanas existentes. En la tarima se oye la risa del ganador junto con su llamada de percusión. El control de grada regula ambas.

### Comparaciones anteriores

[Escuchar la versión C](../../../prototipo/SiloeUnity/capturas/sonido/Personajes-C.mp3) · [Comparar B y C por personaje](../../../prototipo/SiloeUnity/capturas/sonido/Comparacion-BC.mp3)

[A · Síntesis inicial](../../../prototipo/SiloeUnity/capturas/sonido/Personajes-A.mp3) · [B · Doce reacciones con texturas naturales](../../../prototipo/SiloeUnity/capturas/sonido/Personajes.mp3)

En cada grupo se oyen, en orden, festejo, asombro y lamento. En la muestra C se repite la secuencia con la segunda interpretación a los 12,96 segundos. La comparación alterna la toma anterior y la nueva del mismo personaje.

| Inicio | Personaje | Sonido |
| --- | --- | --- |
| 0 s | El Flaco | Risa nerviosa y suspiro rápido |
| 3,24 s | El Mono | Carcajada aguda y sorpresa breve |
| 6,48 s | Don Gilberto | Risa grave y resoplido de disgusto |
| 9,72 s | Marleny | Risa contenida y suspiro largo |

La animación y el sonido consultan la misma función de [Grada.cs](../../../prototipo/SiloeUnity/Assets/Grada.cs). En los tiros al piso se alternan los dos hinchas de quien lanzó. De cada tres mechas o embocinadas, se oyen dos festejos del equipo y un gesto de asombro del rival. En la moñona festejan dos personajes con una pequeña separación para dejar oír la mecha. Un tiro normal en greda deja espacio al golpe.

## Mezcla

- **Música** ajusta la rocola y los remates. Baja al apuntar y deja espacio al vuelo, el golpe y las reacciones de la grada.
- **Golpes** controla el vuelo, los impactos y la explosión. La posición del contacto determina el balance entre izquierda y derecha.
- **Grada** controla las reacciones, los aplausos y el silbido.
- **Ambiente** controla los insectos, los motores lejanos, los vasos y las botellas. El fondo baja al apuntar y durante el impacto.

## Generación

Ejecuta `node arte/audio/siloe/mezcla.cjs` en la raíz del repositorio para regenerar los WAV. El script usa funciones de Node sin dependencias externas. En [gestos.cjs](gestos.cjs) cada fila lleva la fuente, el inicio y fin del fragmento en segundos, su posición en la reacción, su duración final, la ganancia y, opcionalmente, la curva de velocidad, el ataque y el tiempo de salida. Si el inicio supera al fin, el sonido se reproduce al revés.

## Fuentes de la versión C

Los [recortes de las tomas humanas](fuentes/Humanas) son archivos WAV mono de 24 kHz y 16 bits. La tabla indica los tiempos en las grabaciones originales. El generador cambia la velocidad, el tono y la envolvente de cada fragmento. La mezcla usa ajustes de volumen por toma y reflexiones breves. Los dos archivos de cada gesto se alternan independientemente en [Sonidos.cs](../../../prototipo/SiloeUnity/Assets/Sonidos.cs). El segundo lleva el sufijo 2.

| Autor y enlace | Licencia indicada | Fragmentos |
| --- | --- | --- |
| [sagetyrtle](https://commons.wikimedia.org/wiki/File:Laughter(s).ogg) | CC0 1.0 | RisaAbierta (0.57–2.11 s), Aire (12.08–12.48 s), Risita (26.12–27.78 s), Gesto (28.26–28.68 s), Asombro (42.54–42.98 s), RisaAlta (42.96–44.19 s) |
| [ezwa](https://commons.wikimedia.org/wiki/File:Four_sighs.ogg) | Dominio público | Suspira (1.11–2.12 s), SuspiraSuave (7.47–8.41 s) |
| [cchenail](https://sfxfree.com/sound/fs-611480-solo-adult-male-laugh) | CC0 1.0 | RisaBreve (0.11–1.59 s), RisaRapida (5.21–6.52 s), RisaGrave (18.08–19.49 s), RisaCorta (15.36–16.12 s) |
| [stuxer](https://sfxfree.com/sound/fs-401214-adult-male-extended-laugh) | CC0 1.0 | Carcajada (3.61–4.99 s), CarcajadaAlta (0.42–1.94 s) |
| [sandralaughs](https://sfxfree.com/sound/fs-519201-frustrated-male-sigh) | CC0 1.0 | Soplo (1.84–2.82 s), Aspira (0.57–1.39 s) |
| [esperar](https://sfxfree.com/sound/fs-171942-surprised-male-breath-gasps) | CC0 1.0 | Susto (1.41–1.92 s), SustoGrave (9.1–9.76 s), SustoCorto (12.62–13.12 s) |
| [salemaudio](https://sfxfree.com/sound/fs-803168-male-effort-groans) | CC0 1.0 | Queja (5.53–6.3 s), Hipo (1.57–2.01 s), Salto (7.25–7.72 s) |
| [lipalearning](https://sfxfree.com/sound/fs-427972-angry-male-frustration-grunts) | CC0 1.0 | Duda (0.51–1.02 s), Resopla (1.9–2.39 s), Disgusto (10.27–10.91 s), QuejaCorta (4.29–4.74 s) |

## Fuentes de la versión B

La versión B se conserva para comparar. Para regenerarla sin afectar al juego, ejecuta `node arte/audio/siloe/mezcla.cjs --version-b`. Los archivos se escriben en `prototipo/SiloeUnity/Logs/version-b`.

Las cinco tomas de [fuentes](fuentes) se convirtieron a PCM mono de 24 kHz y 16 bits con filtrado de graves y agudos. Estas tomas quedan fuera de la versión C.

| Archivo local | Grabación de origen | Autor | Licencia indicada |
| --- | --- | --- | --- |
| Trino.wav | [Guinea Pig Happy](https://commons.wikimedia.org/wiki/File:Guinea_Pig_Happy.ogg) | The undertow | Dominio público |
| Chillido.wav | [Guinea Pig Feeding Wheek](https://commons.wikimedia.org/wiki/File:Guinea_Pig_Feeding_Wheek.ogg) | The undertow | Dominio público |
| Grunido.wav | [Piglet squeal 01](https://commons.wikimedia.org/wiki/File:618483_foleyhaven_piglet-squeal-01.flac) | Foleyhaven | CC0 1.0 |
| Ronroneo.wav | [Purring cat](https://commons.wikimedia.org/wiki/File:Purring_cat.oga) | Mysid | Dominio público |
| Arrullo.wav | [Dove cooing](https://commons.wikimedia.org/wiki/File:Dove_cooing.ogg) | mary905 | Dominio público |

La [entrevista con el equipo de sonido de My Father's Dragon](https://www.asoundeffect.com/my-fathers-dragon-sound/) sirvió de referencia para buscar la emoción de cada gesto en grabaciones naturales.

[PruebasSonido.cs](../../../prototipo/SiloeUnity/Assets/Editor/PruebasSonido.cs) verifica el banco, la duración de los gestos y la selección de sonidos para ambos turnos.
