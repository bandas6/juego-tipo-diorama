# De Patio en Patio · Candidato de Google Play

**Bandsoft Group** · [admin@bandsoft.dev](mailto:admin@bandsoft.dev) · [Primera prueba cerrada](PRUEBA-CERRADA.md) · [Ficha e invitaciones](FICHA-Y-PRIVACIDAD.md) · [Política de privacidad](https://bandsoft.dev/de-patio-en-patio/privacidad)

## Paquete de carga

| Campo | Resultado |
| --- | --- |
| Identificador | `com.bandsoft.depatioenpatio` |
| Nombre y código de versión | 1.0 (3) |
| Archivo de carga local | `prototipo/SiloeUnity/Build/Play/DePatioEnPatio-3-carga.aab` |
| SHA-256 del archivo firmado | `E37E9EBA8EC2530D5635F3E2517B6022FB9BD3ABC7DFFE5384C937BB59E1CBF6` |
| Tamaño | 58 431 575 bytes |
| SHA-256 del certificado de carga | `6B5C0AA594FF6C9D254264866DFA5B857AB8A1D3B67DC83A60381E9490A3CF0F` |
| Estado | Firmado y verificado. En la última consulta, Play Console mostraba la prueba cerrada Alpha en revisión. Comprobar la disponibilidad antes de compartir el enlace. |

El código 1 era un ensayo local sin firma. El código 2 era una versión de trabajo anterior a la confirmación del nombre público. Usar únicamente el archivo de carga del código 3. La beta USB de `co.juegosdecasa.siloe.prueba` constituye una instalación independiente.

La revisión local comprueba la firma de cada entrada, la huella esperada del certificado, la ausencia de firma de depuración, el manifiesto, la API objetivo 36, la arquitectura ARM64, los recursos de arranque, la alineación de 16 KB y el aviso de privacidad incluido en el juego. También verifica que la [página HTML](privacidad.html) provenga del mismo texto. No se ha validado todavía la entrega mediante Play ni la ejecución en un dispositivo con páginas de 16 KB.

## Custodia de la clave

El titular autorizó crear una clave de carga local. El directorio privado está en `%LOCALAPPDATA%\bandas6\DePatioEnPatio\Carga` bajo el usuario de Windows que la creó. El nombre de la carpeta y el sujeto del certificado conservan el identificador inicial de la preparación. El nombre público que figura en el juego y en la política es Bandsoft Group.

El almacén PKCS12 está protegido por una contraseña aleatoria. El archivo de acceso la cifra con DPAPI del usuario de Windows. El certificado público tiene extensión .cer. Ningún archivo de esa carpeta debe incorporarse a Git ni adjuntarse a la ficha. El certificado de carga y el certificado de firma de la aplicación que administra Play cumplen funciones distintas. [Guía oficial](https://developer.android.com/studio/publish/app-signing?hl=es-419).

**Respaldo pendiente del titular.** El cifrado depende del perfil de Windows. Copiar la carpeta no garantiza poder abrirla en otra máquina. Antes de sustituir o reinstalar este equipo, preparar y comprobar un respaldo privado recuperable con el titular. No pasar contraseñas por chat ni por argumentos de la terminal. En la máquina actual, `./docs/beta/CargaWindows.ps1` comprueba el acceso y muestra solo los datos públicos del certificado. No volver a ejecutar la opción de creación.

## Validar o actualizar

Desde PowerShell 7.2 o posterior, en la raíz del repositorio, para comprobar la entrega actual sin volver a firmar:

```powershell
./docs/beta/ComprobarBundle.ps1 -Bundle ./prototipo/SiloeUnity/Build/Play/DePatioEnPatio-3-carga.aab -Paquete com.bandsoft.depatioenpatio -CodigoPlay 3 -CertificadoSHA256 6B5C0AA594FF6C9D254264866DFA5B857AB8A1D3B67DC83A60381E9490A3CF0F
```

Para una compilación posterior, elegir un código nuevo. Este ejemplo reserva el 4 para el siguiente candidato local. El proceso conserva el paquete USB y rechaza la sustitución de un AAB firmado existente.

```powershell
./docs/beta/ExportarPrivacidad.ps1 -Comprobar
./prototipo/SiloeUnity/Verificar.ps1 -Prueba Navegacion
./prototipo/SiloeUnity/Verificar.ps1 -Prueba Android -CodigoPlay 4
./docs/beta/CargaWindows.ps1 -CodigoPlay 4
```

Los archivos de compilación de `Build` quedan fuera del control de versiones. Un archivo con sufijo `sin-firma`, `revision` o `Ensayo-local` no se utiliza para distribuir.

## Símbolos para diagnóstico

El código 3 se compiló sin minificación en Gradle. No se generó un mapa de R8 o ProGuard. Los [símbolos nativos de Unity](https://docs.unity3d.com/6000.3/Documentation/Manual/android-symbols.html) permiten identificar las funciones de una traza de fallo en [Google Play](https://support.google.com/googleplay/android-developer/answer/9848633?hl=es-419).

Ejecutar `./docs/beta/SimbolosPlay.ps1 -Codigo 3` antes de recompilar Unity. El script coteja el identificador de compilación ELF de libmain, libunity y libil2cpp con cada biblioteca del AAB firmado. Se detiene si los símbolos no coinciden. Empaqueta solo las tres tablas públicas para arm64-v8a, sin archivos .dbg.so. Conservar el ZIP fuera de Git junto al AAB de la misma versión.

- Archivo local `prototipo/SiloeUnity/Build/Play/DePatioEnPatio-3-simbolos.zip`.
- SHA-256 `4F969D46EBEDAA462DEC2D1E9E1414D5193FA1E69D35492912BD9C35C39F9CD6`.
