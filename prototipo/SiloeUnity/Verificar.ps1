# Ejecución local en Windows. No instala ni cambia datos del dispositivo.
param(
    [ValidateSet('Todo','Interfaz','Android','Perfiles','Compacta','Billar','Domino','Parques','Navegacion','Portadas')][string]$Prueba='Todo',
    [switch]$RecorridoLargo,
    [switch]$PantallasExtra,
    [switch]$EnsayoBundle,
    [ValidateRange(1,2100000000)][int]$CodigoPlay,
    [switch]$VideoFichas,
    [string]$Unity='C:\Program Files\Unity\Hub\Editor\6000.3.28f1\Editor\Unity.exe'
)
$ErrorActionPreference='Stop'
if($EnsayoBundle -and $Prueba -notin @('Android','Todo')){throw 'El ensayo de AAB requiere -Prueba Android o Todo.'}
if($CodigoPlay -and ($EnsayoBundle -or $Prueba -ne 'Android')){throw 'CodigoPlay requiere -Prueba Android sin EnsayoBundle.'}
$raiz=$PSScriptRoot
$logs=Join-Path $raiz 'Logs'
New-Item -ItemType Directory -Force -Path (Join-Path $logs 'Club') | Out-Null

function Invoke-PruebaUnity {
    param([string]$Programa,[string]$Argumentos,[string]$Registro)
    $rutaLog=Join-Path $logs "$Registro.log"
    $argumentosFinales=$Argumentos+' -logFile "'+$rutaLog+'"'
    $proceso=Start-Process -FilePath $Programa -ArgumentList $argumentosFinales -WorkingDirectory $raiz -WindowStyle Hidden -PassThru
    $proceso.WaitForExit()
    if($proceso.ExitCode -ne 0){
        if(Test-Path -LiteralPath $rutaLog){
            Select-String -Path $rutaLog -Pattern 'error CS|Exception:|Error building|BuildFailed' | Select-Object -First 10
            Get-Content -LiteralPath $rutaLog -Tail 12
        }
        throw "Falló $Registro. Código $($proceso.ExitCode)"
    }
    if(!(Test-Path -LiteralPath $rutaLog)){ throw "Falta el registro de $Registro" }
    $fallo=Select-String -LiteralPath $rutaLog -Pattern 'error CS\d+|Shader error|\w*Exception:|BuildFailedException' | Select-Object -First 1
    if($fallo){ throw "Error en $Registro. $($fallo.Line)" }
    $marcas=if($Registro -like 'portadas*'){
        'Portadas OK','PortadaPatioA','PortadaPatioB','PortadaPatioC'
    }elseif($Registro -like 'navegacion*'){
        'Privacidad OK','Navegacion OK','Salento OK','Norte OK','Recuerdos OK','Vida OK','Sabana OK','Ayuda de ruta OK','Primer tiro OK'
    }elseif($Registro -like 'parques*'){
        'Arrastre de peones OK','Familia OK'
        if($Registro -notlike 'parquesAncho*'){'Peones OK','Colecciones OK','Fiestas OK',('Parqu'+[char]0xE9+'s jugable OK')}
    }elseif($Registro -like 'domino*'){
        ('Selector de domin'+[char]0xF3+' OK'),'Trazado OK'
    }elseif($Registro -like 'paisaje*'){
        'Billar horizontal OK','Pantalla completa OK'
    }elseif($Registro -like 'billar*'){
        'Billar jugable OK','Pausa de billar OK','Taco OK','Perspectiva OK','Variantes OK','Control de giro OK','Ensayo de billar completo'
    }elseif($Registro -eq 'perfiles'){
        'Perfiles en memoria OK','144 duelos','Guardado aislado OK'
    }elseif($Registro -like 'prueba*'){
        'Guardado aislado OK','Perfiles en memoria OK','Ensayo completo','Seguir jugando OK','Tejo en curso OK','Sapo en curso OK','Reglas en pausa OK','Recuerdo 3D OK','Escuela OK'
        'Serie local OK','Balances OK','Lectura OK','Pausa de billar OK','Taco OK'
        'Foco OK','Revancha postal OK','Teclado OK','Relevo OK','Sapo en visita OK','Peones OK','Peones de muestra OK','Metas del patio OK','Abonos OK','Plano OK','Blancos OK',('Fichas de pr'+[char]0xE1+'ctica OK')
        ('Domin'+[char]0xF3+' en curso OK')
        if($Argumentos -match '-recorridoLargo'){ '40 ciclos completos','Ritmo local OK' }
    }else{
        'Build Successful','Identidad OK','Fluidez OK','Giro OK','Reglas individuales OK','Tradicional OK'
        if($Registro -eq 'ensayo'){
            'Sala TCP OK'
            ('Reanudar domin'+[char]0xF3+' OK')
        }else{
            'Inicio Android OK','Reanudar tejo OK','Reanudar sapo OK',('Cucunub'+[char]0xE1+' OK')
        }
    }
    if($Registro -like 'prueba*'){
        $inicio=Get-Content -LiteralPath (Join-Path $logs 'Ensayo/Patio_Data/boot.config') -Raw
        if($inicio -notmatch '(?m)^build-guid=([0-9a-f]{8})[0-9a-f]{24}\r?$'){throw 'Falta el codigo de Windows.'}
        $codigo=$Matches[1].ToUpperInvariant()
        $marcas+=@("BETA $codigo","$ancho X $alto PX")
        $visitas=@(Select-String -LiteralPath $rutaLog -Encoding UTF8 -SimpleMatch -Pattern 'Detalle de visita OK' |
            ForEach-Object { $_.Line } | Sort-Object -Unique)
        if($visitas.Count -ne 5){throw "Faltan pruebas de la vista de los cinco juegos en $Registro."}
    }
    foreach($marca in $marcas){
        if(!(Select-String -LiteralPath $rutaLog -Encoding UTF8 -SimpleMatch -Pattern $marca -Quiet)){
            throw "Falta en $Registro la confirmación de $marca"
        }
    }
    Write-Output "Completado $Registro"
}

