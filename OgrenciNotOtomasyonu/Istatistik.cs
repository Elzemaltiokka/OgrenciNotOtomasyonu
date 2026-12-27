using System;

namespace OgrenciNotOtomasyonu
{
    //Özyinelemeli (recursive) sınıf ortalaması, başarı sayacı ve sınıf analizi
    partial class Program
    {
    
        static double OrtalamaToplami(int n)
        {
            if (n == 0)
                return 0;
            return ortalamalar[n - 1] + OrtalamaToplami(n - 1);
        }

        //ÖZYİNELEMELİ METODU Çok boyutlu dizide bir sütunun (VIZE ya da FINAL) toplamı
        static double SutunToplami(int sutun, int n)
        {
            if (n == 0)
                return 0;
            return notlar[n - 1, sutun] + SutunToplami(sutun, n - 1);
        }

        // ÖZYİNELEMELİ METODU İlk n öğrenciden ortalaması "sinir" ve üzerinde olanların sayısı
    
        static int BasariliSay(int n, double sinir)
        {
            if (n == 0)
                return 0;
            int buOgrenci = ortalamalar[n - 1] >= sinir ? 1 : 0;   // Üçlü (ternary) operatör
            return buOgrenci + BasariliSay(n - 1, sinir);
        }

        //Sınıf başarı analizi
        static void SinifAnalizi()
        {
            BaslikYaz("Sınıf Başarı Analizi");

            if (ogrenciSayisi == 0)
            {
                Console.WriteLine("Analiz için önce öğrenci eklenmelidir.");
                return;
            }

            int n = ogrenciSayisi;
            double sinifOrtalamasi = OrtalamaToplami(n) / n;
            double vizeOrtalamasi = SutunToplami(VIZE, n) / n;
            double finalOrtalamasi = SutunToplami(FINAL, n) / n;

            int basarili = BasariliSay(n, BASARI_SINIRI);          // CC ve üzeri
            int gecebilen = BasariliSay(n, KOSULLU_SINIRI);        // DD ve üzeri (koşullular dahil)
            int kosullu = gecebilen - basarili;
            int basarisiz = n - gecebilen;
            int ortalamaUstu = BasariliSay(n, sinifOrtalamasi);    // Aynı özyinelemeli metot, farklı sınırla
            double basariYuzdesi = (double)basarili / n * 100;

            // En yüksek ve en düşük ortalamalı öğrencinin dizideki yeri (for döngüsü)
            int enYuksek = 0, enDusuk = 0;
            for (int i = 1; i < n; i++)
            {
                if (ortalamalar[i] > ortalamalar[enYuksek]) enYuksek = i;
                if (ortalamalar[i] < ortalamalar[enDusuk]) enDusuk = i;
            }

            Console.WriteLine($"Öğrenci sayısı            : {n}");
            Console.WriteLine($"Vize ortalaması           : {vizeOrtalamasi:F2}");
            Console.WriteLine($"Final ortalaması          : {finalOrtalamasi:F2}");
            Console.WriteLine($"Sınıf ortalaması          : {sinifOrtalamasi:F2} ({HarfNotuBelirle(sinifOrtalamasi)})");
            Console.WriteLine($"En yüksek ortalama        : {ortalamalar[enYuksek]:F2} - {adSoyadlar[enYuksek]}");
            Console.WriteLine($"En düşük ortalama         : {ortalamalar[enDusuk]:F2} - {adSoyadlar[enDusuk]}");
            Console.WriteLine($"Sınıf ortalaması ve üstü  : {ortalamaUstu} öğrenci");
            Console.WriteLine();
            Console.WriteLine($"Başarılı  (AA-CC)         : {basarili}");
            Console.WriteLine($"Koşullu   (DC-DD)         : {kosullu}");
            Console.WriteLine($"Başarısız (FD-FF)         : {basarisiz}");
            Console.WriteLine($"Başarı oranı              : %{basariYuzdesi:F1}");
            Console.WriteLine();

            // Harf notu dağılımı-
            Console.WriteLine("Harf notu dağılımı:");
            string[] harfler = { "AA", "BA", "BB", "CB", "CC", "DC", "DD", "FD", "FF" };
            foreach (string harf in harfler)
            {
                int adet = 0;
                for (int i = 0; i < n; i++)
                {
                    if (harfNotlari[i] == harf)
                        adet++;
                }
                Console.WriteLine($"  {harf}: {adet,2}  {new string('*', adet)}");
            }
        }
    }
}
