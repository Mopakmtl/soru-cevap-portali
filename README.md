# ❓ Soru-Cevap (Yardımlaşma) Portalı

![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core_9.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![EF Core](https://img.shields.io/badge/EF_Core_9.0.15-512BD4?style=for-the-badge&logo=entity-framework&logoColor=white)
![MySQL](https://img.shields.io/badge/MySQL-4479A1?style=for-the-badge&logo=mysql&logoColor=white)
![Bootstrap 5](https://img.shields.io/badge/Bootstrap_5.3.3-7952B3?style=for-the-badge&logo=bootstrap&logoColor=white)
![jQuery](https://img.shields.io/badge/jQuery-0769AD?style=for-the-badge&logo=jquery&logoColor=white)
![License](https://img.shields.io/badge/License-MIT-yellow?style=for-the-badge)

---

## 📋 Proje Adı ve Açıklaması

**Soru-Cevap (Yardımlaşma) Portalı**, kullanıcıların soru sorabildiği, diğer kullanıcıların cevap verebildiği, topluluk tabanlı bir bilgi paylaşım platformudur. StackOverflow benzeri bir mantıkla çalışan bu portal, üyelerin bilgiye kolayca erişmesini ve sorularına en doğru cevabı almasını sağlar.

**Amaç:** Kullanıcılar arasında bilgi paylaşımını teşvik etmek, sorulara en doğru ve hızlı yanıtı almayı sağlamak ve çözülen sorularla bir bilgi tabanı oluşturmaktır.

**Kimler için:** Öğrenciler, yazılımcılar, akademisyenler ve herhangi bir konuda soru sorup cevap almak isteyen tüm internet kullanıcıları.

---

## ✨ Özellikler

- ✅ **Kullanıcı Yönetimi** – Kayıt, giriş, çıkış işlemleri (Session tabanlı)
- ✅ **Soru Sorma** – Başlık ve içerik ile yeni soru ekleme
- ✅ **Tüm Sorular** – Ana sayfada tüm soruları listeleyip arama yapma
- ✅ **Soru Arama** – Başlık veya içerikte tam metin arama
- ✅ **Kendi Sorularım** – Kullanıcının kendi sorduğu soruları listeleme
- ✅ **Soru Detay & Cevap** – Soru detay sayfasında tüm cevapları görüntüleme
- ✅ **Cevap Verme** – Her soruya yanıt yazabilme
- ✅ **Cevap Onaylama** – Soru sahibinin bir cevabı "çözüm" olarak işaretlemesi
- ✅ **Çözüm İşaretleme** – Onaylanan cevap ile soru "Çözüldü" olarak işaretlenir
- ✅ **Soru Düzenleme/Silme** – Kendi sorularında CRUD işlemleri
- ✅ **Amber Renk Teması** – Sıcak ve davetkar kullanıcı arayüzü

---

## 🛠 Kullanılan Teknolojiler

| Teknoloji | Sürüm | Açıklama |
|-----------|-------|----------|
| **ASP.NET Core MVC** | 9.0 | Web uygulama çatısı |
| **Entity Framework Core** | 9.0.15 | ORM – Veritabanı işlemleri |
| **MySQL** | 8.0+ | Veritabanı yönetim sistemi |
| **MySql.EntityFrameworkCore** | 9.0.15 | MySQL veritabanı sağlayıcısı |
| **Bootstrap** | 5.3.3 | Önyüz tasarım kütüphanesi |
| **Bootstrap Icons** | 1.11.3 | İkon kütüphanesi |
| **jQuery** | 3.x | JavaScript kütüphanesi |
| **Session Yönetimi** | — | Kullanıcı oturumları |

---

## 🗄 Veritabanı Şeması (ERD)

### Tablo: `Kullanicilar`

| Sütun | Tip | Açıklama |
|-------|-----|----------|
| `Id` | int (PK, Auto Increment) | Birincil anahtar |
| `AdSoyad` | nvarchar | Kullanıcının adı soyadı |
| `Email` | nvarchar | E-posta adresi (benzersiz) |
| `Sifre` | nvarchar | Şifre |
| `KayitTarihi` | datetime | Kayıt tarihi |

### Tablo: `Sorular`

| Sütun | Tip | Açıklama |
|-------|-----|----------|
| `Id` | int (PK, Auto Increment) | Birincil anahtar |
| `Baslik` | nvarchar | Soru başlığı |
| `Icerik` | nvarchar(MAX) | Soru içeriği (detaylı açıklama) |
| `Tarih` | datetime | Soru oluşturulma tarihi |
| `KullaniciId` | int (FK → Kullanicilar.Id) | Soruyu soran kullanıcı |
| `CozulduMu` | tinyint(1) / bool | Sorunun çözülüp çözülmediği |

### Tablo: `Cevaplar`

| Sütun | Tip | Açıklama |
|-------|-----|----------|
| `Id` | int (PK, Auto Increment) | Birincil anahtar |
| `Icerik` | nvarchar(MAX) | Cevap içeriği |
| `SoruId` | int (FK → Sorular.Id) | Hangi soruya ait olduğu |
| `KullaniciId` | int (FK → Kullanicilar.Id) | Cevabı yazan kullanıcı |
| `Tarih` | datetime | Cevap tarihi |
| `OnaylandiMi` | tinyint(1) / bool | Soru sahibi tarafından onaylanma durumu |

### İlişkiler

```
Kullanicilar 1 ── * Sorular
Kullanicilar 1 ── * Cevaplar
Sorular      1 ── * Cevaplar
Cevaplar      * ── 1 Sorular
Cevaplar      * ── 1 Kullanicilar
```

---

## 🚀 Kurulum Adımları

### 1. Projeyi Clone'la

```bash
git clone https://github.com/Mopakmtl/soru-cevap-portali.git
cd soru-cevap-portali
```

### 2. MySQL'de Veritabanı Oluştur

```sql
CREATE DATABASE SoruCevapPortalDb;
```

### 3. Connection String'i Güncelle

`appsettings.json` dosyasını açın:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=SoruCevapPortalDb;User=root;Password=sifreniz;"
  }
}
```

### 4. Migration'ları Çalıştır

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### 5. Projeyi Çalıştır

```bash
dotnet run
```

---

## 📁 Proje Yapısı

```
SoruCevapPortal/
│
├── Controllers/
│   ├── CevapController.cs        # Cevap ekleme ve onaylama
│   ├── HomeController.cs         # Ana sayfa, soru arama
│   ├── KullaniciController.cs    # Kayıt, giriş, çıkış
│   └── SoruController.cs         # Soru CRUD işlemleri
│
├── Data/
│   └── AppDbContext.cs           # DbContext – ilişki tanımları
│
├── Models/
│   ├── Cevap.cs
│   ├── ErrorViewModel.cs
│   ├── Kullanici.cs
│   └── Soru.cs
│
├── Views/
│   ├── Home/                     # Ana sayfa (tüm sorular + arama)
│   ├── Kullanici/                # Login, Register
│   ├── Shared/                   # Layout, Error, Validation
│   ├── Soru/                     # Soru listeleme, detay, ekleme, düzenleme
│   ├── _ViewImports.cshtml
│   └── _ViewStart.cshtml
│
├── wwwroot/
│   ├── css/
│   ├── js/
│   └── lib/
│
├── appsettings.json
├── appsettings.Development.json
├── Program.cs
├── SoruCevapPortal.csproj
└── SoruCevapPortal.sln
```

---

## 🌐 API / Controller Endpoint'leri

| HTTP Metot | Route | Controller | Action | Açıklama |
|------------|-------|------------|--------|----------|
| GET | `/` | Home | Index | Ana sayfa – tüm sorular (arama destekli) |
| GET | `/Home/Privacy` | Home | Privacy | Gizlilik sayfası |
| GET | `/Home/Error` | Home | Error | Hata sayfası |
| GET | `/Kullanici/Register` | Kullanici | Register | Kayıt formu |
| POST | `/Kullanici/Register` | Kullanici | Register | Kullanıcı kaydı |
| GET | `/Kullanici/Login` | Kullanici | Login | Giriş formu |
| POST | `/Kullanici/Login` | Kullanici | Login | Kullanıcı girişi |
| GET | `/Kullanici/Logout` | Kullanici | Logout | Oturum kapatma |
| GET | `/Soru` | Soru | Index | Kullanıcının kendi soruları |
| GET | `/Soru/Create` | Soru | Create | Yeni soru formu |
| POST | `/Soru/Create` | Soru | Create | Soru kaydet |
| GET | `/Soru/Details/{id}` | Soru | Details | Soru detayı ve cevaplar |
| GET | `/Soru/Edit/{id}` | Soru | Edit | Soru düzenleme formu |
| POST | `/Soru/Edit` | Soru | Edit | Soru güncelle |
| GET | `/Soru/Delete/{id}` | Soru | Delete | Soru sil |
| POST | `/Cevap/AddAnswer` | Cevap | AddAnswer | Soruya cevap ekle |
| GET | `/Cevap/ApproveAnswer/{id}` | Cevap | ApproveAnswer | Cevabı onayla/çözüm işaretle |

---

## ⚙ İş Mantığı

### Soru Sorma Süreci
1. Kullanıcı giriş yaptıktan sonra "Soru Sor" butonuna tıklar.
2. Başlık ve içerik alanlarını doldurarak soruyu gönderir.
3. Soru, `SoruController.Create` metodu ile veritabanına kaydedilir (`CozulduMu = false`).
4. Kullanıcı ana sayfaya yönlendirilir ve yeni soru listede görünür.

### Arama Fonksiyonu
- Ana sayfadaki arama kutusuna yazılan terim, `HomeController.Index` metoduna `ara` parametresi olarak iletilir.
- `ara` parametresi boş değilse, `Baslik` veya `Icerik` alanlarında `Contains` (LIKE) sorgusu yapılır.
- Sonuçlar, eşleşen soru sayısı ile birlikte gösterilir.

### Cevap Verme ve Onaylama Süreci
1. Herhangi bir kullanıcı, soru detay sayfasında "Cevap Yaz" bölümünden yanıt gönderebilir.
2. `CevapController.AddAnswer` metodu ile cevap kaydedilir (`OnaylandiMi = false`).
3. Soruyu soran kullanıcı, gelen cevaplar arasından birini **"Onayla"** butonuna tıklayarak çözüm olarak işaretleyebilir.
4. `CevapController.ApproveAnswer` metodu:
   - Soruya ait tüm cevapların `OnaylandiMi` değerini `false` yapar.
   - Seçilen cevabın `OnaylandiMi` değerini `true` yapar.
   - İlgili sorunun `CozulduMu` değerini `true` yapar.
5. Bu sayede her sorunun **yalnızca bir "çözüm" cevabı** olması garanti edilir.

### Yetkilendirme
- `SoruController.Index` (kendi sorularım) ve `SoruController.Create` gibi metodlar, giriş yapmamış kullanıcıları Login sayfasına yönlendirir.
- `CevapController.AddAnswer` da aynı şekilde oturum kontrolü yapar.

---

## 📸 Ekran Görüntüleri

> *Ekran görüntüleri yakında eklenecektir.*

### Ana Sayfa
```
┌────────────────────────────────────────────────────────────────┐
│ 🔍 [Soru ara...                        ] [ Ara ]              │
├────────────────────────────────────────────────────────────────┤
│ ❓ ASP.NET Core'da Dependency Injection nasıl çalışır?        │
│   👤 Ali Yılmaz | 10.06.2026 14:30         [Çözüldü] 3 cevap │
├────────────────────────────────────────────────────────────────┤
│ ❓ Entity Framework'te Include ile ThenInclude farkı nedir?   │
│   👤 Ayşe Demir | 09.06.2026 16:45         [Bekliyor] 1 cevap│
├────────────────────────────────────────────────────────────────┤
│ ❓ MySQL'de full-text search nasıl yapılır?                    │
│   👤 Mehmet Can | 08.06.2026 10:20         [Bekliyor] 0 cevap│
└────────────────────────────────────────────────────────────────┘
```

---

## 📄 Lisans

Bu proje **MIT Lisansı** ile lisanslanmıştır. Detaylı bilgi için `LICENSE` dosyasına bakınız.

---

<p align="center">⭐ Bu projeyi beğendiyseniz yıldız vermeyi unutmayın!</p>
