# Проверка компьютера ученика (Windows). Запуск из папки репозитория:
#   powershell -ExecutionPolicy Bypass -File .\check-setup.ps1
# Проверяет .NET 10, Git, psql, восстанавливает dotnet-ef, собирает проект и запускает тесты.

$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot

function Step($t) { Write-Host "`n=== $t ===" -ForegroundColor Cyan }
function Fail($t) {
    Write-Host "ОШИБКА: $t" -ForegroundColor Red
    Write-Host "Найдите эту строку в таблице «Частые ошибки» или покажите учителю." -ForegroundColor Red
    exit 1
}
function Check($what) { if ($LASTEXITCODE -ne 0) { Fail $what } }

Step "Проверка .NET SDK"
$sdk = $null
if (Get-Command dotnet -ErrorAction SilentlyContinue) {
    $ErrorActionPreference = 'Continue'
    $sdk = (& dotnet --version 2>$null | Select-Object -First 1)
    $ErrorActionPreference = 'Stop'
}
if (-not $sdk -or -not $sdk.StartsWith('10.')) { Fail "нужен .NET SDK 10, сейчас: '$sdk'" }
Write-Host "SDK $sdk — ок" -ForegroundColor Green

Step "Проверка Git"
if (Get-Command git -ErrorAction SilentlyContinue) { Write-Host "Git — ок" -ForegroundColor Green } else { Fail "Git не установлен" }

Step "Проверка psql (клиент PostgreSQL)"
if (Get-Command psql -ErrorAction SilentlyContinue) {
    Write-Host "psql — ок" -ForegroundColor Green
} else {
    Write-Host "psql не найден в PATH. Если PostgreSQL работает в Docker — это нормально, иначе добавьте C:\Program Files\PostgreSQL\17\bin в PATH (см. инструкцию)." -ForegroundColor Yellow
}

Step "Восстановление dotnet-ef"
dotnet tool restore; Check "dotnet tool restore"

Step "Сборка"
dotnet build TeamProject; Check "dotnet build"

Step "Тесты"
dotnet test TeamProject.Tests; Check "dotnet test"

Write-Host "`nВсё готово. Запуск приложения: dotnet run --project TeamProject" -ForegroundColor Green
