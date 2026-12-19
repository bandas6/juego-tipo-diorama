# Prepara un ZIP local con tablas de simbolos publicas. No sube ni modifica el AAB.
[CmdletBinding()]
param(
    [ValidateRange(1,2100000000)][int]$Codigo=3,
    [string]$AndroidPlayer='C:\Program Files\Unity\Hub\Editor\6000.3.28f1\Editor\Data\PlaybackEngines\AndroidPlayer'
)
$ErrorActionPreference='Stop'
Add-Type -AssemblyName System.IO.Compression.FileSystem
$unity=(Resolve-Path -LiteralPath "$PSScriptRoot/../../prototipo/SiloeUnity").Path
$base="$unity/Build/Play/DePatioEnPatio-$Codigo"
$aab="$base-carga.aab"
$salida="$base-simbolos.zip"
$elf="$AndroidPlayer/NDK/toolchains/llvm/prebuilt/windows-x86_64/bin/llvm-readelf.exe"
function Read-TablaElf([string]$Opcion,[string]$Ruta) {
    # Un .sym.so sin codigo ejecutable puede carecer de tabla dinamica.
    $lineas=& $elf $Opcion $Ruta 2>&1
    if($LASTEXITCODE -ne 0){ throw ($lineas -join ' ') }
    foreach($linea in $lineas){
        if($linea -is [System.Management.Automation.ErrorRecord]){
            if($Ruta.EndsWith('.sym.so') -and "$linea" -match 'no valid dynamic table was found'){continue}
            throw "$linea"
        }
        $linea
    }
}
function Get-IdNativo([string]$Ruta) {
    $notas=(Read-TablaElf '-n' $Ruta) -join ' '
    if($notas -notmatch 'Build ID: ([a-f0-9]+)'){throw "Falta Build ID en $Ruta"}
    return $Matches[1]
}
$abi='arm64-v8a'
$temp=New-Item -ItemType Directory -Path "$unity/Build/Play/tmp-$([guid]::NewGuid())"
$bundle=[IO.Compression.ZipFile]::OpenRead($aab)
try {
    $archivos=@{}
    foreach($lib in 'libmain','libunity','libil2cpp'){
        $entrada=$bundle.GetEntry("base/lib/$abi/$lib.so")
        if(!$entrada){throw "Falta $lib en el AAB"}
        $referencia=Join-Path $temp.FullName "$lib.so"
        [IO.Compression.ZipFileExtensions]::ExtractToFile($entrada,$referencia)
        $id=Get-IdNativo $referencia
        $candidatos=if($lib -eq 'libil2cpp'){
            Get-Item -LiteralPath "$unity/Library/Bee/artifacts/Android/il2cppOutput/build/$abi/$lib.sym.so"
        } else {
            Get-Item -Path "$AndroidPlayer/Variations/il2cpp/Release*/Symbols/$abi/$lib.sym.so"
        }
        $publico=$candidatos | Where-Object {(Get-IdNativo $_.FullName) -eq $id} | Select-Object -First 1
        if(!$publico){throw "No hay simbolos de $lib para $id. No mezclar compilaciones."}
        $secciones=(Read-TablaElf '-SW' $publico.FullName) -join ' '
        if($secciones -notmatch '\.symtab\s' -or $secciones -match '\.(z?debug_|text\s+PROGBITS)'){
            throw "Tabla ausente, datos de depuracion privados o codigo en $lib"
        }
        $archivos["$abi/$lib.so"]=$publico.FullName
        Write-Output "$lib coincide con el AAB ($id)"
    }
    $zip=Join-Path $temp.FullName 'simbolos.zip'
    $archivo=[IO.Compression.ZipFile]::Open($zip,'Create')
    try {
        foreach($nombre in ($archivos.Keys | Sort-Object)){
            $null=[IO.Compression.ZipFileExtensions]::CreateEntryFromFile($archivo,$archivos[$nombre],$nombre)
        }
    } finally { $archivo.Dispose() }
    if(Test-Path -LiteralPath $salida){
        if((Get-FileHash -LiteralPath $zip).Hash -ne (Get-FileHash -LiteralPath $salida).Hash){throw "Ya existe un ZIP distinto en $salida"}
    } else { [IO.File]::Copy($zip,$salida) }
    Get-FileHash -LiteralPath $salida
} finally {
    $bundle.Dispose()
    foreach($nombre in 'libmain.so','libunity.so','libil2cpp.so','simbolos.zip'){
        [IO.File]::Delete((Join-Path $temp.FullName $nombre))
    }
    [IO.Directory]::Delete($temp.FullName)
}
