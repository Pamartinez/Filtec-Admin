# 42 — Preparación de la máquina de despliegue (Paso 1)

Pasos para dejar una computadora Windows limpia lista para hospedar Filtec.Admin.

**Al terminar el sitio NO funciona todavía.** Eso es el Paso 2 en adelante. Aquí solo se instalan los
prerrequisitos.

**Necesita:** permisos de administrador, la contraseña de Windows del usuario, internet, y acceso a la
cuenta de GitHub `Pamartinez`. Son **2 reinicios** obligatorios (🔄). Tiempo: 60–90 min, casi todo
descargas.

Todos los comandos van en **PowerShell como administrador** (Windows → `powershell` → clic derecho →
*Ejecutar como administrador*). Si sale texto **rojo**, deténgase y vea la sección 12.

---

## 1. Verificar la máquina

```powershell
(Get-CimInstance Win32_OperatingSystem) | Select-Object Caption, Version, OSArchitecture
(Get-CimInstance Win32_ComputerSystem).HypervisorPresent
winget --version
```

Debe ver: Windows 10 (10.0.19045+) u 11, **64-bit**, `True`, y una versión de winget.

⚠️ Si `HypervisorPresent` es `False`: reinicie a la BIOS (F2/F10/Del) y active **Intel VT-x** / **AMD-V**.

---

## 2. WSL2 🔄

> **¿Qué es WSL?** *Windows Subsystem for Linux* — una capa de Windows que corre un núcleo de Linux
> real, sin necesidad de una máquina virtual aparte. **WSL2** es su segunda versión y es la que Docker
> Desktop usa como motor: los contenedores de este proyecto son contenedores Linux, y WSL2 es el Linux
> donde corren. Sin WSL2, Docker Desktop no arranca. No hay que aprender a usarlo ni abrirlo nunca —
> solo tiene que estar instalado.

Habilite las dos características de Windows que WSL2 necesita:

```powershell
dism.exe /online /enable-feature /featurename:Microsoft-Windows-Subsystem-Linux /all /norestart
dism.exe /online /enable-feature /featurename:VirtualMachinePlatform /all /norestart
```

Salida esperada — **las dos** deben terminar en `The operation completed successfully.`:

```text
Deployment Image Servicing and Management tool
Version: 10.0.22621.2792

Image Version: 10.0.22621.3880

Enabling feature(s)
[==========================100.0%==========================]
The operation completed successfully.
```

**🔄 Reinicie.** Luego, en una ventana **nueva de PowerShell como administrador** (Windows →
`powershell` → clic derecho → *Ejecutar como administrador*):

```powershell
wsl --update --web-download
wsl --set-default-version 2
wsl --status
```

Salida esperada:

```text
Downloading: Windows Subsystem for Linux
Installing: Windows Subsystem for Linux
Windows Subsystem for Linux has been installed.
WSL is finishing an upgrade...
For information on key differences with WSL 2 please visit https://aka.ms/wsl2
The operation completed successfully.
Default Version: 2
```

Lo único obligatorio es **`Default Version: 2`**. No aparece *Default Distribution* porque no instalamos
ninguna distro — eso es correcto.

---

## 3. Git

```powershell
winget install --id Git.Git --exact --source winget --accept-source-agreements --accept-package-agreements
```

Salida esperada — lo importante es la última línea:

```text
Found Git [Git.Git] Version 2.55.0.3
Downloading https://github.com/git-for-windows/git/releases/download/v2.55.0.windows.3/Git-2.55.0.3-64-bit.exe
  ██████████████████████  62.3 MB / 62.3 MB
Successfully verified installer hash
Starting package install...
Successfully installed
```

📌 Se abre por unos segundos una ventana gráfica *Git Setup* mostrando el progreso. Es normal, se cierra
sola. **No** presione Cancel.

**Cierre y reabra PowerShell**, luego `git --version` → `2.55.0` o mayor.

