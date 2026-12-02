using System;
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
        public string Tur => Gonderi.Tur;
        public decimal Agirlik => Gonderi.AgirlikKg;
        public decimal? Desi => (Gonderi as Koli)?.Desi;
        public decimal Ucret => Gonderi.UcretHesapla();
        public string Durum => Gonderi.Durum;
        public DateTime Kabul => Gonderi.KabulZamani;

        private static readonly (string Alan, string Baslik, int Oran, string Bicim)[] Sutunlar =
        {
            ("TakipNo", "Takip no", 95, null), ("Gonderici", "Gönderici", 110, null), ("Alici", "Alıcı", 110, null),
            ("Rota", "Rota", 150, null), ("Tur", "Tür", 55, null), ("Agirlik", "Ağırlık (kg)", 90, "N3"),
            ("Desi", "Desi", 60, "N1"), ("Ucret", "Ücret (TL)", 85, "N2"), ("Durum", "Durum", 100, null),
            ("Kabul", "Kabul", 125, "dd.MM.yyyy HH:mm")
        };

        // Alan verilmezse bütün sütunlar eklenir.
        public static void SutunlariKur(Action<string, string, int, string> ekle, params string[] alanlar)
        {
            foreach (var s in Sutunlar)
                if (alanlar.Length == 0 || alanlar.Contains(s.Alan)) ekle(s.Alan, s.Baslik, s.Oran, s.Bicim);
        }
    }

    [System.ComponentModel.DesignerCategory("Code")]
    public sealed class GonderiListeFormu : TemelForm
    {
        private readonly DataGridView tablo = Tablo();
        private readonly TextBox txtArama = new TextBox { Width = 240, Margin = new Padding(0, 6, 0, 0) };
        private readonly Label bilgi = Yazi("");
        private readonly Label etiket = new Label
        {
            Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(16, 0, 8, 0), AutoEllipsis = true,
            TextAlign = ContentAlignment.MiddleLeft, Margin = new Padding(0, 0, 12, 0), UseMnemonic = false
        };
        private readonly Kart[] turKartlari =
            { new Kart(Zarf.Ad, Tema.Turuncu), new Kart(Paket.Ad, Tema.Deniz), new Kart(Koli.Ad, Tema.Petrol) };
        private List<Gonderi> gonderiler = new List<Gonderi>();
        private readonly List<string> okunamayan = new List<string>();

        public GonderiListeFormu() : base("Gönderiler", 1060, 720, false)
        {
            GonderiSatiri.SutunlariKur((alan, baslik, oran, bicim) => Sutun(tablo, alan, baslik, oran, bicim));
            foreach (var ad in new[] { "TakipNo", "Tur", "Agirlik", "Desi", "Ucret", "Durum", "Kabul" })
                tablo.Columns[ad].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            foreach (var ad in new[] { "Gonderici", "Alici" }) tablo.Columns[ad].MinimumWidth = 105;
            tablo.Columns["Rota"].MinimumWidth = 150;

            var alt = new TableLayoutPanel { Dock = DockStyle.Fill, Margin = new Padding(0, 14, 0, 0), ColumnCount = 2, RowCount = 1 };
            alt.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46));
            alt.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54));
            alt.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            alt.Controls.Add(etiket, 0, 0);
            turKartlari[2].Margin = Padding.Empty;
            alt.Controls.Add(Kartlar(turKartlari), 1, 0);

            var sayfa = Sayfa(100, 48, 48, 0, 132);
            TamSatir(sayfa, 0, Baslik("Gönderiler", bilgi));
            TamSatir(sayfa, 1, Serit(Yazi("Ara"), txtArama, Yazi("   Takip no, müşteri, şube, tür veya durum")));
            TamSatir(sayfa, 2, tablo);
            TamSatir(sayfa, 3, alt);

            txtArama.TextChanged += (s, e) => Filtrele();
            tablo.SelectionChanged += (s, e) =>
                etiket.Text = (tablo.CurrentRow?.DataBoundItem as GonderiSatiri)?.Gonderi.EtiketMetni() ?? "";
            Load += async (s, e) => await Yenile();
            ResumeLayout(true);
        }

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

        // Liste Zarf, Paket ve Koli nesnelerini birlikte taşır. Her nesne UcretHesapla ile kendi tarifesini uygular.
        private void Filtrele()
        {
            var k = CultureInfo.CurrentCulture.CompareInfo;
            string aranan = txtArama.Text.Trim();
            var satirlar = gonderiler.Select(g => new GonderiSatiri(g)).Where(s =>
                k.IndexOf(string.Join(" ", s.TakipNo, s.Gonderici, s.Alici, s.Rota, s.Tur, s.Durum), aranan,
                    CompareOptions.IgnoreCase) >= 0).ToList();

            tablo.DataSource = satirlar;
            if (satirlar.Count == 0) etiket.Text = "";
            bilgi.Text = satirlar.Count + " gönderi, toplam " + satirlar.Sum(s => s.Ucret).ToString("N2") + " TL"
                + (okunamayan.Count == 0 ? "" : ".  Sınırlara uymayan kayıt: " + string.Join(", ", okunamayan));
            foreach (var kart in turKartlari)
            {
                var tur = satirlar.Where(s => s.Tur == kart.Text).ToList();
                kart.Goster(tur.Sum(s => s.Ucret).ToString("N2") + " TL", tur.Count + " gönderi");
            }
        }
    }
}
