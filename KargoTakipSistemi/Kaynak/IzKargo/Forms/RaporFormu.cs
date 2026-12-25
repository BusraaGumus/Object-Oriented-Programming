using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using IzKargo.Data;
using IzKargo.Models;

namespace IzKargo.Forms
{
    // Şube bazlı günlük gönderi ve gelir raporu
    [System.ComponentModel.DesignerCategory("Code")]
    internal sealed class RaporFormu : TemelForm
    {
        internal sealed class Satir
        {
            public Satir(SubeRaporu r, decimal toplam) { Rapor = r; Pay = toplam == 0 ? 0 : r.Gelir.Tutar / toplam; }
            [System.ComponentModel.Browsable(false)]
            public SubeRaporu Rapor { get; }
            public string Kod => Rapor.Kod;
            public string SubeAdi => Rapor.SubeAdi;
            public int Adet => Rapor.Adet;
            public decimal Gelir => Rapor.Gelir.Tutar;
            public decimal Pay { get; }
        }

        private readonly DateTimePicker tarih = new DateTimePicker
        {
            Format = DateTimePickerFormat.Custom, CustomFormat = "dd.MM.yyyy", Width = 150,
            Font = Tema.Yazi(Tema.Govde, 12), AccessibleName = "Rapor günü", Margin = new Padding(8, 5, 8, 0)
        };
        private readonly Label bilgi = Yazi("");
        private readonly Label adet = Yazi("", 30, Tema.Dar, Tema.Gece);
        private readonly Label gelir = Yazi("", 30, Tema.Dar, Tema.Deniz);
        private readonly Label one = Yazi("", 30, Tema.Dar, Tema.Turuncu);
        private readonly HareketOzeti turOzeti = new HareketOzeti();
        private readonly Label detayBaslik = Yazi("", 13, Tema.Dar, Tema.Gece);
        private readonly DataGridView subeler = Tablo.Olustur(("Kod", "Kod", 70, null), ("SubeAdi", "Şube", -100, null),
            ("Adet", "Gönderi", 90, "0"), ("Gelir", "Gelir (TL)", 120, "N2"), ("Pay", "Gelir payı", -100, null));
        private readonly DataGridView gonderiler = Tablo.Olustur(("TakipNo", "Takip no", 112, null), ("Alici", "Alıcı", -100, null),
            ("Tur", "Tür", 58, null), ("Ucret", "Ücret", 80, "N2"), ("Durum", "Durum", 134, null));
        private List<Gonderi> gununGonderileri = new List<Gonderi>();
        private bool tarihSecildi, dolduruyor;

