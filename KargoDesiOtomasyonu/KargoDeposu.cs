using System;

namespace KargoDesiOtomasyonu
{
    /// <summary>
    /// Gönderi kayıtlarını paralel dizilerde saklar; string metotlarıyla arama,
    /// Array.Sort ile ücret sıralama ve özet istatistik işlemlerini yürütür.
    /// </summary>
    public class KargoDeposu
    {
        public const int MaksimumKapasite = 100;

        // Paralel diziler (Veritabanı yerine bellekte dizi tabanlı saklama)
        private readonly string[] _takipNolari = new string[MaksimumKapasite];
        private readonly string[] _gondericiler = new string[MaksimumKapasite];
        private readonly string[] _alicilar = new string[MaksimumKapasite];
        private readonly double[] _desiler = new double[MaksimumKapasite];
        private readonly string[] _siniflar = new string[MaksimumKapasite];
        private readonly int[] _aktarmaSayilari = new int[MaksimumKapasite];
        private readonly double[] _toplamUcretler = new double[MaksimumKapasite];

        private int _kayitSayisi = 0;

        public int KayitSayisi => _kayitSayisi;

        public KargoDeposu()
        {
            OrnekKayitlariYukle();
        }

        /// <summary>
        /// Program başlangıcında test ve sunum kolaylığı için örnek gönderiler ekler.
        /// </summary>
        private void OrnekKayitlariYukle()
        {
            GonderiEkle("Ahmet Yılmaz", "Ayşe Demir", 20, 15, 10, 1);
            GonderiEkle("Zeynep Kaya", "Mehmet Çelik", 40, 30, 25, 2);
            GonderiEkle("Can Öztürk", "Elif Şahin", 60, 45, 35, 3);
        }

        /// <summary>
        /// Yeni gönderi hesaplar, otomatik takip numarası üretir ve dizilere kaydeder.
        /// </summary>
        public string GonderiEkle(
            string gonderici,
            string alici,
            double en,
            double boy,
            double yukseklik,
            int aktarmaSayisi)
        {
            if (_kayitSayisi >= MaksimumKapasite)
            {
                throw new InvalidOperationException("Kargo deposu maksimum kapasiteye ulaştı!");
            }

            // String metotları ile temizleme ve biçimlendirme
            string temizGonderici = gonderici.Trim();
            string temizAlici = alici.Trim();

            double desi = KargoHesaplayici.DesiHesapla(en, boy, yukseklik);
            string sinif = KargoHesaplayici.PaketSinifiBelirle(desi);
            double toplam = KargoHesaplayici.ToplamUcretHesapla(
                desi, sinif, aktarmaSayisi, out _, out _);

            string takipNo = $"KRG-2026-{(_kayitSayisi + 1):D4}";

            _takipNolari[_kayitSayisi] = takipNo;
            _gondericiler[_kayitSayisi] = temizGonderici;
            _alicilar[_kayitSayisi] = temizAlici;
            _desiler[_kayitSayisi] = desi;
            _siniflar[_kayitSayisi] = sinif;
            _aktarmaSayilari[_kayitSayisi] = aktarmaSayisi;
            _toplamUcretler[_kayitSayisi] = toplam;

            _kayitSayisi++;
            return takipNo;
        }

        /// <summary>
        /// Tüm gönderileri tablo halinde listeler.
        /// </summary>
        public void TumGonderileriListele()
        {
            if (_kayitSayisi == 0)
            {
                Console.WriteLine("Kayıtlı gönderi bulunmamaktadır.");
                return;
            }

            TabloBasligiYazdir();
            for (int i = 0; i < _kayitSayisi; i++)
            {
                SatirYazdir(i);
            }
            Console.WriteLine(new string('-', 98));
            Console.WriteLine($"Toplam Gönderi Sayısı: {_kayitSayisi}");
        }

        /// <summary>
        /// Takip numarası veya alıcı adına göre string metotları (Trim, ToLower, Contains) ile arama yapar.
        /// </summary>
        public void GonderiAra(string aramaMetni)
        {
            string aranan = aramaMetni.Trim().ToLower();
            if (string.IsNullOrEmpty(aranan))
            {
                Console.WriteLine("Arama metni boş olamaz.");
                return;
            }

            int bulunan = 0;
            TabloBasligiYazdir();

            for (int i = 0; i < _kayitSayisi; i++)
            {
                bool takipEslesiyor = _takipNolari[i].ToLower().Contains(aranan);
                bool aliciEslesiyor = _alicilar[i].ToLower().Contains(aranan);

                if (takipEslesiyor || aliciEslesiyor)
                {
                    SatirYazdir(i);
                    bulunan++;
                }
            }

            Console.WriteLine(new string('-', 98));
            if (bulunan == 0)
            {
                Console.WriteLine($"\"{aramaMetni.Trim()}\" ile eşleşen gönderi bulunamadı.");
            }
            else
            {
                Console.WriteLine($"Toplam {bulunan} eşleşen kayıt bulundu.");
            }
        }

