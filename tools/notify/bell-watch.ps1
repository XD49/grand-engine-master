# The Lead's bell. Run on the PC the director sits at.
# Every 20 s it asks GitHub for the small branch "notify". When the Lead has
# written a new line there, it plays a sound and shows the line in a window.
# It only fetches one branch. It never touches the files of the project.
#
# Start:  powershell -ExecutionPolicy Bypass -File tools\notify\bell-watch.ps1
# Stop:   close its window, or end the powershell process that runs it.
param(
  [string]$Repo = (Resolve-Path (Join-Path $PSScriptRoot '..\..')).Path,
  [int]$EverySeconds = 20,
  [string]$BoardUrl = 'https://claude.ai/artifact/CkCdET6ZBkZ8vv3gSPWPjL',
  [switch]$Once
)

$ErrorActionPreference = 'Continue'
$stateFile = Join-Path $env:LOCALAPPDATA 'grand-engine-bell.txt'
$msgFile   = Join-Path $env:TEMP 'grand-engine-bell-msg.txt'

function Get-Ping {
  & git -C $Repo fetch -q origin "+refs/heads/notify:refs/remotes/origin/notify" 2>$null
  if ($LASTEXITCODE -ne 0) { return $null }
  $id = (& git -C $Repo rev-parse -q --verify refs/remotes/origin/notify 2>$null)
  if (-not $id) { return $null }
  $text = (& git -C $Repo show "refs/remotes/origin/notify:ping.txt" 2>$null) -join "`n"
  return [pscustomobject]@{ Id = $id.Trim(); Text = $text }
}

function Invoke-Bell([string]$text) {
  # A line "@board" means: cards wait, so open the Approval Board, which reads them aloud.
  $openBoard = $text -match '(?m)^@board\s*$'
  $text = ($text -replace '(?m)^@board\s*\r?\n?', '').Trim()
  # The window first, in its own process, so the sound does not wait for a click.
  Set-Content -LiteralPath $msgFile -Value $text -Encoding UTF8
  $cmd = "`$t = Get-Content -LiteralPath '$msgFile' -Raw -Encoding UTF8; " +
         "(New-Object -ComObject WScript.Shell).Popup(`$t, 0, 'Grand Engine: the Lead has something for you', 0x40 + 0x1000) | Out-Null"
  Start-Process powershell -WindowStyle Hidden -ArgumentList '-NoProfile', '-Command', $cmd | Out-Null

  # One short chime, then the line is read aloud.
  $wav = 'C:\Windows\Media\Windows Notify System Generic.wav'
  if (-not (Test-Path $wav)) { $wav = 'C:\Windows\Media\notify.wav' }
  try {
    $p = New-Object System.Media.SoundPlayer $wav
    $p.PlaySync()
  } catch {
    [console]::Beep(880, 300); [console]::Beep(660, 400)
  }

  # Read only the message, not the date line in brackets at the end.
  $say = ($text -split "`n" | Where-Object { $_.Trim() -and $_ -notmatch '^\(\d{4}-\d\d-\d\d' }) -join ' '
  try {
    Add-Type -AssemblyName System.Speech
    $voice = New-Object System.Speech.Synthesis.SpeechSynthesizer
    $en = $voice.GetInstalledVoices() | Where-Object { $_.Enabled -and $_.VoiceInfo.Culture.Name -like 'en-*' } | Select-Object -First 1
    if ($en) { $voice.SelectVoice($en.VoiceInfo.Name) }
    $voice.Rate = -1
    $voice.Speak("Message from the Lead. " + $say)
    $voice.Dispose()
  } catch {
    # No voice on this PC: fall back to the alarm, twice.
    for ($i = 0; $i -lt 2; $i++) {
      try { (New-Object System.Media.SoundPlayer 'C:\Windows\Media\Alarm01.wav').PlaySync() } catch { [console]::Beep(880, 600) }
    }
  }
  if ($openBoard) { try { Start-Process $BoardUrl } catch {} }
}

$last = ''
if (Test-Path $stateFile) { $last = (Get-Content -LiteralPath $stateFile -Raw).Trim() }

# First start: remember what is there now, do not ring for old news.
if (-not $last -and -not $Once) {
  $now = Get-Ping
  if ($now) { $last = $now.Id; Set-Content -LiteralPath $stateFile -Value $last }
}

Write-Host "The Lead's bell is listening. Repo: $Repo. Checks every $EverySeconds s."
while ($true) {
  $ping = Get-Ping
  if ($ping -and $ping.Id -ne $last) {
    $last = $ping.Id
    Set-Content -LiteralPath $stateFile -Value $last
    Write-Host ("[{0}] {1}" -f (Get-Date -Format 'HH:mm'), $ping.Text)
    Invoke-Bell $ping.Text
  }
  if ($Once) { break }
  Start-Sleep -Seconds $EverySeconds
}
