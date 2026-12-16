using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using IzKargo.Data;
using IzKargo.Models;

namespace IzKargo.Forms
{
    // Açılış: rota üzerinde durumlar, bekleyen işler ve tür dağılımı
    [System.ComponentModel.DesignerCategory("Code")]
    internal sealed class GenelBakisFormu : TemelForm
    {
        private readonly Label bilgi = Yazi("");
        private readonly Label agirlik = Yazi("", 11, Tema.Govde, Tema.Petrol);
        private readonly Istasyon[] istasyonlar;
        private readonly TurDagilimi dagilim = new TurDagilimi();
        private readonly DataGridView bekleyen = Tablo.Olustur(("TakipNo", "Takip no", 112, null), ("Rota", "Rota", -100, null),
            ("Tur", "Tür", 64, null), ("Bekleme", "Süre", 72, null), ("Durum", "Durum", 134, null));

        public GenelBakisFormu(Action<string> listeyiAc) : base("Genel bakış", 1180, 600)
        {
            istasyonlar = Gonderi.Durumlar.Select((d, i) => new Istasyon(d, i, () => listeyiAc(d))).ToArray();
            var rota = Izgara(new[] { 0, 0, 0 }, new[] { 0 }, istasyonlar.Select((s, i) => ((Control)s, i, 0)).ToArray());
            rota.BackColor = Tema.Beyaz;
            rota.Margin = new Padding(0, 8, 0, 18);

            var rapor = new Dugme("Proje belgesi", 120, Stil.Cizgi, RaporAc) { Anchor = AnchorStyles.Right, Margin = Padding.Empty };
            var baslik = Izgara(new[] { 0, 120 }, new[] { 0 }, (Baslik("Operasyon masası", bilgi), 0, 0), (rapor, 1, 0));

            var sol = Izgara(new[] { 0 }, new[] { 30, 0 },
                (Yazi("Bekleyen işler", 13, Tema.Dar, Tema.Gece), 0, 0), (bekleyen, 0, 1));
            sol.Margin = new Padding(0, 0, 20, 0);
            var sag = Izgara(new[] { 0 }, new[] { 30, 0, 28 },
                (Yazi("Tür dağılımı", 13, Tema.Dar, Tema.Gece), 0, 0), (dagilim, 0, 1), (agirlik, 0, 2));

            var sayfa = Izgara(new[] { 0 }, new[] { 62, 152, 0 }, (baslik, 0, 0), (rota, 0, 1),
                (Izgara(new[] { -2, -1 }, new[] { 0 }, (sol, 0, 0), (sag, 1, 0)), 0, 2));
            sayfa.Padding = new Padding(28, 16, 28, 20);
            Controls.Add(sayfa);

            bekleyen.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) Ac(); };
            bekleyen.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { e.Handled = true; Ac(); } };
            Load += async (s, e) => await Yenile();
            ResumeLayout(true);
        }

        public override Task Yenile()
        {
            var okunamayan = new List<string>();
            return Yukle(bilgi, () => VeriTabani.GonderileriGetir(okunamayan), liste =>
            {
                bilgi.Text = DateTime.Now.ToString("d MMMM yyyy, dddd") + "   •   " + liste.Count + " gönderi"
                    + (okunamayan.Count == 0 ? "" : "   •   " + okunamayan.Count + " kayıt sınırlara uymadığı için sayılmadı");

                foreach (var i in istasyonlar)
                {
                    var o = liste.Where(g => g.Durum == i.Durum).ToList();
                    i.Goster(o.Count, Topla(o));
                }

                bekleyen.DataSource = liste.Where(g => !g.TeslimEdildiMi).OrderBy(g => g.KabulZamani)
                    .Select(g => new GonderiSatiri(g)).ToList();
                bekleyen.ClearSelection();
                dagilim.Goster(liste);

                // Teslim bekleyen yük = toplam − teslim edilen
                Agirlik toplam = Topla(liste);
                Agirlik bekleyenYuk = toplam - Topla(liste.Where(g => g.TeslimEdildiMi));
                agirlik.Text = "Toplam " + toplam + "   •   teslim bekleyen " + (bekleyenYuk == Agirlik.Sifir ? "yok" : bekleyenYuk.ToString());
            }, false);
        }

        internal static Agirlik Topla(IEnumerable<Gonderi> gonderiler) =>
            gonderiler.Aggregate(Agirlik.Sifir, (toplam, g) => toplam + g.Agirlik);

        private void Ac()
        {
            if (!(bekleyen.CurrentRow?.DataBoundItem is GonderiSatiri satir)) return;
            using (var form = new GonderiDetayFormu(satir.Gonderi))
            {
                form.ShowDialog(TopLevelControl);
                if (form.Degisti) _ = Yenile();
            }
        }

        private void RaporAc()
        {
            const string dosya = "IzKargo-Hafta1.pdf";
            string dizin = AppDomain.CurrentDomain.BaseDirectory;
            string yol = Path.Combine(dizin, dosya);
            if (!File.Exists(yol)) yol = Path.GetFullPath(Path.Combine(dizin, "..", "Belgeler", dosya));
            if (!File.Exists(yol))
            {
                MessageBox.Show(TopLevelControl, "Raporu açmak için proje paketinin tamamını aynı klasöre çıkarın.",
                    "Rapor bulunamadı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            try { Process.Start(new ProcessStartInfo(yol) { UseShellExecute = true }); }
            catch (System.ComponentModel.Win32Exception)
            {
                MessageBox.Show(TopLevelControl, "PDF dosyasını Belgeler klasöründen bir PDF okuyucuyla açabilirsiniz.",
                    "Rapor açılamadı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }

    // Rota çizgisi üzerindeki durak. Tıklanınca o durumun gönderileri açılır.
    [System.ComponentModel.DesignerCategory("Code")]
    internal sealed class Istasyon : Button
    {
        public string Durum { get; }
        private readonly int sira;
        private int adet;
        private Agirlik yuk = Agirlik.Sifir;

        public Istasyon(string durum, int sira, Action tiklama)
        {
            Durum = durum;
            this.sira = sira;
            Text = durum;
            Dock = DockStyle.Fill;
            Margin = Padding.Empty;
            Cursor = Cursors.Hand;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
            Click += (s, e) => tiklama();
        }

        public int Adet => adet;

        public void Goster(int yeniAdet, Agirlik yeniYuk)
        {
            adet = yeniAdet;
            yuk = yeniYuk;
            AccessibleName = Durum + ": " + adet + " gönderi, " + yuk;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            Cizim.Hazirla(g);
            float d = DeviceDpi / 96f;
            g.ScaleTransform(d, d);
            float en = Width / d, boy = Height / d;
            g.Clear(Tema.Beyaz);
            Color renk = Tema.DurumRengi(Durum);

            // Çizgi duraklar arasında kesintisiz görünür.
            using (var kalem = new Pen(Tema.Cizgi, 4))
            {
                if (sira > 0) g.DrawLine(kalem, 0, 40, 44, 40);
                if (sira < 2) g.DrawLine(kalem, 44, 40, en, 40);
            }
            using (var firca = new SolidBrush(renk)) g.FillEllipse(firca, 26, 22, 36, 36);
            Cizim.Ikon(g, sira == 0 ? Simge.Sube : sira == 1 ? Simge.Kurye : Simge.Onay, 34, 30, 20, Tema.Beyaz);
            Cizim.Yazi(g, adet.ToString(), Tema.Dar, 44, Tema.Murekkep, new RectangleF(22, 66, 110, 52));
            float x = 30 + g.MeasureString(adet.ToString(), Tema.Yazi(Tema.Dar, 44, GraphicsUnit.Pixel)).Width;
            Cizim.Yazi(g, Durum, Tema.Kalin, 14, renk, new RectangleF(x, 74, en - x - 8, 20));
            Cizim.Yazi(g, yuk.ToString(), Tema.Govde, 12, Tema.Soluk, new RectangleF(x, 94, en - x - 8, 18));
            if (Focused && ShowFocusCues)
                using (var kalem = new Pen(Tema.Turuncu) { DashStyle = System.Drawing.Drawing2D.DashStyle.Dot })
                    g.DrawRectangle(kalem, 4, 4, en - 9, boy - 9);
        }
    }

    // Zarf, paket, koli: adet, ağırlık ve ücret payı
    [System.ComponentModel.DesignerCategory("Code")]
    internal sealed class TurDagilimi : CizimAlani
    {
        private List<(string Tur, int Adet, Agirlik Yuk, Ucret Tutar)> satirlar = new List<(string, int, Agirlik, Ucret)>();

        public TurDagilimi()
        {
            Dock = DockStyle.Fill;
            BackColor = Tema.Kagit;
        }

        public Ucret Toplam { get; private set; } = Ucret.Sifir;

        public void Goster(List<Gonderi> liste)
        {
            satirlar = Gonderi.Turler.Select(tur =>
            {
                var o = liste.Where(g => g.Tur == tur).ToList();
                return (tur, o.Count, GenelBakisFormu.Topla(o), o.Aggregate(Ucret.Sifir, (t, g) => t + g.Ucret));
            }).ToList();
            Toplam = satirlar.Aggregate(Ucret.Sifir, (t, s) => t + s.Tutar);
            AccessibleName = string.Join(", ", satirlar.Select(s => s.Tur + " " + s.Adet + " adet " + s.Tutar));
            Invalidate();
        }

        protected override void Ciz(Graphics g, float en, float boy)
        {
            Cizim.Kutu(g, new RectangleF(0.5f, 0.5f, en - 1, boy - 1), 8, Tema.Beyaz, Tema.Cizgi);
            if (satirlar.Count == 0) return;
            float adim = Math.Min(72, (boy - 56) / 3);
            for (int i = 0; i < satirlar.Count; i++)
            {
                var s = satirlar[i];
                float y = 8 + i * adim;
                Cizim.Ikon(g, Cizim.TurSimgesi(s.Tur), 14, y + 8, 24, Tema.Petrol);
                Cizim.Yazi(g, s.Tur, Tema.Dar, 16, Tema.Murekkep, new RectangleF(48, y + 4, 80, 22));
                Cizim.Yazi(g, s.Adet + " adet  •  " + s.Yuk, Tema.Govde, 11, Tema.Soluk, new RectangleF(48, y + 24, en - 150, 18));
                Cizim.Yazi(g, s.Tutar.ToString(), Tema.Dar, 16, Tema.Murekkep, new RectangleF(en - 130, y + 12, 116, 22), StringAlignment.Far);
                float oran = Toplam.Tutar == 0 ? 0 : (float)(s.Tutar.Tutar / Toplam.Tutar);
                using (var zemin = new SolidBrush(Tema.Kagit)) g.FillRectangle(zemin, 14, y + adim - 8, en - 28, 4);
                using (var dolu = new SolidBrush(Tema.Turuncu)) g.FillRectangle(dolu, 14, y + adim - 8, (en - 28) * oran, 4);
            }
            Cizim.Yazi(g, "Toplam ücret", Tema.Govde, 12, Tema.Soluk, new RectangleF(14, boy - 34, 100, 18));
            Cizim.Yazi(g, Toplam.ToString(), Tema.Dar, 22, Tema.Deniz, new RectangleF(en - 184, boy - 40, 170, 30), StringAlignment.Far);
        }
    }
}
