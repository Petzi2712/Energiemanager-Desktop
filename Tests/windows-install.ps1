# Only for disposable CI machines. Test the installer without changing Windows security.
param([Parameter(Mandatory)][string]$Setup)
$ErrorActionPreference = 'Stop'
if ($env:GITHUB_ACTIONS -ne 'true' -or $env:RUNNER_ENVIRONMENT -ne 'github-hosted') {
    throw 'Only run on a fresh hosted runner.'
}
$dir = Join-Path $env:LOCALAPPDATA 'Programs\SysDatIQ-Lokaltest'
$data = Join-Path $env:LOCALAPPDATA 'SysDatIQ-Lokaltest\energie.db'
$key = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Uninstall\SysDatIQ-Lokaltest'
$links = @('Programs','DesktopDirectory') | ForEach-Object {
    Join-Path ([Environment]::GetFolderPath($_)) 'SysDatIQ Lokaltest.lnk'
}
if ((Test-Path $dir) -or (Test-Path $data) -or (Test-Path $key)) { throw 'Nonempty test environment' }
$path = Join-Path $dir 'SysDatIQ.exe'
$installer = Start-Process -FilePath $Setup -ArgumentList '/S' -Wait -PassThru
if ($installer.ExitCode -ne 0) { throw "Setup failed $($installer.ExitCode)" }
$version = ([xml](Get-Content Desktop/Desktop.csproj -Raw)).Project.PropertyGroup.Version | Where-Object { $_ }
if ((Get-ItemProperty $key).DisplayVersion -ne $version) { throw 'Registration failed' }
foreach ($link in $links) {
    if (!(Test-Path $link) -or (New-Object -ComObject WScript.Shell).CreateShortcut($link).TargetPath -ne $path) {
        throw "Shortcut failed $link"
    }
}
$app = Start-Process -FilePath $path -PassThru
try {
    for ($i=0; $i -lt 60; $i++) {
        Start-Sleep -Seconds 1
        $app.Refresh()
        if ($app.HasExited) { throw 'Application exited during startup' }
        if ($app.MainWindowTitle -like "SysDatIQ Energiemanager*$version" -and (Test-Path $data)) { break }
    }
    if ($i -eq 60) { throw 'No application window or database' }
    Write-Output "Started $($app.MainWindowTitle)"
} finally {
    if (!$app.HasExited) {
        $null = $app.CloseMainWindow()
        if (!$app.WaitForExit(15000)) { throw 'Application did not close' }
    }
}
$hash = (Get-FileHash $data).Hash
$uninstall = Start-Process -FilePath (Join-Path $dir 'Entfernen.exe') -ArgumentList '/S' -Wait -PassThru
if ($uninstall.ExitCode -ne 0 -or (Test-Path $path) -or (Test-Path $key) -or ((Test-Path $links) -contains $true)) {
    throw 'Uninstall incomplete'
}
if ((Get-FileHash $data).Hash -ne $hash) { throw 'Database changed during uninstall' }
Write-Output 'Installation, startup and uninstall passed. Database retained.'