⚠️ `--source winget` es obligatorio en redes con inspección TLS (proxy corporativo). Sin él, `winget`
intenta también la fuente `msstore`, el proxy le cambia el certificado y falla con
`0x8a15005e : The server certificate did not match any of the expected values`. Todo lo que necesitamos
está en la fuente `winget`.

---

## 4. Docker Desktop 🔄

```powershell
winget install --id Docker.DockerDesktop --exact --source winget --accept-source-agreements --accept-package-agreements
```

Son ~600 MB, tarda varios minutos. Salida esperada:

```text
Found Docker Desktop [Docker.DockerDesktop] Version 4.86.0
Downloading https://desktop.docker.com/win/main/amd64/236216/Docker%20Desktop%20Installer.exe
  ██████████████████████  599 MB / 599 MB
Successfully verified installer hash
Starting package install...
Successfully installed
```

📌 A diferencia de Git, aquí no se abre ninguna ventana gráfica. Si la barra de descarga parece detenida,
espere — no está congelado.

**🔄 Reinicie.**

---

## 5. Primer arranque de Docker (manual, no se puede automatizar)

1. Abra **Docker Desktop** desde el menú Inicio.
2. **Accept** en *Docker Subscription Service Agreement*.
3. **Skip** si pide cuenta.
4. Espere el indicador **verde** abajo a la izquierda: **Engine running**. La primera vez, 2–3 min.
5. **Settings** (engranaje arriba a la derecha) → **General** → active el interruptor
   **“Start Docker Desktop when you log in to your computer”** (el primero de la página, viene apagado).
6. **Apply**, abajo a la derecha. Mientras no cambie nada dice *No unsaved changes* y el botón está gris;
   al mover el interruptor se habilita.

⚠️ El paso 5 es obligatorio. Sin él, después de un reinicio Docker no levanta solo, el runner no lo
encuentra y el despliegue falla.

---

## 6. Verificar Docker

```powershell
docker version
docker compose version
docker run --rm hello-world
```

Debe ver: bloques `Client` **y** `Server`, una línea `Docker Compose version v...`, y
`Hello from Docker!`.

📌 No verifique un número de versión específico de Compose. Con Docker Desktop 4.86 sale **v5.3.1**; el
proyecto solo necesita que `docker compose` responda. Lo que sí importa: es `docker compose` **con
espacio**, no `docker-compose` con guion.

---

## 7. mkcert

```powershell
winget install --id FiloSottile.mkcert --exact --source winget --accept-source-agreements --accept-package-agreements
```

**Cierre y reabra PowerShell**, luego `mkcert -version` → `v1.4.4` o mayor.

---

## 8. Certificado

```powershell
mkcert -install
New-Item -ItemType Directory -Force -Path C:\filtec\certs | Out-Null
Set-Location C:\filtec\certs
mkcert -pkcs12 filtectcr.admin.com www.filtectcr.admin.com
```

Debe ver: `The local CA is now installed...` y luego `Created a new certificate valid for the following
names` con **los dos** nombres. El archivo se llama `filtectcr.admin.com+1.p12`.

⚠️ Los dos nombres van en el mismo comando. Un comodín `*.filtectcr.admin.com` **no** cubre el nombre
corto `filtectcr.admin.com`.

Verificar:

```powershell
certutil -p changeit -dump "C:\filtec\certs\filtectcr.admin.com+1.p12" | Select-String "filtectcr"
Get-ChildItem Cert:\CurrentUser\Root, Cert:\LocalMachine\Root | Where-Object { $_.Subject -like "*mkcert*" } | Select-Object Subject, NotAfter
```

📌 **Anote para el Paso 3:** ruta `C:\filtec\certs\filtectcr.admin.com+1.p12`, contraseña `changeit`.
📌 **Anote la fecha `NotAfter` en un calendario.** Dura ~2 años 3 meses y no se renueva solo.

---

## 9. Archivo hosts

