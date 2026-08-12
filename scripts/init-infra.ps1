# Preparacion de una sola vez de la maquina de despliegue: carpetas del host y C:\filtec\.env,
# que es lo unico que Compose no puede crear. Se corre despues de doc/42 y antes del primer
# "docker compose up". No necesita permisos de administrador.
#
#   powershell -ExecutionPolicy Bypass -File scripts\init-infra.ps1
#
# Escrito para Windows PowerShell 5.1: doc/42 no instala PowerShell 7.

[CmdletBinding()]
param(
    [string] $Root = 'C:\filtec'
)

$ErrorActionPreference = 'Stop'

function Paso($texto)  { Write-Host "`n== $texto" -ForegroundColor Cyan }
function Ok($texto)    { Write-Host "   OK    $texto" -ForegroundColor Green }
function Aviso($texto) { Write-Host "   AVISO $texto" -ForegroundColor Yellow }

# ConvertFrom-SecureString -AsPlainText es de PowerShell 7.
function ConvertTo-PlainText([System.Security.SecureString] $Secure) {
    $ptr = [Runtime.InteropServices.Marshal]::SecureStringToBSTR($Secure)
    try     { [Runtime.InteropServices.Marshal]::PtrToStringBSTR($ptr) }
    finally { [Runtime.InteropServices.Marshal]::ZeroFreeBSTR($ptr) }
}

$envFile = Join-Path $Root '.env'
$certDir = Join-Path $Root 'certs'
$bakDir  = Join-Path $Root 'backups'

Paso "Carpetas en $Root"
foreach ($d in @($Root, $certDir, $bakDir)) {
    if (Test-Path $d) { Ok "ya existe  $d" }
    else { New-Item -ItemType Directory -Force -Path $d | Out-Null; Ok "creada     $d" }
}

Paso "Certificado del Paso 1"
$cert = Get-ChildItem -Path (Join-Path $certDir '*') -Include '*.p12', '*.pfx' -ErrorAction SilentlyContinue |
        Select-Object -First 1
if ($cert) {
    Ok "encontrado $($cert.FullName)"
} else {
    Aviso "No hay ningun .p12 ni .pfx en $certDir."
    Aviso "Genere el certificado con la seccion 8 de doc/42 antes de levantar el servicio web."
}

Paso "Archivo de entorno $envFile"
if (Test-Path $envFile) {
    Aviso "Ya existe. No se toca — borrelo a mano si quiere regenerarlo."
} else {
    # Se piden en pantalla para que no queden en el historial ni en la lista de procesos.
    $sa = ConvertTo-PlainText (Read-Host -AsSecureString -Prompt '   Contrasena para "sa" de SQL Server (8+, mayus/minus/numero/simbolo)')
    $db = ConvertTo-PlainText (Read-Host -AsSecureString -Prompt '   Contrasena para el login "Filtec" que usa la aplicacion')

    if ([string]::IsNullOrWhiteSpace($sa) -or [string]::IsNullOrWhiteSpace($db)) {
        throw 'Las dos contrasenas son obligatorias.'
    }

    $certPwd = ConvertTo-PlainText (Read-Host -AsSecureString -Prompt '   Contrasena del certificado (Enter = changeit, el valor por defecto de mkcert)')
    if ([string]::IsNullOrWhiteSpace($certPwd)) { $certPwd = 'changeit' }

    $certPath = if ($cert) { $cert.FullName.Replace('\', '/') }
                else { ($certDir.Replace('\', '/')) + '/filtectcr.admin.com+1.p12' }

    $contenido = @"
MSSQL_SA_PASSWORD=$sa
FILTEC_DB_PASSWORD=$db
BACKUPS_PATH=$($bakDir.Replace('\', '/'))
CERT_PATH=$certPath
CERT_PASSWORD=$certPwd
"@

    # UTF-8 sin BOM: Set-Content -Encoding utf8 en 5.1 escribe BOM y eso rompe la primera variable.
    [System.IO.File]::WriteAllText($envFile, $contenido, (New-Object System.Text.UTF8Encoding($false)))
    Ok "creado con 5 variables"
}

Paso "Resumen"
Get-Content $envFile | ForEach-Object {
    $nombre = ($_ -split '=', 2)[0]
    if ($nombre -match 'PASSWORD') { Write-Host "     $nombre=********" -ForegroundColor Gray }
    else { Write-Host "     $_" -ForegroundColor Gray }
}

Write-Host "`nSigue:" -ForegroundColor Cyan
Write-Host "  docker compose --env-file $envFile up -d sqlserver"
Write-Host "  docker compose --env-file $envFile --profile init up db-init"
Write-Host "  docker compose --env-file $envFile up -d"
