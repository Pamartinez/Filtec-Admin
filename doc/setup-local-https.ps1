# Prepares a Windows development machine for https://localhost.filtectcr.admin.com:5001. Safe to run again.
$ErrorActionPreference = 'Stop'

$hostName  = 'localhost.filtectcr.admin.com'
$wildcard  = '*.filtectcr.admin.com'
$hostsFile = "$env:SystemRoot\System32\drivers\etc\hosts"

function Write-Step($text) { Write-Host "`n== $text" -ForegroundColor Cyan }

function Find-DevCertificate {
    $trusted = (Get-ChildItem Cert:\CurrentUser\Root).Subject
    Get-ChildItem Cert:\CurrentUser\My | Where-Object {
        $_.Subject -like "CN=$([WildcardPattern]::Escape($wildcard))*" -and
        $_.HasPrivateKey -and
        $_.NotAfter -gt (Get-Date).AddDays(30) -and
        $trusted -contains $_.Issuer
    } | Select-Object -First 1
}

function Test-HostsEntry {
    [bool](Select-String -Path $hostsFile -Pattern "^\s*127\.0\.0\.1\s+([^#]*\s)?$([regex]::Escape($hostName))(\s|#|$)" -Quiet)
}

try {
    Write-Step 'mkcert'
    if (-not (Get-Command mkcert -ErrorAction SilentlyContinue)) {
        winget install --id FiloSottile.mkcert --exact --source winget --accept-source-agreements --accept-package-agreements
        $env:Path = [Environment]::GetEnvironmentVariable('Path', 'Machine') + ';' + [Environment]::GetEnvironmentVariable('Path', 'User')
        if (-not (Get-Command mkcert -ErrorAction SilentlyContinue)) { throw 'mkcert was not found after installing it. Close this window and run the script again.' }
    }
    Write-Host (Get-Command mkcert).Source

    Write-Step 'Local certificate authority (accept the Windows security prompt if it appears)'
    mkcert -install
    if ($LASTEXITCODE -ne 0) { throw 'mkcert -install failed.' }

    Write-Step "Certificate for $wildcard"
    if (Find-DevCertificate) {
        Write-Host 'Already installed.'
    }
    else {
        $p12 = Join-Path $env:TEMP "filtec-dev-$([guid]::NewGuid()).p12"
        try {
            mkcert -pkcs12 -p12-file $p12 $wildcard
            if ($LASTEXITCODE -ne 0) { throw 'mkcert could not create the certificate.' }
            # 'changeit' is mkcert's fixed password for this file, which is deleted right below.
            $password = ConvertTo-SecureString 'changeit' -AsPlainText -Force
            Import-PfxCertificate -FilePath $p12 -CertStoreLocation Cert:\CurrentUser\My -Password $password | Out-Null
        }
        finally {
            if (Test-Path $p12) { Remove-Item $p12 }
        }
        if (-not (Find-DevCertificate)) { throw 'The certificate was imported but is not usable.' }
        Write-Host 'Installed.'
    }

    Write-Step "hosts entry for $hostName"
    if (Test-HostsEntry) {
        Write-Host 'Already present.'
    }
    else {
        Write-Host 'Windows will ask for administrator permission to edit the hosts file.'
        # Only this step is elevated: the certificate has to land in your own user's store.
        $edit = @"
`$text = [IO.File]::ReadAllText('$hostsFile')
`$prefix = if (`$text -and -not `$text.EndsWith("``n")) { "``r``n" } else { '' }
[IO.File]::AppendAllText('$hostsFile', `$prefix + "127.0.0.1    $hostName``r``n")
"@
        $encoded = [Convert]::ToBase64String([Text.Encoding]::Unicode.GetBytes($edit))
        Start-Process powershell.exe -Verb RunAs -Wait -ArgumentList '-NoProfile', '-EncodedCommand', $encoded
        if (-not (Test-HostsEntry)) { throw "The hosts file was not updated. Add this line by hand: 127.0.0.1 $hostName" }
        Write-Host 'Added.'
    }

    Write-Host "`nDone. Run:  dotnet run --project src/Filtec.Admin" -ForegroundColor Green
    Write-Host "Then open:  https://${hostName}:5001"
}
catch {
    Write-Host "`nSetup failed: $($_.Exception.Message)" -ForegroundColor Red
    exit 1
}
