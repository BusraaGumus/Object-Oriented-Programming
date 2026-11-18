-- İz Kargo / 01 • SQL Server 2016 SP1 ve üzeri. SSMS'te dosyanın tamamını yürütün.
USE master;
GO
IF DB_ID(N'IzKargoDB') IS NULL
    EXEC(N'CREATE DATABASE IzKargoDB');
GO
USE IzKargoDB;
GO
SET XACT_ABORT ON;
BEGIN TRANSACTION;

IF OBJECT_ID(N'dbo.Subeler', N'U') IS NULL
    CREATE TABLE dbo.Subeler (
        SubeId int IDENTITY(1,1) CONSTRAINT PK_Subeler PRIMARY KEY,
        Kod varchar(6) NOT NULL CONSTRAINT UQ_Subeler_Kod UNIQUE,
        SubeAdi nvarchar(70) NOT NULL,
        Il nvarchar(40) NOT NULL,
        Ilce nvarchar(50) NOT NULL,
        Adres nvarchar(200) NOT NULL,
        CONSTRAINT CK_Subeler_Ad CHECK (LEN(LTRIM(RTRIM(SubeAdi))) > 0)
    );

IF OBJECT_ID(N'dbo.Musteriler', N'U') IS NULL
    CREATE TABLE dbo.Musteriler (
        MusteriId int IDENTITY(1,1) CONSTRAINT PK_Musteriler PRIMARY KEY,
        AdSoyad nvarchar(100) NOT NULL,
        Telefon varchar(11) NOT NULL,
        Adres nvarchar(250) NULL,
        Eposta nvarchar(150) NULL,
        CONSTRAINT CK_Musteriler_Ad CHECK (LEN(LTRIM(RTRIM(AdSoyad))) > 0),
        CONSTRAINT CK_Musteriler_Tel CHECK (LEN(Telefon)=11 AND Telefon LIKE '05%' AND Telefon NOT LIKE '%[^0-9]%')
    );

IF OBJECT_ID(N'dbo.Kuryeler', N'U') IS NULL
    CREATE TABLE dbo.Kuryeler (
        KuryeId int IDENTITY(1,1) CONSTRAINT PK_Kuryeler PRIMARY KEY,
        SubeId int NOT NULL CONSTRAINT FK_Kuryeler_Sube REFERENCES dbo.Subeler(SubeId),
        AdSoyad nvarchar(100) NOT NULL,
        SicilNo varchar(12) NOT NULL CONSTRAINT UQ_Kuryeler_Sicil UNIQUE,
        CONSTRAINT CK_Kuryeler_Ad CHECK (LEN(LTRIM(RTRIM(AdSoyad))) > 0)
    );

