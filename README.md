# MyBlog

MyBlog, yazılarımı yayımlamak ve içeriklerimi yönetmek için geliştirdiğim kişisel blog projesi.

Backend tarafını .NET 9, EF Core ve PostgreSQL ile geliştiriyorum. Ziyaretçilerin kullandığı public API ile içerik yönetimi için kullanılan AdminAPI’yi ayrı uygulamalar olarak tasarladım. Kimlik doğrulama ve rol yönetiminde Keycloak kullanıyorum.

## Proje yapısı

Backend kodları `backend/MyBlog` dizininde bulunuyor.

| Proje | Sorumluluk |
|---|---|
| MyBlog.Domain | Modeller ve iş kuralları |
| MyBlog.Data | EF Core yapılandırmaları, migration’lar, repository’ler ve unit of work |
| MyBlog.Business | Servisler, DTO’lar ve uygulama akışları |
| MyBlog.Infrastructure | Dosya depolama ve görsel işleme |
| MyBlog.API | Ziyaretçilere açık endpoint’ler ve medya sunumu |
| MyBlog.AdminAPI | Yetki gerektiren içerik yönetimi endpoint’leri |

## Tamamlanan özellikler

- Yazı oluşturma, güncelleme ve silme
- Taslak ve yayımlanmış yazı yönetimi
- Kategori yönetimi ve yazı–kategori ilişkileri
- Sayfalama, arama ve filtreleme
- Slug kontrolü ve okuma süresi hesabı
- SEO başlığı ve açıklaması
- Keycloak ile kimlik doğrulama ve Admin rolü kontrolü
- Medya yükleme, listeleme, alt metin düzenleme ve silme
- Markdown içindeki medya kullanımının takibi
- Kapak görseli seçimi ve doğrulaması
- Disk ve veritabanı arasındaki medya tutarsızlıklarını listeleme
- Ortak hata yönetimi ve CORS yapılandırması

## Geliştirme adresleri

| Uygulama | Adres |
|---|---|
| Public API | https://localhost:7165 |
| AdminAPI | https://localhost:7219 |
| Keycloak | http://localhost:8081 |
| Blog frontend’i için ayrılan adres | http://localhost:3000 |
| Admin frontend’i için ayrılan adres | http://localhost:3001 |

PostgreSQL, geliştirme ortamında `localhost:5432` üzerinden kullanılıyor.

## Gereksinimler

- .NET 9 SDK
- PostgreSQL
- Keycloak
- Docker üzerinden çalıştırılacak servisler için Docker
- İsteğe bağlı olarak Visual Studio 2022 ve Postman

## Yerel kurulum

### 1. Altyapı servisleri

Önce PostgreSQL ve Keycloak servislerini çalıştırın.

Keycloak tarafında AdminAPI’nin kullandığı ayarlar:

- Realm: `myblog`
- Audience: `myblog-admin-api`
- Yönetim işlemleri için gereken rol: `Admin`
- Token içindeki rol alanı: `roles`

Keycloak client, audience ve rol eşlemelerinin bu ayarlarla uyumlu olması gerekiyor. Yalnızca API ayarlarını eklemek realm kurulumunu tamamlamaz.

### 2. Veritabanı bağlantısı

İki API de `ConnectionStrings:MyBlog` ayarını kullanıyor.

Gerçek bağlantı bilgilerini kaynak koduna yazmak yerine User Secrets veya ortam değişkenleriyle veriyorum.

Aşağıdaki komutları `backend/MyBlog` dizininde çalıştırabilirsiniz:

```powershell
dotnet user-secrets set "ConnectionStrings:MyBlog" "Host=localhost;Port=5432;Database=MyBlog;Username=YOUR_USER;Password=YOUR_PASSWORD" --project .\MyBlog.API\MyBlog.API.csproj

dotnet user-secrets set "ConnectionStrings:MyBlog" "Host=localhost;Port=5432;Database=MyBlog;Username=YOUR_USER;Password=YOUR_PASSWORD" --project .\MyBlog.AdminAPI\MyBlog.AdminAPI.csproj
```

