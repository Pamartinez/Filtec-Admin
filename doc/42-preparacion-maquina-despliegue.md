# 42 — Preparar la máquina de despliegue y desplegar por primera vez

Pasos para dejar una computadora Windows limpia lista para hospedar Filtec.Admin.

**De cero hasta el sitio andando.** Las secciones 1 a 10 instalan los prerrequisitos, la 11 crea lo que
Compose no puede crear, y la 13 lanza el primer despliegue. Al terminar el sitio responde.

Las secciones 11 y 13 son **una sola vez por máquina**. Después de eso, cada push a `main` despliega solo.

**Necesita:** permisos de administrador, la contraseña de Windows del usuario, internet, y acceso a la
cuenta de GitHub `Pamartinez`. Son **2 reinicios** obligatorios (🔄). Tiempo: 60–90 min, casi todo
descargas.

Todos los comandos van en **PowerShell como administrador** (Windows → `powershell` → clic derecho →
*Ejecutar como administrador*). Si sale texto **rojo**, deténgase y vea la sección 14.

---

## 1. Verificar la máquina

```powershell
(Get-CimInstance Win32_OperatingSystem) | Select-Object Caption, Version, OSArchitecture
(Get-CimInstance Win32_ComputerSystem).HypervisorPresent
[math]::Round((Get-CimInstance Win32_ComputerSystem).TotalPhysicalMemory / 1GB, 2)
winget --version
```

Debe ver: Windows 10 (10.0.19045+) u 11, **64-bit**, `True`, **8 GB o más** de RAM, y una versión de
winget.

⚠️ Si `HypervisorPresent` es `False`: reinicie a la BIOS (F2/F10/Del) y active **Intel VT-x** / **AMD-V**.

### 8 GB no es una recomendación, es un mínimo

**SQL Server se niega a arrancar con menos de 2000 MB** y lo dice así, en bucle porque `restart: always`
lo reintenta:

```
sqlservr: This program requires a machine with at least 2000 megabytes of memory.
```

El problema es que **WSL2 toma la mitad de la RAM de la máquina por defecto**, así que una máquina de 4 GB
le da ~1.7 GB al motor de Docker y SQL Server nunca levanta. El despliegue falla en *"Aplicar login,
datos minimos..."* con `container filtec-sqlserver is unhealthy`, que no menciona la memoria — hay que
leer `docker logs filtec-sqlserver` para verlo. Pasó en la VM de prueba el 2026-08-12.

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

Debe superar `3800000000` (un `memory=4GB` reporta ~96% de lo asignado, no los 4e9 exactos). Los 4 GB alcanzan para SQL Server (2 GB), la app y el `docker build`.

📌 **En una máquina virtual** la RAM se sube desde el anfitrión con la VM apagada (Hyper-V Manager →
Settings → Memory), y tiene que ser **memoria estática**: la virtualización anidada que Docker necesita
no funciona con *Dynamic Memory*.

Si al encenderla el anfitrión responde:

```
Unable to allocate 8192 MB of RAM: Insufficient system resources exist to complete
the requested service. (0x800705AA)
```

no es que falte RAM instalada, es que **la memoria estática se reserva completa al arrancar** y en ese
momento no hay tanto libre. Mirar el total no sirve; hay que mirar lo disponible:

```powershell
[math]::Round((Get-CimInstance Win32_OperatingSystem).FreePhysicalMemory/1MB, 1)
Get-Process | Sort-Object WorkingSet64 -Descending | Select-Object -First 8 ProcessName, @{n='GB';e={[math]::Round($_.WorkingSet64/1GB,2)}}
```

Cerrar el navegador suele liberar varios GB de una (en la prueba del 2026-08-12 pasó de 6.7 a 12.5 GB
disponibles y los 8192 MB entraron sin problema). Si no alcanza, `wsl --shutdown` en el anfitrión, o
reiniciarlo y arrancar la VM **antes** de abrir todo lo demás.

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

Con la cuenta local **sin contraseña** de esta máquina eso sale gratis: Windows no tiene credencial que
pedir y arranca directo al escritorio. **Verificado 2026-08-12** — se reinició la VM sin tocar el teclado
y el runner volvió a `Idle` por su cuenta.

