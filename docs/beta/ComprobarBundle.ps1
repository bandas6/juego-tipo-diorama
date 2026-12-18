# Solo lectura. No firma, instala ni envia archivos a Google Play.
[CmdletBinding()]
param(
    [string]$Bundle=(Join-Path $PSScriptRoot '../../prototipo/SiloeUnity/Build/Ensayo-local.aab'),
    [string]$Paquete='co.juegosdecasa.siloe.prueba',
    [ValidateRange(1,2100000000)][int]$CodigoPlay,
    [ValidatePattern('^[a-fA-F0-9]{64}$')][string]$CertificadoSHA256,
    [string]$AndroidPlayer='C:\Program Files\Unity\Hub\Editor\6000.3.28f1\Editor\Data\PlaybackEngines\AndroidPlayer'
)
$ErrorActionPreference='Stop'
$ruta=(Resolve-Path -LiteralPath $Bundle).Path
$java=Join-Path $AndroidPlayer 'OpenJDK/bin/java.exe'
$herramienta=(Get-ChildItem -LiteralPath (Join-Path $AndroidPlayer 'Tools') -Filter 'bundletool-all-*.jar'|Select-Object -First 1).FullName
if(!$herramienta){throw 'Falta bundletool'}
function Invoke-RevisionBundle([string[]]$Orden){
    $texto=& $java -jar $herramienta @Orden "--bundle=$ruta"
    if($LASTEXITCODE -ne 0){throw "Fallo de bundletool en $Orden"}
    return $texto -join [Environment]::NewLine
}
$null=Invoke-RevisionBundle @('validate')
$manifiesto=Invoke-RevisionBundle @('dump','manifest','--module=base')
$config=Invoke-RevisionBundle @('dump','config')
if($config -notmatch 'PAGE_ALIGNMENT_16K'){throw 'Falta alineacion ZIP de 16 KB en BundleConfig'}
[xml]$xml=$manifiesto
$ns='http://schemas.android.com/apk/res/android'
$m=$xml.manifest
$api=[int]$m.'uses-sdk'.GetAttribute('targetSdkVersion',$ns)
if($m.package -ne $Paquete -or $api -lt 36){throw 'Revisar paquete o API'}
if($CodigoPlay -and ($Paquete -cne 'com.bandsoft.depatioenpatio' -or [int]$m.GetAttribute('versionCode',$ns) -ne $CodigoPlay)){
    throw 'Identificador o codigo de Play incorrecto'
}
if($Paquete -eq 'com.bandsoft.depatioenpatio' -and !$CodigoPlay){throw 'Indica el codigo esperado con -CodigoPlay'}
if($CertificadoSHA256 -and !$CodigoPlay){throw 'El certificado se verifica con -CodigoPlay'}
if($manifiesto -match 'android.permission.INTERNET'){throw 'La version local declara acceso a Internet'}
if($m.application.GetAttribute('debuggable',$ns) -eq 'true'){throw 'Build depurable'}
Add-Type -AssemblyName System.IO.Compression.FileSystem
$zip=[IO.Compression.ZipFile]::OpenRead($ruta)
try{
    if($CodigoPlay){
        if($manifiesto -notmatch 'android:theme="@style/InicioPatio"'){throw 'Falta el tema de inicio'}
        foreach($arte in 'tienda_patio','sapo_patio'){
            if(!($zip.Entries.FullName -match "^base/res/drawable-nodpi[^/]*/$arte[.]png$")){throw "Falta $arte"}
        }
        # El TextAsset de Unity se identifica por su GUID dentro de esta compilacion.
        $recurso=Join-Path $PSScriptRoot '../../prototipo/SiloeUnity/Assets/Resources/Privacidad.json'
        $aviso=[IO.File]::ReadAllText($recurso).Trim().Replace("`r`n","`n")
        $guid=[regex]::Match([IO.File]::ReadAllText("$recurso.meta"),'(?m)^guid: ([0-9a-f]{32})').Groups[1].Value
        $entrada=$zip.GetEntry("base/assets/bin/Data/$guid")
        if(!$entrada -or !$aviso){throw 'Falta el recurso de privacidad'}
        $lector=[IO.StreamReader]::new($entrada.Open(),[Text.Encoding]::UTF8,$false)
        try{$actual=$lector.ReadToEnd().Replace("`r`n","`n")}finally{$lector.Dispose()}
        if(!$actual.Contains($aviso)){throw 'El aviso del AAB no coincide con el de Unity'}
        $null=& (Join-Path $PSScriptRoot 'ExportarPrivacidad.ps1') -Comprobar
        $firmas=@($zip.Entries | Where-Object {$_.FullName -match '^META-INF/[^/]+\.(RSA|DSA|EC|SF)$'})
        if(!$CertificadoSHA256 -and $firmas.Count){throw 'El candidato debe salir de Unity sin firma.'}
        if($CertificadoSHA256){
            if(!$firmas.Count){throw 'Falta la firma de carga'}
            & $java (Join-Path $PSScriptRoot 'ValidarFirma.java') $ruta $CertificadoSHA256
            if($LASTEXITCODE -ne 0){throw 'Firma de carga no verificada'}
        }
    }
    $libs=@($zip.Entries | Where-Object {$_.FullName -match '/lib/arm64-v8a/[^/]+\.so$'})
    if(!$libs.Count){throw 'Faltan bibliotecas arm64'}
    if($zip.Entries.FullName -match '/lib/(?!arm64-v8a/)[^/]+/[^/]+\.so$'){throw 'Arquitectura adicional sin validar'}
    foreach($lib in $libs){
        $r=[IO.BinaryReader]::new($lib.Open())
        try{$h=$r.ReadBytes(65536)}finally{$r.Dispose()}
        if([BitConverter]::ToUInt32($h,0) -ne 0x464c457f -or $h[4] -ne 2){throw $lib.FullName}
        $tabla=[BitConverter]::ToUInt64($h,32)
        $paso=[BitConverter]::ToUInt16($h,54)
        $n=[BitConverter]::ToUInt16($h,56)
        $cargas=0
        for($i=0;$i -lt $n;$i++){
            $p=[int]($tabla+$paso*$i)
            if([BitConverter]::ToUInt32($h,$p) -ne 1){continue}
            $cargas++
            $alineacion=[BitConverter]::ToUInt64($h,$p+48)
            if($alineacion -lt 16384){throw "ALINEACION ELF: $($lib.Name) $alineacion"}
        }
        if(!$cargas){throw "ELF sin PT_LOAD $($lib.Name)"}
    }
}finally{$zip.Dispose()}
[PSCustomObject]@{
    Paquete=$m.package
    Codigo=$m.GetAttribute('versionCode',$ns)
    API=$api
    Bundletool='Valido'
    BibliotecasArm64ConELF16K=$libs.Count
    AlineacionZip16KDeclarada=($config -match 'PAGE_ALIGNMENT_16K')
    SHA256=(Get-FileHash -LiteralPath $ruta).Hash
    Privacidad=if($CodigoPlay){'AAB, Unity y HTML coinciden'}else{'Sin validar'}
    Firma=if($CertificadoSHA256){'Certificado de carga verificado'}elseif($CodigoPlay){'Sin firmar'}else{'Sin validar'}
    Uso=if($CertificadoSHA256){'Revisar en Play Console antes de distribuir'}elseif($CodigoPlay){'Candidato local pendiente de firma. No subir'}else{'Solo ensayo local'}
}
