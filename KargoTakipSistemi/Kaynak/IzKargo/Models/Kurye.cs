using System;

namespace IzKargo.Models
{
    // Bir şubeye bağlı dağıtım görevlisi. Gönderi, varış şubesinin kuryesiyle yola çıkar.
    public sealed class Kurye
    {
        public int Id { get; set; }
        public int SubeId { get; }
        public string AdSoyad { get; }
        public string SicilNo { get; }

        public Kurye(string adSoyad, string sicilNo, int subeId)
        {
            if (string.IsNullOrWhiteSpace(adSoyad))
                throw new ArgumentException("Kurye adı boş bırakılamaz.");
            if (string.IsNullOrWhiteSpace(sicilNo) || sicilNo.Trim().Length > 12)
                throw new ArgumentException("Sicil numarası 1-12 karakter olmalıdır.");
            if (subeId <= 0)
                throw new ArgumentException("Kuryenin şubesini seçin.");
            AdSoyad = adSoyad.Trim();
            SicilNo = sicilNo.Trim().ToUpperInvariant();
            SubeId = subeId;
        }

        public override string ToString() => AdSoyad + " (" + SicilNo + ")";
    }
}
