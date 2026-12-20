# 📬 Postane — ASP.NET Core Identity E-posta Uygulaması

🇹🇷 Türkçe | [🇬🇧 English](README.en.md)

M&Y Akademi 12. Dönem **Proje 02: Identity Email Case** kapsamında geliştirilmiş, kullanıcıların birbirine mesaj gönderebildiği kurumsal bir e-posta uygulaması.

Kayıt, 6 haneli e-posta doğrulaması, giriş ve hesap kilitleme gibi kimlik işlemlerinden gelen/giden kutusu, taslaklar, yıldızlı mesajlar, çöp kutusu, etiketler ve Chart.js destekli bir dashboard'a kadar tüm akış **ASP.NET Core MVC + Identity** üzerine kurulu. Uygulamadaki her veri veritabanından geliyor, sabit (statik) veri yok.

---

## 🖼️ Ekran Görüntüleri

| Giriş | Kayıt | E-posta Doğrulama |
|---|---|---|
| ![Giriş](docs/screenshots/giris.png) | ![Kayıt](docs/screenshots/kayit.png) | ![Doğrulama](docs/screenshots/dogrulama.png) |

| Dashboard | Gelen Kutusu |
|---|---|
| ![Dashboard](docs/screenshots/dashboard.png) | ![Gelen Kutusu](docs/screenshots/gelen-kutusu.png) |

| Yeni Mesaj (Çoklu alıcı + CC) | Ekip Seçimi |
|---|---|
| ![Yeni Mesaj](docs/screenshots/yeni-mesaj.png) | ![Ekip Seçimi](docs/screenshots/yeni-mesaj-ekip.png) |

| Mesaj Detayı (Kime + Cc) | Profil |
|---|---|
| ![Mesaj Detayı](docs/screenshots/mesaj-detay.png) | ![Profil](docs/screenshots/profil.png) |

| 401 Sayfası | 404 Sayfası |
|---|---|
| ![401](docs/screenshots/401.png) | ![404](docs/screenshots/404.png) |

---

## 🛠️ Kullanılan Teknolojiler

| Alan | Teknoloji |
|---|---|
| Framework | ASP.NET Core MVC (.NET 9) |
| Kimlik yönetimi | ASP.NET Core Identity |
| ORM / Veritabanı | Entity Framework Core (Code First) + SQL Server |
| E-posta gönderimi | MailKit / MimeKit (SMTP) |
| Grafikler | Chart.js |
| Arayüz | Bootstrap 5, Bootstrap Icons |
| Gizli bilgiler | .NET User Secrets |

---

## ✨ Özellikler

### 🔐 Kimlik Doğrulama
- Kayıt formu (DataAnnotations ile sunucu ve tarayıcı tarafı doğrulama)
- Kayıt sonrası e-postaya **6 haneli doğrulama kodu** (MailKit), kod **3 dakika** geçerli
- **Kodu tekrar gönder** (eski kod otomatik geçersiz olur)
- E-postası doğrulanmamış kullanıcı giriş yapamaz, doğrulama sayfasına yönlendirilir
- Hatalı şifrede **hesap kilitleme** (5 deneme)
- Çıkış (POST + anti-forgery token)
- **Şifremi unuttum**: Identity token'ı ile tek kullanımlık sıfırlama bağlantısı
- Mesaj sayfaları `[Authorize]` ile korunuyor, oturum çerezi 60 dakika (kayan süre)

### ✉️ Mesajlaşma
- **Gelen Kutusu**, **Gönderilenler**, **Yeni Mesaj**, **Mesaj Detayı**
- Mesaj açılınca alıcı için otomatik **okundu** (gönderen tarafında okundu tiki)
- Başkasına ait bir mesajın adresini açmaya çalışan kullanıcıya **403**
- Navbar'da giriş yapan kullanıcının adı, e-postası ve fotoğrafı
- Sidebar'da veritabanından gelen **okunmamış / taslak / yıldızlı** sayıları

### 🗂️ Kutu İşlemleri
- ⭐ **Yıldızlı mesajlar** (kişiye özel)
- 🗑️ **Çöp kutusu**: kişiye özel soft delete ve geri alma (alıcı silince gönderenin kutusu etkilenmez)
- ☑️ **Toplu işlemler**: seçili mesajları okundu / okunmadı yapma ve silme
- 📝 **Taslaklar**: taslak kaydetme, düzenleme ve taslaktan gönderme
- 🏷️ **6 etiket** (İş, Kişisel, Eğitim, Önemli, Finans, Sosyal): mesaja etiket seçme ve etikete göre filtreleme

### 👤 Profil
- Ad, soyad ve "hakkımda" düzenleme
- **Profil fotoğrafı yükleme** (uzantı ve 2 MB boyut kontrolü, eski fotoğraf otomatik silinir)

### 📊 Dashboard
- 6 sayaç kartı: gelen, okunmamış, gönderilen, taslak, yıldızlı, çöp
- **Son 7 gün** gelen/gönderilen mesaj grafiği (Chart.js, çubuk)
- **Etiketlere göre** gelen mesaj dağılımı (Chart.js, halka)

