$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
$sdk = Join-Path $env:LOCALAPPDATA "Android\Sdk"
$jdk = Join-Path $env:LOCALAPPDATA "CoffeePOS\jdk"
$adb = Join-Path $sdk "platform-tools\adb.exe"

if (!(Test-Path $adb)) { throw "Android SDK не знайдено: $sdk" }
if (!(Test-Path (Join-Path $jdk "bin\java.exe"))) { throw "JDK не знайдено: $jdk" }
& $adb start-server
$devices = & $adb devices
if (!($devices -match "emulator-\d+\s+device")) {
    throw "Спочатку запусти VillaKlen_Phone у панелі EmbeDroid."
}
$env:JAVA_HOME = $jdk
& dotnet build (Join-Path $root "VillaKlen.Android\VillaKlen.Android.csproj") -t:Run -p:AndroidSdkDirectory="$sdk" -p:JavaSdkDirectory="$jdk"
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
