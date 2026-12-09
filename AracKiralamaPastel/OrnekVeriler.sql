-- Bu dosyayı AracKiralamaDB veritabanına bağlı bir sorgu penceresinde çalıştırın.
SET XACT_ABORT ON;
BEGIN TRANSACTION;

-- Adlar kurgusaldır; numaralar gösterim amacıyla maskelenmiştir.
DECLARE @Musteriler TABLE (No nchar(2) PRIMARY KEY, Model nvarchar(50), AdSoyad nvarchar(100), Telefon nvarchar(20));
INSERT @Musteriler (No, Model, AdSoyad, Telefon)
VALUES (N'01', N'320i M Sport',      N'Ceren Aydemir', N'+90 532 *** ** 41'),
       (N'02', N'XC60 B5',           N'Mert Arslan',   N'+90 505 *** ** 82'),
       (N'03', N'A5 Sportback',      N'Ece Karaca',    N'+90 542 *** ** 16'),
       (N'04', N'Model 3 Long Range',N'Derya Erdem',   N'+90 534 *** ** 73'),
       (N'05', N'Passat Variant',    N'Can Yalçın',    N'+90 555 *** ** 29');


-- Var olan bir filoya veya kiralama geçmişine örnek kayıt eklenmez.
IF NOT EXISTS (SELECT 1 FROM dbo.Araclar WITH (TABLOCKX, HOLDLOCK))
   AND NOT EXISTS (SELECT 1 FROM dbo.Kiralamalar WITH (TABLOCKX, HOLDLOCK))
BEGIN
    DECLARE @Araclar TABLE (AracId int NOT NULL, Model nvarchar(50) NOT NULL);
    DECLARE @Bugun date = CONVERT(date, SYSDATETIME());

    INSERT dbo.Araclar (Marka, Model, Renk, UretimYili, GunlukUcret, KapiSayisi, YakitTuru, VitesTuru, Durum)
    OUTPUT inserted.AracId, inserted.Model INTO @Araclar
    VALUES
        (N'BMW',        N'320i M Sport',           N'Füme',        2024, 4200, 4, N'Benzin',   N'Otomatik', N'Kirada'),
        (N'Mercedes',   N'C 200 AMG',              N'Siyah',       2025, 4750, 4, N'Benzin',   N'Otomatik', N'Müsait'),
        (N'Audi',       N'A5 Sportback',           N'Gümüş',       2024, 4650, 5, N'Benzin',   N'Otomatik', N'Müsait'),
        (N'Volvo',      N'XC60 B5',                N'Beyaz',       2025, 4950, 5, N'Benzin',   N'Otomatik', N'Kirada'),
        (N'Lexus',      N'NX 350h',                N'Gece Mavisi', 2025, 5100, 5, N'Hibrit',   N'Otomatik', N'Müsait'),
        (N'CUPRA',      N'Formentor VZ',           N'Bakır Gri',   2024, 3400, 5, N'Benzin',   N'Otomatik', N'Müsait'),
        (N'Tesla',      N'Model 3 Long Range',     N'İnci Beyazı', 2025, 3900, 4, N'Elektrik', N'Otomatik', N'Müsait'),
        (N'Volkswagen', N'Passat Variant',         N'Lacivert',    2024, 2950, 5, N'Dizel',    N'Otomatik', N'Müsait'),
        (N'Škoda',      N'Superb Sportline',       N'Grafit',      2025, 3200, 5, N'Dizel',    N'Otomatik', N'Müsait');

    INSERT dbo.Kiralamalar (AracId, MusteriAdSoyad, Telefon, BaslangicTarihi, GunSayisi, ToplamUcret, TeslimDurumu)
    SELECT a.AracId, m.AdSoyad, m.Telefon,
           DATEADD(day, v.GunFarki, @Bugun), v.GunSayisi, v.Toplam, v.Durum
    FROM (VALUES
        (N'320i M Sport',       N'01',   0, 3, 12600.00, N'Kirada'),
        (N'XC60 B5',            N'02',  -1, 2,  9900.00, N'Kirada'),
        (N'A5 Sportback',       N'03',  -5, 3, 13950.00, N'Teslim Edildi'),
        (N'Model 3 Long Range', N'04', -12, 8, 26676.00, N'Teslim Edildi'),
        (N'Passat Variant',     N'05',  -3, 2,  5900.00, N'Teslim Edildi')
    ) v(Model, No, GunFarki, GunSayisi, Toplam, Durum)
    INNER JOIN @Araclar a ON a.Model = v.Model
    INNER JOIN @Musteriler m ON m.No = v.No AND m.Model = a.Model;
END;

-- Önceki sürümün kimliği doğrulanan yer tutucu kayıtlarını yerinde güncelle.
UPDATE k
SET MusteriAdSoyad = m.AdSoyad, Telefon = m.Telefon
FROM dbo.Kiralamalar k
INNER JOIN dbo.Araclar a ON a.AracId = k.AracId
INNER JOIN @Musteriler m ON m.Model = a.Model
WHERE k.MusteriAdSoyad = CONCAT(N'Örnek Müşteri ', m.No) AND k.Telefon = N'0000000000';

COMMIT TRANSACTION;
GO