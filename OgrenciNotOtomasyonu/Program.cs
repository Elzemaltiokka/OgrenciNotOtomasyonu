using System;
using System.Globalization;
using System.Text;

namespace OgrenciNotOtomasyonu
{
    /*
     * BLI 1117 Programlama Temelleri - Ekip Projesi (2026-2027 Güz)
     * Konu 2: Öğrenci Ders Notu ve Başarı Analiz Otomasyonu
     *
     * Program sınıfı "partial" (parçalı) tanımlandı: aynı sınıfın metotları
     * birden fazla .cs dosyasına bölündü, böylece her ekip üyesi kendi dosyasında çalışır.
     *
     *   Program.cs      -> Ana menü, sabitler ve ortak diziler            (1. Üye)
     *   NotIslemleri.cs -> Not girişi, ağırlıklı ortalama, harf notu      (1. Üye)
     *   Listeleme.cs    -> Öğrencileri tablo halinde listeleme            (1. Üye)
     *   Arama.cs        -> Ad / numara ile arama                          (2. Üye)
     *   Siralama.cs     -> Array.Sort ile sıralama                        (2. Üye)
     *   Istatistik.cs   -> Özyinelemeli sınıf ortalaması, başarı sayacı   (2. Üye)
     */
    partial class Program
    {
        // ---------- SABİTLER (const: program boyunca değişmez) ----------
        const int MAKS_OGRENCI = 50;          // Dizilerin kapasitesi
        const double VIZE_AGIRLIGI = 0.40;    // Vize, ortalamanın %40'ı
        const double FINAL_AGIRLIGI = 0.60;   // Final, ortalamanın %60'ı
        const double BASARI_SINIRI = 70;      // 70 ve üzeri (AA-CC): başarılı
        const double KOSULLU_SINIRI = 60;     // 60-69 (DC-DD): koşullu başarılı

        // Çok boyutlu not dizisinin sütun numaraları
        const int VIZE = 0;
        const int FINAL = 1;

        // ---------- ORTAK VERİLER ----------
        // Sınıf düzeyinde (static) tanımlanan bu dizilere bütün dosyalardaki metotlar erişebilir.
        // Bir metodun içinde tanımlanan değişken ise yalnızca o metodun içinde geçerlidir (yerel kapsam).
        static string[] numaralar = new string[MAKS_OGRENCI];
        static string[] adSoyadlar = new string[MAKS_OGRENCI];
        static double[,] notlar = new double[MAKS_OGRENCI, 2];   // notlar[öğrenci, VIZE] ve notlar[öğrenci, FINAL]
        static double[] ortalamalar = new double[MAKS_OGRENCI];
        static string[] harfNotlari = new string[MAKS_OGRENCI];
        static int ogrenciSayisi = 0;                             // Şu an kayıtlı öğrenci sayısı

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;                  // ç, ğ, ı, İ, ö, ş, ü doğru görünsün
            if (OperatingSystem.IsWindows())
                Console.InputEncoding = Encoding.Unicode;            // Windows konsolunda klavyeden Türkçe harf girilebilsin
            CultureInfo.CurrentCulture = new CultureInfo("tr-TR");   // Türkçe alfabe sırası, İ/ı dönüşümü, 72,50 biçimi

            OrnekVerileriYukle();   // Deneme için hazır öğrenciler (NotIslemleri.cs)

            string secim;           // Main metoduna ait yerel değişken
            do
            {
                MenuyuGoster();
                secim = Oku("Seçiminiz: ");
                Console.WriteLine();

                switch (secim)
                {
                    case "1": OgrenciEkle(); break;          // NotIslemleri.cs
                    case "2": OgrencileriListele(); break;   // Listeleme.cs
                    case "3": OgrenciAra(); break;
                    case "4": SiraliListele(); break;
                    case "5": SinifAnalizi(); break;
                    case "0": Console.WriteLine("Programdan çıkılıyor. İyi çalışmalar!"); break;
                    default: Console.WriteLine("Geçersiz seçim! Lütfen menüdeki numaralardan birini girin."); break;
                }

                if (secim != "0")
                {
                    Console.WriteLine();
                    Oku("Ana menüye dönmek için Enter'a basın...");
                }
            } while (secim != "0");
        }

        static void MenuyuGoster()
        {
            if (!Console.IsOutputRedirected)
                Console.Clear();   // Ekranı temizle (çıktı bir dosyaya yönlendirilmişse atla)

            Console.WriteLine("==================================================");
            Console.WriteLine("   ÖĞRENCİ DERS NOTU VE BAŞARI ANALİZ OTOMASYONU");
            Console.WriteLine("==================================================");
            Console.WriteLine($"   Kayıtlı öğrenci : {ogrenciSayisi} / {MAKS_OGRENCI}");
            Console.WriteLine($"   Ortalama        : Vize x %{VIZE_AGIRLIGI * 100:0} + Final x %{FINAL_AGIRLIGI * 100:0}");
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine("   1. Öğrenci ekle");
            Console.WriteLine("   2. Öğrencileri listele");
            Console.WriteLine("   3. Öğrenci ara (ad / numara)");
            Console.WriteLine("   4. Sıralı liste (ortalama / ad)");
            Console.WriteLine("   5. Sınıf başarı analizi");
            Console.WriteLine("   0. Çıkış");
            Console.WriteLine("--------------------------------------------------");
        }

        // Ekrana mesajı yazar; kullanıcının girdiği satırı baştaki/sondaki boşluklar silinmiş olarak döndürür.
        static string Oku(string mesaj)
        {
            Console.Write(mesaj);
            string giris = Console.ReadLine() ?? "";   // Girdi gelmezse (null) boş metin kullan
            return giris.Trim();
        }

        // Her ekranın başına aynı biçimde başlık yazar.
        static void BaslikYaz(string baslik)
        {
            Console.WriteLine("=== " + baslik.ToUpper() + " ===");
            Console.WriteLine();
        }
    }
}
