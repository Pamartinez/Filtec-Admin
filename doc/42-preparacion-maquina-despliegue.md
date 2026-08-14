# 42 — Preparar la máquina de despliegue y desplegar por primera vez

Pasos para dejar una computadora Windows limpia lista para hospedar Filtec.Admin.

**De cero hasta el sitio andando.** Las secciones 1 a 10 instalan los prerrequisitos, la 11 crea lo que
Compose no puede crear, y la 13 lanza el primer despliegue. Al terminar el sitio responde.

Las secciones 11 y 13 son **una sola vez por máquina**. Después de eso, cada push a `main` despliega solo.

**Necesita:** permisos de administrador, una cuenta local (con o sin contraseña, ver 10.6), internet, y acceso a la
cuenta de GitHub `Pamartinez`. Son **2 reinicios** obligatorios (🔄). Tiempo: 60–90 min, casi todo
descargas.

Todos los comandos van en **PowerShell como administrador** (Windows → `powershell` → clic derecho →
*Ejecutar como administrador*). Si sale texto **rojo**, deténgase y vea la sección 14.

---

## 1. Requisitos mínimos del servidor

| | Mínimo | Por qué ese número |
|---|---|---|
| **Sistema** | Windows 10 (10.0.19045+) u 11, **64-bit** | Docker Desktop con motor WSL2 |
| **RAM** | **8 GB** | SQL Server exige 2 GB y se niega a arrancar con menos; WSL2 se lleva 4 GB. Ver abajo |
| **CPU** | 2 núcleos, con **virtualización activada en la BIOS** | Sin VT-x / AMD-V, WSL2 no arranca. La máquina **no compila**: la imagen llega ya construida |
| **Disco** | **30 GB libres** antes de empezar | Imagen de SQL Server 2.3 GB, imagen de la app ~0.3 GB (más las de los últimos 7 días, que la poda conserva), volumen de datos, y Docker Desktop ~2 GB de instalación |
| **Red** | Salida HTTPS a `github.com`, `ghcr.io`, `mcr.microsoft.com` | El runner baja el compose y los scripts SQL; Docker baja las imágenes |
| **Uso** | **Dedicada a esto** | Con 8 GB, 4 son del motor de Docker. No queda margen para navegadores ni herramientas abiertas todo el día |
| **Encendido** | Permanente, sin suspensión, con sesión de Windows abierta | Docker Desktop necesita una sesión; ver la sección 10.6 |

Verifíquelo:

```powershell
(Get-CimInstance Win32_OperatingSystem) | Select-Object Caption, Version, OSArchitecture
(Get-CimInstance Win32_ComputerSystem) | Select-Object HypervisorPresent, NumberOfLogicalProcessors,
    @{n='RAM_GB';e={[math]::Round($_.TotalPhysicalMemory/1GB,1)}}
Get-PSDrive C | Select-Object @{n='Libre_GB';e={[math]::Round($_.Free/1GB,1)}}
winget --version
```

⚠️ Si `HypervisorPresent` es `False`: reinicie a la BIOS (F2/F10/Del) y active **Intel VT-x** /
**AMD-V**. Si está activado y sigue en `False`, revise que no lo esté bloqueando otro hipervisor.

### Los 8 GB no son una recomendación, son un mínimo

**SQL Server se niega a arrancar con menos de 2000 MB** y lo dice así, en bucle porque `restart: always`
lo reintenta:

```
sqlservr: This program requires a machine with at least 2000 megabytes of memory.
```

El problema es que **WSL2 toma la mitad de la RAM de la máquina por defecto**, así que una máquina de 4 GB
le da ~1.7 GB al motor de Docker y SQL Server nunca levanta. `Deploy DB` falla en *"Aplicar login, datos
minimos..."* con `container filtec-sqlserver is unhealthy`, que no menciona la memoria — hay que leer
`docker logs filtec-sqlserver` para verlo. Comprobado el 2026-08-12.

Con 8 GB, fije el límite de WSL2 explícitamente en lugar de confiar en la mitad automática:

```powershell
@"
[wsl2]
memory=4GB
processors=2
"@ | Set-Content "$env:USERPROFILE\.wslconfig" -Encoding ascii
wsl --shutdown
```

Reinicie Docker Desktop y confirme que el motor tiene la memoria:

```powershell
docker info --format '{{.MemTotal}}'
```

