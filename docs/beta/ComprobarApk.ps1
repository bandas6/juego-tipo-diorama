# Lee el APK de la beta sin instalarlo ni abrir ADB. Usa aapt del SDK Android de Unity.
[CmdletBinding()]
param(
    [string]$Apk,
    [string]$Aapt,
    [ValidatePattern('^[a-fA-F0-9]{8}$')][string]$Codigo
)
$ErrorActionPreference='Stop'
if(!$Apk){$Apk=Join-Path $PSScriptRoot '../../prototipo/SiloeUnity/Build/Tejo-Siloe.apk'}
$archivo=Get-Item -LiteralPath $Apk
if(!$Aapt){
    $sdk=Join-Path $env:ProgramFiles 'Unity/Hub/Editor/6000.3.28f1/Editor/Data/PlaybackEngines/AndroidPlayer/SDK/build-tools'
    $Aapt=(Get-ChildItem -Path (Join-Path $sdk '*/aapt.exe') | Sort-Object FullName | Select-Object -Last 1).FullName
    if(!$Aapt){throw 'Indica la ruta de aapt.exe con -Aapt.'}
}

# Evitar asociar un identificador a otro archivo si alguien inicia una compilacion.
Add-Type -AssemblyName System.IO.Compression.FileSystem
$zip=[System.IO.Compression.ZipFile]::OpenRead($archivo.FullName)
try{
    foreach($ruta in @('AndroidManifest.xml','assets/bin/Data/boot.config','lib/arm64-v8a/libunity.so',
        'lib/arm64-v8a/libil2cpp.so','assets/bin/Data/Managed/Metadata/global-metadata.dat')){
        $pieza=$zip.GetEntry($ruta)
        if(!$pieza -or $pieza.Length -eq 0){throw "APK incompleto. Falta $ruta"}
    }
    $lector=[IO.StreamReader]::new($zip.GetEntry('assets/bin/Data/boot.config').Open())
    try{$arranque=$lector.ReadToEnd()}finally{$lector.Dispose()}
    if($arranque -notmatch '(?m)^build-guid=([a-f0-9]{32})\r?$'){throw 'Falta el identificador de Unity.'}
    $id=$Matches[1].Substring(0,8).ToUpperInvariant()
    if($Codigo -and $Codigo -ne $id){throw "Codigo distinto. El APK corresponde a $id."}

    $datos=@(& $Aapt dump badging $archivo.FullName)
    if($LASTEXITCODE -ne 0){throw 'No se pudo leer el manifiesto con aapt.'}
    $paquete='co.juegosdecasa.siloe.prueba'
    if($datos[0] -notmatch ("^package: name='"+[regex]::Escape($paquete)+"' versionCode='(\d+)' versionName='([^']+)'")){
        throw 'El archivo no es el APK de prueba de Siloe.'
    }
    $numero=[int]$Matches[1]
    $version=$Matches[2]
    if(!($datos -match "^application-label:'De Patio en Patio'$")){throw 'Nombre inesperado en el lanzador.'}
    foreach($linea in @("sdkVersion:'26'","targetSdkVersion:'36'","native-code: 'arm64-v8a'",
        "uses-gl-es: '0x30000'","uses-feature: name='android.hardware.screen.portrait'")){
        if(!($datos -match ('^\s*'+[regex]::Escape($linea)+'\s*$'))){throw "Revisar el ajuste $linea"}
    }
    if(!($datos -match "^launchable-activity: name='com\.unity3d\.player\.")){throw 'Falta la actividad inicial de Unity.'}
    if($datos -match "uses-permission[^:]*: name='android\.permission\.INTERNET'"){throw 'La beta local declara permiso de Internet.'}
    $entrada=@($datos -match '^application-icon-160:')
    if($entrada.Count -ne 1 -or $entrada[0] -notmatch "^application-icon-160:'(res/[^']+\.xml)'$"){throw 'Falta el icono adaptativo.'}
    $icono=$Matches[1]
    $arbol=@(& $Aapt dump xmltree $archivo.FullName $icono)
    if($LASTEXITCODE -ne 0){throw 'No se pudo leer el icono.'}
    foreach($nodo in @('adaptive-icon','background','foreground')){
        if(!($arbol -match "^\s*E: $nodo\s")){throw "Falta $nodo en el icono."}
    }
    [PSCustomObject]@{
        Codigo=$id
        Version=$version
        VersionCode=$numero
        Paquete=$paquete
        Nombre='De Patio en Patio'
        Bytes=$archivo.Length
        FechaLocal=$archivo.LastWriteTime
        Arquitectura='ARM64 IL2CPP'
        Icono='Adaptativo'
        PermisoInternet=$false
    }
}finally{$zip.Dispose()}
