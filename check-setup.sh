#!/usr/bin/env bash
# Проверка компьютера ученика (macOS / Linux). Запуск из папки репозитория:
#   bash check-setup.sh
# Проверяет .NET 10, Git, psql, восстанавливает dotnet-ef, собирает проект и запускает тесты.

red()   { printf '\033[31m%s\033[0m\n' "$1"; }
green() { printf '\033[32m%s\033[0m\n' "$1"; }
step()  { printf '\n\033[36m=== %s ===\033[0m\n' "$1"; }
fail()  { red "ОШИБКА: $1"; red "Найдите эту строку в таблице «Частые ошибки» или покажите учителю."; exit 1; }

cd "$(dirname "$0")"

step "Проверка .NET SDK"
command -v dotnet >/dev/null 2>&1 || fail "команда dotnet не найдена — установите .NET SDK 10"
SDK=$(dotnet --version 2>/dev/null)
case "$SDK" in 10.*) green "SDK $SDK — ок";; *) fail "нужен .NET SDK 10, сейчас: '$SDK'";; esac

step "Проверка Git"
command -v git >/dev/null 2>&1 && green "$(git --version) — ок" || fail "Git не установлен"

step "Проверка psql (клиент PostgreSQL)"
if command -v psql >/dev/null 2>&1; then green "$(psql --version) — ок"
else red "psql не найден в PATH. Если PostgreSQL работает в Docker — это нормально, иначе добавьте psql в PATH (см. инструкцию)."; fi

step "Восстановление dotnet-ef"
dotnet tool restore || fail "dotnet tool restore"

step "Сборка"
dotnet build TeamProject || fail "dotnet build"

step "Тесты"
dotnet test TeamProject.Tests || fail "dotnet test"

green "
Всё готово. Запуск приложения: dotnet run --project TeamProject"