Debe superar `3800000000` (un `memory=4GB` reporta ~96% de lo asignado, no los 4e9 exactos). Los 4 GB alcanzan para SQL Server (2 GB) y la app.

📌 Esta máquina no debe hacer nada más. Con 8 GB, 4 para el motor de Docker y el resto para Windows, no
sobra para navegadores ni herramientas de desarrollo abiertos todo el día.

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

📌 **Genere el certificado en esta máquina, no lo copie de otra.** El `.p12` se puede copiar, pero la CA
raíz que lo firma vive en el almacén de quien corrió `mkcert -install`. Sin esa CA instalada aquí, el
navegador muestra `ERR_CERT_AUTHORITY_INVALID` y el `.p12` se ve perfectamente válido. Si de todas formas
lo copia, traiga también `rootCA.pem` (de `mkcert -CAROOT`) e instálelo en *Entidades de certificación
raíz de confianza*.

⚠️ **No reutilice un certificado comodín** `*.filtectcr.admin.com`. Un comodín **no** cubre el nombre
corto `filtectcr.admin.com`, solo sus subdominios. El de `doc/41` sirve para desarrollo local, donde el
nombre es `localhost.filtectcr.admin.com` y sí es un subdominio.

📌 **Anote para la sección 11:** ruta `C:\filtec\certs\filtectcr.admin.com+1.p12`, contraseña `changeit`.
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

### 10.4 Permitir scripts de PowerShell

Sin esto **ningún paso del workflow corre**. Cada paso con `shell: powershell` se escribe como un `.ps1`
temporal en `_work\_temp\` y se invoca, así que con la política en `Restricted` —el valor por omisión de
Windows— falla antes de leer su propio contenido:

```
File C:\actions-runner\_work\_temp\....ps1 cannot be loaded because running scripts
is disabled on this system.   (FullyQualifiedErrorId : UnauthorizedAccess)
```

El error apunta a un archivo temporal con nombre aleatorio y no menciona la política, así que se lee
como un problema del workflow. No lo es. Con el **mismo usuario que corre el runner**, sin administrador:

```powershell
Set-ExecutionPolicy -Scope CurrentUser -ExecutionPolicy RemoteSigned
Get-ExecutionPolicy -List
```

`RemoteSigned` alcanza: el `.ps1` del runner es local y sin marca de zona. No hace falta reiniciar el
runner — cada paso arranca un `powershell.exe` nuevo que lee la política al iniciar. Si `CurrentUser`
queda en `Restricted` porque una política de grupo lo fuerza, hágalo en `LocalMachine` como
administrador.

### 10.5 Arrancarlo al iniciar sesión

Cree un acceso directo en la carpeta de Inicio, para que el runner se levante solo cuando alguien inicie
sesión:

```powershell
$startup = [Environment]::GetFolderPath('Startup')
$ws = New-Object -ComObject WScript.Shell
$lnk = $ws.CreateShortcut("$startup\actions-runner.lnk")
$lnk.TargetPath       = "C:\actions-runner\run.cmd"
$lnk.WorkingDirectory = "C:\actions-runner"
$lnk.WindowStyle      = 7   # minimizada: sigue corriendo, no estorba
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

### 10.6 Que quede corriendo solo, sin que nadie toque nada

`run.cmd` **es** el runner, no un lanzador — cerrar la ventana lo detiene. Y no se instala como servicio a
propósito (10.3), porque un servicio arranca antes del login y Docker Desktop todavía no existe. Así que
la cadena es siempre **sesión abierta → Docker Desktop → runner**, y "siempre corriendo" significa
"sesión siempre abierta".

Cuatro ajustes, en este orden:

1. **Docker Desktop** → Settings → General → ✅ *Start Docker Desktop when you sign in*. Desmarque
   *Open Docker Dashboard at startup* para que no tape la pantalla.

2. **El acceso directo de 10.5**, con `WindowStyle = 7` para que arranque minimizada.

3. **Que la sesión se abra al arrancar.** Dos opciones, y las dos son válidas. Vea 10.7 — es una
   decisión, no un paso.

4. **Que la máquina no se suspenda.** El olvido más común, y tira el sitio entero:

   ```powershell
   powercfg /change standby-timeout-ac 0
   powercfg /change hibernate-timeout-ac 0
   ```

   La pantalla puede apagarse; suspenderse no. Una máquina dormida es un sitio caído.

Con eso: enciende → entra sola → Docker levanta → runner minimizado → los contenedores vuelven por
`restart: always`.

