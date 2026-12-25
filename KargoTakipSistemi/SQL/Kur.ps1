# Veritabanını kurar ve kurgusal operasyon verilerini yükler (01, 02, 04).
# Tekrar çalıştırmak güvenlidir: var olan kayıtlar silinmez, veriler ikinci kez eklenmez.
# -Yedek verilirse betikler yerine IzKargoDB.bak geri yüklenir. Var olan veritabanının üzerine yazılmaz.
param(
    [string]$Sunucu = '(localdb)\MSSQLLocalDB',
    [string]$Veritabani = 'IzKargoDB',
    [switch]$Yedek
)
$ErrorActionPreference = 'Stop'

$baglanti = New-Object System.Data.SqlClient.SqlConnection("Server=$Sunucu;Database=master;Integrated Security=True;Connect Timeout=60")
$baglanti.add_InfoMessage({ param($s, $e) if ($e.Errors[0].Number -ne 5701) { Write-Host "  $($e.Message)" } })
$baglanti.Open()
try {
    if ($Yedek) {
        $komut = $baglanti.CreateCommand()
        $komut.CommandTimeout = 180
        $komut.CommandText = @'
IF DB_ID(@ad) IS NOT NULL THROW 51200, N'Bu adda bir veritabanı zaten var. Yedek üzerine yazılmadı.', 1;
DECLARE @veri nvarchar(400) = CONVERT(nvarchar(300), SERVERPROPERTY('InstanceDefaultDataPath')) + @ad + N'.mdf',
        @gunluk nvarchar(400) = CONVERT(nvarchar(300), SERVERPROPERTY('InstanceDefaultLogPath')) + @ad + N'_log.ldf';
RESTORE DATABASE @ad FROM DISK = @dosya WITH MOVE N'IzKargoDB' TO @veri, MOVE N'IzKargoDB_log' TO @gunluk;
'@
        [void]$komut.Parameters.AddWithValue('@ad', $Veritabani)
        [void]$komut.Parameters.AddWithValue('@dosya', (Join-Path $PSScriptRoot 'IzKargoDB.bak'))
        [void]$komut.ExecuteNonQuery()
        Write-Host 'Yedek geri yüklendi.'
        return
    }
    foreach ($dosya in '01_Sema.sql', '02_OrnekVeriler.sql', '04_SentetikVeriler.sql') {
        Write-Host $dosya
        $metin = [IO.File]::ReadAllText((Join-Path $PSScriptRoot $dosya), [Text.Encoding]::UTF8).Replace('IzKargoDB', $Veritabani)
        foreach ($parca in [regex]::Split($metin, '(?im)^\s*GO\s*$')) {
            if (-not $parca.Trim()) { continue }
            $komut = $baglanti.CreateCommand()
            $komut.CommandTimeout = 180
            $komut.CommandText = $parca
            [void]$komut.ExecuteNonQuery()
        }
    }
    Write-Host 'Veritabanı hazır.'
}
finally {
    $baglanti.Close()
}
