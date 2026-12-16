param([ValidateSet('PhanCongGiangDay_Final','PhanCongGiangDay_Final_Test')][string]$Database='PhanCongGiangDay_Final',[string]$Server='.\SQLEXPRESS',[switch]$Upgrade,[switch]$NoSeed)
$ErrorActionPreference='Stop'
function Open-BConnection($name){
 $cfg=New-Object System.Data.SqlClient.SqlConnectionStringBuilder
 $cfg['Data Source']=$Server
 $cfg['Initial Catalog']=$name
 $cfg['Integrated Security']=$true
 $dbConn=New-Object System.Data.SqlClient.SqlConnection $cfg.ConnectionString
 $dbConn.Open()
 return $dbConn
}
function Invoke-BSql($dbConn,$sql){
 $cmd=$dbConn.CreateCommand()
 $cmd.CommandTimeout=120
 $cmd.CommandText=$sql
 try{[void]$cmd.ExecuteNonQuery()}finally{$cmd.Dispose()}
}
if(!$Upgrade){
 $master=Open-BConnection master
 try{Invoke-BSql $master "CREATE DATABASE [$Database]"}finally{$master.Dispose()}
}
$conn=Open-BConnection $Database
try{
 if(!$Upgrade){Invoke-BSql $conn "IF EXISTS (SELECT 1 FROM sys.tables) THROW 51001,'Target must be empty',1;"}
 if($conn.Database -cne $Database){throw 'Wrong database'}
 Invoke-BSql $conn 'SET XACT_ABORT ON; SET ANSI_NULLS ON; SET ANSI_PADDING ON; SET ANSI_WARNINGS ON; SET ARITHABORT ON; SET QUOTED_IDENTIFIER ON; BEGIN TRAN'
 foreach($file in Get-ChildItem "$PSScriptRoot/*.sql" |Sort-Object Name){
  if($Upgrade -and $file.Name -notmatch '^(04|05|06|08)'){continue}
  if($Database -like '*_Test' -and $file.Name -match 'ZImport|Demo'){continue}
  if($Database -notlike '*_Test' -and $file.Name -match 'Seed'){continue}
  if($file.Name -like '09*' -and ($NoSeed -or $Upgrade)){continue}
  Write-Host $file.Name
  foreach($batch in ((Get-Content $file.FullName -Encoding utf8 -Raw) -split '(?im)^\s*GO\s*$')){
   if($batch.Trim()){Invoke-BSql $conn $batch}
  }
  if($file.Name -like '02_Phieu*'){
   foreach($table in 'KHOA','BOMON','GIAOVIEN','NGUOIDUNG','HOCKY','MONHOC','LOPCHUYENNGANH','LOPHOCPHAN','LHP_LCN','PHONGHOC'){
    $cmd=$conn.CreateCommand()
    $cmd.CommandText="select string_agg(quotename(name),',') from sys.columns where object_id=object_id('$table') and is_computed=0"
    $cols=$cmd.ExecuteScalar()
    Invoke-BSql $conn "INSERT dbo.$table ($cols) SELECT $cols FROM PhanCongGiangDay.dbo.$table"
   }
  }
 }
 Invoke-BSql $conn 'COMMIT'
}finally{$conn.Dispose()}
