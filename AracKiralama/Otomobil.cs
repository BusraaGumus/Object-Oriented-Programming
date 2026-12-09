using System;

namespace AracKiralama
{
    public sealed class Otomobil : Arac
    {
        public int KapiSayisi { get; }
        public string YakitTuru { get; }
        public string VitesTuru { get; }

        public Otomobil(string marka, string model, string renk, int uretimYili, decimal gunlukUcret,
            int kapiSayisi, string yakitTuru, string vitesTuru)
            : base(marka, model, renk, uretimYili, gunlukUcret)
        {
            this.KapiSayisi = kapiSayisi;
            this.YakitTuru = yakitTuru;
            this.VitesTuru = vitesTuru;
        }

        public decimal KiralamaUcretiHesapla(int gun)
        {
            if (gun < 1)
                throw new ArgumentOutOfRangeException(nameof(gun), "Gün sayısı en az 1 olmalıdır.");
            decimal tutar = GunlukUcret * gun;
            if (YakitTuru == "Elektrik") tutar *= 0.95m;
            if (gun >= 7) tutar *= 0.90m;
            return Math.Round(tutar, 2, MidpointRounding.AwayFromZero);
        }
    }
}