using System;
using System.Text.RegularExpressions;

namespace IzKargo.Models
{
    // Gönderici veya alıcı. Kısa kurucu yalnızca ad ve telefon, uzun kurucu adres ve e-posta da alır.
    public class Musteri
    {
        public int Id { get; set; }
        public string Ad { get; }
        public string Telefon { get; }
        public string Adres { get; }
        public string Eposta { get; }

        // Zorunlu bilgilerle kayıt. Diğer kurucuyu çağırır.
        public Musteri(string ad, string telefon) : this(ad, telefon, null, null)
        {
        }

        public Musteri(string ad, string telefon, string adres, string eposta)
        {
            if (string.IsNullOrWhiteSpace(ad))
                throw new ArgumentException("Müşteri adı boş bırakılamaz.");
            if (!TelefonUygun(telefon))
                throw new ArgumentException("Telefon 05 ile başlamalı ve 11 rakamdan oluşmalıdır.");

            Ad = ad.Trim();
            Telefon = telefon;
            Adres = string.IsNullOrWhiteSpace(adres) ? null : adres.Trim();
            Eposta = string.IsNullOrWhiteSpace(eposta) ? null : eposta.Trim();
        }

        public static bool TelefonUygun(string telefon) =>
            telefon != null && Regex.IsMatch(telefon, @"\A05[0-9]{9}\z");

        // Açılır listelerde görünen metin
        public override string ToString() => Ad + " (" + Telefon + ")";
    }
}