Para operación desatendida sin depender de una sesión, el camino es **Docker Engine dentro de WSL2 sin
Docker Desktop**: ahí el runner sí puede instalarse como servicio. Es rehacer la base de la máquina, así
que no se hizo aquí.

### 10.7 La decisión: ¿la cuenta de Windows lleva contraseña?

Las dos opciones funcionan y el sitio queda igual de disponible. Lo que cambia es **cómo se administra el
servidor de aquí en adelante**, así que conviene decidirlo ahora y no cuando haga falta entrar de urgencia.

| | **A — sin contraseña** | **B — con contraseña** |
|---|---|---|
| Sesión al arrancar | Sola, nada que configurar | **Requiere Autologon** |
| Escritorio Remoto | **No funciona** | Sí |
| PowerShell remoto | No | Sí |
| Consola de Hyper-V | Sí, sesión básica | Sí, básica y mejorada |
| Portapapeles y copiar archivos | No | Sí |
| Bloquear la sesión | Inútil, no protege nada | Sí, y conviene |
| Contraseña en el registro | No | **Sí**, recuperable por un administrador |
| Mantenimiento | Sentado frente a la máquina, o por consola de Hyper-V | Desde cualquier parte |

#### Opción A — la cuenta no tiene contraseña

No hay nada que hacer. Windows no tiene credencial que pedir y arranca directo al escritorio. **Autologon
no sirve aquí** — falla con `AutoLogon does not support NULL passwords`.

El costo real: Windows limita las cuentas sin contraseña al **inicio de sesión de consola**, así que no
hay Escritorio Remoto ni PowerShell remoto. Para ver un log o correr algo hay que estar frente a la
máquina — o llegar por la consola de Hyper-V si es una máquina virtual
(`doc/43-conectarse-al-servidor-hyper-v.md`).

⚠️ **No desactive** la política de contraseñas en blanco para habilitar RDP. Sería abrir escritorio remoto
a una cuenta sin contraseña, peor que el problema que resuelve. Y no bloquee la sesión: desbloquear no
pide nada.

#### Opción B — la cuenta tiene contraseña

Necesita **Autologon** de Sysinternals, o la sesión no se abre y el sitio no levanta tras un reinicio:

```powershell
winget install --source winget --id Microsoft.Sysinternals.Autologon
```

Ejecútelo, ponga usuario y contraseña, y **Enable**. Después **bloquee la sesión** con una tarea
programada al iniciar sesión: `rundll32.exe user32.dll,LockWorkStation`. Docker y el runner siguen
corriendo con la sesión bloqueada, así que se gana desatendido *y* pantalla bloqueada.

El costo real: la contraseña queda en el registro, ofuscada pero recuperable por un administrador de la
máquina. Use una **cuenta local dedicada** a esto, no una con acceso a otros sistemas.

#### Si cambia de opinión

Es reversible en los dos sentidos, con una sola trampa: **al ponerle contraseña a una cuenta que no la
tenía, configure Autologon en el mismo momento.** Si no, el próximo reinicio deja el sitio caído esperando
que alguien inicie sesión — y sin RDP todavía habilitado, esa espera puede ser larga.

Al quitarla, desactive Autologon: queda apuntando a una contraseña que ya no existe.

---

## 11. Crear la infraestructura (`C:\filtec` y `.env`)

**Una sola vez por máquina, no por despliegue.** Es el único paso que pide contraseñas, y por eso no está
en el workflow: no pueden vivir en el repo. Una vez hecho, cada push despliega solo.

