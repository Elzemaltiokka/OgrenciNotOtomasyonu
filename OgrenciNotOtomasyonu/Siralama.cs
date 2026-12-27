using System;

namespace OgrenciNotOtomasyonu
{
    // Dizi metotlarıyla sıralama
    partial class Program
    {
        static void SiraliListele()
        {
            BaslikYaz("Sıralı Liste");

            if (ogrenciSayisi == 0)
            {
                Console.WriteLine("Sıralanacak öğrenci yok.");
                return;
            }

            Console.WriteLine("1. Ortalamaya göre (en yüksekten en düşüğe)");
            Console.WriteLine("2. Ada göre (Türkçe alfabe sırası)");
            string secim = Oku("Seçiminiz: ");
            Console.WriteLine();

            // Asıl dizilerin sırası bozulmasın diye öğrencilerin dizideki yerlerini sıralıyoruz.
            int[] indeksler = new int[ogrenciSayisi];
            for (int i = 0; i < ogrenciSayisi; i++)
                indeksler[i] = i;

            if (secim == "1")
            {
                double[] anahtarlar = new double[ogrenciSayisi];
                Array.Copy(ortalamalar, anahtarlar, ogrenciSayisi);   
                Array.Sort(anahtarlar, indeksler);    
                Array.Reverse(indeksler);            
                Console.WriteLine("Başarı sıralaması (ortalamaya göre):");
            }
            else if (secim == "2")
            {
                string[] anahtarlar = new string[ogrenciSayisi];
                Array.Copy(adSoyadlar, anahtarlar, ogrenciSayisi);
                Array.Sort(anahtarlar, indeksler);  
                Console.WriteLine("Ada göre sıralı liste:");
            }
            else
            {
                Console.WriteLine("Geçersiz seçim! 1 veya 2 girmelisiniz.");
                return;
            }

            TabloBasligiYaz();
            for (int s = 0; s < indeksler.Length; s++)
                OgrenciSatiriYaz(indeksler[s], s + 1);
        }
    }
}
