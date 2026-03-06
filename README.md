# HInvoice

Küçük ve orta ölçekli işletmeler için geliştirilmiş, **tam yığın (full-stack)** fatura yönetim sistemi.  
Arka uç .NET 10 / Clean Architecture, ön yüz Angular 21 ile inşa edilmiştir; tüm servisler Docker Compose ile tek komutla ayağa kalkar.

---

## İçindekiler

- [Başlangıç](#başlangıç)
  - [Ön Koşullar](#ön-koşullar)
  - [Ortam Değişkenleri](#ortam-değişkenleri)
  - [Docker ile Çalıştırma](#docker-ile-çalıştırma)
  - [Yerel Geliştirme](#yerel-geliştirme)
- [Özellikler](#özellikler)
- [Teknoloji Yığını](#teknoloji-yığını)
- [Mimari](#mimari)
- [Proje Yapısı](#proje-yapısı)
- [API Dokümantasyonu](#api-dokümantasyonu)
- [Kimlik Doğrulama ve Yetkilendirme](#kimlik-doğrulama-ve-yetkilendirme)
- [İzin Matrisi](#i̇zin-matrisi)
- [Varlık Modeli](#varlık-modeli)

---

## Başlangıç

### Ön Koşullar

| Araç | Minimum Sürüm |
|---|---|
| Docker Desktop | 4.x |
| Docker Compose | v2 |
| .NET SDK *(yalnızca yerel geliştirme)* | 10.0 |
| Node.js *(yalnızca yerel geliştirme)* | 22.x |

### Ortam Değişkenleri

```env
# SQL Server
SA_PASSWORD=YourStr0ng!Password

# JWT
JWT_KEY=your-super-secret-key-minimum-32-characters-long
JWT_ISSUER=HInvoice
JWT_AUDIENCE=HInvoice

# CORS
ALLOWED_ORIGIN=http://localhost:4200
```

> **Not:** `JWT_KEY` en az 32 karakter (256-bit) olmalıdır.

### Docker ile Çalıştırma

```bash
# Tüm servisleri (SQL Server + API + Angular) derle ve başlat
docker compose up --build

# Arka planda çalıştırmak için
docker compose up --build -d
```

Servisler ayağa kalktıktan sonra:

| Servis | URL |
|---|---|
| Angular Arayüzü | http://localhost:4200 |
| REST API | http://localhost:5001 |
| SQL Server | localhost:1433 |

```bash
# Tüm servisleri durdur ve volume'ları temizle
docker compose down -v
```

> **Başlatma sırası:** SQL Server sağlık kontrolünü geçmeden API başlamaz; API konteyneri ayağa kalkmadan Angular konteyneri bağımlılık beklemez.  
> İlk çalıştırmada API, migration'ları otomatik uygular ve seed verilerini yükler.

### Yerel Geliştirme

#### Arka Uç

```bash
# Bağımlılıkları yükle
cd src/Api/WebApi/HInvoice.API

# Geliştirme ortamı için appsettings.Development.json dosyanıza bağlantı dizesini ekleyin
dotnet run
```

`appsettings.Development.json` örneği:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost,1433;Database=HInvoiceDb;User Id=sa;Password=YourStr0ng!Password;TrustServerCertificate=True;"
  },
  "JwtSettings": {
    "Key": "your-super-secret-key-minimum-32-characters-long",
    "Issuer": "HInvoice",
    "Audience": "HInvoice",
    "AccessTokenExpirationInMinutes": 15,
    "RefreshTokenExpirationInDays": 7
  }
}
```

#### Ön Yüz

```bash
cd src/Web/HInvoice.Client
npm install
npm start          # http://localhost:4200
```

---

## Özellikler

| Modül | Açıklama |
|---|---|
| **Kimlik Doğrulama** | JWT (Access Token + Refresh Token), Token iptali, Güvenlik damgası doğrulama |
| **Kullanıcı Yönetimi** | Kullanıcı oluşturma, güncelleme, silme, rol atama |
| **Rol & İzin Yönetimi** | Role-Based Access Control (RBAC), granüler izin sistemi |
| **Müşteri Yönetimi** | Müşteri kartı (vergi no, unvan, adres, e-posta), sayfalama, arama |
| **Fatura Yönetimi** | Fatura oluşturma / düzenleme / silme, fatura satır kalemleri, PDF dışa aktarma |
| **Tanımlar (Lookup)** | Para birimi ve birim türü tanımları |
| **Dashboard** | Toplu istatistikler ve özet görünümler |
| **Denetim İzi** | Tüm kayıtlarda otomatik `CreatedAt`, `CreatedBy`, `UpdatedAt`, `UpdatedBy` takibi |
---

## Teknoloji Yığını

### Arka Uç

| Bileşen | Teknoloji |
|---|---|
| Çerçeve | ASP.NET Core 10 |
| ORM | Entity Framework Core 10 |
| Veritabanı | Microsoft SQL Server 2022 |
| CQRS / Mediation | MediatR |
| Doğrulama | FluentValidation |
| Kimlik | ASP.NET Core Identity |
| Token | JWT Bearer + Refresh Token |
| Önbellek | In-Memory Cache (Security Stamp) |
| Containerization | Docker (çok aşamalı build, .NET SDK 10 → ASP.NET Runtime 10) |

### Ön Yüz

| Bileşen | Teknoloji |
|---|---|
| Çerçeve | Angular 21 (Standalone Components) |
| UI | Bootstrap 5 + Bootstrap Icons |
| HTTP | Angular HttpClient (interceptor tabanlı) |
| Bildirimler | ngx-toastr, SweetAlert2 |
| PDF Dışa Aktarma | jsPDF + html2canvas |
| Containerization | Docker (Node 22 Alpine build → Nginx 1.27 Alpine runtime) |

---

## Mimari

Proje, **Clean Architecture** prensiplerini ve **CQRS** desenini birlikte kullanır.

```
┌─────────────────────────────────────────────────────┐
│                    Angular Client                   │
│              (SPA – port 4200 / 80)                 │
└──────────────────────┬──────────────────────────────┘
                       │ HTTP/REST
┌──────────────────────▼──────────────────────────────┐
│                  ASP.NET Core API                   │
│              (Controllers – port 5001)              │
│  ┌──────────────────────────────────────────────┐   │
│  │           Application Layer (CQRS)           │   │
│  │   Commands / Queries / Handlers / Validators │   │
│  └───────────────────┬──────────────────────────┘   │
│  ┌───────────────────▼──────────────────────────┐   │
│  │              Domain Layer                    │   │
│  │    Entities / Enums / Domain Logic           │   │
│  └───────────────────┬──────────────────────────┘   │
│  ┌───────────────────▼──────────────────────────┐   │
│  │          Infrastructure Layer                │   │
│  │   EF Core / Repositories / JWT / Identity    │   │
│  └───────────────────┬──────────────────────────┘   │
└──────────────────────┼──────────────────────────────┘
                       │
┌──────────────────────▼──────────────────────────────┐
│            SQL Server 2022 (port 1433)              │
└─────────────────────────────────────────────────────┘
```

### Pipeline

Her API isteği şu pipeline'dan geçer:

```
Controller
  └─► MediatR Send()
        └─► ValidationBehavior   (FluentValidation)
              └─► TransactionBehavior  (UnitOfWork)
                    └─► Handler
```

---

## Proje Yapısı

```
HInvoice/
├── docker-compose.yml
├── HInvoice.sln
└── src/
    ├── Api/
    │   ├── Core/
    │   │   ├── HInvoice.Domain/          # Varlıklar, Enums
    │   │   └── HInvoice.Application/     # CQRS Features, DTOs, Soyutlamalar
    │   ├── Infrastructure/
    │   │   └── HInvoice.Persistence/     # EF Core, Migrations, Repositories, Seed
    │   └── WebApi/
    │       └── HInvoice.API/             # Controllers, Middleware, Program.cs
    ├── Common/
    │   └── HInvoice.Common/              # Authorization, Behaviors, CQRS Arayüzleri,
    │                                     # Pagination, Primitives, Results
    └── Web/
        └── HInvoice.Client/              # Angular 21 SPA
```

---

## API Dokümantasyonu

Geliştirme ortamında OpenAPI (Scalar) şu adresten erişilebilir:

```
http://localhost:5001/openapi/v1.json
```

### Uç Noktalar Özeti

#### Kimlik Doğrulama — `/api/auth`

| Metod | Uç Nokta | Açıklama | Auth |
|---|---|---|---|
| `POST` | `/register` | Yeni kullanıcı kaydı | Hayır |
| `POST` | `/login` | Kullanıcı girişi, token çifti döner | Hayır |
| `POST` | `/refresh-token` | Access token yenileme | Hayır |
| `POST` | `/revoke-refresh-token` | Refresh token iptali | Evet |
| `GET` | `/me` | Mevcut kullanıcı bilgisi | Evet |

#### Kullanıcılar — `/api/users`

| Metod | Uç Nokta | İzin |
|---|---|---|
| `GET` | `/` | `users.read` |
| `GET` | `/{id}` | `users.read` |
| `POST` | `/` | `users.create` |
| `PUT` | `/{id}` | `users.update` |
| `DELETE` | `/{id}` | `users.delete` |

#### Müşteriler — `/api/customers`

| Metod | Uç Nokta | İzin |
|---|---|---|
| `GET` | `/` | `customers.read` |
| `GET` | `/{id}` | `customers.read` |
| `POST` | `/` | `customers.create` |
| `PUT` | `/{id}` | `customers.update` |
| `DELETE` | `/{id}` | `customers.delete` |

#### Faturalar — `/api/invoices`

| Metod | Uç Nokta | İzin |
|---|---|---|
| `GET` | `/` | `invoices.read` |
| `GET` | `/{id}` | `invoices.read` |
| `POST` | `/` | `invoices.create` |
| `PUT` | `/{id}` | `invoices.update` |
| `DELETE` | `/{id}` | `invoices.delete` |

#### Roller — `/api/roles`

| Metod | Uç Nokta | İzin |
|---|---|---|
| `GET` | `/` | `roles.read` |
| `GET` | `/{id}` | `roles.read` |
| `POST` | `/` | `roles.create` |
| `PUT` | `/{id}` | `roles.update` |
| `DELETE` | `/{id}` | `roles.delete` |

#### Tanımlar — `/api/lookup`

| Metod | Uç Nokta | İzin |
|---|---|---|
| `GET` | `/` | `lookup.read` |
| `POST` | `/` | `lookup.create` |
| `PUT` | `/{id}` | `lookup.update` |
| `DELETE` | `/{id}` | `lookup.delete` |

#### Dashboard — `/api/dashboard`

| Metod | Uç Nokta | Açıklama |
|---|---|---|
| `GET` | `/` | Toplu istatistikler |

---

## Kimlik Doğrulama ve Yetkilendirme

### JWT Akışı

```
1. POST /api/auth/login
   → { accessToken, refreshToken }

2. Her istekte Authorization: Bearer <accessToken>

3. Access token süresi dolduğunda:
   POST /api/auth/refresh-token
   → { accessToken, refreshToken }

4. Çıkış / token iptali:
   POST /api/auth/revoke-refresh-token
```

**Yapılandırma:**

| Parametre | Varsayılan |
|---|---|
| Access Token Süresi | 15 dakika |
| Refresh Token Süresi | 7 gün |
| Hesap Kilitleme Süresi | 15 dakika |
| Maksimum Başarısız Giriş | 5 deneme |
| Clock Skew | 0 (sıfır tolerans) |

### Güvenlik Damgası Doğrulama

Her token doğrulamasında kullanıcının `SecurityStamp` değeri kontrol edilir.  
Sonuç **5 dakika** bellek önbelleğinde tutulur; şifre değişikliği veya rol güncellemesi gibi işlemlerde stamp yenilenerek tüm aktif tokenlar anında geçersiz kılınır.

### İzin Tabanlı Yetkilendirme

`[HasPermission("invoices.create")]` özniteliği ile uç noktalar granüler izinlerle korunur.  
İzinler rol taleplerine (claim) eklenir ve özel `PermissionAuthorizationHandler` ile doğrulanır.

---

## İzin Matrisi

| Modül | Create | Read | Update | Delete |
|---|---|---|---|---|
| `users` | `users.create` | `users.read` | `users.update` | `users.delete` |
| `invoices` | `invoices.create` | `invoices.read` | `invoices.update` | `invoices.delete` |
| `customers` | `customers.create` | `customers.read` | `customers.update` | `customers.delete` |
| `roles` | `roles.create` | `roles.read` | `roles.update` | `roles.delete` |
| `lookup` | `lookup.create` | `lookup.read` | `lookup.update` | `lookup.delete` |

---

## Varlık Modeli

```
User ──────────── UserRole ──── Role ──── RoleClaim
 │                                          (permission claims)
 └── RefreshToken

Customer ──── Invoice ──── InvoiceLine ──── UnitType
                                       └─── Currency
```

### Temel Varlıklar

**`Customer`**

| Alan | Tür | Açıklama |
|---|---|---|
| `Id` | `Guid` | Birincil anahtar |
| `TaxNumber` | `string` | Vergi numarası |
| `Title` | `string` | Firma unvanı |
| `Address` | `string?` | Adres (isteğe bağlı) |
| `Email` | `string` | E-posta |

**`Invoice`**

| Alan | Tür | Açıklama |
|---|---|---|
| `Id` | `Guid` | Birincil anahtar |
| `InvoiceNumber` | `string` | Fatura numarası |
| `InvoiceDate` | `DateTimeOffset` | Fatura tarihi |
| `TotalAmount` | `decimal` | Toplam tutar |
| `CustomerId` | `Guid` | Müşteri FK |

**`InvoiceLine`**

| Alan | Tür | Açıklama |
|---|---|---|
| `Id` | `Guid` | Birincil anahtar |
| `InvoiceId` | `Guid` | Fatura FK |
| `ItemName` | `string` | Kalem adı |
| `Description` | `string?` | Açıklama |
| `Quantity` | `decimal` | Miktar |
| `UnitPrice` | `decimal` | Birim fiyat |
| `Total` | `decimal` | `Quantity × UnitPrice` (hesaplanan) |
| `UnitTypeId` | `Guid` | Birim türü FK |
| `CurrencyId` | `Guid` | Para birimi FK |

Tüm varlıklar `AuditableEntity<TId>` temel sınıfından türer:  
`CreatedAt`, `CreatedBy`, `UpdatedAt`, `UpdatedBy` alanları Entity Framework interceptor'ı aracılığıyla otomatik doldurulur.

---

> Geliştirici: **Umut Haydar**