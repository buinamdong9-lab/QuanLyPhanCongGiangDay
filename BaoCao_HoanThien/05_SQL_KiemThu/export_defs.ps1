$conn = New-Object System.Data.SqlClient.SqlConnection("Server=.\SQLEXPRESS;Database=PhanCongGiangDay;Integrated Security=True;TrustServerCertificate=True")
$conn.Open()
$cmd = $conn.CreateCommand()
$cmd.CommandText = @"
SELECT o.type, o.type_desc, o.name, m.definition
FROM sys.objects o
JOIN sys.sql_modules m ON o.object_id = m.object_id
WHERE o.type IN ('V','FN','IF','TF','P','TR')
  AND o.name NOT LIKE 'sp_%diagram%'
  AND o.name <> 'fn_diagramobjects'
ORDER BY o.type, o.name
"@
$rdr = $cmd.ExecuteReader()
$sb = New-Object System.Text.StringBuilder
while ($rdr.Read()) {
    [void]$sb.AppendLine("-- === " + $rdr["type_desc"] + ": dbo." + $rdr["name"] + " ===")
    [void]$sb.AppendLine($rdr["definition"].ToString())
    [void]$sb.AppendLine("GO")
    [void]$sb.AppendLine("")
}
$conn.Close()
$outPath = Join-Path (Get-Location) "BaoCao_HoanThien\05_SQL_KiemThu\03_All_Object_Definitions.sql"
[System.IO.File]::WriteAllText($outPath, $sb.ToString(), [System.Text.Encoding]::UTF8)
Write-Output ("Saved bytes: " + (Get-Item $outPath).Length)
