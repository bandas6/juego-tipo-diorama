# Resumen local de ventanas de Unity. No inicia, instala ni detiene el juego.
[CmdletBinding(DefaultParameterSetName='Archivo')]
param(
    [Parameter(Mandatory,ParameterSetName='Archivo')][string]$Archivo,
    [Parameter(Mandatory,ParameterSetName='S22')][switch]$S22,
    [switch]$Detalle
)
$ErrorActionPreference='Stop'
if($PSCmdlet.ParameterSetName -eq 'S22'){
    $serie='R5CT303G44T'
    $paquete='co.juegosdecasa.siloe.prueba'
    $proceso=(& adb -s $serie shell pidof -s $paquete | Out-String).Trim()
    if($LASTEXITCODE -ne 0 -or $proceso -notmatch '^[1-9]\d*$'){
        throw 'No se encuentra la partida en el S22. Usa -Archivo para revisar un registro de Unity.'
    }
    $lineas=@(& adb -s $serie logcat -d -v raw "--pid=$proceso" 'Unity:I' '*:S' |
        Where-Object { $_ -match 'Siloe cuadros v1 ' })
    if($LASTEXITCODE -ne 0){throw 'No se pudo leer el registro del proceso del juego.'}
}else{
    $lineas=@(Select-String -LiteralPath $Archivo -Encoding UTF8 -SimpleMatch -Pattern 'Siloe cuadros v1 ' |
        ForEach-Object { $_.Line })
}
if(!$lineas.Count){throw 'Sin ventanas completas. Comprueba la version y permanece en el juego al menos cinco segundos.'}
$patron='Siloe cuadros v1 (Cali|Patio|Tejo|Sapo|Domino|Billar|Parques) ([1-9]\d*x[1-9]\d*) tope=(20|30) n=(\d+) us=(\d+) p95ms=(\d+) maxms=(\d+) lentos=(\d+) mov=(\d+)\s*$'
$datos=foreach($linea in $lineas){
    if($linea -notmatch $patron){throw 'Ventana de fluidez incompleta o desconocida.'}
    $juego=$Matches[1]
    $medida=$Matches[2]
    $tope=[int]$Matches[3]
    $n=[int]$Matches[4]
    $us=[long]$Matches[5]
    $p95=[int]$Matches[6]
    $maximo=[int]$Matches[7]
    $lentos=[int]$Matches[8]
    $activos=[int]$Matches[9]
    if($n -lt 1 -or $us -lt 4000000 -or $p95 -lt 1 -or $p95 -gt 1001 -or $maximo -lt $p95 -or
        $lentos -gt $n -or $activos -gt $n -or $us -gt [long]$maximo*$n*1000){
        throw 'Los conteos de la ventana no son coherentes.'
    }
    [PSCustomObject]@{
        Juego=$juego; Resolucion=$medida; Tope=$tope; Cuadros=$n; DuracionUs=$us
        FPS=[math]::Round($n*1000000.0/$us,2); P95ms=$p95; MaxMs=$maximo
        Lentos=$lentos; Activos=$activos
    }
}
if($Detalle){$datos;return}
foreach($grupo in ($datos | Group-Object -Property Juego,Resolucion,Tope)){
    $filas=$grupo.Group
    $primera=$filas[0]
    $cuadros=($filas | Measure-Object Cuadros -Sum).Sum
    $us=($filas | Measure-Object DuracionUs -Sum).Sum
    $lentos=($filas | Measure-Object Lentos -Sum).Sum
    $activos=($filas | Measure-Object Activos -Sum).Sum
    [PSCustomObject]@{
        Juego=$primera.Juego; Resolucion=$primera.Resolucion; Tope=$primera.Tope
        Ventanas=$filas.Count; Segundos=[math]::Round($us/1000000.0,2)
        FPS=[math]::Round($cuadros*1000000.0/$us,2)
        PeorP95ms=($filas | Measure-Object P95ms -Maximum).Maximum
        MaxMs=($filas | Measure-Object MaxMs -Maximum).Maximum
        Cuadros=$cuadros; Lentos=$lentos; Activos=$activos
        PorcentajeLentos=[math]::Round(100.0*$lentos/$cuadros,2)
    }
}
