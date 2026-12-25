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
    // Şube ağı: solda kodlu şube listesi, sağda şubenin bilgisi ve kuryeleri
    [System.ComponentModel.DesignerCategory("Code")]
    internal sealed class SubelerFormu : TemelForm
    {
        private readonly ListBox liste = new ListBox
        {
            Dock = DockStyle.Fill, DrawMode = DrawMode.OwnerDrawFixed, BorderStyle = BorderStyle.None,
            BackColor = Tema.Kagit, IntegralHeight = false, Margin = new Padding(0, 10, 0, 0), AccessibleName = "Şubeler"
        };
        private readonly DataGridView kuryeTablosu = Tablo.Olustur(("Basharf", "", 50, null), ("AdSoyad", "Kurye", -100, null),
            ("SicilNo", "Sicil no", 120, null), ("Uzerinde", "Üzerindeki gönderi", 160, null));
        private readonly TextBox txtArama = Kutu(60);
        private readonly Label bilgi = Yazi("");
        private readonly Label ad = Yazi("", 22, Tema.Dar, Tema.Gece);
        private readonly Label adres = Yazi("", 10.5f);
        private readonly HareketOzeti ozet = new HareketOzeti();
        private readonly RotaOzeti rotalar = new RotaOzeti();
        private readonly Dugme duzenle, sil, kuryeEkle, kuryeDuzenle, kuryeSil;
        private List<Sube> subeler = new List<Sube>();
        private List<Kurye> kuryeler = new List<Kurye>();
        private List<Gonderi> gonderiler = new List<Gonderi>();

        private sealed class KuryeSatiri
        {
            public KuryeSatiri(Kurye k, int uzerinde) { Kurye = k; Uzerinde = uzerinde; }
            [System.ComponentModel.Browsable(false)]
            public Kurye Kurye { get; }
            public string Basharf => Tablo.Basharfler(Kurye.AdSoyad);
            public string AdSoyad => Kurye.AdSoyad;
            public string SicilNo => Kurye.SicilNo;
            public int Uzerinde { get; }
        }

        public SubelerFormu() : base("Şubeler", 1180, 600)
        {
            liste.ItemHeight = (int)(68 * DeviceDpi / 96f);
            liste.DrawItem += SubeCiz;
            txtArama.AccessibleName = "Ara";
            txtArama.HandleCreated += (s, e) => GonderiListeFormu.IpucuYaz(txtArama, "Şube veya il ara");
            var ekle = new Dugme("Yeni şube", 300, Stil.Koyu, () => SubeDuzenle(null), Simge.Arti) { Margin = new Padding(0, 10, 0, 0), Anchor = AnchorStyles.Left | AnchorStyles.Right };
            var sol = Izgara(new[] { 0 }, new[] { 62, 34, 0, 50 }, (Baslik("Şubeler", bilgi), 0, 0), (txtArama, 0, 1), (liste, 0, 2), (ekle, 0, 3));

            duzenle = new Dugme("Şubeyi düzenle", 150, Stil.Cizgi, () => SubeDuzenle(Secili));
            sil = new Dugme("Şubeyi sil", 110, Stil.Tehlike, SubeSil);
            kuryeEkle = new Dugme("Kurye ekle", 130, Stil.Koyu, () => KuryeDuzenle(null), Simge.Arti);
            kuryeDuzenle = new Dugme("Düzenle", 100, Stil.Cizgi, () => { if (SeciliKurye != null) KuryeDuzenle(SeciliKurye); });
            kuryeSil = new Dugme("Sil", 80, Stil.Tehlike, KuryeSil);

            var sag = Izgara(new[] { 0 }, new[] { 44, 26, 72, 48, 36, 148, 48, 0 },
                (ad, 0, 0), (adres, 0, 1), (ozet, 0, 2), (Serit(duzenle, sil), 0, 3),
                (Yazi("Kuryeler", 14, Tema.Dar, Tema.Gece), 0, 4), (kuryeTablosu, 0, 5), (Serit(kuryeEkle, kuryeDuzenle, kuryeSil), 0, 6), (rotalar, 0, 7));
            sag.BackColor = Tema.Beyaz;
            sag.Padding = new Padding(24, 18, 24, 12);
            sag.Margin = new Padding(24, 0, 0, 0);

            var sayfa = Izgara(new[] { 300, 0 }, new[] { 0 }, (sol, 0, 0), (sag, 1, 0));
            sayfa.Padding = new Padding(28, 16, 28, 20);
            Controls.Add(sayfa);

            txtArama.TextChanged += (s, e) => Filtrele();
            liste.SelectedIndexChanged += (s, e) => SeciliyiGoster();
            Load += async (s, e) => await Yenile();
            ResumeLayout(true);
        }

        private Sube Secili => liste.SelectedItem as Sube;
        private Kurye SeciliKurye => (kuryeTablosu.CurrentRow?.DataBoundItem as KuryeSatiri)?.Kurye;

        public override Task Yenile()
        {
            var atlanan = new List<string>();
            return Yukle(bilgi, () => (VeriTabani.SubeleriGetir(), VeriTabani.KuryeleriGetir(), VeriTabani.GonderileriGetir(atlanan)), veri =>
            {
                subeler = veri.Item1;
                kuryeler = veri.Item2;
                gonderiler = veri.Item3;
                Filtrele();
            });
        }

        private void Filtrele()
        {
            var k = CultureInfo.CurrentCulture.CompareInfo;
            int secili = Secili?.Id ?? 0;
            var bulunan = subeler.Where(s => k.IndexOf(s.Kod + " " + s, txtArama.Text.Trim(), CompareOptions.IgnoreCase) >= 0).ToList();
            liste.BeginUpdate();
            liste.Items.Clear();
            liste.Items.AddRange(bulunan.ToArray<object>());
            liste.EndUpdate();
            if (bulunan.Count > 0) liste.SelectedIndex = System.Math.Max(0, bulunan.FindIndex(s => s.Id == secili));
            bilgi.Text = bulunan.Count == 0 ? "Kayıt bulunamadı." : bulunan.Count + " şube";
            SeciliyiGoster();
        }

        private void SeciliyiGoster()
        {
            var s = Secili;
            duzenle.Enabled = sil.Enabled = kuryeEkle.Enabled = s != null;
            var kendi = kuryeler.Where(k => s != null && k.SubeId == s.Id)
                .Select(k => new KuryeSatiri(k, gonderiler.Count(g => g.KuryeId == k.Id && !g.TeslimEdildiMi))).ToList();
            ad.Text = s == null ? "Şube seçin" : s.Kod + "  " + s.SubeAdi;
            adres.Text = s == null ? "" : s.Adres + ", " + s.Ilce + " / " + s.Il;
            var ilgili = gonderiler.Where(g => s != null && (g.Cikis.Id == s.Id || g.Varis.Id == s.Id)).ToList();
            ozet.Visible = s != null;
            ozet.Goster(("Çıkış", ilgili.Count(g => g.Cikis.Id == s.Id).ToString()),
                ("Varış", ilgili.Count(g => g.Varis.Id == s.Id).ToString()),
                ("Kurye", kendi.Count.ToString()), ("Teslim bekleyen", ilgili.Count(g => !g.TeslimEdildiMi).ToString()));
            rotalar.Goster(ilgili);
            kuryeTablosu.DataSource = kendi;
            kuryeDuzenle.Enabled = kuryeSil.Enabled = kendi.Count > 0;
        }

        private void SubeCiz(object gonderen, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;
            var s = (Sube)liste.Items[e.Index];
            bool secili = (e.State & DrawItemState.Selected) != 0;
            var g = e.Graphics;
            var onceki = g.Save();
            Cizim.Hazirla(g);
            float d = DeviceDpi / 96f;
            g.TranslateTransform(e.Bounds.X, e.Bounds.Y);
            g.ScaleTransform(d, d);
            float en = e.Bounds.Width / d;
            using (var zemin = new SolidBrush(Tema.Kagit)) g.FillRectangle(zemin, 0, 0, en, 68);
            Cizim.Kutu(g, new RectangleF(1, 1, en - 3, 62), 6, secili ? Tema.Gece : Tema.Beyaz, secili ? Tema.Gece : Tema.Cizgi);
            Cizim.Yazi(g, s.Kod, Tema.Dar, 22, secili ? Tema.Turuncu : Tema.Petrol, new RectangleF(12, 18, 78, 30));
            Cizim.Yazi(g, s.SubeAdi, Tema.Kalin, 14, secili ? Tema.Beyaz : Tema.Murekkep, new RectangleF(94, 13, en - 104, 20));
            Cizim.Yazi(g, s.Il, Tema.Govde, 12, secili ? Color.FromArgb(150, 180, 176) : Tema.Soluk, new RectangleF(94, 34, en - 104, 18));
            g.Restore(onceki);
        }

        private async void SubeDuzenle(Sube s)
        {
            using (var form = new SubeFormu(s))
                if (form.ShowDialog(TopLevelControl) == DialogResult.OK) await Yenile();
        }

        private async void SubeSil()
        {
            var s = Secili;
            if (s == null || !Onayla(s + "\n\nBu şube silinsin mi?", "Şubeyi sil")) return;
            if (Dene(() => VeriTabani.SubeSil(s))) await Yenile();
        }

        private async void KuryeDuzenle(Kurye k)
        {
            if (Secili == null) return;
            using (var form = new KuryeFormu(Secili, k))
                if (form.ShowDialog(TopLevelControl) == DialogResult.OK) await Yenile();
        }

        private async void KuryeSil()
        {
            var k = SeciliKurye;
            if (k == null || !Onayla(k + "\n\nBu kurye silinsin mi?", "Kuryeyi sil")) return;
            if (Dene(() => VeriTabani.KuryeSil(k))) await Yenile();
        }
    }
}
