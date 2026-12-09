using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using IzKargo.Data;
using IzKargo.Models;

namespace IzKargo.Forms
{
    // Müşteri rehberi: solda liste, sağda seçili kişinin kartı ve gönderileri
    [System.ComponentModel.DesignerCategory("Code")]
    internal sealed class MusterilerFormu : TemelForm
    {
        private sealed class Satir
        {
            public Satir(Musteri m) { Musteri = m; }
            [System.ComponentModel.Browsable(false)]
            public Musteri Musteri { get; }
            public string Basharf => Tablo.Basharfler(Musteri.Ad);
            public string Ad => Musteri.Ad;
            public string Telefon => Musteri.Telefon;
            public string Eposta => Musteri.Eposta;
        }

        private readonly DataGridView tablo = Tablo.Olustur(("Basharf", "", 50, null), ("Ad", "Ad soyad", -100, null),
            ("Telefon", "Telefon", 118, null), ("Eposta", "E-posta", -100, null));
        private readonly DataGridView hareketler = Tablo.Olustur(("TakipNo", "Takip no", 112, null), ("Rota", "Rota", -100, null),
            ("Durum", "Durum", 134, null));
        private readonly TextBox txtArama = Kutu(60);
        private readonly Label bilgi = Yazi("");
        private readonly Label ad = Yazi("", 19, Tema.Dar, Tema.Gece);
        private readonly Label iletisim = Yazi("", 10);
        private readonly Label ozet = Yazi("", 10, Tema.Kalin, Tema.Petrol);
        private readonly Dugme duzenle, sil;
        private List<Musteri> musteriler = new List<Musteri>();
        private List<Gonderi> gonderiler = new List<Gonderi>();

        public MusterilerFormu() : base("Müşteriler", 1180, 600)
        {
            txtArama.AccessibleName = "Ara";
            txtArama.HandleCreated += (s, e) => GonderiListeFormu.IpucuYaz(txtArama, "Ad veya telefon ara");
            var ekle = new Dugme("Yeni müşteri", 140, Stil.Koyu, () => Duzenle(null), Simge.Arti) { Anchor = AnchorStyles.Right, Margin = Padding.Empty };
            var ust = Izgara(new[] { 0, 260, 140 }, new[] { 0 }, (Baslik("Müşteriler", bilgi), 0, 0), (txtArama, 1, 0), (ekle, 2, 0));
            txtArama.Margin = new Padding(0, 0, 12, 0);

            duzenle = new Dugme("Düzenle", 110, Stil.Cizgi, () => Duzenle(Secili));
            sil = new Dugme("Sil", 90, Stil.Tehlike, Sil);
            iletisim.TextAlign = ContentAlignment.TopLeft;
            var kart = Izgara(new[] { 0 }, new[] { 36, 56, 26, 46, 0 },
                (ad, 0, 0), (iletisim, 0, 1), (ozet, 0, 2), (Serit(duzenle, sil), 0, 3), (hareketler, 0, 4));
            kart.BackColor = Tema.Beyaz;
            kart.Padding = new Padding(18, 14, 18, 12);
            kart.Margin = new Padding(20, 0, 0, 0);

            var sayfa = Izgara(new[] { 0 }, new[] { 68, 0 }, (ust, 0, 0),
                (Izgara(new[] { -3, -2 }, new[] { 0 }, (tablo, 0, 0), (kart, 1, 0)), 0, 1));
            sayfa.Padding = new Padding(28, 16, 28, 20);
            Controls.Add(sayfa);

            txtArama.TextChanged += (s, e) => Filtrele();
            tablo.SelectionChanged += (s, e) => SeciliyiGoster();
            tablo.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) Duzenle(Secili); };
            Load += async (s, e) => await Yenile();
            ResumeLayout(true);
        }

        private Musteri Secili => (tablo.CurrentRow?.DataBoundItem as Satir)?.Musteri;

        public override Task Yenile()
        {
            var atlanan = new List<string>();
            return Yukle(bilgi, () => (VeriTabani.MusterileriGetir(), VeriTabani.GonderileriGetir(atlanan)), veri =>
            {
                musteriler = veri.Item1;
                gonderiler = veri.Item2;
                Filtrele();
            });
        }

        private void Filtrele()
        {
            var k = CultureInfo.CurrentCulture.CompareInfo;
            var bulunan = musteriler.Where(m => k.IndexOf(m.ToString(), txtArama.Text.Trim(), CompareOptions.IgnoreCase) >= 0)
                .Select(m => new Satir(m)).ToList();
            int secili = Secili?.Id ?? 0;
            tablo.DataSource = bulunan;
            int sira = bulunan.FindIndex(s => s.Musteri.Id == secili);
            if (sira > 0) tablo.CurrentCell = tablo[0, sira];
            bilgi.Text = bulunan.Count == 0 ? "Kayıt bulunamadı." : bulunan.Count + " kayıt";
            SeciliyiGoster();
        }

        private void SeciliyiGoster()
        {
            var m = Secili;
            duzenle.Enabled = sil.Enabled = m != null;
            var ilgili = m == null ? new List<Gonderi>() : gonderiler.Where(g => g.Gonderici.Id == m.Id || g.Alici.Id == m.Id).ToList();
            var giden = ilgili.Where(g => g.Gonderici.Id == m.Id).ToList();
            ad.Text = m?.Ad ?? "Müşteri seçin";
            iletisim.Text = m == null ? "" : m.Telefon + (m.Eposta == null ? "" : "   •   " + m.Eposta) + "\n" + (m.Adres ?? "Adres girilmemiş");
            ozet.Text = m == null ? "" : giden.Count + " gönderdi (" + giden.Aggregate(Ucret.Sifir, (t, g) => t + g.Ucret) + ")   •   "
                + (ilgili.Count - giden.Count) + " aldı";
            hareketler.DataSource = ilgili.Select(g => new GonderiSatiri(g)).ToList();
            hareketler.ClearSelection();
        }

        private async void Duzenle(Musteri m)
        {
            using (var form = new MusteriFormu(m))
                if (form.ShowDialog(TopLevelControl) == DialogResult.OK) await Yenile();
        }

        private async void Sil()
        {
            var m = Secili;
            if (m == null || !Onayla(m + "\n\nBu müşteri silinsin mi?", "Müşteriyi sil")) return;
            if (Dene(() => VeriTabani.MusteriSil(m))) await Yenile();
        }
    }
}
