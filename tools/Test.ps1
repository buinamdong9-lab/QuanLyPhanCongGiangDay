$ErrorActionPreference='Stop'
Push-Location "$PSScriptRoot/.."
try{
 $test='QuanLyPhanCongGiangDay.Tests'
 if(Test-Path "$env:TEMP/n8Bpy/pyodbc*.pyd"){$env:PYTHONPATH="$env:TEMP/n8Bpy;$env:PYTHONPATH"}
 dotnet build -m:1 -c Release
 if($LASTEXITCODE){throw 'Build failed'}
 dotnet test $test -c Release --no-build --logger 'trx;LogFileName=Final.trx' --results-directory docs | Tee-Object docs/Final.txt
 if($LASTEXITCODE){throw 'xUnit failed'}
 dotnet run --project tools/Preview -c Release -- --e2e | Tee-Object docs/Integration.txt
 if($LASTEXITCODE){throw 'Integration failed'}
 py tools/kiemtra.py | Tee-Object docs/KiemTraB.txt
 if($LASTEXITCODE){throw 'B01-B19 failed'}
 py tools/kiemtra_phieu.py | Tee-Object docs/TestPhieu.txt
 if($LASTEXITCODE){throw 'Phieu failed'}
 $target=(Resolve-Path docs).Path
 Push-Location 'QuanLyPhanCongGiangDay/Database'
 try{
  foreach($file in Get-ChildItem Tests/*.sql){
   sqlcmd -I -S .\SQLEXPRESS -C -E -d PhanCongGiangDay_Final_Test -f 65001 -b -i $file.FullName |Tee-Object "$target/$($file.Name).txt"
   if($LASTEXITCODE){throw $file.Name}
  }
 }finally{Pop-Location}
}finally{Pop-Location}
