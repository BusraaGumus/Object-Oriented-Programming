using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using IzKargo.Data;
using IzKargo.Models;

namespace IzKargo.Forms
{
    [System.ComponentModel.DesignerCategory("Code")]
    public sealed class GonderiListeFormu : TemelForm
    {
        // Tablonun gösterdiği satır
        private sealed class Satir
        {
            private readonly Gonderi g;
            public Satir(Gonderi g) { this.g = g; }
            public string TakipNo => g.TakipNo;
            public string Gonderici => g.Gonderici.Ad;
            public string Alici => g.Alici.Ad;
            public string Rota => g.Cikis.SubeAdi + " → " + g.Varis.SubeAdi;
            public string Tur => g.Tur;
            public decimal Agirlik => g.AgirlikKg;
            public decimal? Desi => g.Desi;
            public decimal Ucret => g.UcretHesapla();
            public string Durum => g.Durum;
            public DateTime Kabul => g.KabulZamani;
        }

        private readonly DataGridView tablo = Tablo();
        private readonly Label ozet = new Label { AutoSize = true, Anchor = AnchorStyles.Left, Font = new Font("Segoe UI Semibold", 10.5f) };

        public GonderiListeFormu() : base("Gönderiler", 1160, 600, false)
        {
            Sutun(tablo, "TakipNo", "Takip no", 95);
            Sutun(tablo, "Gonderici", "Gönderici", 110);
            Sutun(tablo, "Alici", "Alıcı", 110);
            Sutun(tablo, "Rota", "Rota", 150);
            Sutun(tablo, "Tur", "Tür", 55);
            Sutun(tablo, "Agirlik", "Ağırlık (kg)", 85, "N3");
            Sutun(tablo, "Desi", "Desi", 60, "N1");
            Sutun(tablo, "Ucret", "Ücret (TL)", 85, "N2");
            Sutun(tablo, "Durum", "Durum", 95);
            Sutun(tablo, "Kabul", "Kabul", 120, "dd.MM.yyyy HH:mm");

            var sayfa = Sayfa(100, 50, 0, 40);
            TamSatir(sayfa, 0, Serit(
                Dugme("Yeni gönderi", 120, (s, e) => YeniGonderi(), true),
                Dugme("Yenile", 85, (s, e) => Yenile())));
            TamSatir(sayfa, 1, tablo);
            TamSatir(sayfa, 2, ozet);
            Load += (s, e) => Yenile();
            ResumeLayout(true);
        }

        private void Yenile()
        {
            var gonderiler = new List<Gonderi>();
            if (!Dene(() => gonderiler = VeriTabani.GonderileriGetir())) return;
            tablo.DataSource = gonderiler.Select(g => new Satir(g)).ToList();
            ozet.Text = gonderiler.Count + " gönderi     Toplam ücret: "
                + gonderiler.Sum(g => g.UcretHesapla()).ToString("N2") + " TL";
        }

        private void YeniGonderi()
        {
            using (var form = new GonderiKabulFormu())
                if (form.ShowDialog(this) == DialogResult.OK) Yenile();
        }
    }
}
