namespace KutuphaneOtomasyonu.Models;

public sealed class Kitap
{
    public int Id { get; set; }
    public string Isbn { get; set; }
    public string Ad { get; set; }
    public string Yazar { get; set; }
    public string YayinEvi { get; set; }
    public int BasimYili { get; set; }
    public int ToplamAdet { get; set; }
    public int MevcutAdet { get; set; }

    public Kitap(string isbn, string ad, string yazar, string yayinEvi, int basimYili, int toplamAdet)
    {
        Isbn = isbn;
        Ad = ad;
        Yazar = yazar;
        YayinEvi = yayinEvi;
        BasimYili = basimYili;
        ToplamAdet = toplamAdet;
        MevcutAdet = toplamAdet;
    }

    public Kitap(int id, string isbn, string ad, string yazar, string yayinEvi,
        int basimYili, int toplamAdet, int mevcutAdet)
        : this(isbn, ad, yazar, yayinEvi, basimYili, toplamAdet)
    {
        Id = id;
        MevcutAdet = mevcutAdet;
    }
}
