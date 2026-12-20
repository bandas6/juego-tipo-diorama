# Roadmap

Actualizado el 20 de diciembre de 2026 con el trabajo de la rama
`codex/rey-de-siloe` (17 y 18 de diciembre).

## Hecho

### Diseño (17 dic)
- [x] Análisis del concepto (`CONCEPTO.md`)
- [x] Centro del producto: el juego (decisión 1)
- [x] Primera actividad: tejo (decisión 2)
- [x] Gesto de lanzamiento: jalar y soltar, probado en el celular (decisión 3)
- [x] Ideas de UX y UI, maquetas y dirección Rótulo de barrio (decisión 4)
- [x] 13 vistas de El Patio (Codex) y prototipo web táctil (Claude)

### Juego en Unity (17 y 18 dic)
- [x] Motor: Unity 6 para Android (decisión 5)
- [x] Cancha de Siloé con física de tejo, mechas, mano medida, pulso y guía opcional
- [x] Torneo El Rey de Siloé con 6 rivales, gestos, percusión y dificultad equilibrada
- [x] Copas de tejo, sapo y dominó en Siloé, Alameda y San Antonio (9 copas, 45 duelos)
- [x] Sapo con tandas de seis argollas y apoyo físico de las argollas
- [x] Dominó libre y por parejas, billar (tres bandas, bola 8 y bola 9) y parqués
- [x] Turnos de dos jugadores en el mismo celular y retos por código
- [x] Mi Patio: decorar, ampliar, vitrina de copas y recuerdos 3D
- [x] Ruta vertical hasta Bogotá con Salento, Altagracia, Caldas, Medellín y Cucunubá, más Cartagena directa
- [x] Canicas (Caldas) y cucunubá (Finca del Telar)
- [x] Pasaporte de 9 sellos, ciclo de luz y tráfico en el mapa
- [x] Prácticas de los cinco juegos de mesa, ayudas de contraste, cámara fija y vibración
- [x] Identidad «A · La tienda» con el sapo de latón (decisión 6)
- [x] Nombre visible De Patio en Patio, de Bandsoft Group (decisión 7)
- [x] Paquete 1.0 (3) firmado y enviado a la prueba cerrada Alpha (decisión 8)
- [x] Ficha de Play, política de privacidad y 8 capturas reales
- [x] Borradores de la convocatoria «Los primeros del patio» (sin publicar)
- [x] Plan para validar la monetización (sin integrar nada)

## Sigue, en orden
1. [ ] Confirmar en Play Console que Alpha pasó la revisión
2. [ ] Instalar desde Play en un perfil nuevo y actualizar sin perder progreso
3. [ ] Probar en un teléfono con páginas de memoria de 16 KB y en otros modelos modestos
4. [ ] Medir sesiones largas: batería, fluidez y mezcla de sonido
5. [ ] Autorizar o ajustar la convocatoria de 25 personas y abrir Alpha
6. [ ] Prueba con jugadores ([`beta/PRUEBA-JUGADORES.md`](beta/PRUEBA-JUGADORES.md)): ¿juegan más de una partida? ¿Encuentran Mi Patio y lo que ganaron?
7. [ ] Entrevistas sobre monetización ([`beta/MONETIZACION.md`](beta/MONETIZACION.md)) y decisión del titular
8. [ ] Con lo aprendido, ajustar el acceso a Viajar y Juegos antes de ampliar el mapa

Quedan para después de la 1.0: el camino continuo a Cartagena, nuevas
regiones, más juegos, torneos y cualquier modo en línea. El alcance
recomendado para la 1.0 termina en la Finca del Telar.

### Del plan original, todavía sin hacer
- [ ] Boceto en papel de la pantalla del lanzamiento (ejercicio 1). El juego ya resolvió esa pantalla, pero el ejercicio sirve para aprender
- [ ] Marcar un lugar real en un mapa y compartir la cancha por enlace. El mapa actual es ilustrativo y sin conexión

## Decisiones pendientes
- **Forma de trabajo:** cómo combinar el aprendizaje del dueño, que escribe código, con el avance autónomo de la IA.
- **Monetización:** se evalúa decoración permanente de pago más anuncios voluntarios. Nada está integrado.
- **Prioridad frente al juego de sigilo** (gunma-cuarentena): ¿antes, después o en paralelo?
- **Dirección visual del juego:** Rótulo de barrio (decisión 4) frente a la ilustración Verbena del juego en Unity. El juego conserva contornos, letreros y la noche con bombillos, pero sus personajes y escenarios siguen otra línea. Ver la [comparación](diseno/el-patio-claude/README.md).
- **Nombre:** De Patio en Patio es el nombre visible de la beta. Falta confirmarlo como definitivo para la 1.0.
- **Lugares reales:** fuente de datos (OpenStreetMap o Google Places) si vuelve el plan de marcar canchas reales.
- **Juego en línea:** salas entre dispositivos y clasificación pública. Solo se probó un prototipo en un PC.