Komutlar User Secrets yapılandırmasının projelerde etkin olmasını gerektirir.

### 3. API ayarları

İki API’nin `appsettings.Development.json` dosyasında medya kök klasörünü tanımlayın. İkisinin de aynı klasörü kullanması gerekiyor.

Public API için örnek:

```json
{
  "Media": {
    "RootPath": "C:/Playground/MyBlog/media"
  },
  "Cors": {
    "AllowedOrigins": [
      "http://localhost:3000"
    ]
  }
}
```

AdminAPI için örnek:

```json
{
  "Keycloak": {
    "Authority": "http://localhost:8081/realms/myblog",
    "Audience": "myblog-admin-api"
  },
  "Media": {
    "RootPath": "C:/Playground/MyBlog/media"
  },
  "Cors": {
    "AllowedOrigins": [
      "http://localhost:3001"
    ]
  }
}
```

Bu bölümleri mevcut ayarlarla birleştirin. Medya klasörü yolunu kendi ortamınıza göre değiştirin.

### 4. Veritabanı migration’ları

Visual Studio Package Manager Console üzerinden:

```powershell
Update-Database -Project MyBlog.Data -StartupProject MyBlog.API
```

Bağlantı bilgisinin başlangıç projesi tarafından okunabildiğinden ve PostgreSQL’in çalıştığından emin olun.

### 5. Uygulamaları çalıştırma

Geliştirme sertifikasına güvenmek için:

```powershell
dotnet dev-certs https --trust
```

Visual Studio’da iki API’yi HTTPS profilleriyle çalıştırabilirsiniz. Medya yükleyip ardından public URL üzerinden görüntülemek için iki API’nin de açık olması gerekiyor.

Geliştirme ortamında OpenAPI belgeleri `/openapi/v1.json` adresinde sunuluyor.

## Medya akışı

Medya bilgilerini `MediaFile` tablosunda, dosyaların kendisini ise yerel diskte tutuyorum. Depolama işlemlerini `IFileStorage` arayüzü üzerinden yürütüyorum. Mevcut implementasyon `LocalDiskFileStorage`.

Yükleme sırasında:

1. Dosya parça parça okunarak boyut sınırı kontrol ediliyor.
2. Orijinal içeriğin SHA-256 değeri hesaplanıyor.
3. Aynı dosya kayıtlıysa mevcut medya bilgileri dönüyor.
4. Görseller işleniyor; PDF’ler dönüştürülmeden saklanıyor.
5. Dosya depolamaya yazılıyor.
6. Medya bilgileri veritabanına kaydediliyor.

Veritabanına kayıt başarısız olursa oluşturulan dosya temizlenmeye çalışılıyor. Eşzamanlı aynı dosya yüklemelerinde hash üzerindeki unique index kullanılıyor; ikinci istek mevcut kaydı döndürüyor.

### Desteklenen türler ve sınırlar

| Tür | Sınır | İşlem |
|---|---|---|
| JPG, PNG, WebP | 10 MB | Yön düzeltme, EXIF temizliği, küçültme ve WebP dönüşümü |
| GIF | 10 MB | Orijinal içerik korunur |
| PDF | 20 MB | Orijinal içerik korunur |

- Görsellerde en fazla 40 milyon piksel kabul ediliyor.
- GIF dışındaki görsellerin uzun kenarı en fazla 2560 piksel olacak şekilde küçültülüyor.
- Küçük görseller büyütülmüyor.
- SVG ve HEIC desteklenmiyor.
- PDF türü başlangıç imzasıyla kontrol ediliyor; bu kontrol tam PDF içerik doğrulaması değildir.
- Alt metin en fazla 500 karakter olabilir.

Dosya anahtarları şu yapıda oluşturuluyor:

```text
2026/11/{benzersiz-kimlik}-{dosya-slug}.{uzanti}
```

Anahtar oluşturulduktan sonra değiştirilmiyor.

### Medya sunumu ve kullanım takibi

