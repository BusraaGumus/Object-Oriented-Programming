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
            public Satir(Musteri m, int adet) { Musteri = m; Adet = adet; }
            public int Adet { get; }
            [System.ComponentModel.Browsable(false)]
            public Musteri Musteri { get; }
            public string Basharf => Tablo.Basharfler(Musteri.Ad);
            public string Ad => Musteri.Ad;
            public string Telefon => Musteri.Telefon;
            public string Eposta => Musteri.Eposta;
        }

        private readonly DataGridView tablo = Tablo.Olustur(("Basharf", "", 50, null), ("Ad", "Ad soyad", -100, null),
            ("Telefon", "Telefon", 118, null), ("Eposta", "E-posta", -100, null), ("Adet", "Gönderi", 84, "0"));
        private readonly DataGridView hareketler = Tablo.Olustur(("TakipNo", "Takip no", 104, null), ("Rota", "Rota", -100, null),
            ("Durum", "Durum", 116, null));
        private readonly TextBox txtArama = Kutu(60);
        private readonly Label bilgi = Yazi("");
        private readonly MusteriProfili profil = new MusteriProfili();
        private readonly RotaOzeti rotalar = new RotaOzeti();
        private readonly HareketOzeti ozet = new HareketOzeti();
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
            var detay = Izgara(new[] { 0 }, new[] { 76, 48, 40, 0 },
                (ozet, 0, 0), (Serit(duzenle, sil), 0, 1),
                (Yazi("Gönderi geçmişi", 12, Tema.Dar, Tema.Gece), 0, 2), (hareketler, 0, 3));
            detay.Padding = new Padding(16, 0, 16, 12);
            var kart = Izgara(new[] { 0 }, new[] { 140, 0 }, (profil, 0, 0), (detay, 0, 1));
            kart.BackColor = Tema.Beyaz;
            kart.Margin = new Padding(20, 0, 0, 0);

            tablo.RowTemplate.Height = 52 * DeviceDpi / 96;
            hareketler.Columns["Rota"].DefaultCellStyle.Font = Tema.Yazi(Tema.Govde, 9);
            hareketler.Columns["Rota"].DefaultCellStyle.Padding = Padding.Empty;
            tablo.Columns["Ad"].DefaultCellStyle.Font = Tema.Yazi(Tema.Kalin, 10);
            tablo.Columns["Adet"].DefaultCellStyle.ForeColor = Tema.Petrol;
            var rehber = Izgara(new[] { 0 }, new[] { -3, -2 }, (tablo, 0, 0), (rotalar, 0, 1));

            var sayfa = Izgara(new[] { 0 }, new[] { 68, 0 }, (ust, 0, 0),
                (Izgara(new[] { -3, -2 }, new[] { 0 }, (rehber, 0, 0), (kart, 1, 0)), 0, 1));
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
                SayilariHazirla();
                Filtrele();
            });
        }

        private Dictionary<int, int> islemSayilari = new Dictionary<int, int>();

        private void SayilariHazirla()
        {
            islemSayilari = gonderiler.SelectMany(g => new[] { g.Gonderici.Id, g.Alici.Id }.Distinct())
                .GroupBy(id => id).ToDictionary(grup => grup.Key, grup => grup.Count());
        }

        private void Filtrele()
        {
            var k = CultureInfo.CurrentCulture.CompareInfo;
            var bulunan = musteriler.Where(m => k.IndexOf(m.ToString(), txtArama.Text.Trim(), CompareOptions.IgnoreCase) >= 0)
                .Select(m => new Satir(m, islemSayilari.TryGetValue(m.Id, out int adet) ? adet : 0)).ToList();
            var ids = new HashSet<int>(bulunan.Select(s => s.Musteri.Id));
            rotalar.Goster(gonderiler.Where(g => ids.Contains(g.Gonderici.Id) || ids.Contains(g.Alici.Id)));
            int secili = Secili?.Id ?? 0;
            tablo.DataSource = bulunan;
            int sira = bulunan.FindIndex(s => s.Musteri.Id == secili);
            if (sira > 0) tablo.CurrentCell = tablo[0, sira];
            bilgi.Text = bulunan.Count == 0 ? "Kayıt bulunamadı." : bulunan.Count + " müşteri";
            SeciliyiGoster();
        }

        private void SeciliyiGoster()
        {
            var m = Secili;
            duzenle.Enabled = sil.Enabled = m != null;
            var ilgili = m == null ? new List<Gonderi>() : gonderiler.Where(g => g.Gonderici.Id == m.Id || g.Alici.Id == m.Id).ToList();
            var giden = ilgili.Where(g => g.Gonderici.Id == m.Id).ToList();
            profil.Goster(m);
            ozet.Visible = m != null;
            ozet.Goster(("Gönderdi", giden.Count.ToString()), ("Aldı", ilgili.Count(g => g.Alici.Id == m?.Id).ToString()),
                ("Gönderim ücreti", giden.Aggregate(Ucret.Sifir, (t, g) => t + g.Ucret).ToString()));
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

    // Seçili müşterinin iletişim kartı
    internal sealed class MusteriProfili : CizimAlani
    {
        private Musteri musteri;

        public MusteriProfili()
        {
            Dock = DockStyle.Fill;
            BackColor = Tema.Gece;
        }

        public void Goster(Musteri m)
        {
            musteri = m;
            AccessibleName = m == null ? "Müşteri seçin" : string.Join(", ", m.Ad, m.Telefon, m.Eposta, m.Adres);
            Invalidate();
        }

        protected override void Ciz(Graphics g, float en, float boy)
        {
            using (var cizgi = new Pen(Tema.Petrol, 1.5f))
                for (int i = 0; i < 6; i++) g.DrawArc(cizgi, en - 100 + 9 * i, -100, 170, 180, 100, 85);
            using (var vurgu = new SolidBrush(Tema.Turuncu)) g.FillRectangle(vurgu, 0, 0, 5, boy);
            if (musteri == null)
            {
                Cizim.Yazi(g, "Müşteri seçin", Tema.Dar, 22, Tema.Beyaz, new RectangleF(24, 46, en - 40, 36));
                return;
            }
            using (var daire = new SolidBrush(Tema.Secim)) g.FillEllipse(daire, 20, 17, 50, 50);
            Cizim.Yazi(g, Tablo.Basharfler(musteri.Ad), Tema.Dar, 20, Tema.Gece, new RectangleF(20, 30, 50, 28), StringAlignment.Center);
            Cizim.Yazi(g, musteri.Ad, Tema.Dar, 22, Tema.Beyaz, new RectangleF(82, 16, en - 96, 30));
            Cizim.Yazi(g, musteri.Telefon, Tema.Govde, 14, Tema.Beyaz, new RectangleF(83, 45, en - 98, 22));
            Cizim.Ikon(g, Simge.Zarf, 21, 81, 17, Tema.Turuncu);
            Cizim.Yazi(g, musteri.Eposta ?? "E-posta girilmemiş", Tema.Govde, 13, Tema.Beyaz, new RectangleF(46, 80, en - 55, 20));
            Cizim.Ikon(g, Simge.Sube, 21, 106, 17, Tema.Turuncu);
            Cizim.Yazi(g, musteri.Adres ?? "Adres girilmemiş", Tema.Govde, 12.5f, Tema.Beyaz, new RectangleF(46, 102, en - 55, 36), StringAlignment.Near, true);
        }
    }
}