Por eso **no hace falta Autologon de Sysinternals**, que además falla acá con
`AutoLogon does not support NULL passwords`. Solo tiene sentido si algún día se le pone contraseña a la
cuenta.

Faltan tres ajustes, ninguno depende de la contraseña:

1. **Docker Desktop** → Settings → General → ✅ *Start Docker Desktop when you sign in*. Desmarque
   *Open Docker Dashboard at startup* para que no tape la pantalla.
2. **El acceso directo de 10.5**, con `WindowStyle = 7` para que arranque minimizada.
3. **Que la máquina no se suspenda.** El olvido más común, y tira el sitio entero:

   ```powershell
   powercfg /change standby-timeout-ac 0
   powercfg /change hibernate-timeout-ac 0
   ```

   La pantalla puede apagarse; suspenderse no. Una máquina dormida es un sitio caído.

Con eso: enciende → entra sola → Docker levanta → runner minimizado → los contenedores vuelven por
`restart: always`.

⚠ **No bloquee la sesión** en esta máquina. Sin contraseña, desbloquear es trivial y no protege nada;
en cambio cualquiera con acceso a la consola de la VM entra. Aceptable para una VM local — pero no la
exponga por escritorio remoto.

Para operación desatendida de verdad, sin depender de una sesión, el camino es **Docker Engine dentro de
WSL2 sin Docker Desktop**: ahí el runner sí puede ser servicio. Es rehacer la base de la máquina, así que
no se hizo aquí.

---

## 11. Crear la infraestructura (`C:\filtec` y `.env`)

**Una sola vez por máquina, no por despliegue.** Es el único paso que pide contraseñas, y por eso no está
en el workflow: no pueden vivir en el repo. Una vez hecho, cada push despliega solo.

Clone el repositorio. **No dentro de `C:\filtec`**, que es la carpeta de datos — el runner y los
contenedores usan esa ruta y mezclarlas termina en un `.env` borrado:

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

### Lanzarlo

Un push a `main` lo dispara solo. Para lanzarlo sin cambios: **Actions → Deploy → Run workflow**. Si una
corrida anterior falló, **Re-run failed jobs** reintenta solo el job `deploy`, sin recompilar.

📌 El botón *Run workflow* solo aparece si `deploy.yml` existe en la **rama por defecto** del repositorio.
Si no lo ve, es eso y no un problema del archivo.

### Qué hace, en orden

| Paso | Qué verifica |
|---|---|
| `build-and-test` | Compila con `-warnaserror` y corre las pruebas **en un runner de GitHub**, no en esta máquina. Si falla, no se despliega nada |
| Verificar el `.env` | Que exista `C:\filtec\.env`. Falla aquí = falta la sección 11 |
| Aplicar login, datos mínimos y job de respaldo | Levanta `sqlserver`, espera su healthcheck y provisiona. **No aplica cambios de esquema** — eso exige destruir y recrear la base a mano |
| Levantar el stack | `up -d --build`. **El paso largo:** compila la app dentro de Docker y baja el SDK de .NET (~1.5 GB). La primera vez, varios minutos |
| Verificar que la aplicación arrancó | Busca `Application started` en el log. Existe porque `up -d` devuelve 0 en cuanto el contenedor arranca, y `restart: always` esconde un ciclo de reinicios — sin esto, una contraseña de certificado mala da despliegue **verde** y sitio caído |
| Estado y poda | `compose ps`, y limpia imágenes y caché de build |

La primera corrida además baja la imagen de SQL Server (~700 MB). Todo eso queda en caché: los
despliegues siguientes son mucho más rápidos.

### Cuando termine

En un navegador **de esa máquina**, con la misma cuenta que corrió `mkcert -install`:

- `https://filtectcr.admin.com` con candado verde.
- `https://www.filtectcr.admin.com` redirige al nombre corto.
- `http://filtectcr.admin.com` redirige a `https` **sin puerto** en la URL. Si aparece `:8443`,
  `ASPNETCORE_HTTPS_PORT` no está tomando.
- El login funciona, y la sesión **sobrevive** un `docker compose restart web`. Si desloguea, las llaves
  de Data Protection no están persistiendo en su volumen.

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

