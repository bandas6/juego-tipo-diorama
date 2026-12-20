# El elenco de San Antonio

Las láminas [Meli, Toto y doña Luz](Mirador.png) y [Beto y Vicky](Finalistas.png) se generaron con la herramienta integrada de imágenes. La referencia de línea y proporciones fue [Alameda](Alameda.png). Los retratos, medallas y cuerpos se extraen de las mismas láminas. [Grada del mirador](../../blender/cancha-siloe/Grada-Mirador.blend) contiene las cinco mallas articuladas. [Ver la tarima en el editor](../../../prototipo/SiloeUnity/capturas/mirador/Tarima-Unity.mp4).

## Regeneración

Desde la raíz, con Chrome y Playwright disponibles para Node. Las dos órdenes de audio utilizan el banco de gestos humanos del proyecto y los [instrumentos de la rocola](../../audio/siloe/musica/README.md). Los recortes del cuerpo en `alameda.cjs`, el centro de los ojos en `Grada.cs` y el marco de cada figura en `animar_grada.py` deben coincidir.

```powershell
node arte/krita/grada/alameda.cjs --mirador
node docs/diseno/siloe-interfaz/exportar-verbena.cjs --mirador
node arte/audio/siloe/mezcla.cjs --mirador
node arte/audio/siloe/musica/rivales.mjs G-Mirador
$blender = 'C:\Program Files\Blender Foundation\Blender 5.3\blender.exe'
& $blender -b --factory-startup --python-exit-code 1 --python arte/blender/cancha-siloe/animar_grada.py -- --mirador
& $blender -b --factory-startup --python-exit-code 1 --python arte/blender/cali/estrellas.py
```

## Instrucciones originales de generación

### Mirador

Make a single transparent game sprite atlas. Use the existing game sheet as drawing style reference ONLY. Entirely NEW original ADULT Colombian tejo tournament rivals in artistic San Antonio, Cali. All looking LEFT, turned three quarter towards the viewer's LEFT, facing left. Match these hand-inked caricatures exactly in style and proportions. Enormous expressive open white eyes, one single round black pupil per eye looking left, eyebrows, huge heads 1/3 of full height, big cheeky self-assured smiles, bold clean black outlines, saturated cel colors, sparse hatch accents, playful attitude. Two arms and two legs per person. Bodies full length including both shoes, standing straight feet on same baseline, equal heights, each fills 92 percent height. One centered figure per equal column, wide transparent gaps, nothing crosses a column boundary. NO text, labels, shadows, background, props outside the clothing, no ground. No copying the original people. LANDSCAPE ratio 3:2. EXACTLY THREE figures. Left third: Meli, athletic 27yo tan Colombian mural painter woman with thick wavy dark brown hair up in a bun, coral backwards baseball cap with teal underside, small paint splash on cheek, yellow T-shirt under bright indigo denim overalls with paint splashes, hands tucked inside big front pocket, red low sneakers. Center third: Toto, slender dark skinned Afrocolombian man of 40, jaunty short-brimmed cream fedora with navy band, pencil moustache, open short sleeved vibrant purple tropical patterned shirt over white tank top, gold chain, sharp high-waisted navy slacks and black and white salsa shoes, hands in pants pockets. Right third: Doña Luz, plump older woman 63 with silver hair in a high bun with bright red flower, brown skin, round cheeks, red short-sleeve blouse with white polka dots and a tied waist, flouncy calf length turquoise skirt, low yellow sandals, gold hoop earrings, both hands on hips.

### Finalistas

Make a single transparent game sprite atlas. Use the existing game sheet as drawing style reference ONLY. Entirely NEW original ADULT Colombian tejo tournament rivals in artistic San Antonio, Cali. All looking LEFT, turned three quarter towards the viewer's LEFT, facing left. Match these hand-inked caricatures exactly in style and proportions. Enormous expressive open white eyes, one single round black pupil per eye looking left, eyebrows, huge heads 1/3 of full height, big cheeky self-assured smiles, bold clean black outlines, saturated cel colors, sparse hatch accents, playful attitude. Two arms and two legs per person. Bodies full length including both shoes, standing straight feet on same baseline, equal heights, each fills 92 percent height. One centered figure per equal column, wide transparent gaps, nothing crosses a column boundary. NO text, labels, shadows, background, props outside the clothing, no ground. No copying the original people. SQUARE. EXACTLY TWO characters. Left half: Beto, middle-aged stocky tan Colombian male coffee shop owner, prominent round nose, glorious short auburn full beard and moustache, black curly hair quiff, bushy dark brows, teal short sleeve rolled up shirt with a coffee brown cross back barista apron with brass buckles, blue jeans, tan work boots. Arms folded. Right half: Vicky, powerful confident Afro-Colombian woman, 36, deep brown skin, voluptuous shiny black curly hair swept up in a high ponytail above her head with vivid fuchsia hibiscus blossoms, gold long earrings, sharply arched eyebrows, bold lipstick, big dazzling smile. Short-sleeve bright magenta ruffle blouse, yellow belt, high waisted tapered midnight purple trousers, magenta dance heels. Hands on hips, proud. Center x25% and x75%.
