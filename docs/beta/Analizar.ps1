# El resumen solo imprime conteos. No modifica los registros ni muestra comentarios.
param([string]$Directorio=$PSScriptRoot)
$ErrorActionPreference='Stop'
function Measure-Prueba {
    param([object[]]$Filas,[string[]]$Metricas,[string]$Grupo)
    foreach($campo in $Metricas){
        $exitos=0
        $total=0
        foreach($fila in $Filas){
            if($fila.PSObject.Properties.Name -notcontains $campo){throw "Falta la columna $campo"}
            $valor=([string]$fila.$campo).Trim()
            if($valor -eq ''){continue}
            if($valor -notin @('0','1')){throw "Dato no valido en $campo, fila $($fila.id)"}
            $total++
            if($valor -eq '1'){$exitos++}
        }
        [PSCustomObject]@{
            Grupo=$Grupo
            Indicador=$campo
            Positivos=$exitos
            Observados=$total
            Porcentaje=if($total){[Math]::Round($exitos*100.0/$total,1)}else{$null}
        }
    }
}
function Read-Registros {
    param([string]$Archivo)
    $filas=@(Import-Csv -LiteralPath (Join-Path $Directorio $Archivo) -Encoding UTF8)
    $vistos=@{}
    foreach($fila in $filas){
        $id=([string]$fila.id).Trim()
        if($id -notmatch '^(0?[1-9]|[12][0-9]|30)$'){throw "Revisa el identificador de $Archivo"}
        if($vistos.ContainsKey([int]$id)){throw "Identificador repetido en $Archivo"}
        $vistos[[int]$id]=$true
    }
    return $filas
}
$base=@(Read-Registros 'sesiones.csv')
$extra=@(Read-Registros 'mesas.csv')
$campos=@('encuentra_patio','lanza_tejo_sin_ayuda','entiende_mano','entiende_sapo','identifica_socio','usa_extremos','repite_sin_sugerencia','entiende_mejora','cambio_turno','regreso_d1','regreso_d7')
$otros=@('encuentra_juego','explica_regla','termina_sin_ayuda','elige_repetir','conserva_progreso')
foreach($fila in $extra){
    if($fila.tarea -notin @('B','P','R')){throw "Tarea incorrecta en la fila $($fila.id)"}
}
Measure-Prueba $base $campos 'Inicial'
foreach($tarea in @('B','P','R')){
    $tanda=@($extra | Where-Object { $_.tarea -eq $tarea })
    Measure-Prueba $tanda $otros $tarea
}
