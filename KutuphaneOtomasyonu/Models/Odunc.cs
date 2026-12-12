namespace KutuphaneOtomasyonu.Models;

public sealed class Odunc
{
    public int Id { get; set; }
    public int KitapId { get; set; }
    public int UyeId { get; set; }
    public DateTime AlisTarihi { get; set; }
    public DateTime SonTeslimTarihi { get; set; }
    public DateTime? IadeTarihi { get; set; }
    public string Durum { get; set; }

    public Odunc(int kitapId, int uyeId, DateTime alisTarihi, DateTime sonTeslimTarihi)
    {
        KitapId = kitapId;
        UyeId = uyeId;
        AlisTarihi = alisTarihi;
        SonTeslimTarihi = sonTeslimTarihi;
        Durum = "Ödünçte";
    }

    public Odunc(int id, int kitapId, int uyeId, DateTime alisTarihi,
        DateTime sonTeslimTarihi, DateTime? iadeTarihi, string durum)
        : this(kitapId, uyeId, alisTarihi, sonTeslimTarihi)
    {
        Id = id;
        IadeTarihi = iadeTarihi;
        Durum = durum;
    }
}
