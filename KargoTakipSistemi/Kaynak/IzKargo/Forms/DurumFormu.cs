using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using IzKargo.Data;
using IzKargo.Models;

namespace IzKargo.Forms
{
    // Üç şeritli sevk panosu. Kart seçilir, alttaki panelden bir sonraki duruma geçirilir.
    [System.ComponentModel.DesignerCategory("Code")]
    internal sealed class DurumFormu : TemelForm
    {
        private readonly Label bilgi = Yazi("");
        private readonly ListBox[] seritler;
        private readonly Label[] basliklar;
        private readonly DurumPaneli panel = new DurumPaneli();
        private List<Kurye> kuryeler = new List<Kurye>();
        private bool seciliyor;

        public DurumFormu() : base("Durum yönetimi", 1180, 600)
        {
            float d = DeviceDpi / 96f;
            seritler = Gonderi.Durumlar.Select(durum => new ListBox
            {
                Dock = DockStyle.Fill, DrawMode = DrawMode.OwnerDrawFixed, ItemHeight = (int)(86 * d),
                BorderStyle = BorderStyle.None, BackColor = Tema.Kagit, IntegralHeight = false,
                Margin = Padding.Empty, AccessibleName = durum
            }).ToArray();
            basliklar = Gonderi.Durumlar.Select(durum => Yazi(durum, 14, Tema.Dar, Tema.DurumRengi(durum))).ToArray();

            var pano = Izgara(new[] { 0, 0, 0 }, new[] { 34, 4, 0 });
            for (int i = 0; i < seritler.Length; i++)
            {
                var liste = seritler[i];
                var cizgi = new Panel { Dock = DockStyle.Fill, BackColor = Tema.DurumRengi(Gonderi.Durumlar[i]), Margin = new Padding(0, 0, 16, 0) };
                liste.Margin = new Padding(0, 8, 16, 0);
                pano.Controls.Add(basliklar[i], i, 0);
                pano.Controls.Add(cizgi, i, 1);
                pano.Controls.Add(liste, i, 2);
                liste.DrawItem += KartCiz;
                liste.SelectedIndexChanged += Secildi;
            }

            panel.Margin = new Padding(0, 12, 16, 0);
            var sayfa = Izgara(new[] { 0 }, new[] { 66, 0, 128 }, (Baslik("Durum yönetimi", bilgi), 0, 0), (pano, 0, 1), (panel, 0, 2));
            sayfa.Padding = new Padding(28, 16, 12, 16);
            Controls.Add(sayfa);

            panel.Degisti += async () => await Yenile();
            Load += async (s, e) => await Yenile();
            ResumeLayout(true);
        }

        public override Task Yenile()
        {
            var okunamayan = new List<string>();
            return Yukle(bilgi, () => (VeriTabani.GonderileriGetir(okunamayan), VeriTabani.KuryeleriGetir()), veri =>
            {
                kuryeler = veri.Item2;
                for (int i = 0; i < seritler.Length; i++)
                {
                    var o = veri.Item1.Where(g => g.Durum == Gonderi.Durumlar[i]);
                    // Bekleyenlerde en eski üstte, teslim edilenlerde en yeni üstte
                    var sirali = (i == 2 ? o.OrderByDescending(g => g.SonHareket) : o.OrderBy(g => g.KabulZamani)).ToArray<object>();
                    seritler[i].BeginUpdate();
                    seritler[i].Items.Clear();
                    seritler[i].Items.AddRange(sirali);
                    seritler[i].EndUpdate();
                    basliklar[i].Text = Gonderi.Durumlar[i] + "   " + sirali.Length + "  •  "
                        + GenelBakisFormu.Topla(sirali.Cast<Gonderi>());
                }
                panel.Goster(null, kuryeler);
                bilgi.Text = "Bir kart seçin; sıradaki adım altta açılır.";
            });
        }

        private void Secildi(object gonderen, EventArgs e)
        {
            if (seciliyor) return;
            var liste = (ListBox)gonderen;
            seciliyor = true;
            foreach (var diger in seritler.Where(s => s != liste)) diger.ClearSelected();
            seciliyor = false;
            panel.Goster(liste.SelectedItem as Gonderi, kuryeler);
        }

        private void KartCiz(object gonderen, DrawItemEventArgs e)
        {
            var liste = (ListBox)gonderen;
            if (e.Index < 0) return;
            var g = (Gonderi)liste.Items[e.Index];
            bool secili = (e.State & DrawItemState.Selected) != 0;

            var cizim = e.Graphics;
            var onceki = cizim.Save();
            Cizim.Hazirla(cizim);
            float d = DeviceDpi / 96f;
            cizim.TranslateTransform(e.Bounds.X, e.Bounds.Y);
            cizim.ScaleTransform(d, d);
            float en = e.Bounds.Width / d;
            using (var zemin = new SolidBrush(Tema.Kagit)) cizim.FillRectangle(zemin, 0, 0, en, 86);
            Cizim.Kutu(cizim, new RectangleF(1, 1, en - 3, 78), 6, secili ? Tema.Secim : Tema.Beyaz, secili ? Tema.Turuncu : Tema.Cizgi);
            Cizim.Ikon(cizim, Cizim.TurSimgesi(g.Tur), 12, 10, 22, Tema.Petrol);
            Cizim.Yazi(cizim, g.Cikis.Kod + " → " + g.Varis.Kod, Tema.Dar, 18, Tema.Murekkep, new RectangleF(42, 9, en - 52, 24));
            Cizim.Yazi(cizim, g.Alici.Ad, Tema.Kalin, 12, Tema.Murekkep, new RectangleF(12, 36, en - 90, 18));
            Cizim.Yazi(cizim, g.Agirlik.ToString(), Tema.Govde, 12, Tema.Soluk, new RectangleF(en - 84, 36, 72, 18), StringAlignment.Far);
            Cizim.Yazi(cizim, g.TakipNo, Tema.Sabit, 11, Tema.Soluk, new RectangleF(12, 56, en - 120, 16));
            Cizim.Yazi(cizim, g.SonHareket.ToString("dd.MM HH:mm"), Tema.Sabit, 11, Tema.Soluk, new RectangleF(en - 112, 56, 100, 16), StringAlignment.Far);
            cizim.Restore(onceki);
        }
    }
}
