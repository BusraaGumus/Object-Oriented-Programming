using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace IzKargo.Forms
{
    internal static class Tema
    {
        public static readonly Color Murekkep = Color.FromArgb(15, 47, 50);
        public static readonly Color Petrol = Color.FromArgb(0, 70, 73);
        public static readonly Color Soluk = Color.FromArgb(73, 98, 98);
        public static readonly Color Turuncu = Color.FromArgb(252, 132, 39);
        public static readonly Color Deniz = Color.FromArgb(0, 117, 107);
    }

    // Birinci haftada örnek senaryo, SQL kurulumu yapılmadan da incelenebilir.
    internal abstract class CizimAlani : Control
    {
        protected CizimAlani()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            TabStop = false;
        }

        protected float Olcek => DeviceDpi / 96f;

        protected void Yazi(Graphics g, string metin, float x, float y, float boyut, Color renk,
            string aile = "Segoe UI", FontStyle stil = FontStyle.Regular)
        {
            using (var font = new Font(aile, boyut * Olcek, stil, GraphicsUnit.Pixel))
            using (var firca = new SolidBrush(renk))
                g.DrawString(metin, font, firca, x, y * Olcek, StringFormat.GenericTypographic);
        }
    }

    internal sealed class Marka : CizimAlani
    {
        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            float d = Olcek;
            using (var firca = new SolidBrush(Tema.Turuncu))
            {
                for (int i = 0; i < 3; i++)
                {
                    float x = 2 + i * 3;
                    float y = 25 + i * 10;
                    g.FillPolygon(firca, new[] { new PointF(x*d, (y+7)*d), new PointF((x+6)*d,y*d),
                        new PointF((x+35-i*8)*d,y*d), new PointF((x+29-i*8)*d,(y+7)*d) });
                }
            }
            Yazi(g, "İZ KARGO", 48*d, 20, 25, Tema.Petrol, "Segoe UI", FontStyle.Bold);
            Yazi(g, "Kargo Takip Sistemi", 185*d, 28, 15, Tema.Soluk);
        }
    }

    internal sealed class RotaGorseli : CizimAlani
    {
        private readonly Bitmap resim;

        public RotaGorseli()
        {
            using (var kaynak = typeof(AnaForm).Assembly.GetManifestResourceStream("Rota.png"))
            using (var gorsel = Image.FromStream(kaynak))
                resim = new Bitmap(gorsel);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (Height == 0 || Width == 0) return;
            var g = e.Graphics;
            g.Clear(resim.GetPixel(10, 10));
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            int w = Math.Min(Width, 3 * Height);
            int h = w * resim.Height / resim.Width;
            g.DrawImage(resim, Width-w, (Height-h)/2, w, h);
            float d = Olcek;
            float x = 32*d;
            float y = (Height/d - 173)/2;
            Yazi(g, "ÖRNEK GÖNDERİ     /     IZ26120001", x, y, 13, Color.FromArgb(255, 189, 113), "Segoe UI", FontStyle.Bold);
            Yazi(g, "Kadıköy’den", x, y+30, 42, Color.White, "Georgia");
            Yazi(g, "Çankaya’ya", x, y+78, 42, Color.White, "Georgia");
            Yazi(g, "Koli     /     4,8 kg     /     8 desi     /     200,00 TL", x, y+148, 16, Color.FromArgb(226, 245, 238), "Segoe UI Semibold");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) resim.Dispose();
            base.Dispose(disposing);
        }
    }

    internal sealed class TakipAkisi : CizimAlani
    {
        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            float d = Olcek;
            g.Clear(Color.White);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Yazi(g, "Gönderi geçmişi", 28*d, 17, 22, Tema.Murekkep, "Segoe UI Semibold");
            Yazi(g, "14 Aralık 2026", Width-142*d, 23, 15, Tema.Soluk);
            float aralik = (Width-56*d) / 3;
            using (var kalem = new Pen(Color.FromArgb(169, 206, 196), 2*d))
                g.DrawLine(kalem, 37*d, 78*d, 37*d + 2*aralik, 78*d);

            Adim(g, 28*d, "08:20", "Hazırlanıyor", "Kadıköy şubesi kabul etti.");
            Adim(g, 28*d+aralik, "09:10", "Yolda", "Araç Kadıköy’den ayrıldı.");
            Adim(g, 28*d+aralik*2, "17:45", "Teslim edildi", "Kurye alıcıya teslim etti.", true);
        }

        private void Adim(Graphics g, float x, string saat, string durum, string olay, bool son = false)
        {
            float d = Olcek;
            using (var dis = new SolidBrush(son ? Tema.Turuncu : Tema.Deniz))
            {
                g.FillEllipse(Brushes.White, x-4*d, 65*d, 26*d, 26*d);
                g.FillEllipse(dis, x, 69*d, 18*d, 18*d);
                if (son)
                {
                    using (var isaret = new Pen(Tema.Murekkep, 1.9f*d))
                        g.DrawLines(isaret, new[] { new PointF(x+4.5f*d,78*d), new PointF(x+8*d,81*d),
                            new PointF(x+13.5f*d,75*d) });
                }
                else
                    g.FillEllipse(Brushes.White, x+6*d, 75*d, 6*d, 6*d);
            }
            Yazi(g, saat, x, 96, 14, Tema.Deniz, "Segoe UI Semibold");
            Yazi(g, durum, x, 117, 19, Tema.Murekkep, "Segoe UI Semibold");
            Yazi(g, olay, x, 148, 15, Tema.Soluk);
        }
    }
}