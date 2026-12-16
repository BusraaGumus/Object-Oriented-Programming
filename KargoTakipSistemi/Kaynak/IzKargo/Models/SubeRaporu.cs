namespace IzKargo.Models
{
    // Bir şubenin bir gündeki kabul sayısı ve geliri
    public sealed class SubeRaporu
    {
        public SubeRaporu(int subeId, string kod, string subeAdi, int adet, Ucret gelir)
        {
            SubeId = subeId;
            Kod = kod;
            SubeAdi = subeAdi;
            Adet = adet;
            Gelir = gelir;
        }

        public int SubeId { get; }
        public string Kod { get; }
        public string SubeAdi { get; }
        public int Adet { get; }
        public Ucret Gelir { get; }
    }
}