Clone el repositorio. **No dentro de `C:\filtec`**, que es la carpeta de datos. Y esta es la razón por la
que el `.env` vive en `C:\filtec\` y no junto al `docker-compose.yml`: **el runner reemplaza su carpeta de
trabajo en cada job** (`C:\actions-runner\_work\Filtec.Admin\Filtec.Admin`), así que cualquier cosa que
quede ahí se pierde en el siguiente despliegue. Por eso el workflow lo pasa con `--env-file`.

```powershell
Set-Location C:\
git clone https://github.com/Pamartinez/Filtec.Admin.git filtec-repo
Set-Location C:\filtec-repo
```

Corra el script en una ventana **de administrador** (crea carpetas en la raíz de `C:\`), con **la misma
cuenta** que hizo la sección 10.4 — si eleva a otro usuario, su política de ejecución no aplica y esto
falla con `UnauthorizedAccess`. Si eso pasa, el `-ExecutionPolicy Bypass` lo salta sin cambiar nada
permanente:

```powershell
.\scripts\init-infra.ps1
# o, si la politica lo bloquea:
powershell -ExecutionPolicy Bypass -File .\scripts\init-infra.ps1
```

Pide tres contraseñas, en este orden. **No se ven al escribir**:

| | Qué es | Valor |
|---|---|---|
| 1 | `sa` de SQL Server | La elige usted. 8+ caracteres con mayúscula, minúscula, número y símbolo, o SQL Server no arranca |
| 2 | El login `Filtec` que usa la aplicación | La elige usted, mismas reglas, y **no puede contener la palabra `Filtec`** |
| 3 | La del certificado | **No la elige usted.** Es la de la sección 8: `changeit`. Enter usa ese valor |

⚠ **La segunda no puede contener `Filtec`.** La política de SQL Server rechaza cualquier contraseña que
contenga el nombre de la cuenta, y el error solo habla de complejidad, así que `Filtec@2026` parece válida
y no lo es:

```
Msg 33064: Password validation failed. The password does not meet SQL Server password policy
requirements because it is not complex enough.
```

⚠ **La tercera es la que se equivoca.** Si no coincide con la del `.p12`, Kestrel no puede abrir el
certificado y el despliegue falla recién en *"Verificar que la aplicacion arranco"*, con un error que
nunca menciona la contraseña. Confirme antes:

```powershell
certutil -p changeit -dump "C:\filtec\certs\filtectcr.admin.com+1.p12" | Select-String "filtectcr"
```

El script escribe `C:\filtec\.env` con 5 variables y **no lo vuelve a tocar** si ya existe. Para corregir
un valor, no use Notepad: el archivo tiene que quedar UTF-8 **sin BOM**, y `Set-Content -Encoding utf8`
en 5.1 escribe BOM, lo que rompe la primera variable.

```powershell
$f = 'C:\filtec\.env'
$t = [IO.File]::ReadAllText($f) -replace '(?m)^CERT_PASSWORD=.*$', 'CERT_PASSWORD=changeit'
[IO.File]::WriteAllText($f, $t, (New-Object System.Text.UTF8Encoding($false)))
```

⚠ **Un `$` en una contraseña va duplicado dentro del `.env`.** Compose interpola el contenido del
`--env-file`, así que `Ab$word1!X` llega al contenedor como `Ab!X` — se come `$word1` como si fuera una
variable vacía. Escrito `Ab$$word1!X`, el contenedor recibe `Ab$word1!X`. Verificado en ambos sentidos.

El script ya lo duplica solo, así que en el prompt se escribe la contraseña normal. Pero **al editar el
`.env` a mano hay que duplicarlo**, y ojo también con el `-replace` de arriba: en el texto de reemplazo,
`$` es una sustitución de expresión regular. Para un valor con `$`, use `[Regex]::Escape` o asigne la
línea completa en lugar de `-replace`.

📌 Anote las dos primeras contraseñas: la de `sa` es la que usará para conectarse con SSMS, y la del
login `Filtec` es la que usa la aplicación.

---

## 12. Verificación final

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
Check "Scripts permitidos"      ((Get-ExecutionPolicy) -notin @('Restricted','AllSigned','Undefined'))
# Por posicion, no por texto: los rotulos de powercfg estan traducidos. Las dos ultimas lineas
# hexadecimales son el indice de CA y el de CC, en ese orden.
$sleep = @(powercfg /query SCHEME_CURRENT SUB_SLEEP STANDBYIDLE | Where-Object { $_ -match '0x[0-9a-fA-F]{8}\s*$' })
Check "No se suspende"          ($sleep.Count -ge 2 -and $sleep[-2] -match '0x00000000\s*$')
Check "Usuario en docker-users" ((Get-LocalGroupMember -Group docker-users -ErrorAction SilentlyContinue).Name -match [regex]::Escape($env:USERNAME))
Check ".env con 5 variables"    ((Test-Path C:\filtec\.env) -and @(Get-Content C:\filtec\.env | Where-Object { $_ -match '^\w+=.+' }).Count -eq 5)
Check ".env sin BOM"            ((Test-Path C:\filtec\.env) -and ([IO.File]::ReadAllBytes('C:\filtec\.env')[0] -ne 0xEF))
""; "Correctos: $ok    Fallas: $bad"
```

