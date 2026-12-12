# Kütüphane Otomasyonu

C# Windows Forms ve SQLite ile hazırlanmış kütüphane otomasyonu ödevi.

## Özellikler

- Kitap ekleme, silme, güncelleme ve arama
- Üye kaydı, silme, güncelleme ve arama
- Kitap ödünç verme ve iade alma
- Stok/müsait kitap kontrolü
- Tarih ve duruma göre ödünç raporu
- Geciken ödünçlerin gösterimi
- En çok ödünç alınan kitaplar raporu
- Parametreli SQL sorguları ve işlem bütünlüğü
- Sınıf, nesne ve constructor kullanımı

## Formlar

1. Ana Form
2. Kitap İşlemleri
3. Üye İşlemleri
4. Ödünç İşlemleri
5. Raporlar

## Veritabanı tabloları

- `Kitaplar`
- `Uyeler`
- `Oduncler`

Veritabanı ilk çalıştırmada `%LocalAppData%\KutuphaneOtomasyonu\kutuphane.db` konumunda otomatik oluşur.

## Çalıştırma

Visual Studio 2022 ile `KutuphaneOtomasyonu.csproj` dosyasını açın. NuGet paketlerinin geri yüklenmesini bekleyin ve `F5` ile çalıştırın.
