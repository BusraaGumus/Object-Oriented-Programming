İZ KARGO
Kargo Takip Sistemi — Proje 14
Nesne Yönelimli Programlama • Birinci hafta
İkbal Büşra Gümüş / 363425031

HIZLI BAŞLANGIÇ
ZIP dosyasını önce bir klasöre çıkarın. Calistir\IzKargo.exe dosyasına çift
tıklayın. Açılış ekranında IZ26120001 numaralı örnek gönderinin üç hareketi
yer alır. “Proje raporunu aç” düğmesi altı sayfalık raporu açar.
Bu ekran birinci haftanın tanıtım formudur. Örneği göstermek için SQL
bağlantısı gerekmez. Canlı gönderi işlemleri sonraki haftaların kapsamındadır.

VISUAL STUDIO
Kaynak\IzKargo.sln dosyasını Visual Studio 2022 veya daha yeni bir sürümde
açın. .NET masaüstü geliştirme iş yükü ve .NET Framework 4.8.1 hedefleme
paketi gereklidir. Visual Studio'da IzKargo başlangıç projesiyle F5'e basın.
Komut satırından derlemek için proje kökünde şu komutu çalıştırın.
dotnet build Kaynak\IzKargo.sln -c Release

Forms, tanıtım formunu ve görsel bileşenleri barındırır. Models ve Data,
sonraki haftaların sınıfları ve veri erişimi için ayrılan klasörlerdir.
App.config dosyası ikinci hafta için Windows kimlik doğrulamalı bağlantıyı
tanımlar. Uygulamayı açmak herhangi bir veritabanı kurulumu başlatmaz.

SQL SERVER KURULUMU
SQL Server Management Studio ile (localdb)\MSSQLLocalDB örneğine Windows
kimlik doğrulamasıyla bağlanın. SQL Server 2016 SP1 veya üzeri kullanılabilir.
Başka bir örnek kullanıyorsanız Kaynak\IzKargo\App.config içindeki Server
değerini değiştirin. Veritabanı adı IzKargoDB. İlk kurulum için bu örnekte
veritabanı oluşturma yetkisi gerekir.

SQL klasöründeki betikleri aynı sunucuda, her dosyanın tamamını seçerek,
aşağıdaki sırayla çalıştırın.

1. 01_Sema.sql
   Veritabanını, beş tabloyu, sekiz yabancı anahtarı, indeksleri, güncel
   durum görünümünü ve hareket sırasını denetleyen tetikleyiciyi oluşturur.
2. 02_OrnekVeriler.sql
   Beş tablo da boş olduğunda 4 şube, 6 müşteri, 4 kurye, 12 gönderi ve
   24 takip hareketi ekler. Örnek kişiler ve iletişim bilgileri kurgusaldır.
   Örnek veri dolu tablolara yeniden eklenmez.
3. 03_Dogrulama.sql
   Örnek kurulumun adetlerini, durumları, ücretleri ve rota bilgilerini
   kontrol eder. İlk sonuç satırı BAŞARILI, 12 gönderi ve 1773,50 TL
   olmalıdır. İkinci sonuç IZ26120001 hareketlerini, üçüncüsü günlük
   şube toplamlarını gösterir. Bu kontrol başlangıç verisi içindir.

Gönderi türleri Zarf, Paket ve Koli'dir. Örnek ücretler sırasıyla 65 TL,
45 TL/kg ve 25 TL/desi olarak seçilmiştir. Ödev planı koli için
(en × boy × yükseklik) / 3000 formülünü belirtir. Ölçüler santimetredir.
Taşıma ücretleri ve ağırlık sınırları ders kapsamında kesinleştirilecektir.

BELGELER
IzKargo-Hafta1.pdf      Roller, süreç, sınıf modeli, ER, veri ve doğrulama
SinifDiyagrami.pdf      Sınıf diyagramı
ER-Diyagrami.pdf        Tablolar, anahtarlar ve çokluklar
*.drawio                diagrams.net ile düzenlenebilen kaynaklar
Baslangic.jpg           Windows Forms önizlemesi

Birinci hafta teslimi, ödev planının 1, 16 ve 17. sayfalarına göre düzenlendi.
