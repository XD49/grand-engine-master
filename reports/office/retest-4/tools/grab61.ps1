# OFFICE-RETEST-4: pictures of the Unity window from outside Unity, about every 0.3 s.
# Reads the screen only (CopyFromScreen over the window's rectangle). Sends no key, no mouse and no window message to Unity.
# Phase "first": from the moment Unity's main window exists until the probe writes <tag>_first.stop (3 s after the black lifts).
# Then phases armed by the probe: <tag>_death.arm (90 s), <tag>_altr.arm (45 s), <tag>_second.arm (60 s). Ends when Unity is gone.
param([string]$tag)
$ErrorActionPreference = 'Continue'
Add-Type -AssemblyName System.Drawing
Add-Type @"
using System; using System.Runtime.InteropServices; using System.Text;
public static class G61 {
  [StructLayout(LayoutKind.Sequential)] public struct R { public int L, T, Rt, B; }
  [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr h, out R r);
  [DllImport("user32.dll")] public static extern bool IsHungAppWindow(IntPtr h);
  [DllImport("user32.dll")] public static extern bool IsIconic(IntPtr h);
  [DllImport("user32.dll", CharSet=CharSet.Unicode)] public static extern int GetWindowText(IntPtr h, StringBuilder s, int n);
  public static string Title(IntPtr h) { var s = new StringBuilder(256); GetWindowText(h, s, 256); return s.ToString(); }
}
"@
$dir = "D:\Game Dev\Grand Engine Master\office-runs\grab61"
New-Item -ItemType Directory -Force $dir | Out-Null
function Find-Unity { $u = Get-CimInstance Win32_Process -Filter "Name='Unity.exe'" | Where-Object { $_.CommandLine -like '*-cw61*' -or $_.CommandLine -like '*-cw30*' -or $_.CommandLine -like '*-cw39*' } | Select-Object -First 1; if ($u) { Get-Process -Id $u.ProcessId -ErrorAction SilentlyContinue } else { $null } }
function Shoot($p, $out, $n, $idx) {
  $p.Refresh(); $h = $p.MainWindowHandle; if ($h -eq [IntPtr]::Zero) { return $false }
  $r = New-Object G61+R; [void][G61]::GetWindowRect($h, [ref]$r); $w = $r.Rt - $r.L; $ht = $r.B - $r.T
  $wall = [DateTimeOffset]::Now.ToUnixTimeMilliseconds(); $hung = [G61]::IsHungAppWindow($h); $min = [G61]::IsIconic($h); $title = ([G61]::Title($h) -replace ',', ' ') -replace [regex]::Escape($env:USERNAME), '<user>'
  $f = ""
  if ($w -gt 50 -and $ht -gt 50 -and -not $min) {
    try { $bmp = New-Object System.Drawing.Bitmap $w, $ht; $g = [System.Drawing.Graphics]::FromImage($bmp); $g.CopyFromScreen($r.L, $r.T, 0, 0, $bmp.Size); $f = "{0:0000}_{1}.png" -f $n, $wall; $bmp.Save("$out\$f", [System.Drawing.Imaging.ImageFormat]::Png); $g.Dispose(); $bmp.Dispose() } catch { $f = "ERR" }
  }
  "$wall,$f,$hung,$min,$title,$w,$ht" | Add-Content $idx -Encoding utf8
  return $true
}
function Phase($p, $name, $secs, $stopFile) {
  $out = "$dir\$tag\$name"; New-Item -ItemType Directory -Force $out | Out-Null
  $idx = "$out\index.csv"; "wall_ms,file,hung,minimized,title,width,height" | Set-Content $idx -Encoding utf8
  $t0 = Get-Date; $n = 0
  while (((Get-Date) - $t0).TotalSeconds -lt $secs) {
    if ($stopFile -and (Test-Path $stopFile)) { Remove-Item $stopFile -Force -ErrorAction SilentlyContinue; break }
    if ($p.HasExited) { break }
    $s0 = Get-Date; [void](Shoot $p $out $n $idx); $n++
    $left = 300 - ((Get-Date) - $s0).TotalMilliseconds; if ($left -gt 0) { Start-Sleep -Milliseconds ([int]$left) }
  }
}
# wait for this run's Unity and its main window
$p = $null; $w0 = Get-Date
while (-not $p -and ((Get-Date) - $w0).TotalSeconds -lt 180) { $p = Find-Unity; if (-not $p) { Start-Sleep -Milliseconds 200 } }
if (-not $p) { "no Unity" | Set-Content "$dir\$tag.none"; exit }
while ($p.MainWindowHandle -eq [IntPtr]::Zero -and -not $p.HasExited) { Start-Sleep -Milliseconds 200; $p.Refresh() }
Phase $p "first" 400 "$dir\${tag}_first.stop"
while (-not $p.HasExited) {
  foreach ($ph in @(@('death', 90), @('altr', 45), @('second', 60))) {
    $a = "$dir\${tag}_$($ph[0]).arm"
    if (Test-Path $a) { Remove-Item $a -Force -ErrorAction SilentlyContinue; Phase $p $ph[0] $ph[1] $null }
  }
  Start-Sleep -Milliseconds 100
}
