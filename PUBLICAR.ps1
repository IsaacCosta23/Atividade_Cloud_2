$ErrorActionPreference = 'Stop'
Set-Location -LiteralPath $PSScriptRoot

function Invoke-Checked {
    param([string]$Program, [string[]]$Arguments)
    & $Program @Arguments
    if ($LASTEXITCODE -ne 0) { throw "O comando $Program falhou. Leia a mensagem acima antes de continuar." }
}

Write-Host 'Publicação do Cloud Sprint no GitHub' -ForegroundColor Green
Write-Host 'Este script usa Git Credential Manager, com MFA pelo navegador.'
Write-Host 'Ele não cria recursos pagos nem configura o Render.'

if (-not (Get-Command git -ErrorAction SilentlyContinue)) { throw 'Instale o Git oficial antes de executar este script.' }
if (-not (Get-Command node -ErrorAction SilentlyContinue)) { throw 'Instale Node.js 24 ou superior antes de publicar.' }

$browserGitArgs = @('-c', 'credential.helper=', '-c', 'credential.helper=manager', '-c', 'credential.https://github.com.helper=', '-c', 'credential.https://github.com.helper=manager', '-c', 'credential.https://github.com.username=IsaacCosta23', '-c', 'credential.gitHubAuthModes=browser', '-c', 'credential.interactive=true', '-c', 'credential.guiPrompt=true')
Invoke-Checked 'git' @('credential-manager', '--version')
Write-Host 'Conclua no navegador o login de IsaacCosta23 e a confirmação MFA solicitada.'
Invoke-Checked 'git' ($browserGitArgs + @('credential-manager', 'github', 'login', '--url', 'https://github.com', '--username', 'IsaacCosta23', '--browser'))
$accounts = & git credential-manager github list
if ($LASTEXITCODE -ne 0 -or ($accounts -join "`n") -notmatch '\bIsaacCosta23\b') { throw 'A conta IsaacCosta23 não foi confirmada pelo gerenciador.' }

Invoke-Checked 'node' @('--check', 'server.js')
Invoke-Checked 'node' @('--check', 'public/app.js')
Invoke-Checked 'node' @('--check', 'public/board.js')
Invoke-Checked 'node' @('--test', 'test/board.test.js', 'test/server.test.js')

if (-not (Test-Path -LiteralPath '.git')) { Invoke-Checked 'git' @('init', '-b', 'main') }
$remote = $null
try { $remote = & git remote get-url origin 2>$null } catch { $remote = $null }
if (-not $remote) {
    Invoke-Checked 'git' @('remote', 'add', 'origin', 'https://github.com/IsaacCosta23/Atividade_Cloud_2.git')
} elseif ($remote.Trim() -notin @('https://github.com/IsaacCosta23/Atividade_Cloud_2.git', 'https://github.com/IsaacCosta23/Atividade_Cloud_2')) {
    throw 'A origem Git aponta para outro repositório. O script não alterou essa configuração.'
}

Invoke-Checked 'git' @('config', '--local', 'user.name', 'Isaac Costa')
Invoke-Checked 'git' @('config', '--local', 'user.email', '267786826+IsaacCosta23@users.noreply.github.com')
Invoke-Checked 'git' @('add', '--', '.dockerignore', '.github', '.gitignore', 'Dockerfile', 'package.json', 'server.js', 'public', 'test', 'render.yaml', 'README.md', 'docs', 'PUBLICAR.ps1', 'tools/publicador')
& git diff --cached --quiet
if ($LASTEXITCODE -eq 1) { Invoke-Checked 'git' @('commit', '-m', 'Implementa Cloud Sprint com Docker, testes e pipeline para Render') }
elseif ($LASTEXITCODE -ne 0) { throw 'Não foi possível conferir os arquivos preparados para o commit.' }
Invoke-Checked 'git' ($browserGitArgs + @('push', '-u', 'origin', 'main'))
Write-Host 'Código publicado. Aguarde o resultado do Actions e conecte o Blueprint no Render.' -ForegroundColor Green
Write-Host 'https://github.com/IsaacCosta23/Atividade_Cloud_2/actions'
