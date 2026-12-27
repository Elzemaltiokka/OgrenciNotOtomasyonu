# Öğrenci Ders Notu ve Başarı Analiz Otomasyonu

**Programlama Temelleri** dersi ekip projesi — 2026-2027 Güz, Konu 2
Manisa Celal Bayar Üniversitesi, Kırkağaç MYO, Bilgisayar Programcılığı

C# ile yazılmış bir konsol uygulamasıdır. Öğrencilerin vize ve final notlarını çok boyutlu bir dizide tutar; ağırlıklı ortalamayı ve harf notunu hesaplar, öğrencileri arar ve sıralar, sınıf ortalamasını ve başarılı öğrenci sayısını özyinelemeli (recursive) metotlarla bulur. Veritabanı kullanılmaz; veriler program çalışırken bellekteki dizilerde tutulur.

## Ekip

| Üye | Ad Soyad | GitHub | Sorumlu olduğu dosyalar |
|---|---|---|---|
| 1. Üye (depo sahibi) | Elzem Altıokka | [@Elzemaltiokka](https://github.com/Elzemaltiokka) | `Program.cs`, `NotIslemleri.cs`, `Listeleme.cs` |
| 2. Üye | [Caner Solak] | [@Canersolak10](https://github.com/Canersolak10) | `Arama.cs`, `Siralama.cs`, `Istatistik.cs` |

## Özellikler

1. **Öğrenci ekle:** Numara, ad soyad, vize ve final girilir. Hatalı girişler (`abc`, `120`, `-5`, boş numara, aynı numara) döngü ve `TryParse` ile yeniden sorulur.
2. **Öğrencileri listele:** Vize, final, ortalama, harf notu ve başarı durumu tablo halinde, durum renkli gösterilir.
3. **Öğrenci ara:** Ad, soyad ya da numaranın bir kısmıyla arama; büyük/küçük harf fark etmez (`İREM` = `irem`).
4. **Sıralı liste:** `Array.Sort` ile ortalamaya göre başarı sıralaması veya Türkçe alfabeye göre ad sıralaması.
5. **Sınıf başarı analizi:** Özyinelemeli sınıf ortalaması ve başarı sayacı, vize/final ortalamaları, en yüksek ve en düşük not, harf notu dağılımı.

Program açılırken deneme için 10 örnek öğrenci yüklenir (`NotIslemleri.cs` → `OrnekVerileriYukle`).

## Hesaplama kuralları

**Ağırlıklı ortalama = Vize × %40 + Final × %60**

Harf notu `if – else if` zinciriyle belirlenir:

| Ortalama | Harf notu | Durum |
|---|---|---|
| 90 – 100 | AA | Başarılı |
| 85 – 89 | BA | Başarılı |
| 80 – 84 | BB | Başarılı |
| 75 – 79 | CB | Başarılı |
| 70 – 74 | CC | Başarılı |
| 65 – 69 | DC | Koşullu başarılı |
| 60 – 64 | DD | Koşullu başarılı |
| 50 – 59 | FD | Başarısız |
| 0 – 49 | FF | Başarısız |

Harf aralıkları MCBÜ'nün yayımladığı not tablosundan alınmıştır. Program basitleştirilmiş mutlak değerlendirme yapar. 
Ağırlıklar ve sınırlar `Program.cs` içindeki sabitlerden değiştirilebilir.

## Ders konularının koddaki karşılığı

| Konu | Koddaki yeri |
|---|---|
| Sabitler ve değişken kapsamı | `const` sabitler; bütün dosyalardan erişilen sınıf düzeyi `static` diziler; metot içindeki yerel değişkenler (`Main` içindeki `secim` gibi) |
| Çok boyutlu dizi | `double[,] notlar` → `notlar[öğrenci, VIZE]`, `notlar[öğrenci, FINAL]` |
| Karar yapıları | Ana menüde `switch-case`; harf notu ve başarı durumunda `if – else if` |
| Döngüler | `do-while` (ana menü, not girişi), `while` (numara ve ad kontrolü), `for` (listeleme, arama, sıralama), `foreach` (rakam kontrolü, harf dağılımı) |
| Operatörler | Aritmetik (`*`, `+`, `-`, `/`), karşılaştırma (`>=`, `<`, `==`, `!=`), mantıksal (`&&`, `\|\|`, `!`), üçlü (`? :`), `++`, tür dönüşümü `(double)` |
| String işlemleri | `Trim`, `Split`, `Join`, `Substring`, `ToUpper`, `ToLower`, `Contains`, `Replace`, `IsNullOrWhiteSpace`, `Length` |
| Metotlar | Değer döndüren (`AgirlikliOrtalama`, `HarfNotuBelirle`, `NotOku`) ve `void` metotlar, parametreler |
| Dizi metotları | `Array.Copy`, `Array.Sort(anahtarlar, indeksler)`, `Array.Reverse` |
| Hatalı veri kontrolü | `double.TryParse` + döngü |
| Özyinelemeli metotlar | `OrtalamaToplami`, `SutunToplami`, `BasariliSay` (`Istatistik.cs`) |

## Çalıştırma

- **Visual Studio:** `OgrenciNotOtomasyonu.sln` dosyasını açın ve **F5** ile çalıştırın (Visual Studio 2022 sürüm 17.8 veya daha yenisi).
- **Komut satırı:** `dotnet run --project OgrenciNotOtomasyonu`
- **Gereksinim:** .NET 8 SDK veya daha yeni bir sürüm.

## Proje yapısı

```
OgrenciNotOtomasyonu.sln
OgrenciNotOtomasyonu/
├── OgrenciNotOtomasyonu.csproj
├── Program.cs         Ana menü, sabitler, ortak diziler
├── NotIslemleri.cs    Not girişi, ağırlıklı ortalama, harf notu
├── Listeleme.cs       Tablo halinde listeleme
├── Arama.cs           Ad / numara ile arama
├── Siralama.cs        Array.Sort ile sıralama
└── Istatistik.cs      Özyinelemeli sınıf analizi
```

`Program` sınıfı `partial` (parçalı) tanımlandığı için metotları bu dosyalara bölünmüştür; her ekip üyesi kendi dosyasında çalışır.
