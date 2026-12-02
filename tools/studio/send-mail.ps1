# Studio mailbox: send one message to the other Lead.
# Messages live on their own git branch "inbox" (folder msgs/), so this never touches your working tree or work branch.
# Usage:
#   powershell -File tools\studio\send-mail.ps1 -From home -To office -Kind brief -File C:\path\msg.md
#   powershell -File tools\studio\send-mail.ps1 -From office -To home -Kind report -Text "Systems report is on office/systems"
# -From / -To: home | office | all      -Kind: brief | report | question | note | reply
param(
  [Parameter(Mandatory)][ValidateSet('home','office')][string]$From,
  [Parameter(Mandatory)][ValidateSet('home','office','all')][string]$To,
  [ValidateSet('brief','report','question','note','reply')][string]$Kind = 'note',
  [string]$File,
  [string]$Text
)
$ErrorActionPreference = 'Stop'
Set-Location (Split-Path -Parent (Split-Path -Parent $PSScriptRoot))
if (-not $File -and -not $Text) { throw 'Give -File or -Text' }
$body = if ($File) { Get-Content -Raw -Encoding UTF8 $File } else { $Text }
$now = (Get-Date).ToUniversalTime()
$name = 'msgs/{0}-{1}-to-{2}-{3}.md' -f $now.ToString('yyyyMMdd-HHmmss'), $From, $To, $Kind
$content = "from: $From`nto: $To`nkind: $Kind`nat: $($now.ToString('yyyy-MM-ddTHH:mm:ssZ'))`n---`n$body`n"
$tmp = [IO.Path]::GetTempFileName()
[IO.File]::WriteAllText($tmp, $content, (New-Object Text.UTF8Encoding $false))
$idx = [IO.Path]::GetTempFileName(); Remove-Item $idx
for ($try = 1; $try -le 5; $try++) {
  git fetch -q origin inbox
  $blob = git hash-object -w $tmp
  $env:GIT_INDEX_FILE = $idx
  git read-tree origin/inbox
  git update-index --add --cacheinfo "100644,$blob,$name"
  $tree = git write-tree
  Remove-Item Env:GIT_INDEX_FILE; Remove-Item $idx -ErrorAction SilentlyContinue
  $commit = git commit-tree $tree -p origin/inbox -m "mail: $From -> $To ($Kind)"
  git push -q origin "${commit}:refs/heads/inbox" 2>$null
  if ($LASTEXITCODE -eq 0) { Remove-Item $tmp; "sent $name"; exit 0 }
  Start-Sleep -Seconds 2
}
Remove-Item $tmp
throw "could not push $name after 5 tries"
