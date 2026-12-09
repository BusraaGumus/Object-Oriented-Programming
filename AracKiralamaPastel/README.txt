ROTA BAHÇE | ARAÇ KİRALAMA
Pastel tasarım sürümü. Varsayılan ayarda Rota ile aynı SQL Server veritabanını kullanır.
C# WinForms • .NET Framework 4.8.1 • SQL Server • ADO.NET

KURULUM
1. Visual Studio'da .NET masaüstü geliştirme iş yükünün ve .NET Framework
   4.8.1 hedefleme paketinin kurulu olduğundan emin olun.
2. SQL Server Express LocalDB örneği: (localdb)\MSSQLLocalDB
   Veritabanı: AracKiralamaDB
   Kimlik doğrulama: Windows (Integrated Security=True)
3. AracKiralama.sln dosyasını açın ve F5 tuşuna basın. Uygulama ilk
   bağlantıda Veritabani.sql betiğini gömülü kaynaktan çalıştırabilir.
   Elle kurulum için Veritabani.sql dosyasını SSMS üzerinde aynı sunucuya
   bağlı bir sorgu penceresinde çalıştırın. Betik mevcut kayıtları silmez.
4. Başka bir SQL Server örneği kullanıyorsanız App.config dosyasındaki
   AracKiralama bağlantısının Server değerini değiştirin. Önceden kurulum
   yapılmadıysa ilk bağlantıyı veritabanı oluşturma yetkisiyle yapın.
5. LocalDB başlatılamıyorsa sıradan Windows kullanıcı oturumunda
   SqlLocalDB info MSSQLLocalDB ve SqlLocalDB start MSSQLLocalDB komutlarıyla
   örneği kontrol edin. SQL Server erişim hatası uygulamada gösterilir.

ÖRNEK SENARYO
1. Araç filosunda Toyota Corolla, Beyaz, 2024, 1250 TL, 4 kapı,
   Hibrit ve Otomatik değerleriyle araç kaydedin. Durum Müsait olur.
2. Kayıtlı aracı seçin ve Kiralama aç düğmesine tıklayın.
   Örnek müşteri Ali Yılmaz, örnek telefon 05550000000, süre 3 gün.
   Hesapla düğmesi 3.750,00 TL gösterir.
3. Kirala düğmesine basın ve onay mesajını kapatın. Geçmişte Kirada
   görünür ve aynı araç tekrar kiralanamaz.
4. Kiralama ve geçmiş ekranında aktif satırı seçin. Teslim al düğmesine
   basıp onaylayın. Geçmiş Teslim Edildi, araç Müsait durumuna geçer.

EK İŞLEVLER
• Elektrikli araçlarda %5 ve en az 7 günlük kiralamada %10 indirim.
  İkisi birlikte uygulanırsa 0,95 × 0,90 çarpanları sırasıyla uygulanır.
• SQL JOIN ile araç ve müşteri bilgilerini gösteren kiralama geçmişi.
• Marka/model araması ve yalnızca müsait araç filtresi.
• Başlangıç tarihi bugün olan kiralamaların toplam bedeli.
• Geçmişi bulunmayan müsait araçları onayla silme.

DOSYALAR
Arac.cs ve Otomobil.cs kalıtım ilişkisini ve fiyat hesabını içerir.
Form1.cs form olaylarını ve iş akışlarını, Form1.Designer.cs arayüzü
içerir. Veritabani.cs parametreli sorguları ve transaction işlemlerini
yönetir. Veritabani.sql tablo, ilişki ve indeksleri oluşturur.
TASARIM ÖNİZLEMESİ
Onizleme klasöründe pastel filo ve kiralama ekranlarının görüntüleri bulunur.
Bahce.png, sarmaşık ve özgün tekboynuz illüstrasyonunu içeren gömülü başlık
görselidir. Rota Bahçe, Rota ile aynı veritabanını kullanır.
DOĞRULAMA
Temiz veritabanında ilk açılış ve şema kurulumu, 3.750 TL örnek ücret,
çift kiralama engeli, teslim, geçmiş, günlük gelir, arama, müsait filtresi
ve koşullu silme sınandı. Release derlemesi 0 hata ve 0 uyarıyla tamamlandı.


