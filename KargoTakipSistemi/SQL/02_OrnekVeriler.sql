-- İz Kargo / 02 • Yalnızca beş tablosu da boş olan şemaya başlangıç verisi ekler.
USE IzKargoDB;
GO
SET XACT_ABORT ON;
SET NOCOUNT ON;
BEGIN TRANSACTION;

IF EXISTS (SELECT 1 FROM dbo.Subeler WITH (TABLOCKX,HOLDLOCK))
    OR EXISTS (SELECT 1 FROM dbo.Musteriler)
    OR EXISTS (SELECT 1 FROM dbo.Kuryeler)
    OR EXISTS (SELECT 1 FROM dbo.Gonderiler)
    OR EXISTS (SELECT 1 FROM dbo.TakipKayitlari)
BEGIN
    COMMIT TRANSACTION;
    PRINT N'Var olan veriler korundu. Örnekler yeniden eklenmedi.';
    RETURN;
END;

INSERT dbo.Subeler (Kod, SubeAdi, Il, Ilce, Adres) VALUES
('KDY', N'Kadıköy', N'İstanbul', N'Kadıköy', N'Caferağa Mah. Rıhtım Cad. No. 16'),
('CNK', N'Çankaya', N'Ankara', N'Çankaya', N'Kavaklıdere Mah. Menekşe Sok. No. 24'),
('BRN', N'Bornova', N'İzmir', N'Bornova', N'Kazımdirik Mah. 178. Sok. No. 7'),
('NFR', N'Nilüfer', N'Bursa', N'Nilüfer', N'İhsaniye Mah. Çınar Cad. No. 35');

-- Kurgusal kişiler. Telefon ve e-posta yalnızca test amaçlıdır.
DECLARE @Musteriler TABLE (Sira int PRIMARY KEY, AdSoyad nvarchar(100), Telefon varchar(11), Adres nvarchar(250), Eposta nvarchar(150));
INSERT @Musteriler VALUES
(1, N'Elif Sönmez',   '05000001024', N'Moda Cad. No. 18, Kadıköy / İstanbul', 'elif.sonmez@example.com'),
(2, N'Kerem Öztürk',  '05000002183', N'Kavaklıdere Mah. Gül Sok. No. 8, Çankaya / Ankara', 'kerem.ozturk@example.com'),
(3, N'Dilara Tan',    '05000003462', N'Erzene Mah. 52. Sok. No. 19, Bornova / İzmir', 'dilara.tan@example.com'),
(4, N'Bora Karaca',   '05000004615', N'Fenerbahçe Mah. Park Sok. No. 4, Kadıköy / İstanbul', 'bora.karaca@example.com'),
(5, N'Selin Aydın',   '05000005897', N'Barış Mah. Lale Cad. No. 27, Nilüfer / Bursa', 'selin.aydin@example.com'),
(6, N'Emir Kaplan',   '05000006129', N'Ayrancı Mah. Vadi Sok. No. 11, Çankaya / Ankara', 'emir.kaplan@example.com');

INSERT dbo.Musteriler (AdSoyad, Telefon, Adres, Eposta)
SELECT AdSoyad, Telefon, Adres, Eposta FROM @Musteriler;

INSERT dbo.Kuryeler (SubeId, AdSoyad, SicilNo)
SELECT s.SubeId, k.AdSoyad, k.Sicil
FROM (VALUES ('KDY', N'Efe Ilgaz','K-101'), ('CNK', N'Deniz Kurt','K-102'),
             ('BRN', N'İrem Çelik','K-103'), ('NFR', N'Arda Ekin','K-104')) k(Kod,AdSoyad,Sicil)
JOIN dbo.Subeler s ON s.Kod = k.Kod;

