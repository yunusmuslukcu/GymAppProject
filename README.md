GymApp - Spor Salonu Yönetim Sistemi

Spor salonları için geliştirdiğim kapsamlı bir üye ve antrenman takip uygulaması. Windows Forms ile modern bir arayüz, Entity Framework Core ile güçlü veritabanı yönetimi ve katmanlı mimari ile sürdürülebilir kod yapısı sunuyor.

Özellikler

- Üye Yönetimi: Üye kaydı, düzenleme, silme ve listeleme. Her üyeye özel kod (BiruniGYM-0001 formatında) atanıyor.
- Egzersiz Yönetimi: Kas gruplarına göre (Göğüs, Sırt, Omuz, Bacak, vb.) kategorize edilmiş egzersiz havuzu.
- Antrenman Programları: Programları oluşturma, egzersiz atama ve üyelere program bağlama.
- Kullanıcı Girişi: Güvenli login sistemi, hatalı giriş denemelerinde hesap kilitleme.
- Modern UI/UX: Gölge efektleri, hover animasyonları ve tutarlı renk paleti.

Teknolojiler

- Sunum Windows Forms (.NET 8) 
- İş Mantığı C# Service/Manager Pattern 
- Veri Erişim Entity Framework Core 8 + SQL Server 
- Mimari N-Tier Architecture, Repository Pattern, Dependency Injection 

Proje Yapısı

GymApp
1) GymAppEntities           - Entity sınıfları (Member, Exercise, TrainingProgram, vb.)
2) GymAppDataAccessLayer    - Repository'ler ve DbContext
3) GymAppBusiness           - Service/Manager sınıfları, iş kuralları
4) GymAppPresentation       - Windows Forms UI, UserControl'ler


Kurulum

Gereksinimler
- .NET 8 SDK
- SQL Server (Express veya üstü)
- Visual Studio 2022+

Varsayılan Giriş Bilgileri
- Kullanıcı Adı: admin
- Şifre: Admin123!

Ekran Görüntüleri

Uygulamayı çalıştırdıktan sonra sol menüden ilgili modüllere erişebilirsiniz:
- Üye Yönetimi
- Egzersiz Yönetimi  
- Antrenman Programları
- Üye-Program Ataması
- Program-Egzersiz Ataması

Mimari Kararlar

Neden N-Tier Architecture?
Projeyi katmanlara ayırmak hem test edilebilirliği artırdı hem de kodun bakımını kolaylaştırdı. Business katmanı değişse bile Presentation katmanını etkilemiyor.

Neden Dependency Injection?
ServiceExtensions.cs dosyasında tüm bağımlılıkları merkezi olarak yönetiyorum. Bu sayede servisler arası bağımlılık minimum düzeyde.

Entity İlişkileri

Member (1) ─────< MemberTraining >───── (N) TrainingProgram
                                               │
TrainingProgram (1) ───< TrainingProgramExercise >─── (N) Exercise


Gelecek Planları

- Üye fotoğrafı ekleme
- Raporlama modülü (aylık üye sayısı, popüler programlar)
- REST API versiyonu (ASP.NET Core Web API)
- Mobil uygulama entegrasyonu

Lisans

Bu proje eğitim amaçlı geliştirilmiştir.


