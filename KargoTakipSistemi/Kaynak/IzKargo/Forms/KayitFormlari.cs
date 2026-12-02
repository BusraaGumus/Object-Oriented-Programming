using System;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using IzKargo.Data;
using IzKargo.Models;

namespace IzKargo.Forms
{
    // Ekleme ve düzenleme pencerelerinin ortak iskeleti
    [System.ComponentModel.DesignerCategory("Code")]
    public abstract class KayitFormu : TemelForm
    {
        protected KayitFormu(string baslik, params (string Etiket, Control Kutu)[] alanlar)
            : base(baslik, 500, alanlar.Length * 42 + 92, true)
        {
            var satirlar = new int[alanlar.Length + 1];
            for (int i = 0; i < alanlar.Length; i++) satirlar[i] = 42;
            var sayfa = Sayfa(130, satirlar);
            for (int i = 0; i < alanlar.Length; i++) Alan(sayfa, i, alanlar[i].Etiket, alanlar[i].Kutu);

            var kaydet = Dugme("Kaydet", 100, (s, e) => { if (Dene(Kaydet)) DialogResult = DialogResult.OK; }, true);
            var vazgec = Dugme("Vazgeç", 90, (s, e) => DialogResult = DialogResult.Cancel);
            var alt = Serit(kaydet, vazgec);
            alt.Margin = new Padding(0, 10, 0, 0);
            TamSatir(sayfa, alanlar.Length, alt);
            AcceptButton = kaydet;
            CancelButton = vazgec;
            ResumeLayout(true);
        }

        // Alanlardan nesneyi kurar ve veritabanına yazar. Kurucu, geçersiz veride ArgumentException fırlatır.
        protected abstract void Kaydet();
    }

    [System.ComponentModel.DesignerCategory("Code")]
    public sealed class MusteriFormu : KayitFormu
    {
        private readonly int id;
        private readonly TextBox ad, telefon, adres, eposta;

        public Musteri Musteri { get; private set; }

        public MusteriFormu(Musteri m = null)
            : this(m, Kutu(100, m?.Ad), Kutu(11, m?.Telefon), Kutu(250, m?.Adres), Kutu(150, m?.Eposta))
        {
        }

        private MusteriFormu(Musteri m, TextBox ad, TextBox telefon, TextBox adres, TextBox eposta)
            : base(m == null ? "Yeni müşteri" : "Müşteriyi düzenle",
                ("Ad soyad", ad), ("Telefon (05…)", telefon), ("Adres", adres), ("E-posta", eposta))
        {
            id = m?.Id ?? 0;
            this.ad = ad;
            this.telefon = telefon;
            this.adres = adres;
            this.eposta = eposta;
            telefon.KeyPress += (s, e) => e.Handled = !char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar);
        }

        protected override void Kaydet()
        {
            if (eposta.Text.Trim() != "" && !Regex.IsMatch(eposta.Text.Trim(), @"\A[^@\s]+@[^@\s]+\.[^@\s]+\z"))
                throw new ArgumentException("E-posta adresini ad@ornek.com biçiminde yazın.");
            // İsteğe bağlı alanlar boşsa kısa kurucu yeterlidir.
            bool kisa = string.IsNullOrWhiteSpace(adres.Text) && string.IsNullOrWhiteSpace(eposta.Text);
            var m = kisa
                ? new Musteri(ad.Text, telefon.Text.Trim())
                : new Musteri(ad.Text, telefon.Text.Trim(), adres.Text, eposta.Text);
            m.Id = id;
            VeriTabani.MusteriKaydet(m);
            Musteri = m;
        }
    }

    [System.ComponentModel.DesignerCategory("Code")]
    public sealed class SubeFormu : KayitFormu
    {
        private readonly int id;
        private readonly TextBox kod, ad, il, ilce, adres;

        public SubeFormu(Sube s = null)
            : this(s, Kutu(6, s?.Kod), Kutu(70, s?.SubeAdi), Kutu(40, s?.Il), Kutu(50, s?.Ilce), Kutu(200, s?.Adres))
        {
        }

        private SubeFormu(Sube s, TextBox kod, TextBox ad, TextBox il, TextBox ilce, TextBox adres)
            : base(s == null ? "Yeni şube" : "Şubeyi düzenle",
                ("Kod", kod), ("Şube adı", ad), ("İl", il), ("İlçe", ilce), ("Adres", adres))
        {
            id = s?.Id ?? 0;
            this.kod = kod;
            this.ad = ad;
            this.il = il;
            this.ilce = ilce;
            this.adres = adres;
        }

        protected override void Kaydet() =>
            VeriTabani.SubeKaydet(new Sube(kod.Text, ad.Text, il.Text, ilce.Text, adres.Text) { Id = id });
    }
}
