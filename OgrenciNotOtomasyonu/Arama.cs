using System;

namespace OgrenciNotOtomasyonu
{
    //Ad, soyad veya numaraya göre öğrenci arama
    partial class Program
    {
        static void OgrenciAra()
        {
            BaslikYaz("Öğrenci Ara");

            if (ogrenciSayisi == 0)
            {
                Console.WriteLine("Aranacak öğrenci yok.");
                return;
            }

            string aranan = Oku("Ad, soyad veya numara (bir kısmı yeterli): ");
            if (string.IsNullOrWhiteSpace(aranan))
            {
                Console.WriteLine("Arama metni boş olamaz.");
                return;
            }
            string arananKucuk = aranan.ToLower();
            int bulunan = 0;
            Console.WriteLine();

            for (int i = 0; i < ogrenciSayisi; i++)
            {
                bool adUyuyor = adSoyadlar[i].ToLower().Contains(arananKucuk);
                bool numaraUyuyor = numaralar[i].Contains(aranan);

                if (adUyuyor || numaraUyuyor)
                {
                    if (bulunan == 0)
                        TabloBasligiYaz();   
                    bulunan++;
                    OgrenciSatiriYaz(i, bulunan);
                }
            }

            Console.WriteLine();
            if (bulunan == 0)
                Console.WriteLine($"\"{aranan}\" ile eşleşen öğrenci bulunamadı.");
            else
                Console.WriteLine($"\"{aranan}\" için {bulunan} öğrenci bulundu.");
        }
    }
}