### 🚧 Hata Sayfaları
- **401, 403, 404, 500** için tek, ortak ve temalı hata sayfası
- `UseStatusCodePagesWithReExecute` ve `UseExceptionHandler` ile otomatik yönlendirme

### 🚀 Ekstra Özellik: Çoklu Alıcı, CC ve Ekip Grupları
- **Kime** alanına virgülle birden çok alıcı yazılabilir
- **Cc (bilgi)** alanı. Aynı kişi hem Kime hem Cc'de yazılırsa tek kayıt oluşur
- Kayıtlı olmayan adresler tek bir hata mesajında listelenir
- **Ekiplerim**: sık yazılan kişilerden grup oluşturma, Yeni Mesaj ekranında tek seçimle bütün ekibi alıcılara ekleme

---

## 🧩 Veri Modeli

```
AppUser (IdentityUser)
 ├─ Name, Surname, Description, ImageUrl
 └─ ValidCode, ValidCodeExpiresAt        → e-posta doğrulama kodu

Message                                  → mesajın kendisi
 ├─ SenderId → AppUser
 ├─ Subject, MessageDetail, SendDate
 ├─ IsDraft, IsDeletedBySender
 ├─ CategoryId? → Category
 └─ Recipients → MessageRecipient[]

MessageRecipient                         → her alıcı için bir satır
 ├─ MessageId → Message, ReceiverId → AppUser
 ├─ Type (To / Cc)
 └─ IsRead, ReadDate, IsStarred, IsDeleted

Category                                 → 6 etiket (HasData ile seed)
TeamGroup                                → Name, OwnerId, MemberEmails
```

**Neden `MessageRecipient`?** Okundu, yıldız ve silinme bilgisi her kullanıcı için ayrı. 3 kişiye giden bir mesaj = 1 `Message` + 3 `MessageRecipient`. Böylece CC, çoklu alıcı ve kişiye özel çöp kutusu aynı yapıyla çözülüyor. Kullanıcıdan alıcı satırına giden iki silme yolu SQL Server'da "multiple cascade paths" hatası vereceği için kullanıcı ilişkileri `Restrict` olarak ayarlandı.

---

## ⚙️ Kurulum

**Gereksinimler:** .NET 9 SDK, SQL Server (Express yeterli), Visual Studio 2022 veya `dotnet` CLI, uygulama şifresi alınmış bir Gmail hesabı (ya da başka bir SMTP sunucusu).

### 1. Projeyi klonla
```bash
git clone https://github.com/yaren-kasimoglu/MyAcademy_IdentityEmail.git
cd MyAcademy_IdentityEmail/MyAcademy_IdentityEmail
```

### 2. Veritabanı bağlantısı
`Context/EmailContext.cs` içindeki `OnConfiguring` metodunda bulunan connection string'i kendi SQL Server'ına göre düzenle:
```csharp
optionsBuilder.UseSqlServer("Server=SUNUCU_ADIN;Database=IdentityEmailDb;integrated security=true;trust server certificate=true");
```

### 3. SMTP ayarlarını User Secrets'a ekle
SMTP şifresi kodda veya `appsettings.json`'da tutulmaz. Visual Studio'da projeye sağ tık → **Manage User Secrets**, ya da terminalde:
```bash
dotnet user-secrets set "SmtpSettings:Host" "smtp.gmail.com"
dotnet user-secrets set "SmtpSettings:Port" "587"
dotnet user-secrets set "SmtpSettings:SenderName" "Postane"
dotnet user-secrets set "SmtpSettings:SenderEmail" "senin-adresin@gmail.com"
dotnet user-secrets set "SmtpSettings:Password" "gmail-uygulama-sifren"
```
> Gmail için normal şifre değil, Google hesabında oluşturulan **Uygulama Şifresi** kullanılmalı.

### 4. Veritabanını oluştur
Package Manager Console:
```powershell
Update-Database
```
veya CLI:
```bash
dotnet ef database update
```
6 etiket migration ile otomatik eklenir.

### 5. Çalıştır
```bash
dotnet run
```
Kayıt ol → mailine gelen 6 haneli kodu gir → giriş yap.

---

## 📁 Proje Yapısı (özet)

```
Controllers/     Register, Login, Message, Profile, Dashboard, Team, ErrorPages
Entities/        AppUser, Message, MessageRecipient, Category, TeamGroup
Models/          ViewModel'ler (kayıt, giriş, mesaj, profil, dashboard, şifre sıfırlama)
Services/        EmailService (MailKit ile SMTP gönderimi)
ViewComponents/  Sidebar, Navbar, Style, Scripts
Views/           Razor view'lar (_AuthLayout ve mesaj layout'u)
```

---

## 👩‍💻 Geliştirici

**Yaren Kasimoglu** · [GitHub](https://github.com/yaren-kasimoglu)

Bu proje M&Y Akademi eğitimi kapsamında öğrenme amacıyla geliştirilmiştir.
