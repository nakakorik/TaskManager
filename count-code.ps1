
$ErrorActionPreference = "Stop"

# Берём путь к папке, в которой лежит сам скрипт
$repoRoot = $PSScriptRoot

if (-not (Test-Path -LiteralPath $repoRoot -PathType Container)) {
    throw "Не удалось определить папку проекта."
}

Push-Location -LiteralPath $repoRoot

try {
    # Проверяем Git
    & git rev-parse --is-inside-work-tree *> $null

    if ($LASTEXITCODE -ne 0) {
        throw "Папка не является Git-репозиторием."
    }

    # Проверяем cloc
    if (-not (Get-Command cloc -ErrorAction SilentlyContinue)) {
        throw "cloc не найден. Установи cloc 2.06 и добавь его в PATH."
    }

    Write-Host "`nВерсия cloc:"
    & cloc --version

    Write-Host "`nПодсчёт строк кода...`n"

    & cloc `
        --vcs=git `
        --include-lang="C#" `
        --exclude-dir=Migration,Migrations,migration,migrations,.vs,.idea,.vscode `
        --not-match-f="(?i)(\.Designer|\.generated|\.g(\.i)?)\.cs$"

    if ($LASTEXITCODE -ne 0) {
        throw "Ошибка при выполнении cloc."
    }
}
finally {
    Pop-Location
}
