# Algoritma, Sözde Kod (Pseudocode) ve Akış Diyagramı
**Proje:** Kargo Desi ve Ücret Hesaplama Otomasyonu (BLI 1117 — Konu 5)

---

## 1. Doğal Dil Algoritması
1. **Başla.**
2. Program başlangıcında bellekte paralel diziler (`takipNolari`, `gondericiler`, `alicilar`, `desiler`, `siniflar`, `aktarmaSayilari`, `toplamUcretler`) oluşturulur ve örnek 3 gönderi yüklenir.
3. Kullanıcıya 6 seçenekli ana menü gösterilir: (1) Yeni Gönderi Ekle, (2) Tüm Gönderileri Listele, (3) Gönderi Ara, (4) Ücrete Göre Sırala, (5) İstatistik Raporu, (6) Çıkış.
4. Kullanıcı **1 (Yeni Gönderi)** seçeneğini seçerse:
   - Gönderici ve alıcı ad-soyad bilgileri boş olmayacak şekilde okunur.
   - Kargonun `en`, `boy`, `yükseklik` (cm) değerleri `double.TryParse` içeren döngü ile sıfırdan büyük geçerli sayı girilene kadar alınır.
   - Aktarma bölgesi sayısı `int.TryParse` ile `0–10` aralığında alınır.
   - `DesiHesapla(en, boy, yukseklik)` metodu ile `(En × Boy × Yükseklik) / 3000` hesaplanır.
   - `PaketSinifiBelirle(desi)` metodu ile desi `<= 5` ise `"Küçük"`, `<= 15` ise `"Orta"`, aksi halde `"Büyük"` sınıfı atanır.
   - `TabanUcretBelirle(sinif)` (`switch-case`) ile taban ücret belirlenir (`Küçük: 85 TL`, `Orta: 145 TL`, `Büyük: 230 TL`).
   - `AktarmaEkUcretiHesaplaRecursive(aktarmaSayisi)` öz yinelemeli metodu ile kademeli mesafe ek ücreti hesaplanır (`0` ise `0 TL`; aksi halde `20 + (n - 1) * 5 + Recursive(n - 1)`).
   - Toplam ücret = `Taban Ücret + (Desi × 4.5 TL) + Aktarma Ek Ücreti` hesaplanır.
   - Otomatik takip numarası (`KRG-2026-000X`) üretilir ve kayıt ilgili dizilere eklenir; fatura özeti ekrana yazdırılır.
5. Kullanıcı **2 (Listele)** seçeneğini seçerse tüm kayıtlar döngüyle tablo halinde yazdırılır.
6. Kullanıcı **3 (Ara)** seçeneğini seçerse girilen metin `Trim().ToLower()` ile temizlenir; takip no ve alıcı dizilerinde `Contains()` ile eşleşen kayıtlar listelenir.
7. Kullanıcı **4 (Sırala)** seçeneğini seçerse ücret dizisinin kopyası ve indeks dizisi `Array.Sort(siraliUcretler, indeksler)` ile küçükten büyüğe sıralanır ve ekrana basılır.
8. Kullanıcı **5 (İstatistik)** seçeneğini seçerse paket sınıfı sayıları, ortalama desi, ortalama ücret ve toplam ciro hesaplanıp yazdırılır.
9. Kullanıcı **6 (Çıkış)** seçeneğini seçtiğinde döngü sonlanır ve program **Biter**.

---

## 2. Sözde Kod (Pseudocode)

```text
BAŞLA
  SABİT DESI_BOLENI = 3000
  DİZİLER takipNolari[100], gondericiler[100], alicilar[100], desiler[100], siniflar[100], aktarmalar[100], ucretler[100]
  kayitSayisi <- 0
  OrnekKayitlariYukle()

  devamEt <- DOĞRU
  DÖNGÜ (devamEt == DOĞRU) İKEN:
    AnaMenuyuYazdir()
    secim <- KULLANICIDAN_OKU()

    SEÇ (secim):
      DURUM "1":
        gonderici <- BosOlmayanMetinOku()
        alici     <- BosOlmayanMetinOku()
        en        <- PozitifSayiOku()        // TryParse ve > 0 kontrolü
        boy       <- PozitifSayiOku()
        yukseklik <- PozitifSayiOku()
        aktarma   <- TamSayiOku(0, 10)

        desi <- DesiHesapla(en, boy, yukseklik)
        sinif <- PaketSinifiBelirle(desi)
        taban <- TabanUcretBelirle(sinif)
        aktarmaUcreti <- AktarmaEkUcretiRecursive(aktarma)
        toplamUcret <- taban + (desi * 4.5) + aktarmaUcreti

        KaydiDizilereEkle(gonderici, alici, desi, sinif, aktarma, toplamUcret)
        SonucuYazdir()

      DURUM "2":
        TumKayitlariListele()

      DURUM "3":
        aranan <- KULLANICIDAN_OKU().Trim().ToLower()
        HER i = 0 .. kayitSayisi - 1 İÇİN:
          EĞER takipNolari[i].ToLower().Contains(aranan) VEYA alicilar[i].ToLower().Contains(aranan) İSE:
            SatirYazdir(i)

      DURUM "4":
        Array.Sort(siraliUcretler, indeksler)
        SiraliListeyiYazdir()

      DURUM "5":
        IstatistikVeCiroYazdir()

      DURUM "6":
        devamEt <- YANLIŞ
    SON_SEÇ
  SON_DÖNGÜ
BİTİR

FONKSİYON DesiHesapla(en, boy, yukseklik):
  DÖNDÜR (en * boy * yukseklik) / 3000

FONKSİYON AktarmaEkUcretiRecursive(n):
  EĞER n <= 0 İSE:
    DÖNDÜR 0
  buKademe <- 20 + (n - 1) * 5
  DÖNDÜR buKademe + AktarmaEkUcretiRecursive(n - 1)
```

---

## 3. Akış Diyagramı (Mermaid)

```mermaid
flowchart TD
    A(["BAŞLA"]) --> B["Dizileri ve Örnek Kayıtları Yükle"]
    B --> C["Ana Menüyü Göster ve Seçim Al"]
    C --> D{"Seçim Nedir?"}
    D -- "1: Yeni Kargo" --> E["Gönderici, Alıcı, En/Boy/Yükseklik (TryParse > 0) ve Aktarma Sayısı Al"]
    E --> F["DesiHesapla: (En*Boy*Yükseklik)/3000"]
    F --> G["PaketSinifiBelirle (Küçük/Orta/Büyük) & Taban Ücret (switch-case)"]
    G --> H["AktarmaEkUcretiRecursive(aktarma)"]
    H --> I["Toplam Ücreti Hesapla, Dizilere Kaydet ve Yazdır"]
    I --> C
    D -- "2: Listele" --> J["Dizideki Tüm Kayıtları Tablo Olarak Yazdır"] --> C
    D -- "3: Ara" --> K["Trim/ToLower/Contains ile Takip No veya Alıcı Ara"] --> C
    D -- "4: Sırala" --> L["Array.Sort ile Ücretleri Küçükten Büyüğe Sırala"] --> C
    D -- "5: İstatistik" --> M["Paket Dağılımı, Ortalama ve Toplam Ciro Yazdır"] --> C
    D -- "6: Çıkış" --> Z(["BİTİR"])
```