        public RaporFormu() : base("Raporlar", 1180, 600)
        {
            Tablo.BekleyenleriRenklendir(gonderiler);
            var geri = new Dugme("‹", 40, Stil.Cizgi, () => tarih.Value = tarih.Value.AddDays(-1)) { AccessibleName = "Önceki gün" };
            var ileri = new Dugme("›", 40, Stil.Cizgi, () => tarih.Value = tarih.Value.AddDays(1)) { AccessibleName = "Sonraki gün" };
            var bugun = new Dugme("Bugün", 80, Stil.Cip, () => tarih.Value = DateTime.Today);
            var son = new Dugme("Son kayıtlı gün", 140, Stil.Cip, () => { tarihSecildi = false; _ = Yenile(); });
            var secim = Serit(geri, tarih, ileri, bugun, son);

            var sayilar = Izgara(new[] { -1, -1, -2 }, new[] { 22, 48 },
                (Yazi("Kabul edilen gönderi"), 0, 0), (Yazi("Günlük gelir"), 1, 0), (Yazi("En yüksek gelirli şube"), 2, 0),
                (adet, 0, 1), (gelir, 1, 1), (one, 2, 1));
            sayilar.BackColor = Tema.Beyaz;
            sayilar.Padding = new Padding(18, 6, 18, 6);
            sayilar.Margin = new Padding(0, 4, 0, 14);

            var sol = Izgara(new[] { 0 }, new[] { 28, 0, 24 }, (Yazi("Şubelere göre", 13, Tema.Dar, Tema.Gece), 0, 0), (subeler, 0, 1),
                (Yazi("Gelir, gönderiyi kabul eden şubeye yazılır.", 9), 0, 2));
            sol.Margin = new Padding(0, 0, 20, 0);
            var sag = Izgara(new[] { 0 }, new[] { 28, 0, 56, 24 }, (detayBaslik, 0, 0), (gonderiler, 0, 1), (turOzeti, 0, 2),
                (Yazi("Renkli satır: henüz teslim edilmedi.", 9), 0, 3));

            var sayfa = Izgara(new[] { 0 }, new[] { 66, 48, 100, 0 }, (Baslik("Şube raporu", bilgi), 0, 0), (secim, 0, 1), (sayilar, 0, 2),
                (Izgara(new[] { -1, -1 }, new[] { 0 }, (sol, 0, 0), (sag, 1, 0)), 0, 3));
            sayfa.Padding = new Padding(28, 16, 28, 14);
            Controls.Add(sayfa);

            tarih.ValueChanged += (s, e) => { if (!dolduruyor) { tarihSecildi = true; _ = Yenile(); } };
            subeler.SelectionChanged += (s, e) => SubeyiGoster();
            gonderiler.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) Ac(); };
            Load += async (s, e) => await Yenile();
            ResumeLayout(true);
        }

        private SubeRaporu Secili => (subeler.CurrentRow?.DataBoundItem as Satir)?.Rapor;

        public override Task Yenile()
        {
            DateTime? istenen = tarihSecildi ? tarih.Value.Date : (DateTime?)null;
            var atlanan = new List<string>();
            return Yukle(bilgi, () =>
            {
                DateTime gun = istenen ?? VeriTabani.SonGonderiGunu() ?? DateTime.Today;
                return (gun, VeriTabani.SubeGunRaporu(gun), VeriTabani.GonderileriGetir(atlanan));
            }, veri =>
            {
                dolduruyor = true;
                tarih.Value = veri.gun;
                dolduruyor = false;

                gununGonderileri = veri.Item3.Where(g => g.KabulZamani.Date == veri.gun).ToList();
                var rapor = veri.Item2;
                Ucret toplam = rapor.Aggregate(Ucret.Sifir, (t, r) => t + r.Gelir);
                int sayi = rapor.Sum(r => r.Adet);
                adet.Text = sayi.ToString();
                gelir.Text = toplam.ToString();
                int eksik = sayi - gununGonderileri.Count;
                decimal fark = toplam.Tutar - gununGonderileri.Sum(g => g.Ucret.Tutar);
                one.Text = sayi == 0 ? "–" : rapor[0].SubeAdi;

                int secili = Secili?.SubeId ?? 0;
                var satirlar = rapor.Select(r => new Satir(r, toplam.Tutar)).ToList();
                subeler.DataSource = satirlar;
                int sira = satirlar.FindIndex(s => s.Rapor.SubeId == secili);
                if (sira > 0) subeler.CurrentCell = subeler[0, sira];
                SubeyiGoster();
                // Gün adı burada yazılır; tarih kutusu Windows diline göre başka dilde gösterebilir.
                bilgi.Text = veri.gun.ToString("d MMMM yyyy, dddd", new System.Globalization.CultureInfo("tr-TR"))
                    + (sayi == 0 ? "   •   bu günde kabul edilen gönderi yok" : "   •   kabul tarihine göre toplamlar");
                if (eksik > 0)
                {
                    bilgi.ForeColor = Tema.Uyari;
                    bilgi.Text = veri.gun.ToString("dd.MM.yyyy") + "  •  Toplama dahil, detayda açılamayan "
                        + eksik + " kayıt (" + fark.ToString("N2") + " TL). Gönderiler ekranını kontrol edin.";
                }
            });
        }

        private void SubeyiGoster()
        {
            var r = Secili;
            detayBaslik.Text = r == null ? "Günün gönderileri" : r.SubeAdi + " şubesinin o günkü gönderileri";
            var secilen = gununGonderileri.Where(g => r != null && g.Cikis.Id == r.SubeId).ToList();
            turOzeti.Goster(Gonderi.Turler.Select(tur => (tur, secilen.Count(g => g.Tur == tur).ToString())).ToArray());
            gonderiler.DataSource = secilen
                .Select(g => new GonderiSatiri(g)).ToList();
            gonderiler.ClearSelection();
        }

        private void Ac()
        {
            if (!(gonderiler.CurrentRow?.DataBoundItem is GonderiSatiri satir)) return;
            using (var form = new GonderiDetayFormu(satir.Gonderi))
            {
                form.ShowDialog(TopLevelControl);
                if (form.Degisti) _ = Yenile();
            }
        }
    }
}
