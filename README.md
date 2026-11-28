# YMH219-KeyEventLogger

Aktif uygulama penceresindeki `KeyDown` olaylarını zaman bilgisiyle listeleyen eğitsel bir Windows Forms uygulamasıdır. Yalnızca tuş adları kaydedilir; tuşla yazılan metin toplanmaz.

## Özellikler

- Başlat / Durdur ile görünür kayıt durumu
- Tuş adı ve milisaniye duyarlığında zaman damgası
- Temizle ve kullanıcı tarafından seçilen `.txt` dosyasına dışa aktarma
- Uygulama penceresi odaktayken çalışan `KeyPreview` ve `KeyDown` olayları

## Teknolojiler

- C# ve .NET 10 Windows Forms (`net10.0-windows`)
- `KeyDown`, `SaveFileDialog`, `File.WriteAllLines`
- Harici NuGet paketi yok

## Çalıştırma

Windows ve .NET 10 SDK gerekir. Visual Studio'da `KeyEventLogger.csproj` dosyasını açıp çalıştırın veya proje klasöründe:

```powershell
dotnet run
```

`BAŞLAT` düğmesine basın, koyu tuş alanına tıklayın ve klavyeyi kullanın. `TXT KAYDET` ile olay listesini istediğiniz yere kaydedebilirsiniz.

## Ekran Görüntüleri

Bu görüntüler projedeki `--capture-readme` seçeneğiyle üretildi: `dotnet run -- --capture-readme docs/screenshots`.

![Durdurulmuş kayıt ekranı](docs/screenshots/01-hazir.png)

![Tuş olayları listesi](docs/screenshots/02-olaylar.png)

## Gizlilik ve Sınırlamalar

- Bu bir sistem keylogger'ı değildir. Global klavye kancası, arka plan/gizli çalışma, başlangıçta otomatik çalışma, ağ aktarımı veya başka uygulamalardan veri toplama yoktur.
- Kayıt yalnızca bu form çalışırken ve Başlat seçildikten sonra yapılır. Tuşların metin değerleri değil, `Keys` adları listelenir.
- Yalnızca Windows masaüstünde çalışır.

## Öğrenci Bilgisi

- Ad Soyad: Baver Katar
- Öğrenci No: 250541052
