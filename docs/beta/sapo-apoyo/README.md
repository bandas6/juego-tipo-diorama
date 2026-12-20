# Sapo · Apoyo y dirección

**Beta USB 8ACF9A16 · 2201117TL** · [Video real de 15 segundos](sapo-8acf9a16.mp4) · [Captura al apuntar](tiro-8acf9a16.jpg)

Prueba de Siloé contra Lucho con guía desactivada. Se apuntó a izquierda y derecha y las marcas regresaron al reposo al soltar. El primer tiro sumó 20 de rebote y el segundo quedó sin puntos. En cuatro ventanas consecutivas con movimiento a 720 × 1600 se registraron 480 cuadros en 16,055 s (29,9 FPS), p95 de 34 ms y un cuadro de 51 ms. La grabación se redujo a 540 × 1200 para compartirla.

[Abrir la maqueta interactiva](index.html) · [Medición en C#](Medicion.cs)

La maqueta HTML conserva la propuesta inicial sobre una grabación de la beta 726C7CBD. La implementación en Unity se mide por separado.

## Resultado en Unity

Se eligió [D · La raya de tiro](tapete.html) tras [comparar tres alternativas](flechas.html). Ambas páginas son maquetas. La beta anterior A2DDEACC había probado el cono y una entrada de rebote de 20 puntos en el 2201117TL.

Con la guía apagada, al alcanzar el 12 % de fuerza, las tres marcas del tapete se iluminan en secuencia. La marca dorada se mueve sobre la raya. El ángulo usa la dirección del tiro con su pulso. La cadencia sube de 0,93 a 1,85 ciclos por segundo mientras aumenta la fuerza. La extensión se mantiene fija para no indicar alcance. Al soltar o cancelar vuelven las marcas de reposo. La guía asistida conserva su trayectoria.

La prueba de Unity verifica 36 combinaciones de potencia, deriva y pulso contra el tiro real sin asistencia, la aceleración de las luces y la restauración de los índices de la malla.

La argolla lenta se inclina hasta 72° y cae en 0,18 s cuando pierde el apoyo. Si aún se sostiene pero ya tiene al menos la mitad del metal sobre el vacío, puede entrar con impulso hacia dentro. Se comprueba de nuevo el apoyo al detenerse. La CPU y el jugador usan la misma simulación.

| Mueble | Tiros | Anotaron | Quietas en tabla sin punto | Mitad o más sobre el vacío | Sin apoyo |
| --- | ---: | ---: | ---: | ---: | ---: |
| Siloé | 7.565 | 1.489 | 3.576 | 72 | 0 |
| Doble | 7.565 | 1.534 | 3.440 | 74 | 0 |
| Alameda | 7.565 | 687 | 4.271 | 14 | 0 |
| Total | 22.695 | 3.710 | 11.287 | 160 | 0 |

Se repitió el barrido con el ensamblado del editor a 30 y 60 FPS. Coincidieron los recuentos y los casos extremos. El tiro de Siloé de −123 al 40 % ahora suma 20 puntos. Las 160 piezas en el límite conservan apoyo según la geometría del aro. En 400 tandas hubo 812 choques y 129 tiros en los que puntuaron fichas anteriores. De 600 gestos, puntuaron 203 sin guía y 366 con guía.

La primera ejecución invirtió el tercer y cuarto duelo. Se ajustó la dispersión de los rivales y se repitió la prueba de 960 tandas por duelo. La media sube en cada uno de los 15 duelos, desde 46,6 hasta 135,8 puntos.

## Diagnóstico anterior · beta 726C7CBD

En [Argolla.Simular](../../../prototipo/SiloeUnity/Assets/Argolla.cs#L290), el radio del hueco es 0,092 y el exterior de la argolla es 0,050 en coordenadas del mueble. La entrada solo ocurre cuando la distancia entre centros es como máximo 0,042. Si el golpe es fuerte, la normal del borde siempre tiene una componente que mira hacia fuera. Con poca velocidad, el modelo reduce el deslizamiento hasta detener la argolla y permite que quede plana aunque el peso quede sin apoyo.

La regla se entiende mejor midiendo el porcentaje **del metal de la argolla que queda sobre el hueco**. Según [FichaSapo](../../../prototipo/SiloeUnity/Assets/FichaSapo.cs#L41), el radio interior es el 54 % del exterior. Incluso una argolla centrada tapa con su metal solo el 20,9 % del área del hueco. Medir el 50 % del hueco impediría anotar.

## Medición inicial

La medición usa TandaSapo de la compilación de pruebas de Unity para Windows. Se recorren 85 posiciones laterales de −126 a 126 en pasos de 3 y 89 potencias del 12 % al 100 % por mesa. Una sola argolla por lanzamiento, sin ayuda ni pulso. Se mide el estado final tras los rebotes. Se compararon los totales y el caso extremo a 30 y 60 FPS.

| Mueble | Tiros | Anotaron | En reposo en la tabla sin punto | Al menos la mitad del metal sobre el vacío | Apoyo insuficiente según el modelo plano |
| --- | ---: | ---: | ---: | ---: | ---: |
| Siloé | 7.565 | 1.145 | 3.920 | 416 | 288 |
| Doble | 7.565 | 1.175 | 3.799 | 433 | 303 |
| Alameda | 7.565 | 517 | 4.441 | 184 | 142 |
| Total | 22.695 | 2.837 | 12.160 | 1.033 | 733 |

Los 733 casos forman parte de los 1.033. Los tiros que terminan fuera de la tabla quedan fuera de los dos últimos cálculos. Este barrido uniforme no representa la frecuencia de fallos en jugadores humanos. Se aproxima el metal con una corona circular y se ignoran biseles, contacto lateral con la figura y otras piezas. Para Siloé, un lateral de −123 al 40 % terminó tras tres rebotes a 0,042390 del hueco 5, con 99,91 % del metal sobre el vacío y cero puntos.

## Criterios de diseño iniciales

1. Mantener la entrada directa. Para una pieza lenta, estimar el apoyo sobre el borde. En el modelo ideal de aro rígido plano, el centro de masa pierde apoyo cuando la distancia entre centros baja de √(0,092² − 0,050²) ≈ 0,07723. Esto corresponde aproximadamente al 55,3 % del metal sobre el vacío. La mitad exacta corresponde a 0,08329. Entre ambos umbrales conviene distinguir si el último impulso continúa hacia dentro o se aleja.
2. Antes de dar por quieta la pieza, resolver el apoyo tras el último choque de la tanda. En una caída, inclinarla sobre el labio y dejarla bajar en unos 0,15–0,22 s. Evitar que atraviese otra argolla o se desplace hacia el centro como atraída por un imán. Anotar una sola vez al quedar comprometida la caída. Conservar los rebotes rápidos y los límites propios de las bocas y el espaldar.
3. En [Sapo.cs](../../../prototipo/SiloeUnity/Assets/Sapo.cs#L331), al apuntar con guía desactivada, proyectar un abanico corto sobre la parte inicial del carril. Usar la dirección del tiro sin asistencia con el desvío real del pulso, longitud fija y un trazo central corto. La maqueta exagera el giro para evaluar legibilidad. En el juego, comprobar que el eje concuerde con la salida, atenuar las flechas estáticas y retirar el cono al soltar. Mantener el medidor de fuerza independiente. Eliminar cualquier pista de destino durante el arrastre sin guía.
4. Validar tres mesas, bordes interiores y exteriores, dos argollas que se empujan, seis tiros por turno, puntuación sin duplicados y paridad con la CPU. Repetir el barrido con 30 y 60 FPS y revisar la dificultad de la copa antes de tocar los parámetros del rival.

## Repetir la medición

Con la compilación de pruebas existente en este equipo, ejecutar desde la raíz en PowerShell. Solo se escribe el ejecutable del diagnóstico en Logs.

```powershell
$mono='C:/Program Files/Unity/Hub/Editor/6000.3.28f1/Editor/Data/MonoBleedingEdge'
$m=(Resolve-Path 'prototipo/SiloeUnity/Logs/Ensayo/Patio_Data/Managed').Path
$a=(Resolve-Path 'prototipo/SiloeUnity/Library/ScriptAssemblies').Path
$env:MONO_PATH="$a;$m"
& "$mono/bin/mono.exe" "$mono/lib/mono/4.5/mcs.exe" "-r:$m/UnityEngine.CoreModule.dll" "-r:$a/Assembly-CSharp.dll" "-r:$mono/lib/mono/4.5/Facades/netstandard.dll" -out:prototipo/SiloeUnity/Logs/Medicion.exe docs/beta/sapo-apoyo/Medicion.cs
if($LASTEXITCODE -eq 0){ & "$mono/bin/mono.exe" prototipo/SiloeUnity/Logs/Medicion.exe }
```
