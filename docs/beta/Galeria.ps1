# Galería de la última prueba de interfaz de Windows. No copia perfiles ni registros.
[CmdletBinding()]
param([string]$Directorio, [switch]$Comprobar, [switch]$PantallasExtra)
$ErrorActionPreference='Stop'
if(!$Directorio){$Directorio=Join-Path $PSScriptRoot '../../prototipo/SiloeUnity/Logs'}
$logs=(Get-Item -LiteralPath $Directorio).FullName
$grupos=[ordered]@{
    'Cali'=[ordered]@{CaliTejo='Elige un barrio';CincoDuelos='Retoma un duelo';EscuelaInicio='Practica los cinco juegos'}
    'Práctica de lanzamiento'=[ordered]@{PlanoGuiado='Primer tiro al bocín';MetaLograda0Izq='Mecha de la izquierda';MetaLograda1Der='Ventana derecha del espaldar'}
    'Práctica en las mesas'=[ordered]@{ClaseDosLados='Una ficha en dos extremos';EnsayoCarambola='Recorrido de la carambola';ClaseSeguro='La segunda ficha llega al seguro'}
    'Mi Patio'=[ordered]@{MiMesa1='El billar en casa';Noche='Terraza de noche';TarimaPatio0='La tarima de salsa'}
    'Metas'=[ordered]@{Diarias='Juegos del día';Semana='Progreso de la semana';GanasteCometa='Prueba la cometa antes de guardarla'}
    'Mis monedas'=[ordered]@{ComoGanar='Cómo se ganan las monedas';AbonoSapo='Un duelo perdido en sapo';AbonoCompleto='Los seis conceptos del abono'}
    'Tejo'=[ordered]@{TejoViaje2='Tiro en Cartagena';Metro='Distancia al bocín';FinDos='Serie en un celular'}
    'Sapo'=[ordered]@{Viaje0='Desde la raya';PlanSapo='El rival apunta';GuiaTanda1='Puntos de las seis argollas'}
    'Dominó'=[ordered]@{Socio='Mesa de cuatro';SumaParejas0='Conteo por parejas';PasarSala='Cambio de mano en la sala'}
    'Billar'=[ordered]@{ApuntarBillar='Ajuste de puntería';RecorridoBillar0='La ruta de la bola';FinBillar='Resultado del duelo libre'}
    'Parqués'=[ordered]@{DosPeones='Dos fichas en la salida';MitadParques='Elección de ficha';FinParques='Pares y capturas'}
    'Viajes y visitas'=[ordered]@{Gira1='Parada en Bogotá';VitrinaGira='Premios del viaje';Visita='Reto sin conexión'}
    'En el mismo celular'=[ordered]@{RelevoSapo='Tanda de seis argollas';RelevoBillar='Identificar el color de la bola';ManoOculta='Volver al dominó en privado'}
    'Retos'=[ordered]@{EditarGrupo='Corrige cuatro dígitos';Teclado='Comprueba la meta';RepetirCodigo='Vuelve a jugar por tu marca'}
    'En casa de un amigo'=[ordered]@{VisitaDetalle1='Mueble de San Antonio';VisitaDetalle3='Posición inicial del billar';VisitaDetalle4='Tablero de parqués'}
    'Pausa y reglas'=[ordered]@{BotonReglas='Pausa y rocola';GuiaPausa3='Los dos contactos de la blanca';GuiaPausa4='Llegar a la estrella'}
    'Ayudas'=[ordered]@{Ayudas='Preferencias de lectura';GuiaPausa0='Reglas en la pausa';ImpactoFijo='Revisar el lanzamiento'}
}
function Read-Captura {
    param([string]$Nombre,[int]$Id)
    $ruta=Join-Path $logs "Club/$Nombre$Id.png"
    $imagen=Get-Item -LiteralPath $ruta
    if(!$listas[$Id].Contains($imagen.Name) -or $imagen.LastWriteTimeUtc -lt $base.LastWriteTimeUtc -or
        $imagen.LastWriteTimeUtc -gt $registros[$Id].LastWriteTimeUtc){
        throw "La captura $($imagen.Name) no corresponde al recorrido actual."
    }
    $bytes=[IO.File]::ReadAllBytes($imagen.FullName)
    if($bytes.Length -lt 10000 -or [BitConverter]::ToString($bytes,0,8) -ne '89-50-4E-47-0D-0A-1A-0A' -or
        [BitConverter]::ToString($bytes,$bytes.Length-8,4) -ne '49-45-4E-44'){
        throw "Captura PNG incompleta en $ruta"
    }
    $ancho=[Net.IPAddress]::NetworkToHostOrder([BitConverter]::ToInt32($bytes,16))
    $alto=[Net.IPAddress]::NetworkToHostOrder([BitConverter]::ToInt32($bytes,20))
    if($ancho -ne $anchos[$Id] -or $alto -ne $alturas[$Id]){throw "Resolución inesperada en $ruta"}
    if(!$Comprobar){return [Convert]::ToBase64String($bytes)}
}
# Usar la misma reserva de Verificar.ps1 para no mezclar dos ejecuciones.
$reserva=[IO.File]::Open((Join-Path $logs 'verificar.lock'),'Open','Read','None')
try{
    $base=Get-Item -LiteralPath (Join-Path $logs 'Ensayo/Patio_Data/boot.config')
    $inicio=Get-Content -LiteralPath $base.FullName -Raw
    if($inicio -notmatch '(?m)^build-guid=([0-9a-f]{8})[0-9a-f]{24}\r?$'){throw 'Falta el código de la prueba.'}
    $codigo=$Matches[1].ToUpperInvariant()
    $alturas=@{600=720;640=768;711=960;854=1025;889=1040}
    $anchos=@{600=480;640=480;711=540;854=480;889=468}
    $ids=if($PantallasExtra){600,640,711,854,889}else{640,854}
    $registros=@{}
    $listas=@{}
    foreach($id in $ids){
        $archivo=Get-Item -LiteralPath (Join-Path $logs "prueba$id.log")
        $lineas=Get-Content -LiteralPath $archivo.FullName -Encoding UTF8
        if($lineas -notcontains 'Ensayo completo' -or !($lineas -match "Pantalla de beta OK .* BETA $codigo .*$($anchos[$id]) X $($alturas[$id]) PX") -or
            ($lineas -match 'Exception:|error CS\d+|Shader error')){
            throw "Falta la prueba completa de Windows $codigo a $($anchos[$id]) × $($alturas[$id])."
        }
        $registros[$id]=$archivo
        $lista=[Collections.Generic.HashSet[string]]::new()
        foreach($linea in $lineas){
            if($linea -match '[\\/]Logs[\\/]Club[\\/]([^\\/]+\.png)$'){[void]$lista.Add($Matches[1])}
        }
        $listas[$id]=$lista
    }
    $estilos=foreach($id in $ids){"body:has(#alto${id}:checked) figure>div:not(.vista$id){display:none}"}
    $pagina=[Text.StringBuilder]::new()
    [void]$pagina.AppendLine(@"
<!doctype html>
<html lang="es-CO"><meta charset="utf-8"><meta name="viewport" content="width=device-width, initial-scale=1">
<meta http-equiv="Content-Security-Policy" content="default-src 'none'; img-src data:; style-src 'unsafe-inline'">
<title>Juegos de Casa · Recorrido $codigo</title>
<style>
*{box-sizing:border-box}html{background:#211428;color:#fff2ce;font:1rem/1.45 system-ui,sans-serif}
body{margin:auto;max-width:1220px;padding:0 4% 8rem}header{padding-top:2rem}strong{color:#ffce35;letter-spacing:.13em}
h1,h2{font-weight:900;margin:.18em 0;line-height:1.1}h1{font-size:clamp(2.25rem,5.4vw,4.2rem);letter-spacing:-.06em}
h2{font-size:2rem;color:#ffce35}p{margin:.8rem 0 1.5rem;max-width:65ch}
nav{display:flex;gap:.55em;flex-wrap:wrap;margin:1rem 0 0}
a,label{font-weight:700;background:#442749;color:inherit;border-radius:12px;padding:.72rem .86rem;text-decoration:none;cursor:pointer}
a:hover,label:hover{background:#007868}aside{display:flex;position:sticky;top:0;background:#211428ef;padding:1rem 0;gap:.6rem;z-index:1}
input{position:absolute;opacity:0}input:focus-visible+label{outline:3px solid white;outline-offset:3px}
input:checked+label{color:#211428;background:#ffce35}
section{scroll-margin-top:5.5rem;padding-top:1.4rem}
article{display:grid;gap:1.5rem;grid-template-columns:repeat(auto-fit,minmax(min(260px,100%),1fr))}
figure{margin:.75rem 0 1.1rem}figcaption{margin-top:.55rem;font-weight:bold}
img{width:100%;height:auto;display:block;border-radius:12px;outline:1px solid #ffecbb33}
$($estilos -join [Environment]::NewLine)
aside{flex-wrap:wrap}
figure>div>span{display:none}
body:has(#comparar:checked) article{grid-template-columns:100%}
body:has(#comparar:checked) figure{display:grid;grid-template-columns:repeat($($ids.Count),minmax(195px,1fr));gap:.7rem;overflow:auto;scroll-snap-type:x proximity;padding:.25rem .25rem 1.1rem}
body:has(#comparar:checked) figcaption{grid-column:1/-1;grid-row:1;color:#ffce35;margin-top:0}
body:has(#comparar:checked) figure>div{scroll-snap-align:start}
body:has(#comparar:checked) figure>div>span{display:block;margin-bottom:.55rem;text-align:center;font-variant-numeric:tabular-nums}
@media(max-width:960px){aside.extra{display:grid;grid-template-columns:repeat(4,minmax(0,1fr));text-align:center}aside.extra a{grid-column:3/5}aside.extra~main section{scroll-margin-top:9rem}}
@media(max-width:550px){aside:not(.extra){display:grid;grid-template-columns:1fr 1fr;text-align:center}aside.extra{grid-template-columns:repeat(3,minmax(0,1fr))}aside.extra a{grid-column:1/-1;padding:.35rem}aside.extra~main section{scroll-margin-top:11rem}section{scroll-margin-top:9rem}}
@media(max-width:420px){aside.extra :is(label,a){font-size:clamp(.63rem,3.3vw,.82rem);padding:.8rem .1rem}}
@media(min-width:850px){header{display:grid;grid-template-columns:1fr 1fr;column-gap:2rem}header p{grid-area:1/2/3/3;align-self:center;margin:0}}
@media(max-width:520px){label,a{font-size:.82rem;padding:.7rem .56rem}header{padding-top:1.25rem}header p{font-size:.9rem;margin-bottom:0}nav{gap:.4rem}aside{gap:.4rem}section{padding-top:.5rem}strong{font-size:.8rem}}
</style>
<body id="inicio"><header><strong>UNITY · WINDOWS · $codigo</strong><h1>Juegos de Casa</h1>
<p>Elige una resolución o pulsa Comparar para ver la misma vista en varios formatos. En pantallas pequeñas desliza las imágenes de lado. Los tiros y los marcadores pueden variar entre partidas de prueba.</p></header>
<nav aria-label="Secciones">
"@)
    $n=0
    foreach($grupo in $grupos.Keys){
        $n++
        [void]$pagina.AppendLine("<a href='#g$n'>$grupo</a>")
    }
    $clases=if($PantallasExtra){'extra'}else{''}
    [void]$pagina.AppendLine("</nav><aside class='$clases' aria-label='Resolución de las imágenes'>")
    foreach($id in $ids){
        $actual=if($id -eq 640){' checked'}else{''}
        [void]$pagina.AppendLine("<input type='radio' name='alto' id='alto$id'$actual><label for='alto$id'>$($anchos[$id]) × $($alturas[$id])</label>")
    }
    [void]$pagina.AppendLine("<input type='radio' name='alto' id='comparar'><label for='comparar'>Comparar</label>")
    [void]$pagina.AppendLine("<a href='#inicio'>Índice</a></aside><main>")
    $n=0
    $cuenta=0
    foreach($grupo in $grupos.Keys){
        $n++
        [void]$pagina.AppendLine("<section id='g$n'><h2>$grupo</h2><article>")
        foreach($nombre in $grupos[$grupo].Keys){
            $leyenda=$grupos[$grupo][$nombre]
            [void]$pagina.AppendLine('<figure>')
            foreach($id in $ids){
                $datos=Read-Captura $nombre $id
                $cuenta++
                if(!$Comprobar){
                    [void]$pagina.AppendLine("<div class='vista$id'><span>$($anchos[$id]) × $($alturas[$id])</span><img width='$($anchos[$id])' height='$($alturas[$id])' loading='lazy' alt='$leyenda' src='data:image/png;base64,$datos'></div>")
                }
            }
            [void]$pagina.AppendLine("<figcaption>$leyenda</figcaption></figure>")
        }
        [void]$pagina.AppendLine('</article></section>')
    }
    [void]$pagina.AppendLine('</main><a href="#inicio">Volver al índice</a></body></html>')
    $destino=$null
    if(!$Comprobar){
        $sufijo=if($PantallasExtra){'-5'}else{''}
        $destino=Join-Path $logs "Galeria-$codigo$sufijo.html"
        [IO.File]::WriteAllText($destino,$pagina.ToString(),[Text.UTF8Encoding]::new($false))
    }
    [PSCustomObject]@{Windows=$codigo;Capturas=$cuenta;Secciones=$n;Archivo=$destino}
}finally{
    $reserva.Dispose()
}
