-- İz Kargo / 03 • Boş şemaya örnek veri yüklendikten hemen sonra çalıştırın.
-- Bu betik salt okunurdur. Başarısız koşullar hata numarasıyla durur.
USE IzKargoDB;
GO
SET NOCOUNT ON;
IF (SELECT COUNT(*) FROM dbo.Subeler) <> 4 OR (SELECT COUNT(*) FROM dbo.Musteriler) <> 6
    OR (SELECT COUNT(*) FROM dbo.Gonderiler) <> 12 OR (SELECT COUNT(*) FROM dbo.Kuryeler) <> 4
    OR (SELECT COUNT(*) FROM dbo.TakipKayitlari) <> 24
    THROW 51100, N'Başlangıç verisi beklenen adetlerle eşleşmiyor.', 1;

IF (SELECT COUNT(*) FROM sys.foreign_keys WHERE parent_object_id IN
    (OBJECT_ID('dbo.Kuryeler'),OBJECT_ID('dbo.Gonderiler'),OBJECT_ID('dbo.TakipKayitlari'))
    AND is_disabled = 0 AND is_not_trusted = 0) <> 8
    THROW 51101, N'Yabancı anahtarları kontrol edin.', 1;

IF (SELECT COUNT(DISTINCT Tur) FROM dbo.Gonderiler) <> 3
    OR EXISTS (SELECT Tur FROM dbo.Gonderiler GROUP BY Tur HAVING COUNT(*) <> 4)
    OR (SELECT COUNT(DISTINCT Durum) FROM dbo.vw_GonderiDurumlari) <> 3
    OR EXISTS (SELECT Durum FROM dbo.vw_GonderiDurumlari GROUP BY Durum HAVING COUNT(*) <> 4)
    THROW 51102, N'Tür veya durum dağılımı hatalı.', 1;

IF EXISTS (SELECT 1 FROM dbo.Gonderiler
    WHERE Ucret <> CASE Tur WHEN N'Zarf' THEN 65 WHEN N'Paket' THEN AgirlikKg*45 ELSE Desi*25 END)
    THROW 51103, N'Ücret ve ölçü uyuşmuyor.', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.vw_GonderiDurumlari WHERE TakipNo='IZ26120001'
    AND Durum=N'Teslim Edildi' AND Desi=8 AND Ucret=200 AND SonHareket='2026-12-14T17:45:00')
    THROW 51104, N'Örnek kolinin teslimi kontrol edilmeli.', 1;

IF EXISTS (SELECT 1 FROM dbo.vw_GonderiDurumlari g
    LEFT JOIN dbo.Kuryeler k ON g.KuryeId=k.KuryeId
    WHERE g.Durum IS NULL OR (g.Durum <> N'Hazırlanıyor' AND (k.KuryeId IS NULL OR k.SubeId <> g.VarisSubeId)))
    THROW 51105, N'Kurye ataması veya takip zinciri hatalı.', 1;

SELECT N'BAŞARILI' AS Sonuc, COUNT(*) AS GonderiSayisi, SUM(Ucret) AS KabulToplamiTL
FROM dbo.vw_GonderiDurumlari;

-- Örnek gönderinin zaman çizelgesi
SELECT g.TakipNo, t.OlayZamani, s.SubeAdi, t.Durum, t.Aciklama
FROM dbo.Gonderiler g JOIN dbo.TakipKayitlari t ON g.GonderiId=t.GonderiId
JOIN dbo.Subeler s ON t.SubeId=s.SubeId
WHERE g.TakipNo='IZ26120001' ORDER BY t.OlayZamani, t.TakipKaydiId;

-- Her gönderi yalnızca kabul edildiği şubenin günlük toplamına girer.
SELECT CONVERT(date,g.KabulZamani) AS Gun, s.SubeAdi, COUNT(*) AS Adet, SUM(g.Ucret) AS GelirTL
FROM dbo.Gonderiler g JOIN dbo.Subeler s ON g.CikisSubeId=s.SubeId
GROUP BY CONVERT(date,g.KabulZamani), s.SubeAdi ORDER BY Gun,s.SubeAdi;
GO