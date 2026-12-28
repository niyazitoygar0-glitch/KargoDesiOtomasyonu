using System;

namespace KargoDesiOtomasyonu
{
    /// <summary>
    /// Kargo desi hesabı, paket sınıflandırma, taban ücret ve
    /// öz yinelemeli (recursive) aktarma bölgesi ek ücret hesaplamalarını içerir.
    /// </summary>
    public static class KargoHesaplayici
    {
        // Sınıf kapsamındaki sabitler (const)
        public const double DesiBoleni = 3000.0;
        public const double KucukPaketTabanUcret = 85.0;
        public const double OrtaPaketTabanUcret = 145.0;
        public const double BuyukPaketTabanUcret = 230.0;
        public const double KucukDesiUstSinir = 5.0;
        public const double OrtaDesiUstSinir = 15.0;

        /// <summary>
        /// En, boy ve yükseklik (cm) değerlerinden desi hesabını yapan değer döndüren metot.
        /// Formül: (En * Boy * Yükseklik) / 3000
        /// </summary>
        public static double DesiHesapla(double en, double boy, double yukseklik)
        {
            double hacim = en * boy * yukseklik;
            double desi = hacim / DesiBoleni;
            return Math.Round(desi, 2);
        }

        /// <summary>
        /// Desi değerine göre paketi 'Küçük', 'Orta' veya 'Büyük' sınıfına ayırır.
        /// </summary>
        public static string PaketSinifiBelirle(double desi)
        {
            if (desi <= KucukDesiUstSinir)
            {
                return "Küçük";
            }
            else if (desi <= OrtaDesiUstSinir)
            {
                return "Orta";
            }
            else
            {
                return "Büyük";
            }
        }

        /// <summary>
        /// Paket sınıfına göre taban kargo ücretini switch-case yapısıyla döndürür.
        /// </summary>
        public static double TabanUcretBelirle(string paketSinifi)
        {
            switch (paketSinifi)
            {
                case "Küçük":
                    return KucukPaketTabanUcret;
                case "Orta":
                    return OrtaPaketTabanUcret;
                case "Büyük":
                    return BuyukPaketTabanUcret;
                default:
                    return BuyukPaketTabanUcret;
            }
        }

        /// <summary>
        /// Aktarma bölgesi sayısına göre kademeli mesafe ek ücretini ÖZ YİNELEMELİ (recursive) hesaplar.
        /// Kural:
        /// - 0 aktarma (temel durum): 0 TL
        /// - n. aktarma bölgesi ücreti: 20 TL + (n - 1) * 5 TL (her ek aktarmada kademeli artış)
        /// Örnek: 1 aktarma = 20 TL, 2 aktarma = 20 + 25 = 45 TL, 3 aktarma = 45 + 30 = 75 TL
        /// </summary>
        public static double AktarmaEkUcretiHesaplaRecursive(int aktarmaBolgesiSayisi)
        {
            // Temel durum (Base Case): Aktarma yoksa ek ücret 0 TL
            if (aktarmaBolgesiSayisi <= 0)
            {
                return 0.0;
            }

            // Bu kademenin ücreti + önceki aktarma bölgelerinin toplamı (Recursive Call)
            double buKademeUcreti = 20.0 + (aktarmaBolgesiSayisi - 1) * 5.0;
            return buKademeUcreti + AktarmaEkUcretiHesaplaRecursive(aktarmaBolgesiSayisi - 1);
        }

        /// <summary>
        /// Taban ücret, desi katsayısı ve aktarma ek ücretini birleştirerek toplam kargo ücretini hesaplar.
        /// </summary>
        public static double ToplamUcretHesapla(double desi, string paketSinifi, int aktarmaSayisi, out double tabanUcret, out double aktarmaUcreti)
        {
            tabanUcret = TabanUcretBelirle(paketSinifi);
            aktarmaUcreti = AktarmaEkUcretiHesaplaRecursive(aktarmaSayisi);
            double desiEkUcreti = desi * 4.5; // Her desi için birim ağırlık/hacim payı
            return Math.Round(tabanUcret + desiEkUcreti + aktarmaUcreti, 2);
        }
    }
}
