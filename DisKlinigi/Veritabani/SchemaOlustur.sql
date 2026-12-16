-- =====================================================
-- DİŞ KLİNİĞİ RANDEVU SİSTEMİ - VERİTABANI ŞEMASI
-- =====================================================

IF DB_ID('DisKlinigiDB') IS NULL
BEGIN
    CREATE DATABASE DisKlinigiDB;
END
GO

USE DisKlinigiDB;
GO

-- DOKTORLAR
IF OBJECT_ID('dbo.Doktorlar', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Doktorlar
    (
        Id           INT IDENTITY(1,1) PRIMARY KEY,
        Ad           NVARCHAR(50)  NOT NULL,
        Soyad        NVARCHAR(50)  NOT NULL,
        Uzmanlik     NVARCHAR(100) NOT NULL,
        KullaniciAdi NVARCHAR(50)  NULL,
        Sifre        NVARCHAR(50)  NULL
    );
END
GO

-- Var olan tabloya yeni sütunlar
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE Name=N'KullaniciAdi' AND Object_ID=Object_ID(N'dbo.Doktorlar'))
BEGIN
    ALTER TABLE dbo.Doktorlar ADD KullaniciAdi NVARCHAR(50) NULL;
END
GO
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE Name=N'Sifre' AND Object_ID=Object_ID(N'dbo.Doktorlar'))
BEGIN
    ALTER TABLE dbo.Doktorlar ADD Sifre NVARCHAR(50) NULL;
END
GO

