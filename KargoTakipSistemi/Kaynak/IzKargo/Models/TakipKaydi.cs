using System;

namespace IzKargo.Models
{
    // Gönderi geçmişindeki tek hareket
    public sealed class TakipKaydi
    {
        public string Durum { get; }
        public DateTime OlayZamani { get; }
        public Sube Sube { get; }
        public string Aciklama { get; }

        public TakipKaydi(string durum, DateTime olayZamani, Sube sube, string aciklama = null)
        {
            if (Array.IndexOf(Gonderi.Durumlar, durum) < 0)
                throw new ArgumentException("Geçersiz gönderi durumu.");
            if (sube == null)
                throw new ArgumentException("Hareketin şubesi bilinmiyor.");
            aciklama = string.IsNullOrWhiteSpace(aciklama) ? null : aciklama.Trim();
            if (aciklama != null && aciklama.Length > 200)
                throw new ArgumentException("Açıklama en fazla 200 karakter olabilir.");

            Durum = durum;
            OlayZamani = olayZamani;
            Sube = sube;
            Aciklama = aciklama;
        }
    }
}
