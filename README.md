# Kargo Desi ve Ücret Hesaplama Otomasyonu

Manisa Celal Bayar Üniversitesi — Kırkağaç Meslek Yüksekokulu  
**BLI 1117 Programlama Temelleri Dersi Ekip Projesi (Konu 5)**

## Proje Özeti
Bu C# konsol uygulaması; kargo gönderilerinin boyutlarını (`en`, `boy`, `yükseklik`) güvenli biçimde doğrular, desi hesabını yapar, paket sınıfını (`Küçük`, `Orta`, `Büyük`) belirler, aktarma bölgesi sayısına göre kademeli mesafe ek ücretini **öz yinelemeli (recursive)** metotla hesaplar ve gönderi kayıtlarını dizilerde yönetir.

## Karşılanan Teknik Gereksinimler
- **Girdi Doğrulama:** Sıfır/negatif ve sayısal olmayan girişlere karşı `while` + `double.TryParse` / `int.TryParse` kontrolü.
- **Desi Hesaplama Metodu:** `KargoHesaplayici.DesiHesapla(en, boy, yukseklik)` → `(En × Boy × Yükseklik) / 3000`.
- **Sınıflandırma ve Taban Ücret:** `if-else if` ile `Küçük` / `Orta` / `Büyük` sınıfı, `switch-case` ile taban ücret belirleme.
- **Öz Yinelemeli (Recursive) Metot:** `KargoHesaplayici.AktarmaEkUcretiHesaplaRecursive(int aktarmaBolgesiSayisi)` ile kademeli aktarma ücreti (`1 aktarma = 20 TL`, `2 aktarma = 45 TL`, `3 aktarma = 75 TL`, ...).
- **Diziler (Arrays):** `KargoDeposu` sınıfında paralel dizilerle gönderi saklama.
- **String Metotları:** `Trim()`, `ToLower()`, `Contains()` ile takip numarası ve alıcı adına göre arama.
- **Sıralama (`Array.Sort`):** Gönderilerin ücret bazlı küçükten büyüğe sıralanması.

## Proje Dosya Yapısı
- `KargoDesiOtomasyonu.sln` — Visual Studio çözüm dosyası
- `KargoDesiOtomasyonu/Program.cs` — Ana menü ve kullanıcı girdi doğrulama
- `KargoDesiOtomasyonu/KargoHesaplayici.cs` — Desi, sınıf, taban ücret ve recursive aktarma hesabı
- `KargoDesiOtomasyonu/KargoDeposu.cs` — Dizi tabanlı kayıt saklama, arama, `Array.Sort` ve istatistik
- `docs/ALGORITMA_VE_SOZDE_KOD.md` — Doğal dil algoritması ve sözde kod (pseudocode)
- `docs/akis_diyagrami.png` — Akış diyagramı

## Kurulum ve Çalıştırma
```bash
git clone https://github.com/kullanici_adi/KargoDesiOtomasyonu.git
cd KargoDesiOtomasyonu
dotnet run --project KargoDesiOtomasyonu
```

## Ekip Üyeleri (2 Kişilik Ekip)
- **1. Üye (Repo Sahibi):** [Ad Soyad] — Proje iskeleti, `Program.cs` (ana menü & `TryParse` doğrulama) ve `KargoDeposu.cs` (diziler, arama & `Array.Sort`)
- **2. Üye:** [Ad Soyad] — `KargoHesaplayici.cs` (desi hesabı, paket sınıflandırma, `switch-case` taban ücret & öz yinelemeli aktarma ek ücreti) ve dokümantasyon/akış diyagramı
