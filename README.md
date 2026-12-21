# Pedal · CET 301
A local multi-profile .NET 10 MAUI campus bike rental simulation with a safety lesson and two practice questions. All six bikes, stations and prices are fictional. No account, physical lock, real payment or server. English interface. Windows and Android targets.

## Windows ile ilk çalıştırma
1. ZIP dosyasını tamamen ayıkla. Windows 11'de örnek konum C:\Projects\Pedal.
2. Visual Studio 2026 Community kur. Installer > Workloads bölümünde .NET Multi-platform App UI development seç. Varsayılan .NET 10, Windows ve Android araçlarını bırak. Mevcut kurulum için Modify kullan.
3. Visual Studio > Open a project or solution > Pedal.csproj. Paketleri indirmesi için internet açık olsun. Üstte Windows Machine seç, Ctrl+F5. Android için bir emülatör veya USB hata ayıklaması açık Android cihaz seçebilirsin.
4. Terminalde proje klasöründeyken aşağıdaki komutları ayrı ayrı kullanabilirsin.

```
dotnet --version
dotnet workload list
dotnet restore Pedal.csproj
dotnet build Pedal.csproj -f net10.0-windows10.0.19041.0
```

Eksik workload hatasında Visual Studio Installer > Modify ile MAUI seçimini kontrol et. Paket hatasında NuGet.org kaynağının etkin olduğunu kontrol et. SQLite için ayrıca sunucu kurma.

## Mac ve Android
.NET 10 SDK, VS Code ve Microsoft .NET MAUI uzantısını kur. Terminalde dotnet workload install maui-android çalıştır. Uzantının Android kurulum yönergelerinden JDK, Android SDK ve sanal cihazı ayarla. VS Code'da Pedal klasörünü aç, Android emülatörünü hedef seç, F5. iOS hedefi yok.

## Demo ve kontrol
- Profile ekranında 2020000001 yaz, Open profile seç. 100 TL demo bakiyesi gelir. Gerçek öğrenci bilgisi girme. Numara yerel profil anahtarıdır, kimlik doğrulaması yoktur.
- Güney, Kuzey, Hisar ve Uçaksavar örnek istasyonlardır. Eksi bakiyeyle iadeye izin verilir. Tekrar kiralamak için en az ilk saat ücreti gerekir. Geçmiş silme ücret iadesi oluşturmaz.
- My ride ekranında saniyelik sayaç cihaz saatini kullanır. Sekmeden çıkınca ekran güncellemesi durur, süre işlemeye devam eder.
- İlk sürümün verileri taşınmaz. Bu sürüm ayrı bir veritabanı açar.
- Learn ekranında dersi oku. Hatalı yanıtta ipucunu gör. Doğru sıra ikinci seçenek, sonra ilk seçenek.
- Bikes ekranında Electric ara, P05'i kirala. Tek aktif kiralama kuralını kontrol et. Uygulamayı kapatıp aç.
- My ride ekranında Hisar seç ve Confirm return ile bitir. İlk saat 45 TL, sonraki her başlayan saat 45 TL. Bikes ekranında yeni konumu doğrula.
- History ekranında kaydı seç ve sil. Toplam azalır, bisikletin konumu korunur. Silme kalıcıdır.
- .NET 10 SDK ile arayüzsüz kontrol: dotnet run --project Checks/Check.csproj
  Geçici SQLite dosyası kullanır. Başarı çıktısı PASS. Bu işlem ekranları test etmez.

## Kodu anlatırken
Models/Ride.cs içindeki Bike bir record. Ride.Cost başlayan saat sayısını yukarı yuvarlar. Views klasöründeki XAML sayfaları aynı CampusViewModel nesnesini kullanır. Search değişince LINQ filtrelemesi çalışır. ObservableCollection değişiklikleri CollectionView ekranına aktarır. RentCommand seçilen Bike nesnesini alır. IRideStore arayüzü sayesinde ViewModel SQLite kodunu bilmez. MauiProgram bağımlılıkları kaydeder. RideStore SQLite işlemlerini yürütür. İade ve park konumu tek transaction içinde kaydedilir. Kalıcı veri FileSystem.AppDataDirectory altındaki campus_v2.db3 dosyasındadır. Quiz ilerlemesi geçicidir.

## Teslim
Hocanın final için verdiği Classroom bağlantısı varsa onu kullan. GitHub Desktop ile depoyu klonla, yeni dal aç, Pedal.csproj ve yanındaki dosyaları depo köküne kopyala. Gizli .github ve .gitignore dosyalarını da dahil et. Var olan ders dosyalarını ezme. Kendi değişikliklerini yapıp test ettikçe anlamlı commitler oluştur. AI-USAGE.md dosyasını kendi katkılarınla güncelle. Publish branch / Push origin, pull request, başarılı Actions kontrolü, merge. Ana dalda dosyaları ve hocanın erişimini doğrula. Moodle'a depo adresini gönder. Classroom yoksa hocanın izin verdiği bir GitHub deposu kullan.
