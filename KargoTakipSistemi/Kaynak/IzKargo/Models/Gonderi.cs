using System;

namespace IzKargo.Models
{
    // Üçüncü haftada Zarf, Paket ve Koli bu sınıftan türetilecek.
    public class Gonderi
    {
        public const string Hazirlaniyor = "Hazırlanıyor";

        public int Id { get; set; }
        public string TakipNo { get; set; }
        public DateTime KabulZamani { get; set; }
        public string Durum { get; set; }

        public Musteri Gonderici { get; }
        public Musteri Alici { get; }
        public Sube Cikis { get; }
        public Sube Varis { get; }
        public string Tur { get; }
        public decimal AgirlikKg { get; }
        public decimal? EnCm { get; }
        public decimal? BoyCm { get; }
        public decimal? YukseklikCm { get; }
        public string TeslimAdresi { get; }

        public Gonderi(string tur, Musteri gonderici, Musteri alici, Sube cikis, Sube varis,
            decimal agirlikKg, string teslimAdresi, decimal en = 0, decimal boy = 0, decimal yukseklik = 0)
        {
            if (gonderici == null || alici == null)
                throw new ArgumentException("Gönderici ve alıcıyı seçin.");
            if (cikis == null || varis == null)
                throw new ArgumentException("Çıkış ve varış şubelerini seçin.");
            if (tur != "Zarf" && tur != "Paket" && tur != "Koli")
                throw new ArgumentException("Gönderi türünü seçin.");
            if (agirlikKg <= 0)
                throw new ArgumentException("Ağırlık sıfırdan büyük olmalıdır.");
            if (tur == "Koli" && (en <= 0 || boy <= 0 || yukseklik <= 0))
                throw new ArgumentException("Koli için en, boy ve yükseklik girilmelidir.");
            if (string.IsNullOrWhiteSpace(teslimAdresi))
                throw new ArgumentException("Teslim adresini yazın.");

            Tur = tur;
            Gonderici = gonderici;
            Alici = alici;
            Cikis = cikis;
            Varis = varis;
            AgirlikKg = agirlikKg;
            TeslimAdresi = teslimAdresi.Trim();
            if (tur == "Koli")
            {
                EnCm = en;
                BoyCm = boy;
                YukseklikCm = yukseklik;
            }
        }

        // Yalnızca kolide değer taşır. SQL'deki Desi sütunuyla aynı formül ve yuvarlama kullanılır.
        public decimal? Desi => Tur != "Koli" ? (decimal?)null
            : Math.Round(EnCm.Value * BoyCm.Value * YukseklikCm.Value / 3000m, 3, MidpointRounding.AwayFromZero);

        // Örnek tarife: zarf 65 TL, paket 45 TL/kg, koli 25 TL/desi
        public decimal UcretHesapla()
        {
            decimal tutar;
            switch (Tur)
            {
                case "Zarf": tutar = 65m; break;
                case "Paket": tutar = AgirlikKg * 45m; break;
                default: tutar = Desi.Value * 25m; break;
            }
            return Math.Round(tutar, 2, MidpointRounding.AwayFromZero);
        }
    }
}
