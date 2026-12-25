using System;
using System.Linq;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using IzKargo.Data;
using IzKargo.Models;

namespace IzKargo.Forms
{
    // Silmeden önce onay ister. Varsayılan düğme Vazgeç'tir.
    internal sealed class SilmeFormu : TemelForm
    {
        public SilmeFormu(string baslik, string soru) : base(baslik, 464, 236)
        {
            var iptal = new Dugme("Vazgeç", 112, Stil.Cizgi, () => DialogResult = DialogResult.Cancel);
            var sil = new Dugme("Sil", 92, Stil.Tehlike, () => DialogResult = DialogResult.Yes);
            var eylemler = Serit(iptal, sil);
            var kayit = Yazi(soru, 11, Tema.Govde, Tema.Murekkep);
            kayit.AutoEllipsis = false;
            var panel = Izgara(new[] { 0 }, new[] { 46, 0, 44 },
                (Yazi(baslik, 17, Tema.Dar, Tema.Uyari), 0, 0), (kayit, 0, 1), (eylemler, 0, 2));
            panel.Padding = new Padding(22, 12, 22, 14);
            Controls.Add(panel);
            AcceptButton = CancelButton = iptal;
            Shown += (s, e) => iptal.Focus();
            ResumeLayout(true);
        }
    }

    // Ekleme ve düzenleme pencerelerinin ortak iskeleti
    [System.ComponentModel.DesignerCategory("Code")]
    public abstract class KayitFormu : TemelForm
    {
        // Düğmelerin yanında, yazarken gösterilen biçim uyarısı
        protected readonly Label Uyari = new Label { AutoSize = true, MaximumSize = new Size(226, 0), Margin = new Padding(8, 10, 0, 0) };

        protected KayitFormu(string baslik, params (string Etiket, Control Kutu)[] alanlar)
            : base(baslik, 500, alanlar.Length * 42 + 132)
        {
            var satirlar = new int[alanlar.Length + 2];
            satirlar[0] = 44;
            for (int i = 1; i <= alanlar.Length; i++) satirlar[i] = 42;
            satirlar[alanlar.Length + 1] = 0;
            var sayfa = Izgara(new[] { 130, 0 }, satirlar);
            sayfa.Padding = new Padding(24, 14, 24, 14);

            var ust = Yazi(baslik, 18, Tema.Dar, Tema.Gece);
            sayfa.Controls.Add(ust, 0, 0);
            sayfa.SetColumnSpan(ust, 2);
            for (int i = 0; i < alanlar.Length; i++)
            {
                sayfa.Controls.Add(Yazi(alanlar[i].Etiket), 0, i + 1);
                sayfa.Controls.Add(alanlar[i].Kutu, 1, i + 1);
            }

            var kaydet = new Dugme("Kaydet", 110, Stil.Ana, () => { if (Dene(Kaydet)) DialogResult = DialogResult.OK; });
            var vazgec = new Dugme("Vazgeç", 90, Stil.Cizgi, () => DialogResult = DialogResult.Cancel);
            var alt = Serit(kaydet, vazgec, Uyari);
            alt.Margin = new Padding(0, 10, 0, 0);
            sayfa.Controls.Add(alt, 0, alanlar.Length + 1);
            sayfa.SetColumnSpan(alt, 2);
            Controls.Add(sayfa);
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
            telefon.TextChanged += (s, e) => TelefonuDenetle();
            TelefonuDenetle();
        }

        private void TelefonuDenetle()
        {
            string no = telefon.Text.Trim();
            string hata = no.Length == 0 ? null
                : no.Any(c => !char.IsDigit(c)) ? "Telefon yalnızca rakam içermelidir."
                : !no.StartsWith("05") && !"05".StartsWith(no) ? "Telefon 05 ile başlamalıdır."
                : no.Length < 11 ? (11 - no.Length) + " rakam daha girin."
                : null;
            bool uygun = Musteri.TelefonUygun(no);
            Uyari.Text = hata ?? (uygun ? "Telefon biçimi uygun." : "Telefon: 05XXXXXXXXX (11 rakam)");
            Uyari.ForeColor = hata != null ? Tema.Uyari : uygun ? Tema.Deniz : Tema.Soluk;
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

    [System.ComponentModel.DesignerCategory("Code")]
    public sealed class KuryeFormu : KayitFormu
    {
        private readonly int id, subeId;
        private readonly TextBox ad, sicil;

        public KuryeFormu(Sube sube, Kurye k = null)
            : this(sube, k, Kutu(100, k?.AdSoyad), Kutu(12, k?.SicilNo))
        {
        }

        private KuryeFormu(Sube sube, Kurye k, TextBox ad, TextBox sicil)
            : base((k == null ? "Yeni kurye" : "Kuryeyi düzenle") + " • " + sube.SubeAdi, ("Ad soyad", ad), ("Sicil no", sicil))
        {
            id = k?.Id ?? 0;
            subeId = sube.Id;
            this.ad = ad;
            this.sicil = sicil;
        }

        protected override void Kaydet() => VeriTabani.KuryeKaydet(new Kurye(ad.Text, sicil.Text, subeId) { Id = id });
    }
}