-- HASTALAR
IF OBJECT_ID('dbo.Hastalar', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Hastalar
    (
        TC           CHAR(11)      NOT NULL PRIMARY KEY,
        Ad           NVARCHAR(50)  NOT NULL,
        Soyad        NVARCHAR(50)  NOT NULL,
        Telefon      NVARCHAR(20)  NULL,
        DogumTarihi  DATE          NOT NULL,
        Cinsiyet     NVARCHAR(15)  NOT NULL DEFAULT 'Belirtilmedi',
        Adres        NVARCHAR(250) NULL,
        KayitTarihi  DATETIME      NOT NULL DEFAULT GETDATE(),
        Sifre        NVARCHAR(50)  NOT NULL DEFAULT '123456'
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE Name=N'Sifre' AND Object_ID=Object_ID(N'dbo.Hastalar'))
BEGIN
    ALTER TABLE dbo.Hastalar ADD Sifre NVARCHAR(50) NOT NULL DEFAULT '123456';
END
GO

-- TEDAVİ KODLARI
IF OBJECT_ID('dbo.TedaviKodlari', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.TedaviKodlari
    (
        Kod         NVARCHAR(10)  NOT NULL PRIMARY KEY,
        KodId       INT           NOT NULL,
        Aciklama    NVARCHAR(100) NOT NULL,
        Fiyat       DECIMAL(10,2) NOT NULL
    );
END
GO

-- RANDEVULAR
IF OBJECT_ID('dbo.Randevular', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Randevular
    (
        Id                  INT IDENTITY(1,1) PRIMARY KEY,
        HastaTC             CHAR(11)      NOT NULL,
        DoktorId            INT           NOT NULL,
        Tarih               DATE          NOT NULL,
        Saat                NVARCHAR(10)  NOT NULL,
        Sikayet             NVARCHAR(500) NULL,
        Durum               NVARCHAR(20)  NOT NULL DEFAULT 'Bekliyor',
        OlusturulmaTarihi   DATETIME      NOT NULL DEFAULT GETDATE(),
        CONSTRAINT FK_Randevu_Hasta  FOREIGN KEY (HastaTC)  REFERENCES dbo.Hastalar(TC)   ON DELETE CASCADE,
        CONSTRAINT FK_Randevu_Doktor FOREIGN KEY (DoktorId) REFERENCES dbo.Doktorlar(Id)
    );
END
GO

-- Aynı doktor, aynı tarih, aynı saatte tek randevu
IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_Randevu_Doktor_Tarih_Saat'
           AND object_id = OBJECT_ID('dbo.Randevular') AND has_filter = 0)
BEGIN
    DROP INDEX UX_Randevu_Doktor_Tarih_Saat ON dbo.Randevular;
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_Randevu_Doktor_Tarih_Saat')
BEGIN
    CREATE UNIQUE INDEX UX_Randevu_Doktor_Tarih_Saat
        ON dbo.Randevular (DoktorId, Tarih, Saat)
        WHERE Durum <> 'IptalEdildi';
END
GO

-- DOKTOR ÇALIŞMA SAATLERİ
IF OBJECT_ID('dbo.DoktorCalismaSaati', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.DoktorCalismaSaati
    (
        Id              INT IDENTITY(1,1) PRIMARY KEY,
        DoktorId        INT NOT NULL,
        GunNo           INT NOT NULL,  -- 1=Pzt .. 7=Paz
        CalisiyorMu     BIT NOT NULL DEFAULT 1,
        BaslangicSaat   NVARCHAR(10) NOT NULL DEFAULT '09:00',
        BitisSaat       NVARCHAR(10) NOT NULL DEFAULT '17:00',
        CONSTRAINT FK_DCS_Doktor FOREIGN KEY (DoktorId) REFERENCES dbo.Doktorlar(Id) ON DELETE CASCADE,
        CONSTRAINT UQ_DCS UNIQUE (DoktorId, GunNo)
    );
END
GO

-- DOKTOR İZİN / TATİL
IF OBJECT_ID('dbo.DoktorIzin', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.DoktorIzin
    (
        Id              INT IDENTITY(1,1) PRIMARY KEY,
        DoktorId        INT NOT NULL,
        BaslangicTarihi DATE NOT NULL,
        BitisTarihi     DATE NOT NULL,
        Aciklama        NVARCHAR(200) NULL,
        CONSTRAINT FK_DI_Doktor FOREIGN KEY (DoktorId) REFERENCES dbo.Doktorlar(Id) ON DELETE CASCADE
    );
END
GO

-- TEDAVİLER
IF OBJECT_ID('dbo.Tedaviler', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Tedaviler
    (
        Id              INT IDENTITY(1,1) PRIMARY KEY,
        HastaTC         CHAR(11)      NOT NULL,
        DoktorAdSoyad   NVARCHAR(120) NOT NULL,
        Tarih           DATE          NOT NULL,
        TedaviKodu      NVARCHAR(10)  NOT NULL,
        TedaviAdi       NVARCHAR(100) NOT NULL,
        Ucret           DECIMAL(10,2) NOT NULL,
        Notlar          NVARCHAR(500) NULL,
        CONSTRAINT FK_Tedavi_Hasta FOREIGN KEY (HastaTC) REFERENCES dbo.Hastalar(TC) ON DELETE CASCADE
    );
END
GO

-- =====================================================
-- ÖRNEK VERİLER
-- =====================================================

IF NOT EXISTS (SELECT 1 FROM dbo.Doktorlar)
BEGIN
    INSERT INTO dbo.Doktorlar (Ad, Soyad, Uzmanlik, KullaniciAdi, Sifre) VALUES
    (N'Ayşe',   N'Yılmaz', N'Ortodonti',  N'ayilmaz', N'1234'),
    (N'Mehmet', N'Demir',  N'Endodonti',  N'mdemir',  N'1234'),
    (N'Zeynep', N'Kaya',   N'Cerrahi',    N'zkaya',   N'1234'),
    (N'Ali',    N'Şahin',  N'Protez',     N'asahin',  N'1234');
END
ELSE
BEGIN
    -- Mevcut doktorlara kullanıcı bilgisi yok ise ata
    UPDATE dbo.Doktorlar SET KullaniciAdi = LOWER(LEFT(Ad,1) + Soyad COLLATE Turkish_CI_AI), Sifre = N'1234'
    WHERE KullaniciAdi IS NULL OR Sifre IS NULL;
END
GO

-- Doktor çalışma saatleri için varsayılan (Pzt-Cum çalışır, hafta sonu çalışmaz)
IF NOT EXISTS (SELECT 1 FROM dbo.DoktorCalismaSaati)
BEGIN
    INSERT INTO dbo.DoktorCalismaSaati (DoktorId, GunNo, CalisiyorMu, BaslangicSaat, BitisSaat)
    SELECT d.Id, n.GunNo,
           CASE WHEN n.GunNo <= 5 THEN 1 ELSE 0 END,
           '09:00', '17:00'
    FROM dbo.Doktorlar d
    CROSS JOIN (VALUES (1),(2),(3),(4),(5),(6),(7)) n(GunNo);
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.TedaviKodlari)
BEGIN
    INSERT INTO dbo.TedaviKodlari (Kod, KodId, Aciklama, Fiyat) VALUES
    (N'MUA', 1, N'Muayene',                  300.00),
    (N'DLG', 2, N'Dolgu',                    800.00),
    (N'KNL', 3, N'Kanal Tedavisi',          2500.00),
    (N'CKM', 4, N'Diş Çekimi',               600.00),
    (N'IMP', 5, N'İmplant',                12000.00),
    (N'DTS', 6, N'Diş Taşı / Beyazlatma',   1500.00),
    (N'TMZ', 7, N'Diş Taşı Temizliği',       700.00),
    (N'ORT', 8, N'Ortodontik Tedavi',      18000.00);
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Hastalar)
BEGIN
    INSERT INTO dbo.Hastalar (TC, Ad, Soyad, Telefon, DogumTarihi, Cinsiyet, Adres, Sifre) VALUES
    (N'12345678901', N'Ahmet',   N'Yıldız', N'0555 111 22 33', '1990-05-12', N'Erkek', N'Bursa / Nilüfer',    N'123456'),
    (N'98765432109', N'Fatma',   N'Çelik',  N'0532 444 55 66', '1985-08-23', N'Kadın', N'Bursa / Osmangazi',  N'123456'),
    (N'55544433322', N'Mustafa', N'Aydın',  N'0543 222 33 44', '2000-02-05', N'Erkek', N'Bursa / Yıldırım',   N'123456');
END
GO