IF OBJECT_ID(N'dbo.Gonderiler', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Gonderiler (
        GonderiId int IDENTITY(1,1) CONSTRAINT PK_Gonderiler PRIMARY KEY,
        TakipNo varchar(20) NOT NULL CONSTRAINT UQ_Gonderiler_TakipNo UNIQUE,
        GondericiId int NOT NULL CONSTRAINT FK_Gonderiler_Gonderici REFERENCES dbo.Musteriler(MusteriId),
        AliciId int NOT NULL CONSTRAINT FK_Gonderiler_Alici REFERENCES dbo.Musteriler(MusteriId),
        CikisSubeId int NOT NULL CONSTRAINT FK_Gonderiler_Cikis REFERENCES dbo.Subeler(SubeId),
        VarisSubeId int NOT NULL CONSTRAINT FK_Gonderiler_Varis REFERENCES dbo.Subeler(SubeId),
        KuryeId int NULL CONSTRAINT FK_Gonderiler_Kurye REFERENCES dbo.Kuryeler(KuryeId),
        Tur nvarchar(10) NOT NULL,
        AgirlikKg decimal(9,3) NOT NULL,
        EnCm decimal(7,2) NULL,
        BoyCm decimal(7,2) NULL,
        YukseklikCm decimal(7,2) NULL,
        Desi AS CAST(EnCm * BoyCm * YukseklikCm / 3000.0 AS decimal(16,3)) PERSISTED,
        Ucret decimal(12,2) NOT NULL,
        KabulZamani datetime2(0) NOT NULL DEFAULT SYSDATETIME(),
        TeslimAdresi nvarchar(250) NOT NULL,
        CONSTRAINT CK_Gonderiler_Tur CHECK (Tur IN (N'Zarf',N'Paket',N'Koli')),
        CONSTRAINT CK_Gonderiler_Deger CHECK (AgirlikKg > 0 AND Ucret >= 0 AND LEN(LTRIM(RTRIM(TakipNo))) > 0 AND LEN(LTRIM(RTRIM(TeslimAdresi))) > 0),
        CONSTRAINT CK_Gonderiler_Olcu CHECK (
            (Tur <> N'Koli' AND EnCm IS NULL AND BoyCm IS NULL AND YukseklikCm IS NULL)
            OR (EnCm IS NOT NULL AND BoyCm IS NOT NULL AND YukseklikCm IS NOT NULL
                AND EnCm > 0 AND BoyCm > 0 AND YukseklikCm > 0))
    );
    CREATE INDEX IX_Gonderiler_SubeGun ON dbo.Gonderiler(CikisSubeId, KabulZamani) INCLUDE(Ucret);
END;

IF OBJECT_ID(N'dbo.TakipKayitlari', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.TakipKayitlari (
        TakipKaydiId int IDENTITY(1,1) CONSTRAINT PK_TakipKayitlari PRIMARY KEY,
        GonderiId int NOT NULL CONSTRAINT FK_Takip_Gonderi REFERENCES dbo.Gonderiler(GonderiId),
        SubeId int NOT NULL CONSTRAINT FK_Takip_Sube REFERENCES dbo.Subeler(SubeId),
        Durum nvarchar(20) NOT NULL,
        OlayZamani datetime2(0) NOT NULL DEFAULT SYSDATETIME(),
        Aciklama nvarchar(200) NULL,
        CONSTRAINT CK_Takip_Durum CHECK (Durum IN (N'Hazırlanıyor', N'Yolda', N'Teslim Edildi')),
        CONSTRAINT UQ_Takip_Adim UNIQUE(GonderiId, Durum)
    );
    CREATE INDEX IX_Takip_Son ON dbo.TakipKayitlari(GonderiId, OlayZamani DESC, TakipKaydiId DESC) INCLUDE (Durum);
END;
COMMIT TRANSACTION;
GO

-- Aynı gönderinin güncel durumu için tek kaynak, en son hareketidir.
CREATE OR ALTER VIEW dbo.vw_GonderiDurumlari AS
SELECT g.*, son.Durum, son.OlayZamani AS SonHareket
FROM dbo.Gonderiler AS g
OUTER APPLY (
    SELECT TOP (1) t.Durum, t.OlayZamani FROM dbo.TakipKayitlari AS t
    WHERE t.GonderiId = g.GonderiId
    ORDER BY t.OlayZamani DESC, t.TakipKaydiId DESC
) AS son;
GO

-- Önceki hareketi atlamak veya teslimden sonra geçmişi değiştirmek engellenir.
CREATE OR ALTER TRIGGER dbo.TR_Takip_Akis ON dbo.TakipKayitlari
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS(SELECT 1 FROM deleted)
        THROW 51001, N'Takip geçmişi yalnızca yeni kayıt eklenerek ilerletilir.', 1;
    IF EXISTS (
        SELECT 1 FROM inserted AS i
        INNER JOIN dbo.Gonderiler AS g WITH (UPDLOCK, HOLDLOCK) ON g.GonderiId = i.GonderiId
        LEFT JOIN dbo.TakipKayitlari AS onceki ON onceki.GonderiId = i.GonderiId
            AND onceki.Durum = CASE i.Durum WHEN N'Yolda' THEN N'Hazırlanıyor' WHEN N'Teslim Edildi' THEN N'Yolda' END
        WHERE i.OlayZamani < g.KabulZamani
           OR (i.Durum <> N'Hazırlanıyor' AND (onceki.TakipKaydiId IS NULL OR onceki.OlayZamani >= i.OlayZamani))
           OR (i.Durum = N'Hazırlanıyor' AND i.SubeId <> g.CikisSubeId)
           OR (i.Durum = N'Teslim Edildi' AND (g.KuryeId IS NULL OR i.SubeId <> g.VarisSubeId))
    )
        THROW 51002, N'Gönderinin durumu, zamanı, kuryesi veya şubesi teslim akışına uymuyor.', 1;
END;
GO