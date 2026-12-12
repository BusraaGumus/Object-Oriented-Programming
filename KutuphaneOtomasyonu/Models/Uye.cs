namespace KutuphaneOtomasyonu.Models;

public sealed class Uye
{
    public int Id { get; set; }
    public string AdSoyad { get; set; }
    public string Telefon { get; set; }
    public string Eposta { get; set; }
    public DateTime KayitTarihi { get; set; }

    public Uye(string adSoyad, string telefon, string eposta)
    {
        AdSoyad = adSoyad;
        Telefon = telefon;
        Eposta = eposta;
        KayitTarihi = DateTime.Today;
    }

    public Uye(int id, string adSoyad, string telefon, string eposta, DateTime kayitTarihi)
        : this(adSoyad, telefon, eposta)
    {
        Id = id;
        KayitTarihi = kayitTarihi;
    }
}
