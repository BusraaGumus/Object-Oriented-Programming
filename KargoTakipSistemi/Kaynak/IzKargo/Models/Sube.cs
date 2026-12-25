using System;
using System.Text.RegularExpressions;

namespace IzKargo.Models
{
    // Gönderinin kabul edildiği veya teslim edildiği şube.
    public class Sube
    {
        public int Id { get; set; }
        public string Kod { get; }
        public string SubeAdi { get; }
        public string Il { get; }
        public string Ilce { get; }
        public string Adres { get; }

        public Sube(string kod, string ad, string il, string ilce, string adres)
        {
            Kod = (kod ?? "").Trim().ToUpperInvariant();
            if (!Regex.IsMatch(Kod, @"\A[A-Z0-9]{2,6}\z"))
                throw new ArgumentException("Şube kodu 2-6 karakter olmalı, yalnızca İngilizce harf ve rakam içermelidir.");
            SubeAdi = Zorunlu(ad, "Şube adı");
            Il = Zorunlu(il, "İl");
            Ilce = Zorunlu(ilce, "İlçe");
            Adres = Zorunlu(adres, "Adres");
        }

        private static string Zorunlu(string deger, string alan)
        {
            if (string.IsNullOrWhiteSpace(deger))
                throw new ArgumentException(alan + " boş bırakılamaz.");
            return deger.Trim();
        }

        public override string ToString() => SubeAdi + " / " + Il;
    }
}
