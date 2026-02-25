# 🛒 ECommerce API — Clean Architecture

Modern .NET 9 ile geliştirilmiş, Clean Architecture prensiplerini takip eden bir E-Ticaret REST API projesi.

## 🏗️ Mimari

```
┌──────────────────────────────────────────────────┐
│                  API Layer                        │
│          (Controllers, Middleware)                │
├──────────────────────────────────────────────────┤
│              Application Layer                    │
│      (Services, DTOs, Validators, Mappers)        │
├──────────────────────────────────────────────────┤
│             Infrastructure Layer                  │
│    (EF Core, Repositories, UnitOfWork, Seed)      │
├──────────────────────────────────────────────────┤
│                Domain Layer                       │
│       (Entities, Enums, Interfaces)               │
└──────────────────────────────────────────────────┘
```

## 🚀 Teknolojiler

| Teknoloji | Versiyon | Amaç |
|-----------|----------|------|
| .NET | 9.0 | Framework |
| ASP.NET Core Web API | 9.0 | REST API |
| Entity Framework Core | 9.0 | ORM |
| SQL Server (LocalDB) | - | Veritabanı |
| JWT Bearer | 9.0 | Authentication |
| AutoMapper | 12.0 | Object Mapping |
| FluentValidation | 11.3 | Input Validation |
| Serilog | 9.0 | Structured Logging |
| Swagger / OpenAPI | 6.9 | API Dokümantasyonu |
| xUnit + Moq | - | Unit Testing |
| BCrypt.Net | 4.0 | Password Hashing |

## 📋 Özellikler

- ✅ **Clean Architecture** — Katmanlı mimari (Domain → Application → Infrastructure → API)
- ✅ **Repository Pattern + Unit of Work** — Veritabanı soyutlama
- ✅ **JWT Authentication** — Token bazlı kimlik doğrulama
- ✅ **Role-Based Authorization** — Admin ve Customer rolleri
- ✅ **Pagination & Filtering** — Sayfalama, arama, fiyat filtreleme, sıralama
- ✅ **FluentValidation** — Giriş doğrulama kuralları
- ✅ **AutoMapper** — DTO-Entity dönüşümleri
- ✅ **Global Error Handling** — Merkezi hata yakalama middleware
- ✅ **Serilog** — Yapılandırılmış loglama (Console + File)
- ✅ **Swagger UI** — Interaktif API dokümantasyonu
- ✅ **CORS** — Cross-Origin desteği
- ✅ **Database Seeding** — Örnek veri ile başlatma
- ✅ **Unit Tests** — xUnit + Moq ile test coverage

## 🔌 API Endpoints

### Auth
| Method | Endpoint | Açıklama | Auth |
|--------|----------|----------|------|
| POST | `/api/auth/register` | Yeni kayıt | ❌ |
| POST | `/api/auth/login` | Giriş yap | ❌ |
| GET | `/api/auth/me` | Profil bilgisi | 🔐 |

### Products
| Method | Endpoint | Açıklama | Auth |
|--------|----------|----------|------|
| GET | `/api/products` | Ürün listesi (filtre+sayfalama) | ❌ |
| GET | `/api/products/{id}` | Ürün detay | ❌ |
| POST | `/api/products` | Ürün ekle | 🔐 Admin |
| PUT | `/api/products/{id}` | Ürün güncelle | 🔐 Admin |
| DELETE | `/api/products/{id}` | Ürün sil | 🔐 Admin |

### Categories
| Method | Endpoint | Açıklama | Auth |
|--------|----------|----------|------|
| GET | `/api/categories` | Kategori listesi | ❌ |
| GET | `/api/categories/{id}` | Kategori detay | ❌ |
| POST | `/api/categories` | Kategori ekle | 🔐 Admin |
| DELETE | `/api/categories/{id}` | Kategori sil | 🔐 Admin |

### Cart
| Method | Endpoint | Açıklama | Auth |
|--------|----------|----------|------|
| GET | `/api/cart` | Sepeti göster | 🔐 |
| POST | `/api/cart` | Sepete ekle | 🔐 |
| PUT | `/api/cart/{id}` | Sepet güncelle | 🔐 |
| DELETE | `/api/cart/{id}` | Sepetten sil | 🔐 |
| DELETE | `/api/cart` | Sepeti temizle | 🔐 |

### Orders
| Method | Endpoint | Açıklama | Auth |
|--------|----------|----------|------|
| POST | `/api/orders` | Sipariş oluştur | 🔐 |
| GET | `/api/orders` | Siparişlerimi listele | 🔐 |
| GET | `/api/orders/{id}` | Sipariş detay | 🔐 |
| PUT | `/api/orders/{id}/status` | Durum güncelle | 🔐 Admin |

## 🏃 Çalıştırma

### Gereksinimler
- .NET 9.0 SDK
- SQL Server LocalDB (Visual Studio ile birlikte gelir)

### Adımlar

```bash
# 1. Repoyu klonla
git clone <repo-url>
cd net-project

# 2. Bağımlılıkları yükle
dotnet restore

# 3. API'yi başlat
dotnet run --project src/ECommerceAPI.API

# 4. Swagger UI'ı aç
# Tarayıcıda: http://localhost:5000
```

### Testleri Çalıştırma

```bash
dotnet test
```

## 🔑 Varsayılan Admin Hesabı

Uygulama ilk çalıştığında otomatik olarak bir admin hesabı oluşturulur:

| | |
|---|---|
| **Email** | admin@ecommerce.com |
| **Şifre** | Admin123! |

## 📁 Proje Yapısı

```
ECommerceAPI/
├── src/
│   ├── ECommerceAPI.Domain/         # Entity'ler, Interface'ler, Enum'lar
│   ├── ECommerceAPI.Application/    # Servisler, DTO'lar, Validators, Mappers
│   ├── ECommerceAPI.Infrastructure/ # EF Core, Repositories, Seeder
│   └── ECommerceAPI.API/            # Controllers, Middleware, Extensions
├── tests/
│   └── ECommerceAPI.UnitTests/      # xUnit Test'ler
├── ECommerceAPI.sln
└── README.md
```

## 📝 Kullanılan Design Pattern'ler

- **Repository Pattern** — Veritabanı erişim soyutlama
- **Unit of Work** — Transaction yönetimi
- **DTO Pattern** — Veri transfer nesneleri
- **Dependency Injection** — Bağımlılık enjeksiyonu
- **Options Pattern** — Konfigürasyon yönetimi

## 📄 Lisans

MIT