Todas deben decir `OK`.

**Prueba final:** reinicie, **inicie sesión**, espere 2–3 min sin abrir nada a mano, y confirme que
(a) Docker Desktop levantó solo y `docker ps` responde, (b) apareció la ventana del runner diciendo
`Listening for Jobs`, y (c) el runner está en **Idle** en GitHub.

---

## 13. Primer despliegue

Aquí el sitio todavía no existe: la máquina está lista, pero nunca corrió la aplicación. Este es el
primer despliegue de verdad, y **no se hace a mano** — lo hace el workflow.

### Antes de lanzarlo

| | Cómo se ve bien |
|---|---|
| El runner | En GitHub, **Idle**. Si dice `Offline`, `C:\actions-runner\run.cmd` |
| Sus etiquetas | `self-hosted`, `Windows`, `X64`, **`filtec-prod`**. Si le falta la última el job queda **en cola para siempre, sin error** |
| Docker | `docker info --format '{{.MemTotal}}'` por encima de `3800000000` |
| El `.env` | Existe, 5 variables, y su `FILTEC_DB_PASSWORD` no contiene `Filtec` |

📌 **El repositorio y el paquete son privados, y no hay nada que configurar a mano para eso.** La máquina
no construye la imagen: la baja de `ghcr.io/pamartinez/filtec-admin` autenticándose con el `GITHUB_TOKEN`
del propio job. Ese token dura lo que dura el job y la acción hace `logout` al terminar, así que **en el
servidor no queda ninguna credencial de registro guardada** — no hace falta ningún PAT en la máquina.

⚠️ Lo que sí hace falta, y es invisible: la imagen lleva la etiqueta
`org.opencontainers.image.source`, que es **lo que vincula el paquete a este repositorio**. Esa
vinculación es la única razón por la que el token del job tiene permiso de lectura sobre un paquete
privado. Si alguien quita esa etiqueta del workflow, el paquete queda huérfano y el `pull` empieza a
fallar con `denied` aunque el push haya funcionado perfectamente.

### Lanzarlo

Un push a `main` lo dispara solo. Para lanzarlo sin cambios: **Actions → Deploy → Run workflow**. Si una
corrida anterior falló, **Re-run failed jobs** reintenta solo el job `deploy`, sin recompilar.

📌 El botón *Run workflow* solo aparece si `deploy.yml` existe en la **rama por defecto** del repositorio.
Si no lo ve, es eso y no un problema del archivo.

⚠️ **Cada máquina necesita su propio runner**, registrado con su propio token. Y si dos máquinas están
en línea con la etiqueta `filtec-prod`, GitHub manda el job **a cualquiera de las dos** — la primera
disponible. Al reemplazar una máquina, borre su runner en Settings → Actions → Runners antes de encender
la nueva, o use una etiqueta distinta.

📌 **Solo `main` despliega.** El disparador escucha `main`, y el job `deploy` tiene además un guard que
lo salta para cualquier otra rama — así `workflow_dispatch`, que permite elegir rama en la interfaz, no
puede desplegar desde una rama de trabajo. Si lanza el workflow desde otra rama, `build-and-test` corre y
`deploy` aparece **omitido**, no fallido.

### Qué hace, en orden

| Paso | Qué verifica |
|---|---|
| `build-and-test` | Compila con `-warnaserror`, corre las pruebas, **construye y publica la imagen** en GHCR (etiquetada con la versión de esquema que espera) y poda las versiones viejas del paquete, todo **en un runner de GitHub**, no en esta máquina. Si algo falla, no se despliega nada |
| Verificar el `.env` | Que exista `C:\filtec\.env`. Falla aquí = falta la sección 11 |
| Traer la imagen | `pull` del tag de este commit. Está separado del `up` para que un fallo aquí deje el sitio actual en pie en lugar de tumbarlo |
| Verificar que la base esté al día | Compara la etiqueta `com.filtec.schema-version` de la imagen contra `MAX(Version)` de `dbo.SchemaVersion`. Si la base va atrás, aborta **antes** de reemplazar el sitio. Falla aquí = lance `Deploy DB` y reintente |
| Levantar el stack | `up -d`. Rápido: la imagen ya está en disco |
| Verificar que la aplicación arrancó | Busca `Application started` en el log. Existe porque `up -d` devuelve 0 en cuanto el contenedor arranca, y `restart: always` esconde un ciclo de reinicios — sin esto, una contraseña de certificado mala da despliegue **verde** y sitio caído |
| Estado y poda | `compose ps`, y borra las imágenes de más de 7 días |

