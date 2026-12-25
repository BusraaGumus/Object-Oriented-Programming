using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using IzKargo.Data;
using IzKargo.Models;

namespace IzKargo.Forms
{
    // Takip numarasıyla sorgulama: gönderinin irsaliyesi ve durum geçmişi
    [System.ComponentModel.DesignerCategory("Code")]
    internal sealed class TakipSorguFormu : TemelForm
    {
        private readonly TextBox txtNo = new TextBox
        {
            MaxLength = 20, Font = Tema.Yazi(Tema.Sabit, 13), BorderStyle = BorderStyle.FixedSingle,
            BackColor = Tema.Beyaz, Anchor = AnchorStyles.Left | AnchorStyles.Right, AccessibleName = "Takip numarası"
        };
        private readonly Label bilgi = Yazi("");
        private readonly TableLayoutPanel karsilama;
        private readonly Label mesaj = Yazi("", 14, Tema.Govde);
        private readonly Label ozet = Yazi("", 17, Tema.Dar, Tema.Gece);
        private readonly Irsaliye irsaliye = new Irsaliye();
        private readonly ZamanCizelgesi cizelge = new ZamanCizelgesi();
        private readonly TableLayoutPanel sonuc;
        private Gonderi gonderi;
        private string sorgulanan;

        public TakipSorguFormu() : base("Takip sorgu", 1180, 600)
        {
            var sorgula = new Dugme("Sorgula", 130, Stil.Ana, () => _ = Sorgula()) { Anchor = AnchorStyles.Left, Margin = new Padding(12, 0, 0, 0) };
            var arama = Izgara(new[] { 416, 150, 0 }, new[] { 0 }, (txtNo, 0, 0), (sorgula, 1, 0));
            txtNo.HandleCreated += (s, e) => GonderiListeFormu.IpucuYaz(txtNo, "Takip numarası, örnek IZ26120001");
            txtNo.KeyDown += (s, e) =>
            {
                if (e.KeyCode != Keys.Enter) return;
                e.SuppressKeyPress = true;
                _ = Sorgula();
            };

            var ilerlet = new Dugme("Ayrıntılar ve durum işlemi", 230, Stil.Koyu, Ac, Simge.Ok);
            var sag = Izgara(new[] { 0 }, new[] { 34, 0, 46 }, (ozet, 0, 0), (cizelge, 0, 1), (Serit(ilerlet), 0, 2));
            sag.Margin = new Padding(32, 0, 0, 0);
            sonuc = Izgara(new[] { 340, 0 }, new[] { 0 }, (irsaliye, 0, 0), (sag, 1, 0));
            sonuc.Visible = false;

            mesaj.TextAlign = ContentAlignment.MiddleCenter;
            mesaj.AutoEllipsis = false;
            mesaj.BackColor = Tema.Beyaz;
            karsilama = Izgara(new[] { 0 }, new[] { 0, 92 }, (new TakipRotasi(), 0, 0), (mesaj, 0, 1));
            karsilama.BackColor = Tema.Beyaz;
            karsilama.Padding = new Padding(16, 6, 16, 16);
            karsilama.Margin = new Padding(0, 10, 0, 0);
            var govde = new Panel { Dock = DockStyle.Fill, Margin = Padding.Empty };
            govde.Controls.Add(sonuc);
            govde.Controls.Add(karsilama);

            var sayfa = Izgara(new[] { 0 }, new[] { 66, 56, 0 }, (Baslik("Takip sorgu", bilgi), 0, 0), (arama, 0, 1), (govde, 0, 2));
            sayfa.Padding = new Padding(28, 16, 28, 20);
            Controls.Add(sayfa);

            MesajGoster("Takip numarasını yazıp Enter'a basın.\nGönderinin nerede olduğunu ve durum geçmişini görürsünüz.", false);
            bilgi.Text = "Gönderi sorgulama ve durum geçmişi";
            Shown += (s, e) => txtNo.Focus();
            ResumeLayout(true);
        }

        public void Odakla() => txtNo.Focus();

        // Boşluk ve Türkçe İ/ı farkı takip numarasını bozmasın.
        private static string Duzelt(string no) =>
            no.Replace(" ", "").Replace('İ', 'I').Replace('ı', 'i').ToUpperInvariant();

        private void MesajGoster(string metin, bool uyari)
        {
            gonderi = null;
            mesaj.Text = metin;
            mesaj.ForeColor = uyari ? Tema.Uyari : Tema.Soluk;
            karsilama.Visible = true;
            sonuc.Visible = false;
        }

        private Task Sorgula()
        {
            sorgulanan = Duzelt(txtNo.Text);
            if (sorgulanan.Length == 0)
            {
                MesajGoster("Sorgulamak için bir takip numarası yazın.", true);
                return Task.CompletedTask;
            }
            txtNo.Text = sorgulanan;
            txtNo.SelectAll();
            return Yenile();
        }

