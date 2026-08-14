# 43 — Conectarse al servidor cuando corre en Hyper-V

Cómo llegar a la máquina que hospeda Filtec.Admin cuando es una máquina virtual de Hyper-V, desde el
anfitrión o desde otra computadora. Complementa `doc/42-preparacion-maquina-despliegue.md`, que trata la
máquina en sí sin importar dónde corra.

**Por qué tiene su propio documento:** la consola de Hyper-V es la única forma de administrar el servidor
que **no** depende de que el invitado tenga Escritorio Remoto ni una contraseña. Eso resuelve el problema
que aparece con una cuenta local sin contraseña (`doc/42` §10.6): Windows solo permite esas cuentas en
inicio de sesión de consola, y la consola de Hyper-V *es* consola.

---

## 1. Qué usar según lo que necesite

| Necesita | Use | Requiere contraseña en el invitado |
|---|---|---|
| Ver la pantalla, teclear en el servidor, arreglar algo roto | **VMConnect** (consola de Hyper-V) | No |
| Copiar archivos, portapapeles, varias pantallas | VMConnect en **sesión mejorada** | Sí — se apoya en RDP |
| Escritorio completo por red, sin pasar por el anfitrión | **Escritorio Remoto** al invitado | Sí |
| Correr comandos sin ver la pantalla | **PowerShell remoto** al invitado | Sí |
| Encender, apagar, cambiar RAM o discos | Hyper-V Manager o el módulo `Hyper-V` **en el anfitrión** | No aplica |

La primera fila es la que importa para este servidor: con ella alcanza para todo el mantenimiento
descrito en `doc/42` — `init-infra.ps1`, mirar `docker logs`, abrir SSMS, arrancar el runner.

---

## 2. Desde el mismo anfitrión

**Hyper-V Manager** → clic derecho en la máquina → **Connect**. O por línea de comandos:

```powershell
vmconnect.exe localhost "Nombre exacto de la VM"
```

`vmconnect.exe` vive en `C:\Windows\System32\` y viene con las herramientas de Hyper-V.

El nombre tiene que ser **exacto**, con espacios incluidos. Si no lo recuerda, la lista sale sin depender
del módulo de Hyper-V — que en algunas máquinas no funciona, ver la sección 5:

```powershell
Get-CimInstance -Namespace root\virtualization\v2 -ClassName Msvm_ComputerSystem |
    Where-Object { $_.Caption -eq 'Virtual Machine' } |
    Select-Object ElementName, EnabledState