La primera corrida baja además la imagen de SQL Server (~700 MB). De ahí en adelante cada despliegue solo
baja la capa de la aplicación.

📌 **Esta máquina no compila y no guarda el código fuente.** El job de despliegue hace un checkout
*parcial*: solo `docker-compose.yml`. Si viene de una versión anterior del workflow, que sí bajaba todo,
borre una vez `C:\actions-runner\_work` con el runner detenido para dejar limpio lo que quedó.

### La base de datos va en su propio workflow

**`Deploy` no toca la base de datos.** Eso vive en **`Deploy DB`** (`.github/workflows/deploy-db.yml`), que
**solo se lanza a mano** — Actions → *Deploy DB* → **Run workflow**, escribiendo `Filtec` en el campo de
confirmación. Un cambio de base no se deshace volviendo a desplegar la versión anterior, así que tiene que
ser una decisión de alguien y no la consecuencia de un commit.

Qué hace `Deploy DB`, en orden: confirma, verifica el `.env`, **respalda `Filtec`** a
`Filtec_predeploy_<fecha>.bak` (el job diario puede haber corrido hace 23 horas, y este es el único punto
de retorno), y luego los seis pasos de provisión: línea base → tabla de versiones → **migraciones** →
contraseña del login → datos mínimos → job de respaldo.

| Cuándo | Qué correr |
|---|---|
| Máquina nueva, base que no existe | **`Deploy DB` primero**, después `Deploy` |
| Cambio de código solamente | `Deploy` (lo dispara el push) |
| Cambio de código con una migración nueva | **`Deploy DB` primero**, después `Deploy` |
| Commit que solo toca `SQL/` | No dispara nada. Lance `Deploy DB` a mano |

**Los dos caminos no se cruzan.** `Deploy` no aplica migraciones ni baja un solo archivo SQL a la máquina;
`Deploy DB` no toca la aplicación. Lo único que `Deploy` hace respecto a la base es **leer** una
precondición, igual que lee que exista el `.env`.

Esa precondición es el freno contra el orden invertido: cada imagen lleva, en la etiqueta
`com.filtec.schema-version`, la versión de esquema que ese commit necesita. `Deploy` la compara contra
`MAX(Version)` de `dbo.SchemaVersion` y **aborta si la base va atrás**, con el sitio anterior todavía en
pie. Sin ese freno el fallo sería silencioso: despliegue **verde** y la aplicación muriendo con
`Invalid column name` en la primera pantalla que toque el cambio.

Para escribir una migración, vea `SQL/migrations/README.md`. Las reglas cortas: un archivo nuevo por
cambio, numerado, **idempotente**, y `SqlQuery.sql` no se toca.

### Cuando termine

En un navegador **de esa máquina**, con la misma cuenta que corrió `mkcert -install`:

- `https://www.filtectcr.admin.com` con candado verde. **Ese es el nombre canónico** — es donde termina
  cualquier visita, y se configura con `CanonicalHost` en `appsettings.Production.json`.
- `https://filtectcr.admin.com` responde **301** hacia el `www`, preservando ruta y query.
- `http://filtectcr.admin.com` termina en `https://www.filtectcr.admin.com` **sin puerto** en la URL. Si
  aparece `:8443`, `ASPNETCORE_HTTPS_PORT` no está tomando.
- El login funciona, y la sesión **sobrevive** un `docker compose restart web`. Si desloguea, las llaves
  de Data Protection no están persistiendo en su volumen.

### Volver a una versión anterior

Cada imagen queda etiquetada con el SHA de su commit, así que revertir es levantar el tag viejo — no hay
que recompilar nada ni tocar el repositorio. En la máquina, en la carpeta donde está el compose
(`C:\actions-runner\_work\Filtec.Admin\Filtec.Admin`):

```powershell
$env:IMAGE_TAG = "el_sha_completo_del_commit_que_funcionaba"
docker compose --env-file C:\filtec\.env pull web
docker compose --env-file C:\filtec\.env up -d
```

Tres advertencias:

- Es **temporal**. El próximo despliegue vuelve a poner el tag de `main`. El arreglo de verdad es revertir
  el commit en el repositorio.
