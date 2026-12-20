# Ejecutar en una terminal interactiva del titular. No recibe ni guarda contraseñas.
[CmdletBinding()]
param(
    [Parameter(Mandatory)][ValidateRange(1,2100000000)][int]$CodigoPlay,
    [Parameter(Mandatory)][string]$Almacen,
    [Parameter(Mandatory)][string]$AliasCarga,
    [Parameter(Mandatory)][ValidatePattern('^[a-fA-F0-9]{64}$')][string]$CertificadoSHA256,
    [securestring]$Secreto,
    [string]$AndroidPlayer='C:\Program Files\Unity\Hub\Editor\6000.3.28f1\Editor\Data\PlaybackEngines\AndroidPlayer'
)
$ErrorActionPreference='Stop'
$raiz=(Resolve-Path (Join-Path $PSScriptRoot '../..')).Path
$clave=(Resolve-Path -LiteralPath $Almacen).Path
if($clave.StartsWith($raiz+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){
    throw 'Usa un almacen bajo custodia del titular fuera del repositorio.'
}
if($AliasCarga.StartsWith('-')){throw 'Alias invalido'}
$base=Join-Path $raiz "prototipo/SiloeUnity/Build/Play/DePatioEnPatio-$CodigoPlay"
$original="$base-sin-firma.aab"
$salida="$base-carga.aab"
if(Test-Path -LiteralPath $salida){throw 'Ya existe el paquete de carga de esta version.'}
$verificar=Join-Path $PSScriptRoot 'ComprobarBundle.ps1'
$opciones=@{CodigoPlay=$CodigoPlay; Paquete='com.bandsoft.depatioenpatio'; AndroidPlayer=$AndroidPlayer}
$null=& $verificar -Bundle $original @opciones
$temporal="$base-revision-$([guid]::NewGuid().ToString('N')).aab"
$javaFirma=Join-Path $AndroidPlayer 'OpenJDK/bin/jarsigner.exe'
if($Secreto){
    . (Join-Path $PSScriptRoot 'ProcesoCarga.ps1')
    Invoke-HerramientaCarga $javaFirma @('-keystore',$clave,'-signedjar',$temporal,$original,$AliasCarga) $Secreto
}else{
    & $javaFirma -keystore $clave -signedjar $temporal $original $AliasCarga
    if($LASTEXITCODE -ne 0){throw 'No se pudo firmar el candidato'}
}
$informe=& $verificar -Bundle $temporal -CertificadoSHA256 $CertificadoSHA256 @opciones
Move-Item -LiteralPath $temporal -Destination $salida -ErrorAction Stop
$informe
Get-Item -LiteralPath $salida | Select-Object FullName,Length