```

`EnabledState` 2 es encendida, 3 apagada.

---

## 3. Sesión básica y sesión mejorada

VMConnect tiene dos modos, y la diferencia decide qué se puede hacer:

- **Sesión básica** — video y teclado crudos sobre VMBus. Funciona siempre: sin red en el invitado, sin
  Escritorio Remoto y **sin contraseña**. No hay portapapeles compartido ni copia de archivos.
- **Sesión mejorada** — se apoya en RDP sobre VMBus, así que trae portapapeles, redimensionar la ventana,
  varias pantallas y unidades locales. Como es RDP, **pide un inicio de sesión válido**: una cuenta sin
  contraseña no entra en este modo.

Se alterna con el botón de la barra de herramientas de VMConnect. Para habilitarla hace falta activarla
en el anfitrión (**Hyper-V Settings → Enhanced Session Mode Policy**) y también en la máquina, y que el
invitado sea Windows 10/11 con Escritorio Remoto disponible.

### Las dos opciones

La contraseña del invitado es lo único que cambia cómo se administra el servidor. Los dos caminos son
válidos; elija uno a conciencia, porque cambia el mantenimiento del día a día.

**Opción A — la cuenta de Windows NO tiene contraseña**

| | |
|---|---|
| Inicio de sesión al arrancar | Automático y gratis. Windows no tiene credencial que pedir |
| Autologon de Sysinternals | **No hace falta**, y de hecho falla con `AutoLogon does not support NULL passwords` |
| Cómo se administra | **VMConnect en sesión básica**, únicamente |
| Portapapeles, copiar archivos | No |
| Escritorio Remoto al invitado | **No funciona.** Windows limita las cuentas sin contraseña al inicio de sesión de consola |
| Bloquear la sesión | Inútil: desbloquear no pide nada |
| Contraseña guardada en el registro | No |

Sirve si acepta que todo el mantenimiento pase por la consola de Hyper-V y que los comandos largos haya
que tipearlos a mano. **No desactive** la política de contraseñas en blanco para habilitar RDP: sería
abrir escritorio remoto a una cuenta sin contraseña.

**Opción B — la cuenta de Windows SÍ tiene contraseña**

| | |
|---|---|
| Inicio de sesión al arrancar | **Requiere Autologon** (`doc/42` §10.6), o la sesión no se abre y el sitio no levanta |
| Cómo se administra | VMConnect en sesión básica **o mejorada**, y también RDP y PowerShell remoto |
| Portapapeles, copiar archivos | Sí, en sesión mejorada |
| Escritorio Remoto al invitado | Sí |
| Bloquear la sesión | Sí, y conviene: Docker y el runner siguen corriendo bloqueados |
| Contraseña guardada en el registro | **Sí**, ofuscada pero recuperable por un administrador de la máquina |

Es la opción más cómoda de operar y la que recomiendo, no por la seguridad de la consola sino por lo
práctico: a los tres meses va a necesitar mirar algo en ese servidor, y con la Opción A eso implica
sentarse frente a él. Use una cuenta local dedicada a esto, no una con acceso a otros sistemas.

**Se puede cambiar de opinión después.** Poner o quitar la contraseña es reversible; lo único que hay que
recordar es que al ponerla **hay que configurar Autologon en el mismo momento**, o el próximo reinicio
deja el sitio caído esperando que alguien inicie sesión.

---

## 4. Desde otra computadora

Aquí se conecta al **anfitrión**, no al invitado. La máquina virtual no expone nada: Hyper-V Manager
habla con el anfitrión y este le pasa la consola.

### 4.1 En el anfitrión

```powershell
Enable-PSRemoting -Force
Enable-VMMigration -ErrorAction SilentlyContinue
Get-Service WinRM | Select-Object Name, Status, StartType
```

`WinRM` viene **detenido** en una instalación limpia — verificado. Sin él no hay administración remota.

La cuenta con la que se conecta tiene que estar en **Administrators** o en **Hyper-V Administrators** del
anfitrión:

```powershell
Add-LocalGroupMember -Group "Hyper-V Administrators" -Member "NOMBREPC\usuario"
```

Y el firewall tiene que permitir la administración remota y el puerto de la consola:

```powershell
Enable-NetFirewallRule -DisplayGroup "Windows Remote Management"
Enable-NetFirewallRule -DisplayGroup "Hyper-V"
Get-NetTCPConnection -LocalPort 2179 -State Listen
```

**2179** es el puerto de VMConnect en el anfitrión — verificado escuchando en `0.0.0.0` y `::`. Si está
bloqueado, Hyper-V Manager lista las máquinas pero **Connect** falla, que es un síntoma confuso porque
parece que la conexión funciona.

### 4.2 En la computadora desde la que administra

Instale solo las herramientas, sin el hipervisor:

```powershell
Enable-WindowsOptionalFeature -Online -FeatureName Microsoft-Hyper-V-Management-Clients -All
```

**Si las dos máquinas no están en el mismo dominio de Active Directory** —o sea, si son máquinas de grupo
de trabajo, que es lo normal aquí— hay que decirle a WinRM que confíe en el anfitrión y permitir que las
credenciales locales viajen:

```powershell
Set-Item WSMan:\localhost\Client\TrustedHosts -Value "NOMBRE_DEL_ANFITRION" -Force
Enable-WSManCredSSP -Role Client -DelegateComputer "NOMBRE_DEL_ANFITRION"
```

Y en el anfitrión:

```powershell
Enable-WSManCredSSP -Role Server
```

⚠️ Sin esto, Hyper-V Manager conecta y algunas operaciones fallan con errores de permisos que no
mencionan las credenciales. Es el punto donde más gente se atasca en entornos sin dominio.

Después, en Hyper-V Manager: **Connect to Server** → nombre del anfitrión → *Connect as another user* si
la cuenta local no coincide.

---

## 5. El módulo `Hyper-V` de PowerShell puede fallar aunque todo funcione

En esta laptop, con Hyper-V corriendo y la interfaz gráfica perfectamente operativa:

```powershell
Get-VMHost      # VirtualizationException
Get-VMSwitch    # falla igual
```

Los servicios están arriba (`vmms` en *Running/Automatic*, `vmcompute` en *Running/Manual*) y las
consultas WMI crudas al espacio de nombres `root\virtualization\v2` responden bien. O sea **el módulo no
alcanza al host aunque el host esté sano**, y el error no dice nada útil.

Dos salidas cuando pasa:

- **Use la interfaz gráfica.** Hyper-V Manager no depende del módulo.
- **Use WMI directo**, como el `Get-CimInstance` de la sección 2. Para cambiar configuración, el método
  `ModifyResourceSettings` de `Msvm_VirtualSystemManagementService` hace lo mismo que los cmdlets.

No pierda tiempo reinstalando la característica ni buscando una versión del módulo: se descartó que fuera
elevación, que fuera `hypervisorlaunchtype`, y que fuera la versión del módulo.

---

## 6. Problemas comunes

| Síntoma | Causa / arreglo |
|---|---|
| Hyper-V Manager lista las máquinas pero **Connect** falla | Puerto **2179** bloqueado en el anfitrión |
| `Access denied` al conectar desde otra máquina | La cuenta no está en *Hyper-V Administrators*, o falta CredSSP / TrustedHosts en entorno sin dominio |
| La sesión mejorada no deja iniciar sesión | Es RDP: la cuenta necesita contraseña. Use sesión básica |
| Sin portapapeles ni copiar archivos | Está en sesión básica. Es lo esperado con una cuenta sin contraseña |
| `Get-VMHost` / `Get-VMSwitch` fallan y la interfaz funciona | Sección 5. Use la GUI o WMI |
| *Quick Create* dice `Not found` | No afecta a este flujo: la máquina ya existe, se conecta con **Connect** |
| La consola muestra la pantalla pero no responde al teclado | La máquina está apagada o suspendida. `EnabledState` 3 es apagada |

---

## 7. Lo que esto **no** reemplaza

- **El sitio en sí** se abre en un navegador **dentro** del servidor, con la cuenta que corrió
  `mkcert -install` (`doc/42` §13). Desde otra computadora el navegador va a mostrar advertencia de
  certificado hasta que se instale `rootCA.pem` de esa máquina.
- **Los respaldos** no se sacan por la consola. Están en `C:\filtec\backups` dentro del servidor; para
  llevárselos, cópielos por red o a un disco externo (`doc/40-sql-server-docker.md` §5).
- **El despliegue** no se lanza desde aquí. Lo dispara un push a `main` (`doc/42` §13).

---

## 8. Documentos relacionados

- `doc/42-preparacion-maquina-despliegue.md` — preparar el servidor y desplegar por primera vez
- `doc/40-sql-server-docker.md` — SQL Server, respaldos y retención
- `doc/41-https-local-certificate.md` — certificado y mkcert
