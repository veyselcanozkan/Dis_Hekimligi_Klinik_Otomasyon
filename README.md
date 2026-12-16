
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
- 👥 **Hasta Yönetimi** — Ekleme, güncelleme, silme, arama, filtreleme, geri alma (Stack — hastanın randevuları ve tedavileriyle birlikte)
- 🩺 **Doktor Yönetimi** — Ekleme/silme/güncelleme + otomatik kullanıcı adı üretimi
- 📅 **Doktor Programı** — Haftalık çalışma saatleri + izin/tatil tablosu
- 📅 **Randevu Yönetimi** — Tüm randevuların CRUD + bekleyen sıra (PriorityQueue) + silinen randevuyu geri alma (Stack)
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

Koleksiyonlar [`Servisler/VeriYonetici.cs`](DisKlinigi/Servisler/VeriYonetici.cs) içinde tutulur:

| Yapı | Kullanım Yeri |
|---|---|
| `List<Hasta>`, `List<Doktor>`, `List<Randevu>`, `List<Tedavi>` | Bellekte tutulan kayıtlar; ekranlarda listeleme, sıralama ve filtreleme |
| `Dictionary<string, Hasta>`, `Dictionary<int, Doktor>`, `Dictionary<int, Randevu>` | Listelerin indeksi: TC / Id ile **O(1)** arama (`HastaBul`, `DoktorBul`, `RandevuBul`) |
| `Dictionary<string, TedaviKodu>` | Tedavi kodu → (KodId, Ad, Fiyat). Adlar ve fiyatlar veritabanından gelir |
| `PriorityQueue<Randevu, (Tarih, Saat, Id)>` | Bekleyen randevu kuyruğu — "Sıradakini Çağır" en erken tarih/saatli randevuyu verir. Durumu değişen ya da silinen randevular **tembel silme** ile atlanır |
| `Stack<SilinenHastaKaydi>` | Silinen hastayı **randevuları ve tedavileriyle birlikte** geri alma (LIFO) |
| `Stack<Randevu>` | Silinen randevuyu geri alma (LIFO) — Randevular ekranındaki "Silinen Randevuyu Geri Al" butonu |

> Geri alma sırasında, silindikten sonra saati başka bir hastaya verilmiş randevular geri yüklenemez; kullanıcıya kaç randevunun atlandığı bildirilir.

---

## ⚙️ Gereksinimler

| Bileşen | Gereken | Not |
|---|---|---|
| İşletim sistemi | Windows 10 veya 11 (64-bit) | Windows Forms yalnızca Windows'ta çalışır |
| .NET | [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) | Kaynaktan derlemek için. Hazır EXE için gerekmez |
| Veritabanı | [SQL Server Express](https://www.microsoft.com/sql-server/sql-server-downloads) **veya** LocalDB | LocalDB, Visual Studio ile birlikte gelir |
| IDE (isteğe bağlı) | Visual Studio 2022 (17.8+) | "Masaüstü .NET geliştirme" iş yükü |

> Uygulamanın **işlevsel gereksinimleri** (numaralı liste) için: [GEREKSINIMLER.docx](GEREKSINIMLER.docx) (Word belgesi)

---

## 🚀 Kurulum ve Çalıştırma

### Yol A — Komut satırı (.NET 8 SDK)

1. Teslim edilen klasörü (zip) bir yere çıkarın.
2. Proje klasörüne geçin (`.csproj` dosyası `DisKlinigi` alt klasöründedir):
   ```powershell
   cd DisKlinigi
   ```
3. Bağımlılıkları yükleyip çalıştırın:
   ```powershell
   dotnet restore
   dotnet run
   ```

### Yol B — Visual Studio

1. `DisKlinigi/DisKlinigi.sln` dosyasını açın.
2. **F5** ile çalıştırın. NuGet paketleri otomatik olarak yüklenir.

> İlk çalıştırmada `DisKlinigiDB` veritabanı, **7 tablo** ve **örnek veriler** otomatik olarak oluşturulur. Elle SQL çalıştırmanıza gerek yoktur.

---

## 🔌 Veritabanı Bağlantısı

Bağlantı bilgisi kaynak kodda değil, EXE'nin yanındaki **`appsettings.json`** dosyasındadır ([kaynak hâli](DisKlinigi/appsettings.json)). Değiştirmek için yeniden derlemeniz gerekmez.

```json
{
  "VeritabaniSunucusu": "Server=.\\SQLEXPRESS;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

Uygulama açılırken sunucuları şu sırayla dener ve **bağlanabildiği ilkini** kullanır:

1. `appsettings.json` içindeki `VeritabaniSunucusu`
2. SQL Express: `.\SQLEXPRESS`
3. LocalDB: `(localdb)\MSSQLLocalDB`
4. Varsayılan örnek: `localhost`

Çoğu kurulumda hiçbir ayar yapmanız gerekmez. SQL kimlik doğrulaması ya da farklı bir sunucu adı kullanıyorsanız `VeritabaniSunucusu` değerini düzenleyin:

```json
"VeritabaniSunucusu": "Server=localhost;User Id=sa;Password=SIFRENIZ;TrustServerCertificate=True;"
```

> Veritabanı adı her zaman `DisKlinigiDB` olur. Bağlantı dizesine `Database=` yazmanıza gerek yoktur.
> JSON içinde ters bölü iki kez yazılır: `.\\SQLEXPRESS`.

Hiçbir sunucuya bağlanılamazsa uygulama, denediği sunucuları ve aldığı hataları bir mesaj kutusunda listeler.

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
├── appsettings.json             # Veritabanı sunucusu ayarı
│
├── Modeller/                    # Domain modelleri
│   ├── Hasta.cs
│   ├── Doktor.cs
│   ├── Randevu.cs
│   ├── Tedavi.cs
│   ├── DoktorProgrami.cs
│   └── TedaviKodu.cs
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

- `UNIQUE INDEX (DoktorId, Tarih, Saat) WHERE Durum <> 'IptalEdildi'` — aynı doktora aynı saatte iki aktif randevu engeli; iptal edilen randevunun saati yeniden verilebilir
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
- ✅ Aynı doktora aynı saatte **iki randevu** verilemez (UNIQUE constraint); **iptal edilen** randevunun saati başka bir hastaya verilebilir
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

Tek dosyalı, .NET runtime gömülü EXE üretmek için `DisKlinigi` klasöründe:

```powershell
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true
```

Çıktı: `DisKlinigi/bin/Release/net8.0-windows/win-x64/publish/DisKlinigiRandevuSistemi.exe`

> EXE'yi başka bir bilgisayara taşırken `publish` klasörünün **tamamını** kopyalayın: `appsettings.json` ve `Veritabani/SchemaOlustur.sql` EXE'nin yanında olmalıdır. Hazır EXE için .NET kurulumu gerekmez, ancak SQL Server Express ya da LocalDB yine gereklidir.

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
- [ ] TC kimlik algoritma doğrulaması
- [ ] Oturum zaman aşımı
- [ ] Audit log (değişiklik kaydı)

Halihazırda mevcut güvenlikler:
- ✅ Bağlantı ayarı kaynak kod dışında (`appsettings.json`)
- ✅ Parametreli SQL sorguları (SQL injection koruması)
- ✅ Transaction (atomik işlemler)
- ✅ DB seviyesinde UNIQUE constraint'ler
- ✅ Kullanıcı rolü bazlı yetkilendirme

---

