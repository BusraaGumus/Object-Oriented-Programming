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
        public DateTime KabulZamani => Gonderi.KabulZamani;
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
        private readonly DataGridView tablo = Tablo.Olustur(("TakipNo", "Takip no", 106, null), ("Gonderici", "Gönderici", -100, null),
            ("Alici", "Alıcı", -100, null), ("Kodlar", "Rota", 100, null), ("Tur", "Tür", 52, null),
            ("Agirlik", "Kg", 52, "0.###"), ("Ucret", "Ücret", 66, "N2"), ("KabulZamani", "Kabul", 58, "dd.MM"), ("Durum", "Durum", 116, null));
        private readonly DateTimePicker ilk = TarihKutusu("Başlangıç tarihi"), son = TarihKutusu("Bitiş tarihi");
        private bool tarihlerHazir;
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
            txtArama.HandleCreated += (s, e) => IpucuYaz(txtArama, "Takip no, ad, şube ara");
            var aralik = Serit(Etiket("Tarih"), ilk, Etiket("–"), son);
            var cubuk = Izgara(new[] { 406, 0, 210 }, new[] { 0 }, (Serit(suzgecler), 0, 0), (aralik, 1, 0), (txtArama, 2, 0));
            ilk.ValueChanged += (s, e) => Filtrele();
            son.ValueChanged += (s, e) => Filtrele();
            Tablo.BekleyenleriRenklendir(tablo);

            ayrinti = new Dugme("Ayrıntılar", 150, Stil.Cizgi, Ac);
            ilerlet = new Dugme("Durumu ilerlet", 162, Stil.Koyu, Ac, Simge.Ok) { Margin = Padding.Empty };
            var yan = Izgara(new[] { 0 }, new[] { 0, 46 }, (irsaliye, 0, 0), (Serit(ayrinti, ilerlet), 0, 1));
            yan.Margin = new Padding(20, 0, 0, 0);

            var govde = Izgara(new[] { 0, 340 }, new[] { 0 }, (tablo, 0, 0), (yan, 1, 0));
            var sayfa = Izgara(new[] { 0 }, new[] { 66, 46, 0, 32 }, (Baslik("Gönderiler", bilgi), 0, 0), (cubuk, 0, 1), (govde, 0, 2), (Izgara(new[] { 0, 290 }, new[] { 0 }, (ozet, 0, 0), (Yazi("Renkli satır: henüz teslim edilmedi.", 9), 1, 0)), 0, 3));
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
                TarihleriHazirla(liste);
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
            bool ters = ilk.Checked && son.Checked && ilk.Value.Date > son.Value.Date;
            var satirlar = gonderiler.Where(g => (durum == null || g.Durum == durum)
                    && (!ilk.Checked || g.KabulZamani.Date >= ilk.Value.Date)
                    && (!son.Checked || g.KabulZamani.Date <= son.Value.Date)).Select(g => new GonderiSatiri(g))
                .Where(s => s.TakipNo.IndexOf(aranan, StringComparison.OrdinalIgnoreCase) >= 0
                    || k.IndexOf(string.Join(" ", s.Gonderici, s.Alici, s.Rota, s.Kodlar, s.Tur), aranan, CompareOptions.IgnoreCase) >= 0).ToList();

            tablo.DataSource = satirlar;
            int sira = satirlar.FindIndex(s => s.TakipNo == secili);
            if (sira > 0) tablo.CurrentCell = tablo[0, sira];
            SeciliyiGoster();

            bilgi.ForeColor = ters ? Tema.Uyari : Tema.Soluk;
            bilgi.Text = ters ? "Başlangıç tarihi bitiş tarihinden sonra olamaz."
                : okunamayan.Count == 0 ? "Çift tıklayınca geçmiş ve durum ekranı açılır."
                : "Sınırlara uymayan kayıt gösterilmiyor: " + string.Join(", ", okunamayan);
            Ucret tutar = satirlar.Aggregate(Ucret.Sifir, (t, s) => t + s.Gonderi.Ucret);
            ozet.Text = satirlar.Count + " gönderi   •   toplam ağırlık " + GenelBakisFormu.Topla(satirlar.Select(s => s.Gonderi))
                + "   •   toplam ücret " + tutar;
        }

        private static DateTimePicker TarihKutusu(string ad) => new DateTimePicker
        {
            Format = DateTimePickerFormat.Custom, CustomFormat = "dd.MM.yyyy", ShowCheckBox = true, Checked = false,
            Width = 128, AccessibleName = ad, Margin = new Padding(0, 7, 4, 0)
        };

        private static Label Etiket(string metin) =>
            new Label { Text = metin, AutoSize = true, ForeColor = Tema.Soluk, Margin = new Padding(0, 10, 4, 0) };

        // İlk yüklemede kutulara kayıt aralığı yazılır ama süzgeç kapalı kalır.
        private void TarihleriHazirla(List<Gonderi> liste)
        {
            if (tarihlerHazir || liste.Count == 0) return;
            ilk.Value = liste.Min(g => g.KabulZamani).Date;
            son.Value = liste.Max(g => g.KabulZamani).Date;
            ilk.Checked = son.Checked = false;
            tarihlerHazir = true;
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
