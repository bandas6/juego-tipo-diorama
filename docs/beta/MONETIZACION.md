# De Patio en Patio · cómo validar la monetización

[Comparación de juegos y precios en Colombia](REFERENCIAS-MONETIZACION.md) · [Simulador mensual en pesos](simulador-patio.html)

La combinación elegida para evaluar es decoración permanente de pago y anuncios voluntarios con una recompensa estética temporal. La beta cerrada mantiene los siete juegos completos sin publicidad, compras, conexión obligatoria ni herramientas de seguimiento. La integración definitiva depende de otra decisión del titular.

## Dos opciones dentro de Decorar

Ejemplo de producto futuro para comparar con personas adultas en la entrevista. Una colección llamada **Noche de verbena** podría combinar un toldo bordado, guirnaldas y un letrero pintado. El primer paso siempre sería visualizar en el patio cómo queda el conjunto, sin cobrar ni pedir un anuncio.

| Opción | Qué recibe el jugador | Comportamiento propuesto |
| --- | --- | --- |
| Seguir con mi patio | Conserva su diseño | Siempre disponible. Incluye volver a las decoraciones que ganó jugando |
| Probar las guirnaldas por 24 horas | Uso temporal de un solo detalle | El jugador decide si ve un anuncio. Mostrar la duración antes de aceptar. Al vencer vuelve a su decoración anterior si no la cambió |
| Comprar la colección | Las tres piezas de forma permanente | Pago único con precio local visible, sin renovación. Restaurar la compra con la cuenta de tienda |

Mantener aparte los premios de torneos, los personajes, las fichas ganadas y los recuerdos del viaje. No vender tiros, precisión, reintentos, progreso ni acceso a las ciudades. Ningún anuncio al abrir, perder, pausar, ganar o viajar. Sin anuncios en el tablero. Una oportunidad voluntaria al día sería un límite inicial para investigar. Si ya tiene el conjunto, ocultar la oferta temporal. Si no hay anuncio o no hay conexión, la decoración actual y los juegos siguen funcionando. Si la entrega falla después de completar un anuncio, recuperar la recompensa una sola vez sin exigir otra reproducción.

## Entrevista después de jugar

Primero observar si la persona encuentra Decorar espontáneamente. Pedirle que cambie una pieza, que encuentre un premio de la ruta y que explique qué conservaría si volviera mañana. Solo después, describir las opciones como **propuestas futuras** y alternar el orden en cada sesión. No presentar botones de compra que no funcionen. No solicitar tarjetas ni información de pago.

1. ¿Qué cambiarías de tu patio y qué te gustaría ganar jugando?
2. Si pudieras dejarlo como está, probar una pieza viendo un anuncio o conservar el conjunto por un pago único, ¿qué harías y por qué?
3. ¿Qué seguiría en tu patio mañana? ¿Qué debería pasar si no ves el anuncio?
4. Si te interesó el conjunto, ¿qué precio te parecería razonable en pesos colombianos? Como segunda pregunta, probar una sola cifra por persona, alternando 4.900 y 9.900 COP. Son hipótesis internas para comparar respuestas.
5. ¿En qué momento dejarías de jugar por la publicidad? ¿Qué te haría regresar a tu patio?

Registrar respuestas anónimas con [esta plantilla](interes-patio.csv). Registrar la opción de no gastar con la misma importancia que las otras dos. No guardar direcciones de correo, nombres ni identificadores de dispositivo. Mantener los registros rellenados fuera de Git. La muestra pequeña orienta decisiones de diseño. Las declaraciones de intención no permiten estimar ventas.

## Cómo decidir

- Si menos de ocho de cada diez participantes distinguen lo temporal, lo permanente y lo ganado, corregir el lenguaje y probarlo otra vez. Es una meta interna.
- Si apenas usan Decorar, mejorar la vitrina y el valor de mostrar los recuerdos antes de desarrollar una tienda. Si prefieren conservar las piezas, validar primero un solo paquete. Si valoran probarlas, comparar la alternativa con anuncio frente a una vista previa gratuita.
- Calcular por separado el ingreso mensual por compras (compradores únicos por ingreso neto medio por comprador) y por anuncios (impresiones remuneradas por ingreso por mil impresiones dividido entre mil). Restar costes operativos sin descontar dos veces las comisiones. En un paquete permanente una persona solo puede comprarlo una vez. Para proyectar el mes siguiente hacen falta nuevos compradores.
- Contrastar el resultado con la repetición de partidas, el regreso al día siguiente y a la semana, las quejas y el abandono. Presentar las cifras reales con su denominador. Si se interrumpe la partida, se pierde una decoración o la compra no se restaura, detener la prueba comercial.

## Antes de cualquier integración

Definir audiencia y países. Si hay menores en la audiencia, revisar [Familias de Google Play](https://support.google.com/googleplay/android-developer/answer/9893335?hl=es) antes de seleccionar un proveedor de anuncios. Para bienes digitales, usar [facturación de Google Play](https://support.google.com/googleplay/android-developer/answer/9858738?hl=es) salvo una excepción aplicable verificada. El anuncio debe ser voluntario, con una recompensa inequívoca y posibilidad de rechazarlo sin perjudicar el uso normal. Consultar las [políticas de anuncios bonificados de AdMob](https://support.google.com/admob/answer/7313578?hl=es).

La compilación actual funciona sin permiso de Internet. Cualquier SDK, permisos nuevos o tratamiento de datos exigirían revisar consentimiento, declaraciones de publicidad, privacidad y seguridad de datos, actualizar las comprobaciones técnicas y repetir las pruebas con anuncios de prueba y compras de prueba antes de un lanzamiento comercial.
