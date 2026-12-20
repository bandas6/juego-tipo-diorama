#requires -Version 7.2
[CmdletBinding(DefaultParameterSetName='Ver')]
param(
    [Parameter(Mandatory,ParameterSetName='Crear')][switch]$Crear,
    [Parameter(Mandatory,ParameterSetName='Firmar')][ValidateRange(1,2100000000)][int]$CodigoPlay,
    [string]$AndroidPlayer='C:\Program Files\Unity\Hub\Editor\6000.3.28f1\Editor\Data\PlaybackEngines\AndroidPlayer'
)
$ErrorActionPreference='Stop'
if(!$IsWindows){throw 'Se necesita la cuenta de Windows que protege la clave.'}
. (Join-Path $PSScriptRoot 'ProcesoCarga.ps1')
$base=Join-Path ([Environment]::GetFolderPath('LocalApplicationData')) 'bandas6/DePatioEnPatio/Carga'
if($base -match 'sandbox[.]'){throw 'No guardar la clave en el entorno temporal.'}
$almacen=Join-Path $base 'subida.p12'
$protegida=Join-Path $base 'acceso.dpapi'
$publico=Join-Path $base 'subida.cer'
$nombre='patio-upload'
$java=Join-Path $AndroidPlayer 'OpenJDK/bin/keytool.exe'
if($Crear){
    if(Test-Path -LiteralPath $base){throw 'Ya existe el directorio de carga. No se reemplazara.'}
    $null=New-Item -ItemType Directory -Path $base -Force
    $sid=[Security.Principal.WindowsIdentity]::GetCurrent().User
    $permisos=Get-Acl -LiteralPath $base
    $permisos.SetAccessRuleProtection($true,$false)
    $permisos.AddAccessRule([Security.AccessControl.FileSystemAccessRule]::new($sid,'FullControl','ContainerInherit,ObjectInherit','None','Allow'))
    Set-Acl -LiteralPath $base -AclObject $permisos
    $bytes=[Security.Cryptography.RandomNumberGenerator]::GetBytes(36)
    $secreto=ConvertTo-SecureString ([Convert]::ToBase64String($bytes)) -AsPlainText -Force
    [Array]::Clear($bytes,0,$bytes.Length)
    try{
        # El formato de ConvertFrom-SecureString sin clave utiliza DPAPI del usuario actual.
        $secreto | ConvertFrom-SecureString | Set-Content -LiteralPath $protegida -Encoding ascii -NoNewline
        Invoke-HerramientaCarga $java @('-genkeypair','-storetype','PKCS12','-keystore',$almacen,'-alias',$nombre,
            '-keyalg','RSA','-keysize','3072','-sigalg','SHA256withRSA','-validity','10000',
            '-dname','CN=bandas6, OU=De Patio en Patio, O=bandas6') $secreto
    }finally{$secreto.Dispose()}
}
$acceso=Get-Content -LiteralPath $protegida -Raw | ConvertTo-SecureString
try{
    if($Crear){
        Invoke-HerramientaCarga $java @('-exportcert','-alias',$nombre,'-keystore',$almacen,'-file',$publico) $acceso
    }
    $huella=(Get-FileHash -LiteralPath $publico -Algorithm SHA256).Hash
    Write-Output "Certificado de carga SHA-256 $huella"
    if($CodigoPlay){
        & (Join-Path $PSScriptRoot 'FirmarCandidato.ps1') -CodigoPlay $CodigoPlay -Almacen $almacen -AliasCarga $nombre -CertificadoSHA256 $huella -Secreto $acceso -AndroidPlayer $AndroidPlayer
    }else{
        Invoke-HerramientaCarga $java @('-list','-keystore',$almacen,'-alias',$nombre) $acceso
    }
}finally{$acceso.Dispose()}
