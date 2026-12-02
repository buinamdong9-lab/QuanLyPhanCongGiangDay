[CmdletBinding()]
param(
    [string]$Server = '.\SQLEXPRESS',
    [string]$Database = 'PhanCongGiangDay',
    [switch]$CreateIfMissing,
    [switch]$WithSeed
)

$ErrorActionPreference = 'Stop'

$dbRoot = $PSScriptRoot
$migrationsDir = Join-Path $dbRoot 'Migrations'
$proceduresDir = Join-Path $dbRoot 'Procedures'
$seedsDir = Join-Path $dbRoot 'Seeds'

function Invoke-SqlFile {
    param(
        [Parameter(Mandatory = $true)][string]$FilePath,
        [Parameter(Mandatory = $true)][string]$TargetDatabase
    )
    if (-not (Test-Path -LiteralPath $FilePath)) {
        throw "Không tìm thấy tệp SQL: $FilePath"
    }
    $rel = $FilePath.Replace($dbRoot + '\', '')
    Write-Host "  [SQL] $rel" -ForegroundColor Cyan
    & sqlcmd -S $Server -d $TargetDatabase -E -C -f 65001 -b -i $FilePath
    if ($LASTEXITCODE -ne 0) {
        throw "Thực thi thất bại (ExitCode=$LASTEXITCODE): $rel"
    }
}

Write-Host "=== MTA-TMS Database Setup ===" -ForegroundColor Green
Write-Host "Server   : $Server"
Write-Host "Database : $Database"

if ($CreateIfMissing) {
    $safeDb = $Database.Replace(']', ']]')
    $escapedLiteral = $Database.Replace("'", "''")
    $createSql = "IF DB_ID(N'$escapedLiteral') IS NULL CREATE DATABASE [$safeDb];"
    Write-Host "[0/3] Kiểm tra / tạo database [$Database]..." -ForegroundColor Yellow
    & sqlcmd -S $Server -d master -E -C -f 65001 -b -Q $createSql
    if ($LASTEXITCODE -ne 0) {
        throw "Không thể tạo database [$Database] (ExitCode=$LASTEXITCODE)."
    }
}

Write-Host "[1/3] Chạy Migrations (000..006)..." -ForegroundColor Yellow
$migrations = Get-ChildItem -LiteralPath $migrationsDir -Filter '*.sql' | Sort-Object Name
foreach ($file in $migrations) {
    Invoke-SqlFile -FilePath $file.FullName -TargetDatabase $Database
}

Write-Host "[2/3] Nạp toàn bộ Stored Procedures..." -ForegroundColor Yellow
$orderedProcedures = @(
    'Khoa.sql',
    'BoMon.sql',
    'MonHoc.sql',
    'GiaoVien.sql',
    'HocKy.sql',
    'PhongHoc.sql',
    'LopChuyenNganh.sql',
    'LopHocPhan.sql',
    'ThongKe.sql',
    'ThongKeBaoCao.sql',
    'TraCuuPhanCong.sql',
    'PhanCongTruyVan.sql',
    'PhanCong.sql',
    'PhanCongDuyet.sql',
    'LichTruyVan.sql',
    'Lich.sql',
    'LichTraCuuTuan.sql',
    'ThoiKhoaBieu.sql',
    'MauTkbHocVien.sql',
    'BaoCaoTongHop.sql',
    'GoiYDaoTao.sql',
    'NguoiDungTruyVan.sql',
    'NguoiDung.sql',
    'NhatKyHeThong.sql',
    'ToanVen.sql',
    'ToanVenDaoTao.sql'
)

$applied = [System.Collections.Generic.HashSet[string]]::new([System.StringComparer]::OrdinalIgnoreCase)
foreach ($name in $orderedProcedures) {
    $path = Join-Path $proceduresDir $name
    if (Test-Path -LiteralPath $path) {
        Invoke-SqlFile -FilePath $path -TargetDatabase $Database
        [void]$applied.Add($name)
    }
}

# Bảo đảm không bỏ sót procedure mới bổ sung ngoài danh sách ưu tiên
Get-ChildItem -LiteralPath $proceduresDir -Filter '*.sql' | Sort-Object Name | ForEach-Object {
    if (-not $applied.Contains($_.Name)) {
        Invoke-SqlFile -FilePath $_.FullName -TargetDatabase $Database
    }
}

if ($WithSeed) {
    Write-Host "[3/3] Nạp dữ liệu mẫu Seeds (000..010)..." -ForegroundColor Yellow
    $seeds = Get-ChildItem -LiteralPath $seedsDir -Filter '*.sql' | Sort-Object Name
    foreach ($file in $seeds) {
        Invoke-SqlFile -FilePath $file.FullName -TargetDatabase $Database
    }
} else {
    Write-Host "[3/3] Bỏ qua Seeds (thêm tham số -WithSeed nếu cần nạp dữ liệu mẫu)." -ForegroundColor DarkGray
}

Write-Host "Hoàn tất dựng cơ sở dữ liệu [$Database] trên [$Server]." -ForegroundColor Green
