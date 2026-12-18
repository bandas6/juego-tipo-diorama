# Ejecución local en Windows. No instala ni cambia datos del dispositivo.
param(
    [ValidateSet('Todo','Interfaz','Android')][string]$Prueba='Todo',
    [switch]$RecorridoLargo,
    [string]$Unity='C:\Program Files\Unity\Hub\Editor\6000.3.28f1\Editor\Unity.exe'
)
$ErrorActionPreference='Stop'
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
    Write-Output "Completado $Registro"
}

$comun='-batchmode -quit -nographics -projectPath "'+$raiz+'"'
if($Prueba -ne 'Android'){
    Invoke-PruebaUnity $Unity ($comun+' -buildTarget Win64 -executeMethod VistasSiloe.PruebaEscritorio') 'ensayo'
    foreach($alto in @(768,1025)){
        $id=[Math]::Round($alto*400/480)
        $registro="prueba$id"
        $extra=if($RecorridoLargo -and $alto -eq 1025){'-recorridoLargo'}else{''}
        Invoke-PruebaUnity (Join-Path $logs 'Ensayo/Patio.exe') "$extra -screen-fullscreen 0 -screen-width 480 -screen-height $alto -force-d3d11 -batchmode -noaudio" $registro
        if(!(Select-String -Path (Join-Path $logs "$registro.log") -Pattern 'Ensayo completo' -Quiet)){
            throw "Ensayo incompleto en 480 x $alto"
        }
    }
}
if($Prueba -ne 'Interfaz'){
    Invoke-PruebaUnity $Unity ($comun+' -buildTarget Android -executeMethod BuildSiloe.Android') 'compilar'
    Get-Item -LiteralPath (Join-Path $raiz 'Build/Tejo-Siloe.apk') | Select-Object FullName,Length,LastWriteTime
}
