# De Patio en Patio · Preparación de la prueba cerrada

**bandas6** · [admin@bandsoft.dev](mailto:admin@bandsoft.dev) · [Ficha, invitación y privacidad](FICHA-Y-PRIVACIDAD.md) · [Plan de observación](PRUEBA-JUGADORES.md)

## Archivos de esta prueba

| Uso | Identificador | Resultado |
| --- | --- | --- |
| Teléfono 2201117TL | `co.juegosdecasa.siloe.prueba` | APK 0322B02C actualizado en el equipo. [Capturas de la carga](../../prototipo/SiloeUnity/capturas/club/Arranque-Android.png) |
| Google Play | `com.bandsoft.depatioenpatio` | AAB local 1.0, código 1. Sin firma. Pendiente de revisión y firma antes de cualquier carga |

El archivo de Play se genera en `prototipo/SiloeUnity/Build/Play/DePatioEnPatio-1-sin-firma.aab`. Se excluye de Git. La verificación local del primer candidato dio 58 323 884 bytes y SHA-256 `8EAC5BE7925C00ACA63B79A1777CE6B05C480A7F3939DA0C81DD4525CE2A132B`. Al volver a compilar o firmar, registrar la nueva huella.

Se verificaron el identificador, el código, Android mínimo 26 y objetivo 36, la entrada de GameActivity, los dos dibujos de carga, la ausencia de la firma de depuración y la ausencia del permiso de Internet. El manifiesto declara un permiso interno de AndroidX protegido por firma. No se especifica una exclusión global de las copias de Android. Se validó el AAB con bundletool y la alineación de 16 KB del paquete y de las seis bibliotecas ARM64. Falta ejecutarlo en un sistema de páginas de 16 KB. Las pruebas USB corresponden a la aplicación de pruebas. Los dos identificadores mantienen datos independientes.

## Repetir y firmar localmente

Desde la raíz, con Unity cerrado, ejecutar solo la segunda orden si ya existe el candidato que se desea revisar. La primera vuelve a generar el archivo sin firma.

```powershell
./prototipo/SiloeUnity/Verificar.ps1 -Prueba Android -CodigoPlay 1
./docs/beta/ComprobarBundle.ps1 -Bundle ./prototipo/SiloeUnity/Build/Play/DePatioEnPatio-1-sin-firma.aab -Paquete com.bandsoft.depatioenpatio -CodigoPlay 1
```

Usar un código nuevo en cada entrega que reemplace una versión ya subida. Si se promueve el mismo artefacto de interna a cerrada se conserva su código. Revisar [firma de aplicaciones y clave de carga](https://developer.android.com/studio/publish/app-signing?hl=es-419) con el titular. El almacén y su respaldo permanecen fuera del proyecto. No pegar claves o contraseñas en el chat, scripts, variables del proyecto ni historial de comandos.

El titular puede ejecutar esta secuencia desde su propia terminal cuando tenga su clave de carga. La huella de 64 dígitos hexadecimales debe proceder del **certificado de carga**, distinta de la del archivo. La utilidad de Java pide las contraseñas en la terminal. La verificación lee todas las entradas del AAB y comprueba firma, certificado y vigencia antes de entregar el archivo de carga. No se ha usado una clave de producción.

```powershell
$almacen = Read-Host 'Ruta local del almacén de carga'
$aliasCarga = Read-Host 'Alias de la clave de carga'
$huella = (Read-Host 'SHA-256 del certificado de carga') -replace '[: ]',''
./docs/beta/FirmarCandidato.ps1 -CodigoPlay 1 -Almacen $almacen -AliasCarga $aliasCarga -CertificadoSHA256 $huella
```

El único archivo pensado para subir tras aprobarlo es `DePatioEnPatio-1-carga.aab`. Los archivos con sufijo `sin-firma`, `revision` o `Ensayo-local` quedan fuera de la consola. El script se detiene si ya existe el archivo de carga.

## Decisiones y pruebas pendientes del titular

1. Confirmar cuenta y dispositivo en la consola, disponibilidad del nombre e identificador, audiencia, clasificación, países y soporte. Revisar letras, música, material gráfico y permisos de uso. Las [reglas del nivel de API](https://support.google.com/googleplay/android-developer/answer/11926878?hl=es-419) se deben volver a comprobar al cargar.
2. Concretar cómo se atiende y elimina el correo de soporte, completar la política y publicar una URL accesible. Incorporar el enlace o texto aprobado dentro del juego antes de distribuir la versión correspondiente. Completar Seguridad de los datos y la declaración de anuncios con el AAB definitivo. La beta local no incorpora anuncios ni compras.
3. Con aprobación para publicar en Play Console, registrar la aplicación, configurar Play App Signing y subir el AAB firmado a [prueba interna](https://support.google.com/googleplay/android-developer/answer/9845334?hl=es-419). Revisar los avisos y el informe previo al lanzamiento. Descargar desde Play con un perfil limpio. Medir arranque, jugar sin conexión, comprobar pausa, restauración y actualización sin pérdida de premios. Capturar pantallas reales individuales para la ficha.
4. Tras resolver los problemas de la interna, pasar a prueba cerrada. Para la cuenta personal indicada, verificar en la consola al menos 12 participantes inscritos de manera continua durante 14 días antes de solicitar producción. El plazo se cuenta en la prueba cerrada. [Requisito de Google](https://support.google.com/googleplay/android-developer/answer/14151465?hl=es-419). Seguir el [plan de 14 días](LANZAMIENTO.md) y documentar hallazgos sin guardar direcciones de participantes en Git.
