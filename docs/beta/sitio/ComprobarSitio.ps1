# Verifica el aviso publico contra la fuente de Unity, sin sesion ni credenciales.
[CmdletBinding()]
param()
$ErrorActionPreference = 'Stop'
& (Join-Path $PSScriptRoot '../ExportarPrivacidad.ps1') -Comprobar
$pagina = [IO.File]::ReadAllText((Join-Path $PSScriptRoot '../privacidad.html')).Replace("`r`n", "`n")
$url = 'https://bandsoft.dev/de-patio-en-patio/privacidad'
foreach ($sufijo in @('', '/', '?origen=play')) {
    $uri = $url + $sufijo
    $respuesta = Invoke-WebRequest -Uri $uri -UseBasicParsing -MaximumRedirection 0 -TimeoutSec 20 -Headers @{'Cache-Control'='no-cache'}
    if ($respuesta.StatusCode -ne 200 -or $respuesta.Headers['Content-Type'] -notmatch '^text/html;\s*charset=utf-8$') {
        throw "Estado o tipo de contenido inesperado en $uri"
    }
    if (-not [string]::Equals(([string]$respuesta.Content).Replace("`r`n", "`n"), $pagina, [StringComparison]::Ordinal)) {
        throw "El aviso publicado en $uri difiere de privacidad.html"
    }
    Write-Output "HTTP 200 y contenido verificado en $uri"
}
