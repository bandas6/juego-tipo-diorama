# El resumen solo imprime conteos. No modifica los registros ni muestra comentarios.
param([string]$Directorio,[switch]$Desglosar,[switch]$Metas)
$ErrorActionPreference='Stop'
if(!$Directorio){$Directorio=$PSScriptRoot}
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
foreach($fila in $base){
    if($fila.orden -notin @('TSD','TDS','STD','SDT','DTS','DST')){throw "Orden incorrecto en la fila $($fila.id)"}
}
# Admitir los dos archivos originales de las primeras sesiones.
$viajes=@()
$indicadoresViaje=@('encuentra_viajar','identifica_rival','termina_duelo','gana_duelo','encuentra_recuerdo','vuelve_desde_vitrina','conserva_copas')
if(Test-Path -LiteralPath (Join-Path $Directorio 'viajes.csv')){
    $viajes=@(Read-Registros 'viajes.csv')
    foreach($fila in $viajes){
        if($fila.destino -notin @('M','B','C') -or $fila.juego -notin @('T','S','D')){
            throw "Destino o juego incorrecto en la fila $($fila.id)"
        }
        if($fila.termina_duelo -ne '1' -and $fila.gana_duelo -match '\S'){
            throw "Comprueba el final del duelo en la fila $($fila.id)"
        }
        if($fila.gana_duelo -ne '1' -and $fila.encuentra_recuerdo -match '\S'){
            throw "Solo se busca el recuerdo tras ganar, fila $($fila.id)"
        }
    }
}
$ayudas=@()
$indicadoresAyuda=@('encuentra_ayudas','lee_normal','lee_con_fondo','prefiere_fondo','prefiere_camara_fija','conserva_ajustes')
if(Test-Path -LiteralPath (Join-Path $Directorio 'ayudas.csv')){
    $ayudas=@(Read-Registros 'ayudas.csv')
    # Las plantillas iniciales no incluian la comparacion de ritmo.
    $ritmo=@('lee_auto','lee_pausa','sigue_sin_ayuda','prefiere_pausa')
    if($ayudas.Count -and ($ritmo | Where-Object { $ayudas[0].PSObject.Properties.Name -contains $_ })){
        $indicadoresAyuda+=$ritmo
    }
    foreach($fila in $ayudas){
        if($fila.orden -notin @('AB','BA') -or $fila.juego -notin @('T','S')){
            throw "Orden o juego de ayudas incorrecto en la fila $($fila.id)"
        }
        if($fila.prefiere_pausa -match '\S' -and ($fila.lee_auto -notmatch '\S' -or $fila.lee_pausa -notmatch '\S')){
            throw "Falta una condicion de lectura al elegir el ritmo, fila $($fila.id)"
        }
    }
}
# Porcentajes exploratorios sobre observaciones elegibles, nunca sobre filas vacías.
$objetivos=[ordered]@{
    lanza_tejo_sin_ayuda=80
    repite_sin_sugerencia=60
    regreso_d1=30
    regreso_d7=10
}
$practicas=@('practica_tejo','practica_sapo','practica_domino')
foreach($fila in $base){
    foreach($columna in $practicas){
        $codigo=([string]$fila.$columna).Trim()
        if($codigo -and $codigo -notin @('R','S','N')){
            throw "Practica incorrecta en $columna, fila $($fila.id)"
        }
    }
}
if($Metas){
    foreach($dato in (Measure-Prueba $base $objetivos.Keys 'Inicial')){
        $meta=$objetivos[$dato.Indicador]
        $n=$dato.Observados
        $minimo=[int][math]::Ceiling($meta*$n/100.0)
        [PSCustomObject]@{
            Indicador=$dato.Indicador
            Observados=$n
            Positivos=$dato.Positivos
            Porcentaje=$dato.Porcentaje
            MetaPct=$meta
            MinimoConEseN=if($n){$minimo}else{$null}
            Diferencia=if($n){$dato.Positivos-$minimo}else{$null}
        }
    }
    return
}
Measure-Prueba $base $campos 'Inicial'
foreach($tarea in @('B','P','R')){
    $tanda=@($extra | Where-Object { $_.tarea -eq $tarea })
    Measure-Prueba $tanda $otros $tarea
}
if($viajes.Count -gt 0){
    Measure-Prueba $viajes $indicadoresViaje 'Viajes'
    foreach($destino in @('M','B','C')){
        foreach($juego in @('T','S','D')){
            $grupo=@($viajes | Where-Object { $_.destino -eq $destino -and $_.juego -eq $juego })
            if($grupo.Count){Measure-Prueba $grupo $indicadoresViaje "Viaje $destino-$juego"}
        }
    }
}
if($ayudas.Count){
    Measure-Prueba $ayudas $indicadoresAyuda 'Ayudas'
    foreach($juego in @('T','S')){
        foreach($orden in @('AB','BA')){
            $grupo=@($ayudas | Where-Object { $_.juego -eq $juego -and $_.orden -eq $orden })
            if($grupo.Count){Measure-Prueba $grupo $indicadoresAyuda "Ayudas $juego-$orden"}
        }
    }
}
$rutaRivales=Join-Path $Directorio 'rivales.csv'
if(Test-Path -LiteralPath $rutaRivales){
    $rivales=@(Read-Registros 'rivales.csv')
    $indicadores=@('termina_par','percibe_diferencia','mayor_mas_dificil','explica_estilo','reaccion_clara','quiere_repetir')
    foreach($fila in $rivales){
        if($fila.juego -notin @('B','P','D') -or $fila.orden -notin @('FC','CF','CG','GC')){
            throw "Pareja de rivales incorrecta en la fila $($fila.id)"
        }
        if($fila.termina_par -ne '1' -and ($fila.percibe_diferencia -match '\S' -or $fila.mayor_mas_dificil -match '\S')){
            throw "Solo se comparan dos partidas completas, fila $($fila.id)"
        }
        if($fila.percibe_diferencia -ne '1' -and $fila.mayor_mas_dificil -match '\S'){
            throw "Solo se puntua la direccion cuando hay diferencia, fila $($fila.id)"
        }
    }
    foreach($juego in @('B','P','D')){
        foreach($orden in @('FC','CG')){
            $inverso=$orden.Substring(1,1)+$orden.Substring(0,1)
            $grupo=@($rivales | Where-Object { $_.juego -eq $juego -and $_.orden -in @($orden,$inverso) })
            if($grupo.Count){Measure-Prueba $grupo $indicadores "Rivales $juego-$orden"}
        }
    }
}
$rutaCortes=Join-Path $Directorio 'reanudacion.csv'
if(Test-Path -LiteralPath $rutaCortes){
    $cortes=@(Read-Registros 'reanudacion.csv')
    $camposCorte=@('retoma_sin_ayuda','usa_acceso_duelos','identifica_turno','conserva_marcador','conserva_mesa','conserva_perfil')
    foreach($fila in $cortes){
        if($fila.juego -notin @('T','S','D') -or $fila.duelos -notin @('U','V')){
            throw "Juego o cantidad de duelos incorrectos en la fila $($fila.id)"
        }
    }
    foreach($juego in @('T','S','D')){
        foreach($cantidad in @('U','V')){
            $grupo=@($cortes | Where-Object { $_.juego -eq $juego -and $_.duelos -eq $cantidad })
            if($grupo.Count){Measure-Prueba $grupo $camposCorte "Continuar $juego-$cantidad"}
        }
    }
}
if($Desglosar){
    foreach($columna in (@('modelo','experiencia','calidad','resolucion','version')+$practicas)){
        if(!$base.Count -or $base[0].PSObject.Properties.Name -notcontains $columna){continue}
        foreach($grupo in ($base | Group-Object -Property $columna)){
            if(![string]::IsNullOrWhiteSpace($grupo.Name)){
                Measure-Prueba $grupo.Group $campos "$columna $($grupo.Name)"
            }
        }
    }
}
