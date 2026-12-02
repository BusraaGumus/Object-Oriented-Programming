using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace IzKargo.Forms
{
    // Uygulamanın renkleri ve elle çizilen küçük bileşenleri
    internal static class Tema
    {
        public static readonly Color Zemin = Color.FromArgb(247, 248, 245);
        public static readonly Color Murekkep = Color.FromArgb(15, 47, 50);
        public static readonly Color Petrol = Color.FromArgb(0, 70, 73);
        public static readonly Color PetrolAcik = Color.FromArgb(12, 92, 87);
        public static readonly Color Soluk = Color.FromArgb(73, 98, 98);
        public static readonly Color Turuncu = Color.FromArgb(252, 132, 39);
        public static readonly Color Deniz = Color.FromArgb(0, 117, 107);
        public static readonly Color Nane = Color.FromArgb(226, 245, 238);
        public static readonly Color Uyari = Color.FromArgb(176, 58, 32);
    }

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
                g.DrawString(metin, font, firca, x * Olcek, y * Olcek, StringFormat.GenericTypographic);
        }
    }

    // Koyu menünün üstündeki logo
    internal sealed class Marka : CizimAlani
    {
        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            float d = Olcek;
            using (var firca = new SolidBrush(Tema.Turuncu))
                for (int i = 0; i < 3; i++)
                {
                    float x = 18 + i * 3, y = 24 + i * 10;
                    g.FillPolygon(firca, new[] { new PointF(x*d, (y+7)*d), new PointF((x+6)*d, y*d),
                        new PointF((x+35-i*8)*d, y*d), new PointF((x+29-i*8)*d, (y+7)*d) });
                }
            Yazi(g, "İZ KARGO", 64, 18, 21, Color.White, "Segoe UI", FontStyle.Bold);
            Yazi(g, "Kargo Takip Sistemi", 64, 44, 12, Color.FromArgb(176, 208, 201));
        }
    }

    // Genel bakıştaki görsel. En son gönderiyi gösterir.
    internal sealed class RotaGorseli : CizimAlani
    {
        private readonly Bitmap resim;
        private string ust = "İZ KARGO", rota = "Kargo Takip Sistemi", ayrinti = "";

        public RotaGorseli()
        {
            using (var kaynak = typeof(RotaGorseli).Assembly.GetManifestResourceStream("Rota.png"))
            using (var gorsel = Image.FromStream(kaynak))
                resim = new Bitmap(gorsel);
            BackColor = resim.GetPixel(10, 10);
        }

        public void Goster(string ustMetin, string rotaMetni, string ayrintiMetni)
        {
            ust = ustMetin;
            rota = rotaMetni;
            ayrinti = ayrintiMetni;
            AccessibleName = ust + ", " + rota + ", " + ayrinti;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (Height == 0 || Width == 0) return;
            var g = e.Graphics;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            int w = Math.Min(Width, 3 * Height);
            int h = w * resim.Height / resim.Width;
            g.DrawImage(resim, Width - w, (Height - h) / 2, w, h);
            float y = (Height / Olcek - 92) / 2;
            Yazi(g, ust, 28, y, 13, Color.FromArgb(255, 189, 113), "Segoe UI", FontStyle.Bold);
            Yazi(g, rota, 28, y + 22, 30, Color.White, "Segoe UI Semibold");
            Yazi(g, ayrinti, 28, y + 72, 15, Tema.Nane);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) resim.Dispose();
            base.Dispose(disposing);
        }
    }

    // Başlık, büyük değer ve açıklamadan oluşan özet kutusu
    internal sealed class Kart : CizimAlani
    {
        private readonly Color renk;
        private string deger = "–", aciklama = "";

        public Kart(string baslik, Color renk)
        {
            Text = baslik;
            this.renk = renk;
            BackColor = Color.White;
            Dock = DockStyle.Fill;
            Margin = new Padding(0, 0, 12, 0);
        }

        public void Goster(string yeniDeger, string yeniAciklama)
        {
            deger = yeniDeger;
            aciklama = yeniAciklama;
            AccessibleName = Text + ": " + deger + ", " + aciklama;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            using (var firca = new SolidBrush(renk)) g.FillRectangle(firca, 0, 0, 4 * Olcek, Height);
            float y = (Height / Olcek - 68) / 2;
            Yazi(g, Text, 18, y, 13, Tema.Soluk);
            Yazi(g, deger, 18, y + 18, 23, Tema.Murekkep, "Segoe UI Semibold");
            Yazi(g, aciklama, 18, y + 51, 12, Tema.Soluk);
        }
    }
}
