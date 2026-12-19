# Sapo · Apoyo y dirección

[Abrir la maqueta interactiva](index.html) · [Medición en C#](Medicion.cs)

Propuesta para evaluar. El fondo de la segunda vista es un recorte de la grabación real del 2201117TL en la beta 726C7CBD. El indicador se dibuja encima en HTML. La simulación y la interfaz instaladas siguen intactas.

## Por qué quedan argollas suspendidas

En [Argolla.Simular](../../../prototipo/SiloeUnity/Assets/Argolla.cs#L290), el radio del hueco es 0,092 y el exterior de la argolla es 0,050 en coordenadas del mueble. La entrada solo ocurre cuando la distancia entre centros es como máximo 0,042. Si el golpe es fuerte, la normal del borde siempre tiene una componente que mira hacia fuera. Con poca velocidad, el modelo reduce el deslizamiento hasta detener la argolla y permite que quede plana aunque el peso quede sin apoyo.

La regla se entiende mejor midiendo el porcentaje **del metal de la argolla que queda sobre el hueco**. Según [FichaSapo](../../../prototipo/SiloeUnity/Assets/FichaSapo.cs#L41), el radio interior es el 54 % del exterior. Incluso una argolla centrada tapa con su metal solo el 20,9 % del área del hueco. Medir el 50 % del hueco impediría anotar.

## Prueba de la simulación actual

La medición usa TandaSapo de la compilación de pruebas de Unity para Windows. Se recorren 85 posiciones laterales de −126 a 126 en pasos de 3 y 89 potencias del 12 % al 100 % por mesa. Una sola argolla por lanzamiento, sin ayuda ni pulso. Se mide el estado final tras los rebotes. Se compararon los totales y el caso extremo a 30 y 60 FPS.

| Mueble | Tiros | Anotaron | En reposo en la tabla sin punto | Al menos la mitad del metal sobre el vacío | Apoyo insuficiente según el modelo plano |
| --- | ---: | ---: | ---: | ---: | ---: |
| Siloé | 7.565 | 1.145 | 3.920 | 416 | 288 |
| Doble | 7.565 | 1.175 | 3.799 | 433 | 303 |
| Alameda | 7.565 | 517 | 4.441 | 184 | 142 |
| Total | 22.695 | 2.837 | 12.160 | 1.033 | 733 |

Los 733 casos forman parte de los 1.033. Los tiros que terminan fuera de la tabla quedan fuera de los dos últimos cálculos. Este barrido uniforme no representa la frecuencia de fallos en jugadores humanos. Se aproxima el metal con una corona circular y se ignoran biseles, contacto lateral con la figura y otras piezas. Para Siloé, un lateral de −123 al 40 % terminó tras tres rebotes a 0,042390 del hueco 5, con 99,91 % del metal sobre el vacío y cero puntos.

## Recomendación para la siguiente beta

1. Mantener la entrada directa. Para una pieza lenta, estimar el apoyo sobre el borde. En el modelo ideal de aro rígido plano, el centro de masa pierde apoyo cuando la distancia entre centros baja de √(0,092² − 0,050²) ≈ 0,07723. Esto corresponde aproximadamente al 55,3 % del metal sobre el vacío. La mitad exacta corresponde a 0,08329. Entre ambos umbrales conviene distinguir si el último impulso continúa hacia dentro o se aleja.
2. Antes de dar por quieta la pieza, resolver el apoyo tras el último choque de la tanda. En una caída, inclinarla sobre el labio y dejarla bajar en unos 0,15–0,22 s. Evitar que atraviese otra argolla o se desplace hacia el centro como atraída por un imán. Anotar una sola vez al quedar comprometida la caída. Conservar los rebotes rápidos y los límites propios de las bocas y el espaldar.
3. En [Sapo.cs](../../../prototipo/SiloeUnity/Assets/Sapo.cs#L331), al apuntar con guía desactivada, proyectar un abanico corto sobre la parte inicial del carril. Usar la dirección del tiro sin asistencia con el desvío real del pulso, longitud fija y un trazo central corto. La maqueta exagera el giro para evaluar legibilidad. En el juego, comprobar que el eje concuerde con la salida, atenuar las flechas estáticas y retirar el cono al soltar. Mantener el medidor de fuerza independiente. Eliminar cualquier pista de destino durante el arrastre sin guía.
4. Validar tres mesas, bordes interiores y exteriores, dos argollas que se empujan, seis tiros por turno, puntuación sin duplicados y paridad con la CPU. Repetir el barrido con 30 y 60 FPS y revisar la dificultad de la copa antes de tocar los parámetros del rival.

## Repetir la medición

Con la compilación de pruebas existente en este equipo, ejecutar desde la raíz en PowerShell. Solo se escribe el ejecutable del diagnóstico en Logs.

```powershell
$mono='C:/Program Files/Unity/Hub/Editor/6000.3.28f1/Editor/Data/MonoBleedingEdge'
$m=(Resolve-Path 'prototipo/SiloeUnity/Logs/Ensayo/Patio_Data/Managed').Path
$env:MONO_PATH=$m
& "$mono/bin/mono.exe" "$mono/lib/mono/4.5/mcs.exe" "-r:$m/UnityEngine.CoreModule.dll" "-r:$m/Assembly-CSharp.dll" "-r:$mono/lib/mono/4.5/Facades/netstandard.dll" -out:prototipo/SiloeUnity/Logs/Medicion.exe docs/beta/sapo-apoyo/Medicion.cs
if($LASTEXITCODE -eq 0){ & "$mono/bin/mono.exe" prototipo/SiloeUnity/Logs/Medicion.exe }
```