# Un solo proceso por proyecto, también durante el intervalo entre ambos reproductores.
# Windows libera este bloqueo al salir del proceso, incluso si se interrumpe el script.
$archivo=Join-Path $logs 'verificar.lock'
try {
    $bloqueo=[System.IO.File]::Open($archivo,'OpenOrCreate','ReadWrite','None')
} catch [System.IO.IOException] {
    throw "No se pudo reservar la prueba de SiloeUnity. Comprueba si hay otra verificación abierta. $($_.Exception.Message)"
}
try {
    if(Test-Path -LiteralPath (Join-Path $raiz 'Temp/UnityLockfile')){
        throw 'Unity tiene abierto este proyecto. Espera a que se cierre antes de verificarlo.'
    }
    $comun='-batchmode -quit -nographics -projectPath "'+$raiz+'"'
    if($Prueba -ne 'Android'){
        Invoke-PruebaUnity $Unity ($comun+' -buildTarget Win64 -executeMethod VistasSiloe.PruebaEscritorio') 'ensayo'
        if($Prueba -eq 'Perfiles'){
            Invoke-PruebaUnity (Join-Path $logs 'Ensayo/Patio.exe') '-soloPerfiles -batchmode -noaudio -force-d3d11 -screen-fullscreen 0 -screen-width 480 -screen-height 768' 'perfiles'
            return
        }
        $formatos=@(@{Ancho=480;Alto=768},@{Ancho=480;Alto=1025})
        if($Prueba -in @('Billar','Domino','Parques','Navegacion','Portadas')){
            $formatos=@(@{Ancho=480;Alto=720},@{Ancho=480;Alto=1025})
        }elseif($Prueba -eq 'Compacta'){
            $formatos=@(@{Ancho=480;Alto=720})
        }elseif($PantallasExtra){
            $formatos=@(@{Ancho=480;Alto=720})+$formatos
            # Reproducir 16:9 y 20:9 en vertical dentro del escritorio de 1080 px.
            # El sufijo del PNG es la altura virtual.
            $formatos+=@(@{Ancho=540;Alto=960},@{Ancho=468;Alto=1040})
        }
        foreach($formato in $formatos){
            $alto=$formato.Alto
            $ancho=$formato.Ancho
            $id=[Math]::Round($alto*400/$ancho)
            $registro="prueba$id"
            $extra=if($RecorridoLargo -and $alto -eq 1025){'-recorridoLargo'}else{''}
            if($Prueba -eq 'Billar'){$registro="billar$id";$extra='-soloBillar'}
            if($Prueba -eq 'Domino'){$registro="domino$id";$extra='-soloDomino'}
            if($Prueba -eq 'Navegacion'){$registro="navegacion$id";$extra='-soloNavegacion'}
            if($Prueba -eq 'Portadas'){$registro="portadas$id";$extra='-soloPortadas'}
            if($Prueba -eq 'Parques'){$registro="parques$id";$extra='-soloParques'}
            if($Prueba -eq 'Parques' -and $VideoFichas -and $id -eq 600){$extra+=' -videoFichas'}
            Invoke-PruebaUnity (Join-Path $logs 'Ensayo/Patio.exe') "$extra -screen-fullscreen 0 -screen-width $ancho -screen-height $alto -force-d3d11 -batchmode -noaudio" $registro
            if($Prueba -eq 'Billar'){
                Invoke-PruebaUnity (Join-Path $logs 'Ensayo/Patio.exe') "-billarHorizontal -screen-fullscreen 0 -screen-width $alto -screen-height $ancho -force-d3d11 -batchmode -noaudio" "paisaje$id"
            }elseif($Prueba -eq 'Domino'){
                Invoke-PruebaUnity (Join-Path $logs 'Ensayo/Patio.exe') "-soloDomino -screen-fullscreen 0 -screen-width $alto -screen-height $ancho -force-d3d11 -batchmode -noaudio" "dominoAncho$id"
            }elseif($Prueba -eq 'Parques'){
                Invoke-PruebaUnity (Join-Path $logs 'Ensayo/Patio.exe') "-soloParques -screen-fullscreen 0 -screen-width $alto -screen-height $ancho -force-d3d11 -batchmode -noaudio" "parquesAncho$id"
            }
        }
    }
    if($Prueba -notin @('Interfaz','Compacta','Billar','Domino','Parques','Navegacion','Portadas')){
        $orden=$comun+' -buildTarget Android -executeMethod BuildSiloe.Android'
        if($CodigoPlay){
            Invoke-PruebaUnity $Unity ($orden+" -codigoPlay $CodigoPlay") 'candidato'
            $archivo=Join-Path $raiz "Build/Play/DePatioEnPatio-$CodigoPlay-sin-firma.aab"
            & (Join-Path $raiz '../../docs/beta/ComprobarBundle.ps1') -Bundle $archivo -Paquete 'com.bandsoft.depatioenpatio' -CodigoPlay $CodigoPlay
        }elseif($EnsayoBundle){
            Invoke-PruebaUnity $Unity ($orden+' -ensayoBundle') 'bundle'
            Get-Item -LiteralPath (Join-Path $raiz 'Build/Ensayo-local.aab') | Select-Object FullName,Length,LastWriteTime
        }else{
            Invoke-PruebaUnity $Unity $orden 'compilar'
            Get-Item -LiteralPath (Join-Path $raiz 'Build/Tejo-Siloe.apk') | Select-Object FullName,Length,LastWriteTime
        }
    }
} finally {
    $bloqueo.Dispose()
}
