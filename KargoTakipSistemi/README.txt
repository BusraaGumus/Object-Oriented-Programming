İZ KARGO
Kargo Takip Sistemi — Proje 14
Nesne Yönelimli Programlama • Altıncı hafta, final teslimi
İkbal Büşra Gümüş / 363425031

HIZLI BAŞLANGIÇ
Önce aşağıdaki SQL kurulumunu yapın, sonra Kaynak\IzKargo.sln dosyasını açıp
F5'e basın. Pencere SQL bağlantısı olmadan da açılır, listeler boş kalır.
Derlemeden denemek için Calistir\IzKargo.exe dosyasını açabilirsiniz.

EKRANLAR
Giriş           Görevli veya müşteri seçilir. Görevli kullanıcı adı admin. Sağ
                üstteki Çıkış düğmesi oturumu kapatır.
Kargomu takip et Müşteri takip numarasını ve gönderici ya da alıcı telefonunun
                son 4 hanesini girer, telefonuyla okutacağı QR kodu alır.
Genel bakış     Rota üzerinde durum sayıları, bekleyen işler ve tür dağılımı.
Takip sorgu     Takip numarasıyla gönderi bilgisi ve durum geçmişi.
Gönderiler      Durum ve kabul tarihi süzgeci, arama, toplamlar, seçili irsaliye.
                Teslim edilmeyen gönderilerin satırı sarıya boyanır.
Gönderi detayı  İrsaliye, takip geçmişi, sıradaki durum adımı, etiket kopyalama.
Durum yönetimi  Üç şeritli pano. Kart seçilip yola çıkarılır veya teslim edilir.
Yeni gönderi    Türe göre sınırları ve canlı irsaliye önizlemesini gösterir.
Müşteriler      Ekleme, düzenleme, silme, arama ve kişinin gönderileri.
Şubeler         Şube ve kurye ekleme, düzenleme, silme ve arama.
Raporlar        Seçilen günde şube bazlı gönderi sayısı ve gelir. Gelir, gönderiyi
                kabul eden şubeye yazılır.
Kısayollar      Ctrl+N yeni gönderi, Ctrl+F takip sorgu, F5 yenile.

MOBİL TAKİP SAYFASI
QR kod, uygulamanın içinde çalışan yerel siteyi açar (port 8642). Telefon aynı
ağda, uygulama açık olmalıdır. İlk kullanımda Windows Güvenlik Duvarı izin ister.
Bağlantı tek gönderiye özeldir ve 24 saat geçerlidir. Windows bir sanal makinede
çalışıyorsa makinenin ağı köprü (bridged) kipinde olmalıdır.
İz Asistan kural tabanlıdır: soruyu anahtar sözcüklerden tanır, teslim tahminini
geçmiş teslimatların ortanca süresinden hesaplar. İnternet kullanmaz.
Kod Kaynak\IzKargo\Mobil klasöründedir.

DOĞRULAMA
Kabul formu, türün ağırlık sınırı aşılınca alanı kırmızıya boyar. Müşteri formu
telefonun 05XXXXXXXXX biçiminde olup olmadığını yazarken gösterir.

DURUM AKIŞI
Hazırlanıyor, Yolda, Teslim Edildi sırasıyla ilerler. Yola çıkarırken varış
şubesinin kuryesi seçilir. Yeni açılan şubeye önce kurye ekleyin. Her adım
TakipKayitlari tablosuna yazılır.

VISUAL STUDIO
Kaynak\IzKargo.sln dosyasını Visual Studio 2022 veya daha yeni bir sürümde
açın. .NET masaüstü geliştirme iş yükü ve .NET Framework 4.8.1 hedefleme
paketi gereklidir. Visual Studio'da IzKargo başlangıç projesiyle F5'e basın.
Komut satırından derlemek için proje kökünde şu komutu çalıştırın.
dotnet build Kaynak\IzKargo.sln -c Release

Forms ekranları, Models sınıfları, Data ise VeriTabani ve
KayitOturumu sınıflarını barındırır. App.config dosyası Windows kimlik doğrulamalı bağlantıyı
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

4. 04_SentetikVeriler.sql
   Kurgusal operasyon ağını ekler: toplam 14 şube, 32 kurye, 202 müşteri ve
   732 gönderi. Bir kez eklenir; 03 kontrolünden sonra çalıştırın.

HIZLI KURULUM
1, 2 ve 4 numaralı betikleri SSMS kullanmadan çalıştırmak için proje kökünde:
powershell -ExecutionPolicy Bypass -File SQL\Kur.ps1

VERİTABANI YEDEĞİ
SQL\IzKargoDB.bak 14 şube, 202 müşteri, 32 kurye, 732 gönderi ve 2153 hareket
içerir. IzKargoDB yokken geri yüklemek için proje kökünde:
powershell -ExecutionPolicy Bypass -File SQL\Kur.ps1 -Yedek
Var olan veritabanının üzerine yazılmaz. Yedek SQL Server 2025 (sürüm 17) ile
alındı; daha eski sürümlerde yukarıdaki hızlı kurulumu kullanın.

Gönderi türleri Zarf, Paket ve Koli'dir. Örnek ücretler sırasıyla 65 TL,
45 TL/kg ve 25 TL/desi olarak seçilmiştir. Ödev planı koli için
(en × boy × yükseklik) / 3000 formülünü belirtir. Ölçüler santimetredir.

SINIF YAPISI
Gonderi soyut taban sınıftır. Zarf, Paket ve Koli ondan türer ve
UcretHesapla ile EtiketMetni virtual metotlarını geçersiz kılar.
Zarf    sabit 65 TL       en fazla 0,5 kg, ölçü verilirse 35 × 35 × 3 cm
Paket   45 TL / kg        0,1 - 30 kg, ölçü verilirse 60 × 60 × 60 cm
Koli    25 TL / desi      0,1 - 50 kg, üç ölçü zorunlu, her kenar 10 - 150 cm
Sınır dışı değerler ArgumentException ile reddedilir. Sınırlar ders için
seçilmiştir, resmi bir taşıma tarifesi değildir.

Agirlik   + - < > == != işleçleri. Toplam ağırlıklar + ile hesaplanır.
Ucret     + ve * işleçleri.
KayitOturumu  IDisposable ve yıkıcı. Gönderi kabulü ve durum değişikliği bu
sınıfla yapılır; onaylanmayan işlem geri alınır ve her kapanış, exe ile aynı
klasördeki islem.log dosyasına yazılır.

BELGELER
IzKargo-Rapor.pdf       Final raporu: diyagramlar, OOP tablosu, ekranlar, 20 test
IzKargo_Demo.mp4        Uygulamanın çalışmasını anlatan sessiz ekran kaydı
IzKargo-Hafta1.pdf      Birinci hafta teslimi
SinifDiyagrami.pdf      Sınıf diyagramı
ER-Diyagrami.pdf        Tablolar, anahtarlar ve çokluklar
*.drawio                diagrams.net ile düzenlenebilen kaynaklar
Baslangic.jpg           Birinci haftadaki ilk Windows Forms önizlemesi

Mobil sayfanın ağ adresi gerekirse App.config içindeki MobilAdres ile seçilir.
