param(
    [Parameter(Mandatory, Position=0)]
    [ValidateSet('run', 'smoke', 'replay', 'stop')]
    [string]$Command,
    [Parameter(Position=1)]
    [string]$CasePath
)

$python = Join-Path $env:USERPROFILE '.cache/codex-runtimes/codex-primary-runtime/dependencies/python/python.exe'
if (-not (Test-Path -LiteralPath $python)) { $python = 'python' }
$arguments = @((Join-Path $PSScriptRoot 'headless.py'), $Command)
if ($CasePath) { $arguments += $CasePath }
& $python @arguments
exit $LASTEXITCODE
