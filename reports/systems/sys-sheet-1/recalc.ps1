# opens the workbook in its own hidden Excel, counts it, saves it; optional: one tab as pdf
param([string]$File,[string]$PdfDir="")
$x=New-Object -ComObject Excel.Application; $x.Visible=$false; $x.DisplayAlerts=$false
try{ $b=$x.Workbooks.Open($File); $x.CalculateFull(); $b.Save()
 if($PdfDir){ foreach($s in $b.Worksheets){ $s.ExportAsFixedFormat(0,(Join-Path $PdfDir ("tab_"+$s.Index+".pdf"))) } }
 $b.Close($false)} finally{ $x.Quit(); [void][Runtime.InteropServices.Marshal]::ReleaseComObject($x) }
