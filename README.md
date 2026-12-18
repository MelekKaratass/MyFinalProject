# MyFinalProject

Ürün ve kategori yönetimini REST API üzerinden sunan, katmanlı mimariyle geliştirilmiş bir .NET projesidir. API; ürünleri listeleme ve yönetme, kategori bilgilerine erişme ve kullanıcı kayıt/giriş işlemleri için temel servisler içerir.

## Özellikler

- Ürün ve kategori işlemleri için Web API uç noktaları
- Kullanıcı kaydı ve girişi
- JWT tabanlı kimlik doğrulama
- İş kuralları ve FluentValidation ile doğrulama
- Entity Framework Core ve SQL Server ile veri erişimi
- Autofac ile bağımlılık yönetimi
- Önbellekleme, loglama, performans ölçümü ve işlem yönetimi için aspect altyapısı
- Veri erişimini sınamak için bellek içi ürün deposu

## Kullanılan Teknolojiler

- C# ve .NET 10
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- JWT Bearer Authentication
- Autofac
- FluentValidation
- Log4Net
- Microsoft MemoryCache

## Proje Yapısı

| Proje | Sorumluluk |
| --- | --- |
| `WebAPI` | HTTP API ve kimlik doğrulama uç noktaları |
| `Business` | İş kuralları, servisler ve doğrulama |
| `DataAccess` | Entity Framework tabanlı veri erişimi ve Northwind bağlamı |
| `Entities` | Ürün, kategori, müşteri, sipariş ve DTO modelleri |
| `Core` | Ortak repository, sonuç tipleri, güvenlik ve aspect altyapısı |
| `ConsoleUI` | Konsol üzerinden servisleri kullanmaya yönelik örnek uygulama |

## Gereksinimler

- .NET 10 SDK
- SQL Server

## Çalıştırma

1. Depoyu klonlayın:

   ```bash
   git clone https://github.com/MelekKaratass/MyFinalProject.git
   cd MyFinalProjec
