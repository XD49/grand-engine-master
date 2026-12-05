# Is mail to the home Lead waiting too long? Prints "DUE <names>" or "NONE" (or "PAUSED").
# DUE = a message to home/all from someone else, newer than the Lead's last sent mail, older than -MinAge minutes.
# Used by the lead-mail-wake scheduled task (every 10 min). Costs no Claude tokens by itself.
# Arm pause: from Sun 6 Dec 14:45 (Bangkok) it prints PAUSED until the file .git/lead-mail-wake-resume exists.
param([int]$MinAge = 10)
Set-Location (Split-Path -Parent (Split-Path -Parent $PSScriptRoot))
$gitDir = git rev-parse --git-dir
if ((Get-Date) -ge [datetime]'2026-12-06 14:45' -and -not (Test-Path (Join-Path $gitDir 'lead-mail-wake-resume'))) { 'PAUSED'; exit 0 }
git fetch -q origin inbox 2>$null
if ($LASTEXITCODE -ne 0) { 'NONE (fetch failed)'; exit 0 }
$all = @(git ls-tree --name-only origin/inbox msgs/ 2>$null) | ForEach-Object { Split-Path $_ -Leaf }
$stamp = { param($n) [datetime]::ParseExact($n.Substring(0,15), 'yyyyMMdd-HHmmss', $null) }  # UTC
$mine = $all | Where-Object { $_ -match '^\d{8}-\d{6}-home-to-' } | Sort-Object | Select-Object -Last 1
$last = if ($mine) { & $stamp $mine } else { [datetime]::MinValue }
$cut = (Get-Date).ToUniversalTime().AddMinutes(-$MinAge)
$due = $all | Where-Object { $_ -match '^\d{8}-\d{6}-(?!home-)[a-z0-9]+-to-(home|all)-' } |
  Where-Object { $t = & $stamp $_; $t -gt $last -and $t -lt $cut }
if ($due) { 'DUE ' + ($due -join ' ') } else { 'NONE' }