```powershell
$hosts = "$env:SystemRoot\System32\drivers\etc\hosts"
foreach ($e in @("127.0.0.1 filtectcr.admin.com", "127.0.0.1 www.filtectcr.admin.com")) {
    if (-not (Select-String -Path $hosts -SimpleMatch $e -Quiet)) { Add-Content -Path $hosts -Value $e; "Agregado: $e" }
    else { "Ya existia: $e" }
}
ipconfig /flushdns
ping -n 1 filtectcr.admin.com
ping -n 1 www.filtectcr.admin.com
```

Debe ver: ambos respondiendo desde **127.0.0.1**. Que diga *tiempo de espera agotado* es normal — todavía
no hay nada escuchando.

---

## 10. Runner de GitHub Actions

### 10.1 Token

Abra `https://github.com/Pamartinez/Filtec.Admin/settings/actions/runners/new?arch=x64&os=win` y copie
el valor de `--token`.

⏱️ Vence en ~1 hora y se usa una sola vez. Consígalo justo antes de 10.3.

### 10.2 Descargar

```powershell
$ver = (Invoke-RestMethod "https://api.github.com/repos/actions/runner/releases/latest").tag_name.TrimStart('v')
New-Item -ItemType Directory -Force -Path C:\actions-runner | Out-Null
Set-Location C:\actions-runner
Invoke-WebRequest -Uri "https://github.com/actions/runner/releases/download/v$ver/actions-runner-win-x64-$ver.zip" -OutFile runner.zip
Expand-Archive -Path runner.zip -DestinationPath . -Force
Remove-Item runner.zip
Add-LocalGroupMember -Group "docker-users" -Member $env:USERNAME -ErrorAction SilentlyContinue
```

### 10.3 Registrar

Reemplace `EL_TOKEN`:

```powershell
.\config.cmd --url https://github.com/Pamartinez/Filtec.Admin --token EL_TOKEN --name filtec-prod --labels filtec-prod --unattended
```

Debe ver: `Runner successfully added` y `Runner connection is good`.

📌 **Sin `--runasservice`** a propósito: un servicio arranca antes del login y no podría hablar con Docker
Desktop, que necesita una sesión abierta. Así tampoco pide contraseña de Windows.

### 10.4 Arrancarlo al iniciar sesión

Cree un acceso directo en la carpeta de Inicio, para que el runner se levante solo cuando alguien inicie
sesión:

```powershell
$startup = [Environment]::GetFolderPath('Startup')
$ws = New-Object -ComObject WScript.Shell
$lnk = $ws.CreateShortcut("$startup\actions-runner.lnk")
$lnk.TargetPath       = "C:\actions-runner\run.cmd"
$lnk.WorkingDirectory = "C:\actions-runner"
$lnk.Save()
Get-ChildItem $startup
```

Arránquelo ahora sin esperar un reinicio:

```powershell
Set-Location C:\actions-runner
.\run.cmd
```

Debe decir `Connected to GitHub` y luego `Listening for Jobs`. **Deje esa ventana abierta** — si la
cierra, el runner se detiene. Abra otra ventana de PowerShell para continuar. En GitHub debe aparecer
en **Idle**.

```powershell
Get-Process -Name "Runner.Listener" -ErrorAction SilentlyContinue | Select-Object Id, ProcessName
```

Debe devolver un proceso.

---

## 11. Verificación final

