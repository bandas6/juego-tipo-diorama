# La herramienta Java recibe la contraseña solo en su propio entorno.
# No se cambia el entorno de PowerShell ni se escribe la contraseña en la orden.
function Invoke-HerramientaCarga {
    param([string]$Programa,[string[]]$Argumentos,[securestring]$Secreto)
    $opciones=[Diagnostics.ProcessStartInfo]::new()
    $opciones.FileName=$Programa
    $opciones.UseShellExecute=$false
    $opciones.CreateNoWindow=$true
    $opciones.ArgumentList.Add('-storepass:env')
    $opciones.ArgumentList.Add('PATIO_CLAVE_CARGA')
    foreach($valor in $Argumentos){$opciones.ArgumentList.Add($valor)}
    try{
        $opciones.Environment['PATIO_CLAVE_CARGA']=[Net.NetworkCredential]::new('', $Secreto).Password
        $proceso=[Diagnostics.Process]::Start($opciones)
    }finally{
        $null=$opciones.Environment.Remove('PATIO_CLAVE_CARGA')
    }
    try{
        $proceso.WaitForExit()
        if($proceso.ExitCode -ne 0){throw "Fallo de la herramienta de carga $Programa"}
    }finally{$proceso.Dispose()}
}