        /// <summary>
        /// Array.Sort kullanarak gönderi ücretlerini küçükten büyüğe sıralar ve raporlar.
        /// </summary>
        public void UcreteGoreSiralaVeListele()
        {
            if (_kayitSayisi == 0)
            {
                Console.WriteLine("Sıralanacak gönderi bulunmamaktadır.");
                return;
            }

            // Mevcut aktif kayıtları kopyalayıp Array.Sort(keys, items) ile eşzamanlı sıralama
            double[] siraliUcretler = new double[_kayitSayisi];
            int[] indeksler = new int[_kayitSayisi];

            for (int i = 0; i < _kayitSayisi; i++)
            {
                siraliUcretler[i] = _toplamUcretler[i];
                indeksler[i] = i;
            }

            // Ücret dizisine göre küçükten büyüğe sıralama (Array.Sort)
            Array.Sort(siraliUcretler, indeksler);

            Console.WriteLine("\n--- ÜCRETE GÖRE SIRALANMIŞ GÖNDERİLER (EN DÜŞÜKTEN EN YÜKSEĞE) ---");
            TabloBasligiYazdir();
            foreach (int idx in indeksler)
            {
                SatirYazdir(idx);
            }
            Console.WriteLine(new string('-', 98));
            Console.WriteLine($"En Düşük Ücret : {siraliUcretler[0]:F2} TL");
            Console.WriteLine($"En Yüksek Ücret: {siraliUcretler[_kayitSayisi - 1]:F2} TL");
        }

        /// <summary>
        /// Paket sınıflarına göre dağılım ve toplam ciro istatistiklerini hesaplar.
        /// </summary>
        public void IstatistikRaporuYazdir()
        {
            if (_kayitSayisi == 0)
            {
                Console.WriteLine("İstatistik için kayıt bulunmamaktadır.");
                return;
            }

            int kucukSay = 0, ortaSay = 0, buyukSay = 0;
            double toplamCiro = 0.0;
            double toplamDesi = 0.0;

            for (int i = 0; i < _kayitSayisi; i++)
            {
                toplamCiro += _toplamUcretler[i];
                toplamDesi += _desiler[i];

                switch (_siniflar[i])
                {
                    case "Küçük": kucukSay++; break;
                    case "Orta": ortaSay++; break;
                    case "Büyük": buyukSay++; break;
                }
            }

            double ortalamaUcret = toplamCiro / _kayitSayisi;
            double ortalamaDesi = toplamDesi / _kayitSayisi;

            Console.WriteLine("\n================ KARGO İSTATİSTİK RAPORU ================");
            Console.WriteLine($"Toplam Gönderi Sayısı : {_kayitSayisi}");
            Console.WriteLine($"Küçük Paket Adedi     : {kucukSay}");
            Console.WriteLine($"Orta Paket Adedi      : {ortaSay}");
            Console.WriteLine($"Büyük Paket Adedi     : {buyukSay}");
            Console.WriteLine($"Ortalama Desi         : {ortalamaDesi:F2}");
            Console.WriteLine($"Ortalama Ücret        : {ortalamaUcret:F2} TL");
            Console.WriteLine($"Toplam Gelir (Ciro)   : {toplamCiro:F2} TL");
            Console.WriteLine("=========================================================");
        }

        private void TabloBasligiYazdir()
        {
            Console.WriteLine(new string('-', 98));
            Console.WriteLine(
                $"{"Takip No",-14} | {"Gönderici",-16} | {"Alıcı",-16} | {"Desi",6} | {"Sınıf",-6} | {"Aktarma",7} | {"Ücret (TL)",12}");
            Console.WriteLine(new string('-', 98));
        }

        private void SatirYazdir(int i)
        {
            Console.WriteLine(
                $"{_takipNolari[i],-14} | {_gondericiler[i],-16} | {_alicilar[i],-16} | {_desiler[i],6:F2} | {_siniflar[i],-6} | {_aktarmaSayilari[i],7} | {_toplamUcretler[i],12:F2}");
        }
    }
}
