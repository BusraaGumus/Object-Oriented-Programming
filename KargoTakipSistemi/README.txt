İZ KARGO
Kargo Takip Sistemi — Proje 14
Nesne Yönelimli Programlama • İkinci hafta
İkbal Büşra Gümüş / 363425031

HIZLI BAŞLANGIÇ
Önce aşağıdaki SQL kurulumunu yapın, sonra Kaynak\IzKargo.sln dosyasını açıp
F5'e basın. Açılış ekranı SQL bağlantısı olmadan da görünür.
Derlemeden denemek için Calistir\IzKargo.exe dosyasını açabilirsiniz.

EKRANLAR
Yeni gönderi    Ücreti hesaplar, takip numarası verir, ilk hareketi yazar.
Gönderiler      Bütün gönderileri güncel durumlarıyla listeler.
Müşteriler      Ekleme, düzenleme, silme ve arama.
Şubeler         Ekleme, düzenleme, silme ve arama.

VISUAL STUDIO
Kaynak\IzKargo.sln dosyasını Visual Studio 2022 veya daha yeni bir sürümde
açın. .NET masaüstü geliştirme iş yükü ve .NET Framework 4.8.1 hedefleme
paketi gereklidir. Visual Studio'da IzKargo başlangıç projesiyle F5'e basın.
Komut satırından derlemek için proje kökünde şu komutu çalıştırın.
dotnet build Kaynak\IzKargo.sln -c Release

Forms ekranları, Models sınıfları, Data ise VeriTabani sınıfını barındırır. App.config dosyası Windows kimlik doğrulamalı bağlantıyı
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
Tarife Models\Gonderi.cs içindedir. Türe özgü ağırlık ve boyut sınırları
üçüncü haftada Zarf, Paket ve Koli sınıflarıyla eklenecektir.

BELGELER
IzKargo-Hafta1.pdf      Roller, süreç, sınıf modeli, ER, veri ve doğrulama
SinifDiyagrami.pdf      Sınıf diyagramı
ER-Diyagrami.pdf        Tablolar, anahtarlar ve çokluklar
*.drawio                diagrams.net ile düzenlenebilen kaynaklar
Baslangic.jpg           Windows Forms önizlemesi

Birinci hafta teslimi, ödev planının 1, 16 ve 17. sayfalarına göre düzenlendi.
