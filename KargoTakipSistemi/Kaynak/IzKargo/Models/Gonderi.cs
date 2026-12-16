using System;

namespace IzKargo.Models
{
    // Bütün gönderi türlerinin taban sınıfı. Ortak bilgileri ve kontrolleri taşır.
    // Ücreti, etiketi ve sınırları her tür kendi sınıfında belirler.
    public abstract class Gonderi
    {
        public const string Hazirlaniyor = "Hazırlanıyor";
        public const string Yolda = "Yolda";
        public const string TeslimEdildi = "Teslim Edildi";

        public static readonly string[] Turler = { Zarf.Ad, Paket.Ad, Koli.Ad };
        // Durumlar yalnızca bu sırayla ilerler.
        public static readonly string[] Durumlar = { Hazirlaniyor, Yolda, TeslimEdildi };

        public int Id { get; set; }
        public string TakipNo { get; set; }
        public DateTime KabulZamani { get; set; }
        public string Durum { get; set; }
        public int? KuryeId { get; set; }
        public DateTime SonHareket { get; set; }
        // Kabul anında veritabanına yazılan tutar. Tarife sonradan değişse de eski gönderi aynı kalır.
        public Ucret KayitliUcret { get; set; }
        public Ucret Ucret => KayitliUcret ?? UcretHesapla();
        public bool TeslimEdildiMi => Durum == TeslimEdildi;

        public abstract string Tur { get; }
        public Musteri Gonderici { get; }
        public Musteri Alici { get; }
        public Sube Cikis { get; }
        public Sube Varis { get; }
        public Agirlik Agirlik { get; }
        public decimal AgirlikKg => Agirlik.Kg;
        public string TeslimAdresi { get; }

        // Zarf ve pakette isteğe bağlı, kolide zorunludur. Girilmemişse null kalır.
        public decimal? EnCm { get; }
        public decimal? BoyCm { get; }
        public decimal? YukseklikCm { get; }

        protected Gonderi(Musteri gonderici, Musteri alici, Sube cikis, Sube varis, decimal agirlikKg,
            string teslimAdresi, decimal en, decimal boy, decimal yukseklik)
        {
            if (gonderici == null || alici == null)
                throw new ArgumentException("Gönderici ve alıcıyı seçin.");
            if (cikis == null || varis == null)
                throw new ArgumentException("Çıkış ve varış şubelerini seçin.");
            if (string.IsNullOrWhiteSpace(teslimAdresi))
                throw new ArgumentException("Teslim adresini yazın.");
            if (agirlikKg <= 0)
                throw new ArgumentException("Ağırlık sıfırdan büyük olmalıdır.");

            Gonderici = gonderici;
            Alici = alici;
            Cikis = cikis;
            Varis = varis;
            Agirlik = new Agirlik(agirlikKg);
            TeslimAdresi = teslimAdresi.Trim();
            if (en == 0 && boy == 0 && yukseklik == 0) return;

            if (en <= 0 || boy <= 0 || yukseklik <= 0)
                throw new ArgumentException("En, boy ve yüksekliğin üçünü de sıfırdan büyük girin.");
            EnCm = en;
            BoyCm = boy;
            YukseklikCm = yukseklik;
        }

        // Türün tarifesini bilen sınıf bu metodu geçersiz kılar.
        public virtual Ucret UcretHesapla() => Ucret.Sifir;

        // Etikette bütün türlerde ortak olan bölüm. Türler kendi satırını ekler.
        public virtual string EtiketMetni() =>
            Tur.ToUpper() + "   " + TakipNo + Environment.NewLine
            + Gonderici.Ad + " → " + Alici.Ad + Environment.NewLine
            + Cikis + " → " + Varis + Environment.NewLine
            + TeslimAdresi;

        // Sıradaki durum. Teslim edilmiş gönderide yoktur.
        public string SonrakiDurum =>
            Durum == Hazirlaniyor ? Yolda : Durum == Yolda ? TeslimEdildi : null;

