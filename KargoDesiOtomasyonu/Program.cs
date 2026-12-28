using System;
using System.Text;

namespace KargoDesiOtomasyonu
{
    /// <summary>
    /// BLI 1117 Programlama Temelleri — Konu 5: Kargo Desi ve Ücret Hesaplama Otomasyonu
    /// Ana menü, kullanıcı girdi doğrulaması (TryParse) ve modül yönetimi.
    /// </summary>
    internal class Program
    {
        private static readonly KargoDeposu Depo = new KargoDeposu();

        private static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            bool devamEt = true;

            while (devamEt)
            {
                AnaMenuyuYazdir();
                Console.Write("Seçiminiz (1-6): ");
                string secim = (Console.ReadLine() ?? "").Trim();

                Console.WriteLine();
                switch (secim)
                {
                    case "1":
                        YeniGonderiKaydiOlustur();
                        break;
                    case "2":
                        Depo.TumGonderileriListele();
                        break;
                    case "3":
                        AramaEkrani();
                        break;
                    case "4":
                        Depo.UcreteGoreSiralaVeListele();
                        break;
                    case "5":
                        Depo.IstatistikRaporuYazdir();
                        break;
                    case "6":
                        devamEt = false;
                        Console.WriteLine("Programdan çıkılıyor. İyi günler dileriz!");
                        break;
                    default:
                        Console.WriteLine("Geçersiz seçim! Lütfen 1 ile 6 arasında bir değer giriniz.");
                        break;
                }

                if (devamEt && !Console.IsInputRedirected)
                {
                    Console.WriteLine("\nDevam etmek için bir tuşa basınız...");
                    Console.ReadKey(true);
                }
            }
        }

        private static void AnaMenuyuYazdir()
        {
            if (!Console.IsInputRedirected)
            {
                Console.Clear();
            }
            Console.WriteLine("============================================================");
            Console.WriteLine("      KARGO DESİ VE ÜCRET HESAPLAMA OTOMASYONU (v1.0)       ");
            Console.WriteLine("============================================================");
            Console.WriteLine("  1. Yeni Kargo Gönderisi Ekle ve Ücret Hesapla");
            Console.WriteLine("  2. Tüm Gönderileri Listele");
            Console.WriteLine("  3. Gönderi Ara (Takip No / Alıcı Adı)");
            Console.WriteLine("  4. Gönderileri Ücrete Göre Sırala (Array.Sort)");
            Console.WriteLine("  5. İstatistik ve Ciro Raporu");
            Console.WriteLine("  6. Çıkış");
            Console.WriteLine("============================================================");
        }

        private static void YeniGonderiKaydiOlustur()
        {
            Console.WriteLine("--- YENİ KARGO GÖNDERİSİ ---");

            string gonderici = BosOlmayanMetinOku("Gönderici Ad Soyad: ");
            string alici = BosOlmayanMetinOku("Alıcı Ad Soyad    : ");

            // Sıfır veya negatif değerlere karşı TryParse doğrulama döngüsü
            double en = PozitifOndalikOku("Kargo Eni (cm)       : ");
            double boy = PozitifOndalikOku("Kargo Boyu (cm)      : ");
            double yukseklik = PozitifOndalikOku("Kargo Yüksekliği (cm): ");
            int aktarmaSayisi = NegatifOlmayanTamSayiOku("Aktarma Bölgesi Sayısı (0-10): ", 0, 10);

            double desi = KargoHesaplayici.DesiHesapla(en, boy, yukseklik);
            string paketSinifi = KargoHesaplayici.PaketSinifiBelirle(desi);
            double toplamUcret = KargoHesaplayici.ToplamUcretHesapla(
                desi, paketSinifi, aktarmaSayisi, out double tabanUcret, out double aktarmaEkUcreti);

            string takipNo = Depo.GonderiEkle(gonderici, alici, en, boy, yukseklik, aktarmaSayisi);

            Console.WriteLine("\n>>> GÖNDERİ BAŞARIYLA KAYDEDİLDİ <<<");
            Console.WriteLine($"Takip Numarası    : {takipNo}");
            Console.WriteLine($"Hesaplanan Desi   : {desi:F2}");
            Console.WriteLine($"Paket Sınıfı      : {paketSinifi}");
            Console.WriteLine($"Taban Ücret       : {tabanUcret:F2} TL");
            Console.WriteLine($"Desi Payı (x4.5)  : {(desi * 4.5):F2} TL");
            Console.WriteLine($"Aktarma Ek Ücreti : {aktarmaEkUcreti:F2} TL ({aktarmaSayisi} aktarma - Recursive)");
            Console.WriteLine($"TOPLAM ÜCRET      : {toplamUcret:F2} TL");
        }

        private static void AramaEkrani()
        {
            Console.WriteLine("--- GÖNDERİ ARAMA ---");
            Console.Write("Takip No veya Alıcı Adı giriniz: ");
            string sorgu = Console.ReadLine() ?? "";
            Depo.GonderiAra(sorgu);
        }

        private static string BosOlmayanMetinOku(string etiket)
        {
            while (true)
            {
                Console.Write(etiket);
                string girdi = (Console.ReadLine() ?? "").Trim();
                if (!string.IsNullOrWhiteSpace(girdi))
                {
                    return girdi;
                }
                Console.WriteLine("Hata: Bu alan boş bırakılamaz. Lütfen tekrar deneyin.");
            }
        }

        private static double PozitifOndalikOku(string etiket)
        {
            while (true)
            {
                Console.Write(etiket);
                string girdi = (Console.ReadLine() ?? "").Trim().Replace(',', '.');
                if (double.TryParse(girdi, System.Globalization.NumberStyles.Any,
                        System.Globalization.CultureInfo.InvariantCulture, out double deger) && deger > 0)
                {
                    return deger;
                }
                Console.WriteLine("Hata: Lütfen sıfırdan büyük geçerli bir sayısal değer giriniz!");
            }
        }

        private static int NegatifOlmayanTamSayiOku(string etiket, int min, int max)
        {
            while (true)
            {
                Console.Write(etiket);
                string girdi = (Console.ReadLine() ?? "").Trim();
                if (int.TryParse(girdi, out int deger) && deger >= min && deger <= max)
                {
                    return deger;
                }
                Console.WriteLine($"Hata: Lütfen {min} ile {max} arasında bir tam sayı giriniz!");
            }
        }
    }
}