```powershell
$ok = 0; $bad = 0
function Check($n, $c) { if ($c) { "  OK    - $n"; $script:ok++ } else { "  FALLA - $n"; $script:bad++ } }
Check "Virtualizacion"          ((Get-CimInstance Win32_ComputerSystem).HypervisorPresent)
Check "WSL"                     ($null -ne (wsl --status 2>$null))
Check "Git"                     ($null -ne (Get-Command git -ErrorAction SilentlyContinue))
Check "Docker servidor"         ($null -ne (docker version --format '{{.Server.Version}}' 2>$null))
Check "Docker Compose"          ((docker compose version 2>$null) -match 'Docker Compose version')
Check "mkcert"                  ($null -ne (Get-Command mkcert -ErrorAction SilentlyContinue))
Check "CA confiable"            (@(Get-ChildItem Cert:\CurrentUser\Root, Cert:\LocalMachine\Root | Where-Object { $_.Subject -like '*mkcert*' }).Count -gt 0)
Check "Certificado"             (Test-Path "C:\filtec\certs\filtectcr.admin.com+1.p12")
Check "hosts apex"              (Select-String -Path "$env:SystemRoot\System32\drivers\etc\hosts" -SimpleMatch "127.0.0.1 filtectcr.admin.com" -Quiet)
Check "hosts www"               (Select-String -Path "$env:SystemRoot\System32\drivers\etc\hosts" -SimpleMatch "127.0.0.1 www.filtectcr.admin.com" -Quiet)
Check "Runner corriendo"        ($null -ne (Get-Process -Name "Runner.Listener" -ErrorAction SilentlyContinue))
Check "Runner en Inicio"        (Test-Path (Join-Path ([Environment]::GetFolderPath('Startup')) "actions-runner.lnk"))
Check "Usuario en docker-users" ((Get-LocalGroupMember -Group docker-users -ErrorAction SilentlyContinue).Name -match [regex]::Escape($env:USERNAME))
""; "Correctos: $ok    Fallas: $bad"
```

Todas deben decir `OK`.

**Prueba final:** reinicie, **inicie sesión**, espere 2–3 min sin abrir nada a mano, y confirme que
(a) Docker Desktop levantó solo y `docker ps` responde, (b) apareció la ventana del runner diciendo
`Listening for Jobs`, y (c) el runner está en **Idle** en GitHub.

---

## 12. Problemas comunes

| Síntoma | Causa / arreglo |
|---|---|
| `winget` no se reconoce | Falta *App Installer*: instálelo desde Microsoft Store |
| Falla con `0x80370102` | Virtualización apagada en la BIOS — vea la sección 1 |
| `docker version` muestra solo `Client` | Docker Desktop no está corriendo. Ábralo y espere el verde |
| `hello-world` falla | Settings → Resources → **WSL Integration** activado → Apply & restart |
| `mkcert -install` sin permisos | La ventana no es de administrador |
| `ping` no da 127.0.0.1 | Revise la línea del hosts (sin `#`, sin espacios raros) y `ipconfig /flushdns` |
| Runner: `Invalid registration token` | Venció (~1 h). Copie uno nuevo y repita 10.3 |
| Runner corre pero no encuentra Docker | Abra Docker Desktop y espere el verde. El runner debe correr en la **misma sesión** que Docker; no lo instale como servicio |
| El runner no volvió tras el reinicio | Falta el acceso directo de 10.4 en la carpeta de Inicio, o la ventana del runner se cerró |
| El sitio no vuelve tras un reinicio | Alguien tiene que iniciar sesión para que Docker y el runner arranquen |
| Otra PC dice "No es seguro" | Instale `rootCA.pem` (de `mkcert -CAROOT`) en esa PC. Firefox necesita instalación aparte |

**Deshacer todo:**

```powershell
Set-Location C:\actions-runner; .\config.cmd remove --token UN_TOKEN_NUEVO
Remove-Item (Join-Path ([Environment]::GetFolderPath('Startup')) "actions-runner.lnk") -ErrorAction SilentlyContinue
mkcert -uninstall
winget uninstall --id Docker.DockerDesktop
winget uninstall --id FiloSottile.mkcert
```

Y borre las dos líneas del archivo hosts.

---

## 13. Documentos relacionados

- `doc/40-sql-server-docker.md` — SQL Server en Docker y provisión de las bases
- `doc/41-https-local-certificate.md` — detalles del certificado local y mkcert