        // Bir sonraki adımın takip kaydını üretir ve kurallarını denetler. Nesneyi değiştirmez.
        public TakipKaydi SonrakiHareket(Kurye kurye, string aciklama, DateTime simdi)
        {
            string hedef = SonrakiDurum;
            if (hedef == null)
                throw new InvalidOperationException("Teslim edilmiş gönderinin durumu değiştirilemez.");
            if (hedef == Yolda && (kurye == null || kurye.SubeId != Varis.Id))
                throw new ArgumentException("Yola çıkarmak için varış şubesinden bir kurye seçin.");
            if (hedef == TeslimEdildi && KuryeId == null)
                throw new InvalidOperationException("Gönderiye kurye atanmamış.");

            // Hareket zamanı bir öncekinden sonra olmalıdır (veritabanı saniye tutar).
            DateTime enErken = SonHareket.AddSeconds(1);
            return new TakipKaydi(hedef, simdi > enErken ? simdi : enErken, hedef == TeslimEdildi ? Varis : Cikis,
                string.IsNullOrWhiteSpace(aciklama) ? (hedef == Yolda ? "Araç çıkışı yapıldı." : "Alıcıya teslim edildi.") : aciklama);
        }

        // Türü yalnızca burada sınıfa çeviririz. Form ve veritabanı aynı yolu kullanır.
        public static Gonderi Olustur(string tur, Musteri gonderici, Musteri alici, Sube cikis, Sube varis,
            decimal agirlikKg, string teslimAdresi, decimal en = 0, decimal boy = 0, decimal yukseklik = 0)
        {
            switch (tur)
            {
                case Zarf.Ad: return new Zarf(gonderici, alici, cikis, varis, agirlikKg, teslimAdresi, en, boy, yukseklik);
                case Paket.Ad: return new Paket(gonderici, alici, cikis, varis, agirlikKg, teslimAdresi, en, boy, yukseklik);
                case Koli.Ad: return new Koli(gonderici, alici, cikis, varis, agirlikKg, teslimAdresi, en, boy, yukseklik);
                default: throw new ArgumentException("Gönderi türünü seçin.");
            }
        }

        // Türün ağırlık sınırı aşılmışsa açıklaması, uygunsa null. Kurucu ve kabul formu aynı kuralı kullanır.
        public static string AgirlikHatasi(string tur, decimal kg)
        {
            decimal enAz, enCok;
            switch (tur)
            {
                case Zarf.Ad: enAz = 0.001m; enCok = 0.5m; break;
                case Paket.Ad: enAz = 0.1m; enCok = 30m; break;
                case Koli.Ad: enAz = 0.1m; enCok = 50m; break;
                default: return null;
            }
            var agirlik = new Agirlik(kg);
            return agirlik < new Agirlik(enAz) || agirlik > new Agirlik(enCok)
                ? tur + " ağırlığı " + enAz.ToString("0.###") + " ile " + enCok.ToString("0.###") + " kg arasında olmalıdır."
                : null;
        }

        protected void AgirlikSiniri()
        {
            string hata = AgirlikHatasi(Tur, AgirlikKg);
            if (hata != null) throw new ArgumentException(hata);
        }

        protected void OlcuSiniri(decimal enCokEn, decimal enCokBoy, decimal enCokYukseklik)
        {
            if (EnCm > enCokEn || BoyCm > enCokBoy || YukseklikCm > enCokYukseklik)
                throw new ArgumentException(Tur + " en fazla " + enCokEn.ToString("0.##") + " × " + enCokBoy.ToString("0.##")
                    + " × " + enCokYukseklik.ToString("0.##") + " cm olabilir.");
        }

        protected static decimal Yuvarla(decimal deger, int basamak) =>
            Math.Round(deger, basamak, MidpointRounding.AwayFromZero);
    }
}
