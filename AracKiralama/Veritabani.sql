USE master;
GO
IF DB_ID(N'AracKiralamaDB') IS NULL
    CREATE DATABASE AracKiralamaDB;
GO
USE AracKiralamaDB;
GO
IF OBJECT_ID(N'dbo.Araclar', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Araclar (
        AracId int IDENTITY(1,1) CONSTRAINT PK_Araclar PRIMARY KEY,
        Marka nvarchar(50) NOT NULL,
        Model nvarchar(50) NOT NULL,
        Renk nvarchar(30) NOT NULL,
        UretimYili int NOT NULL CHECK (UretimYili >= 1886),
        GunlukUcret decimal(10,2) NOT NULL CHECK (GunlukUcret > 0),
        KapiSayisi int NOT NULL CHECK (KapiSayisi BETWEEN 2 AND 6),
        YakitTuru nvarchar(30) NOT NULL CHECK (YakitTuru IN (N'Benzin', N'Dizel', N'Hibrit', N'Elektrik')),
        VitesTuru nvarchar(30) NOT NULL CHECK (VitesTuru IN (N'Manuel', N'Otomatik')),
        Durum nvarchar(20) NOT NULL DEFAULT N'Müsait' CHECK (Durum IN (N'Müsait', N'Kirada'))
    );
END;
GO
IF OBJECT_ID(N'dbo.Kiralamalar', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Kiralamalar (
        KiralamaId int IDENTITY(1,1) CONSTRAINT PK_Kiralamalar PRIMARY KEY,
        AracId int NOT NULL CONSTRAINT FK_Kiralamalar_Araclar REFERENCES dbo.Araclar(AracId),
        MusteriAdSoyad nvarchar(100) NOT NULL,
        Telefon nvarchar(20) NOT NULL,
        BaslangicTarihi date NOT NULL,
        GunSayisi int NOT NULL CHECK (GunSayisi >= 1),
        ToplamUcret decimal(13,2) NOT NULL CHECK (ToplamUcret > 0),
        TeslimDurumu nvarchar(20) NOT NULL DEFAULT N'Kirada'
            CHECK (TeslimDurumu IN (N'Kirada', N'Teslim Edildi'))
    );
    CREATE INDEX IX_Kiralamalar_AracId ON dbo.Kiralamalar(AracId);
END;
IF NOT EXISTS (SELECT 1 FROM sys.indexes
    WHERE object_id = OBJECT_ID(N'dbo.Kiralamalar') AND name = N'UX_Kiralamalar_AktifArac')
    CREATE UNIQUE INDEX UX_Kiralamalar_AktifArac ON dbo.Kiralamalar(AracId)
        WHERE TeslimDurumu = N'Kirada';
GO