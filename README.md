
# 🦷 Diş Kliniği Randevu Sistemi

Diş kliniği için tasarlanmış, **hasta**, **doktor** ve **yönetici** olmak üzere üç farklı kullanıcı rolünü destekleyen Windows Forms tabanlı randevu yönetim sistemi.

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=flat-square&logo=dotnet)
![C#](https://img.shields.io/badge/C%23-12.0-239120?style=flat-square&logo=csharp)
![MSSQL](https://img.shields.io/badge/MSSQL-Server-CC2927?style=flat-square&logo=microsoftsqlserver&logoColor=white)
![Windows](https://img.shields.io/badge/Windows-10%2F11-0078D6?style=flat-square&logo=windows)

---

## 📋 Proje Hakkında

Bu proje, **Görsel Programlama** dersi kapsamında geliştirilmiş, bir diş kliniğinin günlük operasyonlarını yönetmesini sağlayan tam kapsamlı bir Windows Forms uygulamasıdır. Üç farklı kullanıcı rolü için ayrı paneller barındırır:

- **Hastalar** çevrimiçi randevu alabilir, geçmiş tedavilerini görebilir.
- **Doktorlar** günlük randevularını yönetip tedavileri kayıt altına alabilir.
- **Yönetici** sistemdeki tüm verileri kontrol edip raporlar oluşturabilir.

Veritabanı katmanı olarak Microsoft SQL Server kullanılmış, ADO.NET ile parametreli sorgular üzerinden veri erişimi sağlanmıştır.

---

## ✨ Özellikler

### 👤 Hasta Paneli
- 🔐 Kendi kendine hesap oluşturma (TC + şifre belirleme)
- 📅 Slot tabanlı randevu alma — sadece doktorun gerçek çalışma saatleri arasından
- 🚫 Geçmiş tarih/saat ve hafta sonu için otomatik engelleme
- 📋 Kendi randevu ve tedavi geçmişini görüntüleme
- ❌ Aktif randevuyu iptal etme
- 🔑 Şifre değiştirme

### 🩺 Doktor Paneli
- 📊 4 istatistik kartı: Bugün / Bu Hafta / Bekleyen / Tamamlanan
- 📋 Bugünün randevuları listesi (Onayla / Tamamla butonları ile)
- 📅 Haftalık takvim ızgarası (renk kodlu doluluk gösterimi)
- ✓ Randevu tamamlama: tedavi kodu + ücret + notlar girerek
- 🔄 Önceki / sonraki hafta navigasyonu

### ⚙️ Yönetici Paneli
- 👥 **Hasta Yönetimi** — Ekleme, güncelleme, silme, arama, filtreleme, geri alma (Stack)
- 🩺 **Doktor Yönetimi** — Ekleme/silme/güncelleme + otomatik kullanıcı adı üretimi
- 📅 **Doktor Programı** — Haftalık çalışma saatleri + izin/tatil tablosu
- 📅 **Randevu Yönetimi** — Tüm randevuların CRUD + bekleyen sıra (Queue)
- 💊 **Tedavi Geçmişi** — Manuel kayıt ekleme (otomatik randevu senkronu)
- 📊 **Raporlar** — 5 istatistik kartı + 4 detaylı sekme (doktor, hasta, aylık, tedavi türü)

---

## 🛠 Kullanılan Teknolojiler

| Katman | Teknoloji |
|---|---|
| **Programlama Dili** | C# 12 |
| **Framework** | .NET 8.0 (Windows) |
| **UI** | Windows Forms |
| **Veritabanı** | Microsoft SQL Server (Express / LocalDB) |
| **Veri Erişimi** | ADO.NET (`Microsoft.Data.SqlClient` 5.2) |
| **Mimari** | Repository Pattern + Static Service Layer |

---

## 📚 Kullanılan Veri Yapıları

Ödev gereği aşağıdaki koleksiyon yapıları projeye entegre edilmiştir:

| Yapı | Kullanım Yeri |
|---|---|
| `List<Hasta>`, `List<Doktor>`, `List<Randevu>`, `List<Tedavi>` | Bellekte tutulan kayıtlar |
| `Dictionary<string, int>` | Tedavi kodu → kod ID eşlemesi |
| `Dictionary<string, decimal>` | Tedavi kodu → fiyat eşlemesi |
| `Queue<Randevu>` | Bekleyen randevu kuyruğu (FIFO) — "Sıradakini Çağır" işlemi |
| `Stack<Hasta>` | Silinen hasta geri alma (LIFO) — "Silmeyi Geri Al" işlemi |
| `Stack<Randevu>` | Silinen randevu geri alma |

---

## ⚙️ Gereksinimler

- **İşletim Sistemi:** Windows 10 veya 11 (64-bit)
- **Geliştirme için:** [.NET 8 SDK](https://dotnet.microsoft.com/download)
- **Veritabanı:** [SQL Server Express](https://www.microsoft.com/sql-server/sql-server-downloads) (ücretsiz) veya LocalDB

---

## 🚀 Kurulum ve Çalıştırma

### 1. Depoyu klonlayın
```bash
git clone https://github.com/<KULLANICI-ADIN>/dis-klinigi-randevu.git
cd dis-klinigi-randevu
```

### 2. Bağımlılıkları yükleyin
```bash
dotnet restore
```

### 3. Uygulamayı çalıştırın
```bash
dotnet run
```

> İlk çalıştırmada `DisKlinigiDB` veritabanı, **7 tablo** ve **örnek veriler** otomatik olarak oluşturulur. Manuel SQL çalıştırmaya gerek yoktur.

---

## 🔌 Veritabanı Bağlantısı

Varsayılan bağlantı dizesi:
```
Server=.\SQLEXPRESS;Database=DisKlinigiDB;Trusted_Connection=True;TrustServerCertificate=True;
```

Farklı bir SQL Server kurulumu kullanıyorsanız [`Veritabani/Veritabani.cs`](DisKlinigi/Veritabani/Veritabani.cs) içindeki `DbConnectionString` değişkenini düzenleyin:

```csharp
// LocalDB
@"Server=(localdb)\MSSQLLocalDB;Database=DisKlinigiDB;Trusted_Connection=True;TrustServerCertificate=True;"

// SQL Express (varsayılan)
@"Server=.\SQLEXPRESS;Database=DisKlinigiDB;Trusted_Connection=True;TrustServerCertificate=True;"

// SQL Authentication
@"Server=localhost;Database=DisKlinigiDB;User Id=sa;Password=xxx;TrustServerCertificate=True;"
```

---

## 🔐 Varsayılan Giriş Bilgileri

İlk çalıştırmada örnek hesaplar otomatik oluşturulur:

### Yönetici
| Kullanıcı Adı | Şifre |
|---|---|
| `admin` | `admin` |

### Doktorlar
| Kullanıcı Adı | Şifre | Ad Soyad | Uzmanlık |
|---|---|---|---|
| `ayilmaz` | `1234` | Dr. Ayşe Yılmaz | Ortodonti |
| `mdemir` | `1234` | Dr. Mehmet Demir | Endodonti |
| `zkaya` | `1234` | Dr. Zeynep Kaya | Cerrahi |
| `asahin` | `1234` | Dr. Ali Şahin | Protez |

### Hastalar
| TC Kimlik No | Şifre | Ad Soyad |
|---|---|---|
| `12345678901` | `123456` | Ahmet Yıldız |
| `98765432109` | `123456` | Fatma Çelik |
| `55544433322` | `123456` | Mustafa Aydın |

> Hasta sekmesindeki **"Yeni Hasta Kaydı Oluşturun"** linkiyle yeni hesap oluşturulabilir.

---

## 📁 Proje Yapısı

```
DisKlinigi/
├── Program.cs                   # Giriş noktası
├── DisKlinigi.csproj            # Proje tanım dosyası
│
├── Modeller/                    # Domain modelleri
│   ├── Hasta.cs
│   ├── Doktor.cs
│   ├── Randevu.cs
│   ├── Tedavi.cs
│   └── DoktorProgrami.cs
│
├── Servisler/                   # İş mantığı katmanı
│   ├── VeriYonetici.cs          # Tüm koleksiyonların yöneticisi
│   ├── TakvimYardimcisi.cs      # Slot hesaplama, çalışma kontrolü
│   └── Oturum.cs                # Aktif kullanıcı oturumu
│
├── Veritabani/                  # Veri erişim katmanı (Repository)
│   ├── Veritabani.cs            # Bağlantı + şema kurulumu
│   ├── HastaRepo.cs             # Hasta CRUD + giriş + şifre değiştirme
│   ├── DoktorRepo.cs            # Doktor CRUD + giriş (transaction)
│   ├── RandevuRepo.cs           # Randevu CRUD
│   ├── TedaviRepo.cs            # Tedavi CRUD + kod yükleme
│   ├── DoktorProgramRepo.cs     # Çalışma saatleri + izin
│   └── SchemaOlustur.sql        # DB şema kurulum scripti
│
└── Formlar/                     # UI katmanı
    ├── GirisForm                # Rol bazlı login
    ├── HastaKayitOlForm         # Hasta hesap oluşturma
    ├── HastaPaneliForm          # Hasta dashboard
    ├── RandevuAlForm            # Slot seçici
    ├── SifreDegistirForm        # Şifre değiştirme
    ├── DoktorPaneliForm         # Doktor dashboard
    ├── RandevuTamamlaForm       # Tedavi kodu + ücret girişi
    ├── AnaForm                  # Yönetici dashboard
    ├── HastaKayitForm           # Yönetici - Hasta CRUD
    ├── DoktorYonetimForm        # Yönetici - Doktor CRUD
    ├── DoktorProgramiForm       # Çalışma saatleri + izin
    ├── RandevuListelemeForm     # Yönetici - Randevu CRUD
    ├── TedaviGecmisiForm        # Yönetici - Tedavi CRUD
    └── RaporForm                # Raporlar
```

---

## 🗄 Veritabanı Şeması

Sistem toplam **7 tablo**dan oluşur, aralarında Foreign Key ilişkileri ve CASCADE silme kuralları tanımlıdır.

### Tablolar

| Tablo | Açıklama |
|---|---|
| `Hastalar` | TC (PK), Ad, Soyad, Telefon, DoğumTarihi, Cinsiyet, Adres, Şifre |
| `Doktorlar` | Id (PK), Ad, Soyad, Uzmanlık, KullanıcıAdı, Şifre |
| `Randevular` | Id (PK), HastaTC (FK), DoktorId (FK), Tarih, Saat, Şikayet, Durum |
| `Tedaviler` | Id (PK), HastaTC (FK), DoktorAdSoyad, Tarih, TedaviKodu, Ücret, Notlar |
| `TedaviKodlari` | Kod (PK), KodId, Açıklama, Fiyat |
| `DoktorCalismaSaati` | Id (PK), DoktorId (FK), GunNo, CalisiyorMu, Başlangıç, Bitiş |
| `DoktorIzin` | Id (PK), DoktorId (FK), BaşlangıçTarihi, BitişTarihi, Açıklama |

### Kısıtlar (Constraints)

- `UNIQUE INDEX (DoktorId, Tarih, Saat)` — aynı doktora aynı saatte iki randevu engeli
- `ON DELETE CASCADE` — doktor silindiğinde çalışma saatleri ve izinleri otomatik temizlenir
- `Hastalar.TC` → `Randevular.HastaTC` (CASCADE)
- `Hastalar.TC` → `Tedaviler.HastaTC` (CASCADE)

---

## 🎯 İş Kuralları

Sistem aşağıdaki iş kurallarını veritabanı ve uygulama katmanlarında sıkı şekilde uygular:

- ✅ Hasta sadece doktorun **çalıştığı gün ve saatte** randevu alabilir
- ✅ Hasta aynı saatte **iki farklı doktordan** randevu alamaz
- ✅ **Geçmiş tarih veya saate** randevu alınamaz
- ✅ Doktor **izinli/tatildeyken** randevu alınamaz
- ✅ Aynı doktora aynı saatte **iki randevu** verilemez (UNIQUE constraint)
- ✅ Doktor silinince **aktif randevuları olan** kullanıcı uyarılır
- ✅ Yönetici manuel tedavi eklediğinde **otomatik randevu senkronu** yapılır
- ✅ Doktor randevuyu tamamlarken **tedavi kodu + ücret** girmek zorundadır

---

## 🖱 Mouse Olayları

Ödev gereği aşağıdaki mouse olayları kullanılmıştır:

| Olay | Form | Açıklama |
|---|---|---|
| `MouseEnter` / `MouseLeave` | AnaForm | Buton hover efekti (renk değişimi) |
| `CellClick` | HastaKayitForm, DoktorYonetimForm, RandevuListelemeForm | Tablodan satır seçimi |
| `CellDoubleClick` | HastaKayitForm | Hasta detayını mesaj kutusunda gösterme |
| `CellMouseDoubleClick` | DoktorPaneliForm | Takvim hücresine tıklayarak randevu detayı |
| `Click` | Tüm formlar | Buton tıklama olayları |

---

## 📦 Yayınlama (Publish)

Tek dosyalı, .NET runtime gömülü EXE üretmek için:

```bash
dotnet publish -c Release -r win-x64 --self-contained true ^
    -p:PublishSingleFile=true ^
    -p:IncludeNativeLibrariesForSelfExtract=true ^
    -p:EnableCompressionInSingleFile=true
```

Çıktı: `bin/Release/net8.0-windows/win-x64/publish/DisKlinigiRandevuSistemi.exe`

> EXE çalışırken `Veritabani/SchemaOlustur.sql` dosyası EXE'nin yanında olmalıdır.

---

## 🧪 Uçtan Uca Test Senaryosu

Sistemin doğru çalıştığını görmek için:

1. **Hasta girişi** (`12345678901 / 123456`) → "Yeni Randevu Al" → bugün için bir saat seç → kaydet
2. **Yönetici girişi** (`admin/admin`) → "Randevular" → randevuyu seç → Durum: `Onaylandı` → Güncelle
3. **Doktor girişi** (`ayilmaz/1234`) → "Bugünün Randevuları" → randevuyu seç → **"Tedavi Gir & Tamamla"**
4. Açılan formda tedavi kodu **DLG (Dolgu)** seç, ücret `800₺`, kaydet
5. **Yönetici girişi** → **"Raporlar"** → ✅ Tamamlanan +1, Toplam Gelir +800₺

---

## 🔒 Güvenlik Notları

Bu bir öğrenci projesidir. Üretim ortamı için aşağıdaki iyileştirmeler önerilir:

- [ ] Şifre hash'leme (SHA256 / Bcrypt) — şu an düz metin
- [ ] Bağlantı dizesinin `appsettings.json`'a taşınması
- [ ] TC kimlik algoritma doğrulaması
- [ ] Oturum zaman aşımı
- [ ] Audit log (değişiklik kaydı)

Halihazırda mevcut güvenlikler:
- ✅ Parametreli SQL sorguları (SQL injection koruması)
- ✅ Transaction (atomik işlemler)
- ✅ DB seviyesinde UNIQUE constraint'ler
- ✅ Kullanıcı rolü bazlı yetkilendirme

---

