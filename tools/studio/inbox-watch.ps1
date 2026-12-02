# Studio mailbox watcher. Prints one line per NEW message addressed to -Me (or "all"), then keeps watching.
# Uses no Claude tokens while quiet: it's just git fetch every -Every seconds.
# Run it from a Claude chat with the Monitor tool so each printed line wakes the Lead.
#   powershell -File tools\studio\inbox-watch.ps1 -Me home
#   powershell -File tools\studio\inbox-watch.ps1 -Me office -Once   (one check, then exit)
#   powershell -File tools\studio\inbox-watch.ps1 -Me home -UntilNew (best for a background Bash run: silent until mail, then exits = wakes the chat; start it again after reading)
# Read a message:   git show origin/inbox:msgs/<name>
# Seen list (local only): .git/inbox-seen-<me>.txt
param(
  [Parameter(Mandatory)][ValidateSet('home','office')][string]$Me,
  [int]$Every = 90,
  [switch]$Once,
  [switch]$UntilNew   # keep checking quietly; exit as soon as new mail was printed (for background runs that wake the chat on exit)
)
Set-Location (Split-Path -Parent (Split-Path -Parent $PSScriptRoot))
$seenFile = Join-Path (git rev-parse --git-dir) "inbox-seen-$Me.txt"
if (-not (Test-Path $seenFile)) { New-Item -ItemType File $seenFile | Out-Null }
while ($true) {
  git fetch -q origin inbox 2>$null
  if ($LASTEXITCODE -eq 0) {
    $seen = @(Get-Content $seenFile)
    $names = @(git ls-tree --name-only origin/inbox msgs/ 2>$null) |
      Where-Object { $_ -match "-to-($Me|all)-" -and $_ -notmatch "-$Me-to-" -and $seen -notcontains $_ }
    foreach ($n in $names) {
      $first = (git show "origin/inbox:$n" | Select-Object -Skip 5 -First 1)
      "NEW MAIL $n :: $first"
      Add-Content $seenFile $n
    }
  } else { "inbox-watch: git fetch failed (network or access?)" }
  if ($Once) { break }
  if ($UntilNew -and $names.Count -gt 0) { break }
  Start-Sleep -Seconds $Every
}
