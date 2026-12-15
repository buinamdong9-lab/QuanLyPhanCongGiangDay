$docxPath = "D:\QuanLiPhanCongGD\QuanLyPhanCongGiangDay\BaoCao_HoanThien\Nhom8_BaoCaoCSDL_HoanChinh.docx"
$pdfPath  = "D:\QuanLiPhanCongGD\QuanLyPhanCongGiangDay\BaoCao_HoanThien\Nhom8_BaoCaoCSDL_HoanChinh.pdf"

$word = New-Object -ComObject Word.Application
$word.Visible = $false
$word.DisplayAlerts = 0

try {
    $doc = $word.Documents.Open($docxPath)
    $doc.Repaginate()
    foreach ($toc in $doc.TablesOfContents) {
        $toc.Update()
    }
    $doc.Fields.Update() | Out-Null
    $doc.Repaginate()
    foreach ($toc in $doc.TablesOfContents) {
        $toc.UpdatePageNumbers()
    }
    $doc.Save()
    $doc.ExportAsFixedFormat($pdfPath, 17) # 17 = wdExportFormatPDF
    Write-Output ("PDF exported successfully. Pages: " + $doc.ComputeStatistics(2)) # 2 = wdStatisticPages
    $doc.Close()
} finally {
    $word.Quit()
}