        public override Task Yenile()
        {
            string no = sorgulanan;
            if (string.IsNullOrEmpty(no)) return Task.CompletedTask;
            var okunamayan = new List<string>();
            return Yukle(bilgi, () =>
            {
                var g = VeriTabani.GonderiBul(no, okunamayan);
                return (g, g == null ? null : VeriTabani.GecmisGetir(g.Id));
            }, veri =>
            {
                bilgi.Text = "Son sorgu: " + no;
                if (veri.g == null)
                {
                    MesajGoster(okunamayan.Count > 0
                        ? no + " kaydı tür sınırlarına uymadığı için gösterilemiyor."
                        : no + " numaralı gönderi bulunamadı.\nNumarayı kontrol edip yeniden deneyin.", true);
                    return;
                }
                gonderi = veri.g;
                ozet.Text = gonderi.Durum + "   •   son hareket " + gonderi.SonHareket.ToString("dd.MM.yyyy HH:mm");
                ozet.ForeColor = Tema.DurumRengi(gonderi.Durum);
                irsaliye.Goster(IrsaliyeBilgisi.Olustur(gonderi));
                cizelge.Goster(veri.Item2);
                karsilama.Visible = false;
                sonuc.Visible = true;
            });
        }

        private void Ac()
        {
            if (gonderi == null) return;
            using (var form = new GonderiDetayFormu(gonderi))
            {
                form.ShowDialog(TopLevelControl);
                if (form.Degisti) _ = Yenile();
            }
        }
    }

    // Sorgudan önce görünen rota yalnızca süreci anlatır.
    internal sealed class TakipRotasi : CizimAlani
    {
        public TakipRotasi()
        {
            Dock = DockStyle.Fill;
            BackColor = Tema.Beyaz;
            AccessibleName = "Şubede kabul, yolda ve teslim aşamaları";
        }

        protected override void Ciz(Graphics g, float en, float boy)
        {
            if (boy < 100 || en < 300) return;
            float olcek = Math.Min(1.35f, Math.Min((boy - 12) / 260, (en - 40) / 880));
            g.TranslateTransform((en - 880 * olcek) / 2, (boy - 260 * olcek) / 2);
            g.ScaleTransform(olcek, olcek);

            // Şehir silüeti ve iki şube arasındaki güzergâh.
            using (var zemin = new SolidBrush(Tema.Kagit))
            using (var yol = new Pen(Tema.Cizgi, 1.5f))
            {
                for (int i = 0; i < 25; i++)
                {
                    int x = 72 + i * 30, h = 24 + i * 29 % 84;
                    g.FillRectangle(zemin, x, 150 - h, 27, h);
                    for (int kat = 12; kat < h; kat += 13)
                        for (int sutun = 0; sutun < 3; sutun++)
                            g.DrawLine(yol, x + 4 + sutun * 8, 150 - kat, x + 8 + sutun * 8, 150 - kat);
                }
                g.DrawLine(yol, 24, 151, 856, 151);
            }
            using (var iz = new Pen(Tema.Deniz, 2.5f) { DashPattern = new[] { 3f, 4f } })
            {
                g.DrawBezier(iz, 138, 104, 180, 6, 240, 6, 330, 86);
                g.DrawBezier(iz, 540, 86, 630, 12, 688, 12, 742, 100);
            }
            foreach (int x in new[] { 130, 750 })
            {
                using (var bas = new SolidBrush(x == 130 ? Tema.Petrol : Tema.Turuncu))
                {
                    g.FillEllipse(bas, x - 26, 74, 52, 52);
                    g.FillPolygon(bas, new[] { new Point(x - 22, 114), new Point(x + 22, 114), new Point(x, 149) });
                }
                Cizim.Ikon(g, x == 130 ? Simge.Sube : Simge.Onay, x - 14, 85, 28, Tema.Beyaz);
            }

            Cizim.Kutu(g, new RectangleF(338, 47, 132, 87), 7, Tema.Petrol);
            Cizim.Kutu(g, new RectangleF(338, 121, 132, 15), 2, Tema.Gece);
            using (var boya = new SolidBrush(Tema.Turuncu))
            {
                g.FillPolygon(boya, new[] { new Point(474, 68), new Point(521, 68), new Point(549, 101),
                    new Point(549, 135), new Point(474, 135) });
                for (int i = 0; i < 3; i++)
                {
                    int x = 374 + i * 5, y = 68 + i * 12;
                    boya.Color = i == 0 ? Tema.Turuncu : Tema.Beyaz;
                    g.FillPolygon(boya, new[] { new Point(x, y + 8), new Point(x + 7, y), new Point(x + 53 - 11*i, y), new Point(x + 46 - 11*i, y + 8) });
                }
            }
            using (var cam = new SolidBrush(Tema.Gece))
            {
                g.FillPolygon(cam, new[] { new Point(484, 76), new Point(517, 76), new Point(537, 102), new Point(484, 102) });
                g.FillRectangle(cam, 334, 127, 220, 9);
                foreach (int x in new[] { 372, 511 })
                {
                    g.FillEllipse(cam, x - 17, 116, 34, 34);
                    using (var jant = new SolidBrush(Tema.Beyaz)) g.FillEllipse(jant, x - 8, 125, 16, 16);
                }
            }
            using (var far = new SolidBrush(Tema.Beyaz)) g.FillRectangle(far, 538, 110, 11, 7);
            using (var hat = new Pen(Tema.Cizgi, 2)) g.DrawLine(hat, 130, 181, 750, 181);
            for (int i = 0; i < Gonderi.Durumlar.Length; i++)
            {
                float x = 130 + 310 * i;
                string durum = Gonderi.Durumlar[i];
                using (var daire = new SolidBrush(Tema.DurumRengi(durum))) g.FillEllipse(daire, x - 6, 175, 12, 12);
                Cizim.Yazi(g, durum, Tema.Dar, 17, Tema.Gece, new RectangleF(x - 126, 200, 252, 27), StringAlignment.Center);
            }
        }
    }
}
