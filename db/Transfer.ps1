param([Parameter(Mandatory)][ValidateSet('Backup','Restore')][string]$Action,[Parameter(Mandatory)][string]$File,[string]$Server='.\SQLEXPRESS')
$ErrorActionPreference='Stop'
# Đường dẫn do dịch vụ SQL Server đọc, trên máy chủ SQL đang sử dụng.
if(![IO.Path]::IsPathFullyQualified($File) -or [IO.Path]::GetExtension($File) -ne '.bak'){throw 'Cần đường dẫn tuyệt đối .bak'}
$cfg=New-Object System.Data.SqlClient.SqlConnectionStringBuilder
$cfg['Data Source']=$Server
$cfg['Integrated Security']=$true
$cfg['Initial Catalog']='master'
$c=New-Object System.Data.SqlClient.SqlConnection $cfg.ConnectionString
$c.Open()
try{
 $cmd=$c.CreateCommand()
 $cmd.CommandTimeout=300
 [void]$cmd.Parameters.Add('@file',[Data.SqlDbType]::NVarChar,4000)
 $cmd.Parameters['@file'].Value=$File
 if($Action -eq 'Backup'){
  $cmd.CommandText="DECLARE @exist int; EXEC master.dbo.xp_fileexist @file,@exist OUT;
   IF @exist=1 THROW 51000,N'Chọn tên tệp mới.',1;
   BACKUP DATABASE PhanCongGiangDay_Final TO DISK=@file WITH COPY_ONLY,CHECKSUM;
   RESTORE VERIFYONLY FROM DISK=@file WITH CHECKSUM;"
 }else{
  $cmd.CommandText="IF DB_ID('PhanCongGiangDay_Final') IS NOT NULL THROW 51000,N'CSDL B đã tồn tại.',1;
   DECLARE @mdf nvarchar(4000)=CONVERT(nvarchar(3900),SERVERPROPERTY('InstanceDefaultDataPath'))+'PhanCongGiangDay_Final.mdf',
   @ldf nvarchar(4000)=CONVERT(nvarchar(3900),SERVERPROPERTY('InstanceDefaultLogPath'))+'PhanCongGiangDay_Final_log.ldf';
   RESTORE VERIFYONLY FROM DISK=@file WITH CHECKSUM;
   RESTORE DATABASE PhanCongGiangDay_Final FROM DISK=@file WITH MOVE 'PhanCongGiangDay_Final' TO @mdf,MOVE 'PhanCongGiangDay_Final_log' TO @ldf,CHECKSUM;"
 }
 [void]$cmd.ExecuteNonQuery()
}finally{$c.Dispose()}
