using System;

namespace IzKargo.Models
{
    // Evrak gönderisi: ağırlıktan bağımsız sabit ücret
    public sealed class Zarf : Gonderi
    {
        public const string Ad = "Zarf";
        public const string Sinirlar = "En fazla 0,5 kg. Ölçü isteğe bağlı, en fazla 35 × 35 × 3 cm.";
        private static readonly Ucret SabitUcret = new Ucret(65m);

        public override string Tur => Ad;

        // Ölçüsüz kabul. Ölçülü kurucuyu çağırır.
        public Zarf(Musteri gonderici, Musteri alici, Sube cikis, Sube varis, decimal agirlikKg, string teslimAdresi)
            : this(gonderici, alici, cikis, varis, agirlikKg, teslimAdresi, 0, 0, 0)
        {
        }

        public Zarf(Musteri gonderici, Musteri alici, Sube cikis, Sube varis, decimal agirlikKg, string teslimAdresi,
            decimal en, decimal boy, decimal yukseklik)
            : base(gonderici, alici, cikis, varis, agirlikKg, teslimAdresi, en, boy, yukseklik)
        {
            AgirlikSiniri(0.001m, 0.5m);
            OlcuSiniri(35m, 35m, 3m);
        }

        public override Ucret UcretHesapla() => SabitUcret;

        public override string EtiketMetni() => base.EtiketMetni() + Environment.NewLine
            + "Evrak, bükmeyin   " + AgirlikKg.ToString("0.###") + " kg";
    }
}