DECLARE @Plan TABLE (
    TakipNo varchar(20) PRIMARY KEY, Cikis varchar(6), Varis varchar(6), Gonderen int, Alan int,
    Tur nvarchar(10), Kg decimal(9,3), En decimal(7,2), Boy decimal(7,2), Yukseklik decimal(7,2),
    Kabul datetime2(0), Adim tinyint
);
INSERT @Plan VALUES
    ('IZ26120001', 'KDY', 'CNK', 1, 2, N'Koli', 4.8, 40, 30, 20, '2026-12-14T08:20:00', 3),
    ('IZ26120002', 'CNK', 'BRN', 2, 3, N'Zarf', 0.12, NULL, NULL, NULL, '2026-12-14T10:05:00', 2),
    ('IZ26120003', 'BRN', 'KDY', 3, 4, N'Paket', 1.6, NULL, NULL, NULL, '2026-12-14T11:30:00', 1),
    ('IZ26120004', 'KDY', 'NFR', 4, 5, N'Koli', 2.35, 30, 25, 20, '2026-12-14T14:15:00', 2),
    ('IZ26120005', 'NFR', 'CNK', 5, 6, N'Paket', 3.5, NULL, NULL, NULL, '2026-12-15T08:40:00', 3),
    ('IZ26120006', 'CNK', 'KDY', 6, 1, N'Zarf', 0.08, NULL, NULL, NULL, '2026-12-15T10:35:00', 1),
    ('IZ26120007', 'KDY', 'BRN', 1, 3, N'Paket', 2.8, NULL, NULL, NULL, '2026-12-15T12:15:00', 2),
    ('IZ26120008', 'CNK', 'KDY', 2, 4, N'Koli', 3.7, 45, 30, 20, '2026-12-15T15:25:00', 1),
    ('IZ26120009', 'BRN', 'NFR', 3, 5, N'Zarf', 0.19, NULL, NULL, NULL, '2026-12-16T08:10:00', 3),
    ('IZ26120010', 'KDY', 'CNK', 4, 6, N'Koli', 6.2, 50, 40, 30, '2026-12-16T09:35:00', 3),
    ('IZ26120011', 'NFR', 'KDY', 5, 1, N'Zarf', 0.15, NULL, NULL, NULL, '2026-12-16T12:50:00', 1),
    ('IZ26120012', 'CNK', 'BRN', 6, 3, N'Paket', 2.4, NULL, NULL, NULL, '2026-12-16T14:20:00', 2);

-- Örnek tarife: zarf 65 TL, paket 45 TL/kg, koli 25 TL/desi. Ücret kabul anındaki tutardır.
INSERT dbo.Gonderiler (TakipNo,GondericiId,AliciId,CikisSubeId,VarisSubeId,KuryeId,Tur,AgirlikKg,
    EnCm,BoyCm,YukseklikCm,Ucret,KabulZamani,TeslimAdresi)
SELECT p.TakipNo, m1.MusteriId, m2.MusteriId, c.SubeId, v.SubeId,
    CASE WHEN p.Adim >= 2 THEN k.KuryeId END, p.Tur, p.Kg, p.En, p.Boy, p.Yukseklik,
    CASE p.Tur WHEN N'Zarf' THEN 65 WHEN N'Paket' THEN p.Kg*45
        ELSE p.En*p.Boy*p.Yukseklik/3000.0*25 END, p.Kabul, m2.Adres
FROM @Plan p
JOIN @Musteriler a ON a.Sira=p.Gonderen
JOIN @Musteriler b ON b.Sira=p.Alan
JOIN dbo.Musteriler m1 ON m1.Eposta=a.Eposta
JOIN dbo.Musteriler m2 ON m2.Eposta=b.Eposta
JOIN dbo.Subeler c ON c.Kod=p.Cikis
JOIN dbo.Subeler v ON v.Kod=p.Varis
JOIN dbo.Kuryeler k ON k.SubeId=v.SubeId;

INSERT dbo.TakipKayitlari (GonderiId,SubeId,Durum,OlayZamani,Aciklama)
SELECT g.GonderiId, g.CikisSubeId, N'Hazırlanıyor', g.KabulZamani, N'Şubede kabul edildi.'
FROM dbo.Gonderiler g JOIN @Plan p ON p.TakipNo=g.TakipNo;

INSERT dbo.TakipKayitlari (GonderiId,SubeId,Durum,OlayZamani,Aciklama)
SELECT g.GonderiId, g.CikisSubeId, N'Yolda', DATEADD(minute,50,g.KabulZamani), N'Araç çıkışı yapıldı.'
FROM dbo.Gonderiler g JOIN @Plan p ON p.TakipNo=g.TakipNo WHERE p.Adim>=2;

INSERT dbo.TakipKayitlari (GonderiId,SubeId,Durum,OlayZamani,Aciklama)
SELECT g.GonderiId, g.VarisSubeId, N'Teslim Edildi', DATEADD(minute,565,g.KabulZamani), N'Alıcıya teslim edildi.'
FROM dbo.Gonderiler g JOIN @Plan p ON p.TakipNo=g.TakipNo WHERE p.Adim=3;

IF (SELECT COUNT(*) FROM dbo.Gonderiler) <> 12 OR (SELECT COUNT(*) FROM dbo.TakipKayitlari) <> 24
    THROW 51003, N'Örnek veri sayıları beklenenden farklı. İşlem iptal edildi.', 1;
COMMIT TRANSACTION;
GO