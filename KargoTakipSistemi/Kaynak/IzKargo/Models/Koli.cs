using System;

namespace IzKargo.Models
{
    // Hacmiyle (desi) ücretlendirilen gönderi. Üç ölçü de zorunludur.
    public sealed class Koli : Gonderi
    {
        public const string Ad = "Koli";
        public const string Sinirlar = "0,1 - 50 kg. Üç ölçü de zorunlu, her kenar 10 - 150 cm.";
        private static readonly Ucret DesiUcreti = new Ucret(25m);

        public override string Tur => Ad;

        // SQL'deki Desi sütunuyla aynı formül ve yuvarlama
        public decimal Desi => Yuvarla(EnCm.Value * BoyCm.Value * YukseklikCm.Value / 3000m, 3);

        public Koli(Musteri gonderici, Musteri alici, Sube cikis, Sube varis, decimal agirlikKg, string teslimAdresi,
            decimal en, decimal boy, decimal yukseklik)
            : base(gonderici, alici, cikis, varis, agirlikKg, teslimAdresi, en, boy, yukseklik)
        {
            if (!EnCm.HasValue)
                throw new ArgumentException("Koli için en, boy ve yükseklik girilmelidir.");
            if (en < 10 || boy < 10 || yukseklik < 10)
                throw new ArgumentException("Kolinin her kenarı en az 10 cm olmalıdır.");
            AgirlikSiniri(0.1m, 50m);
            OlcuSiniri(150m, 150m, 150m);
        }

        public override Ucret UcretHesapla() => DesiUcreti * Desi;

        public override string EtiketMetni() => base.EtiketMetni() + Environment.NewLine
            + AgirlikKg.ToString("0.###") + " kg   " + EnCm.Value.ToString("0.##") + " × " + BoyCm.Value.ToString("0.##")
            + " × " + YukseklikCm.Value.ToString("0.##") + " cm   " + Desi.ToString("0.###") + " desi";
    }
}