- **No revierte la base de datos.** Si la versión nueva cambió el esquema, volver atrás la aplicación deja
  una app vieja contra un esquema nuevo.
- Hay **dos** podas, y las dos limitan cuánto atrás puede volver: la máquina conserva **7 días** de
  imágenes en disco, y GHCR conserva las **últimas 5 versiones** (para no agotar la cuota de Packages del
  repositorio privado). Más atrás que eso, la imagen ya no existe en ninguna parte y hay que reconstruirla
  desde el commit.

### Costo: cómo garantizar que nunca haya un cargo

Con el repositorio **privado**, Actions y Packages pasan a ser productos medidos. Nada de esto cuesta hoy,
y estas son las tres razones por las que no puede costar mañana tampoco.

**1. El límite de gasto por defecto es $0.** En una cuenta facturada mensualmente, GitHub trae un límite de
cero: al agotarse la cuota incluida, **bloquea el uso en lugar de cobrarlo**. Verifíquelo una vez en
Settings → Billing, y de paso ponga una alerta al 75% para enterarse antes de que algo se bloquee. Mientras
ese límite siga en $0, el peor escenario posible es un workflow que falla — nunca una factura.

**2. El consumo real está muy por debajo de lo incluido.**

| Recurso | Incluido en el plan gratuito | Lo que usa esto |
|---|---|---|
| Minutos de Actions (repo privado) | 2,000 / mes | ~10 min por despliegue → unos 200 despliegues |
| Runner autohospedado | Ilimitado, siempre gratis | El job `deploy` completo |
| Caché de Actions | 10 GB por repositorio, con desalojo automático | El caché de capas del `docker build` |
| Almacenamiento de Packages | Compartido con los artifacts de Actions | 5 versiones de la imagen |

El caché de compilación **no se factura**: solo se cobra si alguien sube el límite de 10 GB a mano, y eso
requiere un plan de pago. Lo que sobra se desaloja solo, empezando por lo menos usado.

**3. El workflow está escrito para no gastar de gusto.** Tres frenos, y conviene no quitarlos:

- **`paths-ignore`** — un commit que solo toca `doc/`, `.md` o `.claude/` no dispara el despliegue. Antes de
  esto, corregir una tilde en un documento gastaba 10 minutos de Actions y creaba una versión más del
  paquete. Para desplegar sin cambios de código, use **Run workflow**.
- **La poda a 5 versiones** — es lo único que evita que el almacenamiento crezca sin techo. Si la sube,
  suba también la vigilancia.
- **`provenance: false` / `sbom: false`** — sin esto, `buildx` publica manifests de atestación extra que
  aparecen como versiones «untagged» del paquete y consumen cuota sin aportar nada aquí.

⚠️ Y el freno más importante de todos: **nunca agregue un disparador `pull_request`** a este workflow. Con
un runner autohospedado eso es además un problema de seguridad, pero incluso sin eso, cada PR pasaría a
consumir minutos y a publicar una imagen.

---

## 14. Problemas comunes

