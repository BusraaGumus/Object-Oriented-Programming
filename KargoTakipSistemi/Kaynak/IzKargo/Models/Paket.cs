using System;

namespace IzKargo.Models
{
    // Ağırlığıyla ücretlendirilen gönderi
    public sealed class Paket : Gonderi
    {
        public const string Ad = "Paket";
        public const string Sinirlar = "0,1 - 30 kg. Ölçü isteğe bağlı, en fazla 60 × 60 × 60 cm.";
        private static readonly Ucret KgUcreti = new Ucret(45m);

        public override string Tur => Ad;

        // Ölçüsüz kabul. Ölçülü kurucuyu çağırır.
        public Paket(Musteri gonderici, Musteri alici, Sube cikis, Sube varis, decimal agirlikKg, string teslimAdresi)
            : this(gonderici, alici, cikis, varis, agirlikKg, teslimAdresi, 0, 0, 0)
        {
        }

        public Paket(Musteri gonderici, Musteri alici, Sube cikis, Sube varis, decimal agirlikKg, string teslimAdresi,
            decimal en, decimal boy, decimal yukseklik)
            : base(gonderici, alici, cikis, varis, agirlikKg, teslimAdresi, en, boy, yukseklik)
        {
            AgirlikSiniri(0.1m, 30m);
            OlcuSiniri(60m, 60m, 60m);
        }

        public override Ucret UcretHesapla() => KgUcreti * AgirlikKg;

        public override string EtiketMetni() => base.EtiketMetni() + Environment.NewLine
            + AgirlikKg.ToString("0.###") + " kg";
    }
}