Public API dosyaları `/media/...` üzerinden sunuyor. Yanıtlarda bir yıllık `immutable` cache kullanılıyor. PDF yanıtlarında `Content-Disposition: inline` bulunuyor.

Markdown içinde göreli adresler kullanılıyor:

```markdown
![Görsel açıklaması](/media/2026/11/ornek-gorsel.webp)

[PDF’yi aç](/media/2026/11/ornek-belge.pdf)
```

Markdown’daki görsel ve bağlantılar ayrıştırılarak `PostMedia` ilişkileri güncelleniyor. Kapak kullanımı ayrıca `CoverImageId` üzerinden takip ediliyor.

- İçerikte veya kapakta kullanılan medya silinemiyor.
- Yazı silindiğinde medya dosyaları silinmiyor.
- Yazıdan kaldırılan medya, başka yerde kullanılmıyorsa kullanılmayanlar listesinde görünüyor.
- Markdown içindeki alt metin esas alınıyor; kütüphanedeki alt metin varsayılan değer olarak tutuluyor.
- Public yazı detayında, içerikteki görseller için adres ve boyut bilgilerini içeren `media` sözlüğü dönüyor.

Taslak yazılara yüklenen dosyalar da URL üzerinden erişilebilir. Bu yapı özel veya hassas dosya paylaşımı için tasarlanmadı.

## Medya endpoint’leri

Aşağıdaki endpoint’ler AdminAPI üzerinde bulunuyor ve `Admin` rolü gerektiriyor.

| Metot | Endpoint | İşlem |
|---|---|---|
| POST | `/api/media` | Multipart dosya yükleme |
| GET | `/api/media` | Sayfalı listeleme ve filtreleme |
| PATCH | `/api/media/{id}/alt` | Varsayılan alt metni güncelleme |
| DELETE | `/api/media/{id}` | Kullanılmayan medyayı silme |
| GET | `/api/media/consistency` | Disk–veritabanı farklarını listeleme |

Listeleme parametreleri:

- `page`
- `pageSize`
- `q`
- `kind`: `1` görsel, `2` PDF
- `unusedOnly`

Tutarlılık kontrolü yalnızca rapor üretir; otomatik dosya veya kayıt silmez. Yükleme ve silme devam ederken oluşan geçici farklar için kontrol yeniden çalıştırılabilir.

## Hata ve yetki davranışı

| Durum | HTTP kodu |
|---|---|
| Geçersiz veri | 400 |
| Kimlik doğrulaması yok | 401 |
| Gerekli rol yok | 403 |
| Kayıt bulunamadı | 404 |
| Slug çakışması veya kullanımda olan medya | 409 |

AdminAPI işlemleri Bearer token ile çağrılıyor. CORS, public API için `localhost:3000`, AdminAPI için `localhost:3001` adreslerinden gelen tarayıcı isteklerine izin verecek şekilde ayarlı.

## Yapılan kontroller

Geliştirme sırasında Postman ile şu akışları kontrol ettim:

- Medya yükleme ve public URL’den görüntüleme
- Aynı dosyanın tekrar ve eşzamanlı yüklenmesi
- Görsel dönüşümü ve dosya boyutu sınırları
- Medya listeleme ve filtreleme
- Alt metin güncelleme
- Kullanılmayan medya silme
- İçerikte kullanılan medya için silme engeli
- Eşzamanlı kullanım durumunda silme koruması
- Public detayda görsel boyutları
- SEO alanlarının kaydı ve uzunluk kontrolleri
- 401 ve 403 yanıtları
- İzin verilen ve verilmeyen origin’ler için CORS header’ları

Bu kontroller manuel API testleridir.

## Sonraki çalışmalar

- Admin medya kütüphanesi ve kapak seçme arayüzü
- Editörde sürükle-bırak ve panodan görsel yükleme
- Blog arayüzünde medya boyutlarının kullanılması
- Azure Blob Storage geçişi
- Production dosya sunumu ve yedekleme düzeni

Yerel depolamada yedekleme yapılırken veritabanı ile medya klasörünün birlikte ele alınması gerekiyor.