using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using IzKargo.Data;
using IzKargo.Models;

namespace IzKargo.Forms
{
    // Gönderi tablolarının gösterdiği satır
    internal sealed class GonderiSatiri
    {
        public GonderiSatiri(Gonderi g) { Gonderi = g; }

        [System.ComponentModel.Browsable(false)]
        public Gonderi Gonderi { get; }
        public string TakipNo => Gonderi.TakipNo;
        public string Gonderici => Gonderi.Gonderici.Ad;
        public string Alici => Gonderi.Alici.Ad;
        public string Rota => Gonderi.Cikis.SubeAdi + " → " + Gonderi.Varis.SubeAdi;
        public string Kodlar => Gonderi.Cikis.Kod + " → " + Gonderi.Varis.Kod;
        public string Tur => Gonderi.Tur;
        public decimal Agirlik => Gonderi.AgirlikKg;
        public decimal Ucret => Gonderi.Ucret.Tutar;
        public string Durum => Gonderi.Durum;
        public string Bekleme
        {
            get
            {
                TimeSpan sure = DateTime.Now - Gonderi.KabulZamani;
                return sure.TotalDays >= 1 ? (int)sure.TotalDays + " gün" : Math.Max(0, (int)sure.TotalHours) + " saat";
            }
        }
    }

    // Liste ve yanında seçili gönderinin irsaliyesi
    [System.ComponentModel.DesignerCategory("Code")]
    internal sealed class GonderiListeFormu : TemelForm
    {
        private readonly DataGridView tablo = Tablo.Olustur(("TakipNo", "Takip no", 112, null), ("Gonderici", "Gönderici", -100, null),
            ("Alici", "Alıcı", -100, null), ("Kodlar", "Rota", 96, null), ("Tur", "Tür", 58, null),
            ("Agirlik", "Kg", 66, "0.###"), ("Ucret", "Ücret", 80, "N2"), ("Durum", "Durum", 134, null));
        private readonly TextBox txtArama = Kutu(60);
        private readonly Label bilgi = Yazi("");
        private readonly Label ozet = Yazi("", 10.5f, Tema.Kalin, Tema.Petrol);
        private readonly Irsaliye irsaliye = new Irsaliye();
        private readonly Dugme ayrinti, ilerlet;
        private readonly Dugme[] suzgecler;
        private readonly List<string> okunamayan = new List<string>();
        private List<Gonderi> gonderiler = new List<Gonderi>();
        private string durum;

        public GonderiListeFormu(string durumSuzgeci = null) : base("Gönderiler", 1180, 600)
        {
            durum = durumSuzgeci;
            suzgecler = new[] { "Tümü" }.Concat(Gonderi.Durumlar).Select(ad => new Dugme(ad, ad.Length * 8 + 28, Stil.Cip, null)).ToArray();
            foreach (var d in suzgecler)
                d.Click += (s, e) => { durum = d.Text == "Tümü" ? null : d.Text; Filtrele(); };

            txtArama.AccessibleName = "Ara";
            txtArama.HandleCreated += (s, e) => IpucuYaz(txtArama, "Takip no, müşteri, şube veya tür ara");
            var cubuk = Izgara(new[] { 0, 270 }, new[] { 0 }, (Serit(suzgecler), 0, 0), (txtArama, 1, 0));

            ayrinti = new Dugme("Ayrıntılar", 150, Stil.Cizgi, Ac);
            ilerlet = new Dugme("Durumu ilerlet", 162, Stil.Koyu, Ac, Simge.Ok) { Margin = Padding.Empty };
            var yan = Izgara(new[] { 0 }, new[] { 0, 46 }, (irsaliye, 0, 0), (Serit(ayrinti, ilerlet), 0, 1));
            yan.Margin = new Padding(20, 0, 0, 0);

            var govde = Izgara(new[] { 0, 340 }, new[] { 0 }, (tablo, 0, 0), (yan, 1, 0));
            var sayfa = Izgara(new[] { 0 }, new[] { 66, 46, 0, 32 }, (Baslik("Gönderiler", bilgi), 0, 0), (cubuk, 0, 1), (govde, 0, 2), (ozet, 0, 3));
            sayfa.Padding = new Padding(28, 16, 28, 12);
            Controls.Add(sayfa);

            txtArama.TextChanged += (s, e) => Filtrele();
            tablo.SelectionChanged += (s, e) => SeciliyiGoster();
            tablo.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) Ac(); };
            tablo.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { e.Handled = true; Ac(); } };
            Load += async (s, e) => await Yenile();
            ResumeLayout(true);
        }

        [System.Runtime.InteropServices.DllImport("user32.dll", CharSet = System.Runtime.InteropServices.CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr kontrol, int ileti, IntPtr w, string l);

        internal static void IpucuYaz(TextBox kutu, string metin) => SendMessage(kutu.Handle, 0x1501, (IntPtr)1, metin);

        private Gonderi Secili => (tablo.CurrentRow?.DataBoundItem as GonderiSatiri)?.Gonderi;

        public override Task Yenile()
        {
            var atlanan = new List<string>();
            return Yukle(bilgi, () => VeriTabani.GonderileriGetir(atlanan), liste =>
            {
                gonderiler = liste;
                okunamayan.Clear();
                okunamayan.AddRange(atlanan);
                Filtrele();
            });
        }

        // Liste Zarf, Paket ve Koli nesnelerini birlikte taşır.
        private void Filtrele()
        {
            foreach (var d in suzgecler) d.Secili = d.Text == (durum ?? "Tümü");
            var k = CultureInfo.CurrentCulture.CompareInfo;
            string aranan = txtArama.Text.Trim();
            string secili = Secili?.TakipNo;
            var satirlar = gonderiler.Where(g => durum == null || g.Durum == durum).Select(g => new GonderiSatiri(g))
                .Where(s => s.TakipNo.IndexOf(aranan, StringComparison.OrdinalIgnoreCase) >= 0
                    || k.IndexOf(string.Join(" ", s.Gonderici, s.Alici, s.Rota, s.Kodlar, s.Tur), aranan, CompareOptions.IgnoreCase) >= 0).ToList();

            tablo.DataSource = satirlar;
            int sira = satirlar.FindIndex(s => s.TakipNo == secili);
            if (sira > 0) tablo.CurrentCell = tablo[0, sira];
            SeciliyiGoster();

            bilgi.Text = okunamayan.Count == 0 ? "Çift tıklayınca geçmiş ve durum ekranı açılır."
                : "Sınırlara uymayan kayıt gösterilmiyor: " + string.Join(", ", okunamayan);
            Ucret tutar = satirlar.Aggregate(Ucret.Sifir, (t, s) => t + s.Gonderi.Ucret);
            ozet.Text = satirlar.Count + " gönderi   •   toplam ağırlık " + GenelBakisFormu.Topla(satirlar.Select(s => s.Gonderi))
                + "   •   toplam ücret " + tutar;
        }

        private void SeciliyiGoster()
        {
            var g = Secili;
            irsaliye.Goster(g == null ? null : IrsaliyeBilgisi.Olustur(g));
            ayrinti.Enabled = g != null;
            ilerlet.Enabled = g != null && !g.TeslimEdildiMi;
        }

        private void Ac()
        {
            var g = Secili;
            if (g == null) return;
            using (var form = new GonderiDetayFormu(g))
            {
                form.ShowDialog(TopLevelControl);
                if (form.Degisti) _ = Yenile();
            }
        }
    }
}