| Síntoma | Causa / arreglo |
|---|---|
| `winget` no se reconoce | Falta *App Installer*: instálelo desde Microsoft Store |
| Falla con `0x80370102` | Virtualización apagada en la BIOS — vea la sección 1 |
| `container filtec-sqlserver is unhealthy` en el despliegue | Casi siempre memoria. `docker logs filtec-sqlserver` → `requires a machine with at least 2000 megabytes`. Vea la sección 1 |
| `Msg 33064 ... not complex enough` al aplicar el login | La contraseña de `FILTEC_DB_PASSWORD` **contiene** la palabra `Filtec`. La política de SQL Server rechaza una contraseña que contenga el nombre de la cuenta, y el mensaje solo habla de complejidad |
| `docker version` muestra solo `Client` | Docker Desktop no está corriendo. Ábralo y espere el verde |
| `hello-world` falla | Settings → Resources → **WSL Integration** activado → Apply & restart |
| `mkcert -install` sin permisos | La ventana no es de administrador |
| `ping` no da 127.0.0.1 | Revise la línea del hosts (sin `#`, sin espacios raros) y `ipconfig /flushdns` |
| Runner: `Invalid registration token` | Venció (~1 h). Copie uno nuevo y repita 10.3 |
| Runner corre pero no encuentra Docker | Abra Docker Desktop y espere el verde. El runner debe correr en la **misma sesión** que Docker; no lo instale como servicio |
| El runner no volvió tras el reinicio | Falta el acceso directo de 10.5 en la carpeta de Inicio, o la ventana del runner se cerró |
| Todo paso del workflow falla con `...ps1 cannot be loaded` / `UnauthorizedAccess` | Política de ejecución en `Restricted` — vea 10.4. El error nombra un archivo temporal y no la política |
| *Traer la imagen* falla con `denied` o `unauthorized` | El paquete no está **vinculado** al repositorio, así que el token del job no lo alcanza. Revise que el workflow siga poniendo la etiqueta `org.opencontainers.image.source` (vea 13), y que el job `deploy` declare `permissions: packages: read` |
| *Podar versiones viejas del paquete* falla siempre (el despliegue sigue verde) | En paquetes de una **cuenta personal**, el `GITHUB_TOKEN` a veces no alcanza para borrar versiones. Pase un PAT con scope `delete:packages` en un secreto del repositorio y úselo en el `token:` de ese paso. El despliegue no depende de esto — pero sin poda la cuota de Packages se agota y entonces **falla el push**, no el pull |
| `build-and-test` falla al publicar la imagen, hablando de cuota o de billing | Se agotó el almacenamiento de Packages del plan (compartido con los artifacts de Actions). Borre versiones viejas del paquete a mano y revise por qué la poda no está corriendo |
| *Traer la imagen* falla con `manifest unknown` | El tag no existe en GHCR. O `build-and-test` no llegó a publicar, o está reintentando un `deploy` de un commit anterior a este cambio de workflow. Vuelva a lanzar el workflow completo, no solo el job fallido |
| El despliegue queda verde pero el sitio muestra la versión **anterior** | Alguien dejó `IMAGE_TAG` fijo en `C:\filtec\.env`. Esa variable la pone el workflow; **no debe estar en el `.env`** |
| `invalid reference format` al hacer `pull` | El nombre de la imagen lleva mayúsculas. `ghcr.io` solo acepta minúsculas: `pamartinez`, no `Pamartinez` |
| El disco se llena con el tiempo | `docker image prune -a -f --filter until=168h`. El `prune -f` sin `-a` **no sirve** aquí: las imágenes viejas están etiquetadas por SHA y por lo tanto no son huérfanas |
| `Deploy` falla en *Verificar que la base esté al día* | Es lo que tiene que pasar: este commit trae una migración que la base no tiene. Lance **`Deploy DB`** y reintente el despliegue. El sitio anterior siguió corriendo todo el tiempo |
| `Deploy DB` falla en *Migraciones* | La migración tiene un error de SQL. El número **no** quedó registrado, así que corregirla y volver a lanzar la reintenta desde el principio — por eso tienen que ser idempotentes (`SQL/migrations/README.md`) |
| Una migración parece aplicarse y no cambia nada | Revise que no lleve un `USE` dentro de una consulta capturada: imprime `Changed database context to...` y contamina la comparación. Se usa `-d`, no `USE` |
| El sitio carga **en blanco**, con candado verde y sin errores en `docker logs` | F12 → Console. Si dice `404` en `/_framework/blazor.web.js`, el publish no incluyó los static web assets del framework y Blazor no arranca. Pasó el 2026-08-12 por un `--no-restore` en el `Dockerfile`; está arreglado y comentado ahí. **No** vuelva a agregarlo |
| Un `.ps1` del repo da `ParserError` en líneas que se ven bien | Un carácter no ASCII. PowerShell 5.1 lee sin BOM como ANSI, y un `—` en UTF-8 se decodifica como `â€”`, cuya `”` cierra la cadena. Los `.ps1` van **solo en ASCII**: `[IO.File]::ReadAllBytes($f) \| Where-Object { $_ -gt 127 }` no debe devolver nada |
| El sitio no vuelve tras un reinicio | La sesión no se abrió sola — vea 10.6. Con la cuenta sin contraseña debería llegar al escritorio sin tocar nada |
| El runner se cae de madrugada sin motivo | La máquina se suspendió. `powercfg`, vea 10.6 |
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

## 15. Documentos relacionados

- `doc/40-sql-server-docker.md` — SQL Server en Docker y provisión de las bases
- `doc/41-https-local-certificate.md` — detalles del certificado local y mkcert
- `doc/43-conectarse-al-servidor-hyper-v.md` — administrar el servidor si corre como máquina virtual, y
  las dos opciones de cuenta de Windows con su detalle completo

