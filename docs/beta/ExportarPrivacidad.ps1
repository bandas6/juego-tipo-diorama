# Genera una pagina HTML autonoma a partir del mismo recurso que lee Unity.
[CmdletBinding()]
param([switch]$Comprobar)
$ErrorActionPreference='Stop'
$origen=Join-Path $PSScriptRoot '../../prototipo/SiloeUnity/Assets/Resources/Privacidad.json'
$salida=Join-Path $PSScriptRoot 'privacidad.html'
$aviso=Get-Content -LiteralPath $origen -Encoding UTF8 -Raw | ConvertFrom-Json
function ConvertTo-TextoHtml([string]$Valor){
    if([string]::IsNullOrWhiteSpace($Valor)){throw 'Falta un campo del aviso'}
    return [Net.WebUtility]::HtmlEncode($Valor)
}
$titulo=ConvertTo-TextoHtml $aviso.titulo
$contacto=ConvertTo-TextoHtml $aviso.correo
$bloques=foreach($s in $aviso.secciones){
    "<section><h2>$(ConvertTo-TextoHtml $s.nombre)</h2>"
    foreach($p in ($s.texto -split '\r?\n\r?\n')){
        "<p>$(ConvertTo-TextoHtml $p)</p>"
    }
    '</section>'
}
$html=@"
<!doctype html>
<html lang="es-CO">
<meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<meta name="referrer" content="no-referrer">
<title>$titulo</title>
<style>
*{box-sizing:border-box}
body{margin:0;background:#fff6de;color:#28152d;font:1.09rem/1.55 system-ui,sans-serif}
header{padding:2rem 0;background:#301538;color:#fff6de;border-bottom:6px solid #ffbf26}
main,header div{width:min(92%,46rem);margin:auto;padding:0 .6rem}
h1,h2{line-height:1.15;letter-spacing:-.025em}h1{font-size:clamp(2rem,5vw,3.2rem);margin:.65rem 0}
b,header a{color:#ffd04e}a{overflow-wrap:anywhere}
section{border-bottom:1px solid #dfc79d;padding:1.1rem 0}
h2{font-size:1.35rem;margin:.5rem 0;color:#075d56}p{margin:.7rem 0}
footer{padding:1rem 0 2rem}footer a{color:#075d56}
</style>
<header><div><b>$(ConvertTo-TextoHtml $aviso.desarrollador)</b>
<h1>$titulo</h1>
<p>Vigente desde el $(ConvertTo-TextoHtml $aviso.fecha)</p>
<a href="mailto:$contacto">$contacto</a>
</div></header>
<main>
$($bloques -join [char]10)
<footer>Contacto de privacidad · <a href="mailto:$contacto">$contacto</a></footer>
</main>
</html>
"@
$html=$html.Replace("`r`n","`n")+"`n"
if($Comprobar){
    if([IO.File]::ReadAllText($salida).Replace("`r`n","`n") -cne $html){throw 'La pagina y el aviso de Unity difieren.'}
    Write-Output "Contenido coincidente en $($aviso.secciones.Count) secciones"
}else{
    [IO.File]::WriteAllText($salida,$html,[Text.UTF8Encoding]::new($false))
}
