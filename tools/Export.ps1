$ErrorActionPreference='Stop'
$file=(Resolve-Path "$PSScriptRoot/../BaoCao/Nhom8_BaoCaoCSDL_B_Final_Phieu.docx").Path
$w=New-Object -ComObject Word.Application
$w.Visible=$false
$w.DisplayAlerts=0
try{
  $doc=$w.Documents.Open($file,$false,$false,$false)
  $doc.Repaginate()
  foreach($toc in $doc.TablesOfContents){$toc.Update()}
  $doc.Repaginate()
  foreach($toc in $doc.TablesOfContents){$toc.UpdatePageNumbers()}
  $doc.Save()
  $doc.ExportAsFixedFormat([io.path]::ChangeExtension($file,'.pdf'),17)
  $doc.ComputeStatistics(2)
}finally{if($doc){$doc.Close(0)};$w.Quit()}
