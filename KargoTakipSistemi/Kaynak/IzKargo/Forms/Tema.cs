using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using IzKargo.Models;

namespace IzKargo.Forms
{
    // Markanın renkleri ve yazı tipleri. Yazı tipleri bir kez oluşturulup tekrar kullanılır.
    internal static class Tema
    {
        public static readonly Color Gece = Color.FromArgb(10, 38, 42);
        public static readonly Color Petrol = Color.FromArgb(14, 74, 78);
        public static readonly Color Deniz = Color.FromArgb(15, 118, 110);
        public static readonly Color Turuncu = Color.FromArgb(242, 106, 27);
        public static readonly Color Kagit = Color.FromArgb(244, 241, 234);
        public static readonly Color Beyaz = Color.FromArgb(255, 254, 251);
        public static readonly Color Cizgi = Color.FromArgb(222, 215, 201);
        public static readonly Color Murekkep = Color.FromArgb(20, 34, 36);
        public static readonly Color Soluk = Color.FromArgb(104, 112, 108);
        public static readonly Color Uyari = Color.FromArgb(178, 52, 30);
        public static readonly Color Secim = Color.FromArgb(253, 237, 224);
        public static readonly Color Bekleyen = Color.FromArgb(255, 243, 201);
        public static readonly Color BekleyenSecim = Color.FromArgb(250, 222, 148);

        public const string Dar = "Bahnschrift", Govde = "Segoe UI", Kalin = "Segoe UI Semibold", Sabit = "Consolas";

        private static readonly Dictionary<string, Font> yazilar = new Dictionary<string, Font>();

        public static Font Yazi(string aile, float boyut, GraphicsUnit birim = GraphicsUnit.Point)
        {
            string anahtar = aile + boyut + birim;
            if (!yazilar.TryGetValue(anahtar, out var font))
                yazilar[anahtar] = font = new Font(aile, boyut, birim);
            return font;
        }

        public static Color DurumRengi(string durum) =>
            durum == Gonderi.Hazirlaniyor ? Turuncu : durum == Gonderi.Yolda ? Deniz : Gece;
    }

    // Cizim.Ikon ile çizilen simgeler
    internal enum Simge { Yok, Zarf, Paket, Koli, Musteri, Sube, Kurye, Arti, Ok, Onay, Kopya }

    // Elle çizilen ikonlar ve ortak çizim yardımcıları. Koordinatlar 96 DPI birimindedir.
    internal static class Cizim
    {
        public static Simge TurSimgesi(string tur) => tur == Zarf.Ad ? Simge.Zarf : tur == Paket.Ad ? Simge.Paket : Simge.Koli;

        public static void Hazirla(Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
        }

        public static void Yazi(Graphics g, string metin, string aile, float boyut, Color renk, RectangleF alan,
            StringAlignment yatay = StringAlignment.Near, bool satirKir = false)
        {
            using (var firca = new SolidBrush(renk))
            using (var bicim = new StringFormat { Alignment = yatay, Trimming = StringTrimming.EllipsisCharacter })
            {
                if (!satirKir) bicim.FormatFlags = StringFormatFlags.NoWrap;
                g.DrawString(metin ?? "", Tema.Yazi(aile, boyut, GraphicsUnit.Pixel), firca, alan, bicim);
            }
        }

        public static GraphicsPath Yuvarlak(RectangleF r, float c)
        {
            var yol = new GraphicsPath();
            float cap = c * 2;
            yol.AddArc(r.X, r.Y, cap, cap, 180, 90);
            yol.AddArc(r.Right - cap, r.Y, cap, cap, 270, 90);
            yol.AddArc(r.Right - cap, r.Bottom - cap, cap, cap, 0, 90);
            yol.AddArc(r.X, r.Bottom - cap, cap, cap, 90, 90);
            yol.CloseFigure();
            return yol;
        }

        public static void Kutu(Graphics g, RectangleF r, float c, Color dolgu, Color? cerceve = null)
        {
            using (var yol = Yuvarlak(r, c))
            {
                using (var firca = new SolidBrush(dolgu)) g.FillPath(firca, yol);
                if (cerceve.HasValue)
                    using (var kalem = new Pen(cerceve.Value)) g.DrawPath(kalem, yol);
            }
        }

        public static void Ikon(Graphics g, Simge simge, float x, float y, float boy, Color renk)
        {
            var durum = g.Save();
            g.TranslateTransform(x, y);
            g.ScaleTransform(boy / 24f, boy / 24f);
            using (var k = new Pen(renk, 1.8f) { LineJoin = LineJoin.Round, StartCap = LineCap.Round, EndCap = LineCap.Round })
            {
                switch (simge)
                {
                    case Simge.Zarf:
                        g.DrawRectangle(k, 2, 5, 20, 14);
                        g.DrawLines(k, new[] { new PointF(2, 6), new PointF(12, 13), new PointF(22, 6) });
                        break;
                    case Simge.Paket:
                        g.DrawRectangle(k, 4, 8, 16, 13);
                        g.DrawLines(k, new[] { new PointF(4, 8), new PointF(7, 3), new PointF(17, 3), new PointF(20, 8) });
                        g.DrawLine(k, 12, 3, 12, 13);
                        break;
                    case Simge.Koli:
                        g.DrawPolygon(k, new[] { new PointF(12, 2), new PointF(21, 7), new PointF(21, 17),
                            new PointF(12, 22), new PointF(3, 17), new PointF(3, 7) });
                        g.DrawLines(k, new[] { new PointF(3, 7), new PointF(12, 12), new PointF(21, 7) });
                        g.DrawLine(k, 12, 12, 12, 22);
                        break;
                    case Simge.Musteri:
                        g.DrawEllipse(k, 8, 3, 8, 8);
                        g.DrawArc(k, 4, 14, 16, 14, 180, 180);
                        break;
                    case Simge.Sube:
                        g.DrawLines(k, new[] { new PointF(3, 10), new PointF(12, 3), new PointF(21, 10) });
                        g.DrawLines(k, new[] { new PointF(5, 9), new PointF(5, 21), new PointF(19, 21), new PointF(19, 9) });
                        g.DrawRectangle(k, 10, 14, 4, 7);
                        break;
                    case Simge.Kurye:
                        g.DrawRectangle(k, 2, 6, 12, 10);
                        g.DrawLines(k, new[] { new PointF(14, 9), new PointF(19, 9), new PointF(22, 13), new PointF(22, 16), new PointF(14, 16) });
                        g.DrawEllipse(k, 4.5f, 15, 4, 4);
                        g.DrawEllipse(k, 15.5f, 15, 4, 4);
                        break;
                    case Simge.Arti:
                        g.DrawLine(k, 12, 5, 12, 19);
                        g.DrawLine(k, 5, 12, 19, 12);
                        break;
                    case Simge.Ok:
                        g.DrawLine(k, 4, 12, 19, 12);
                        g.DrawLines(k, new[] { new PointF(13, 6), new PointF(19, 12), new PointF(13, 18) });
                        break;
                    case Simge.Onay:
                        g.DrawLines(k, new[] { new PointF(5, 12), new PointF(10, 17), new PointF(19, 7) });
                        break;
                    case Simge.Kopya:
                        g.DrawRectangle(k, 8, 8, 12, 13);
                        g.DrawLines(k, new[] { new PointF(16, 4), new PointF(4, 4), new PointF(4, 16) });
                        break;
                }
            }
            g.Restore(durum);
        }

        // Durum etiketi: renkli nokta ve ad
        public static void DurumHapi(Graphics g, string durum, float x, float y)
        {
            Color renk = Tema.DurumRengi(durum);
            var yazi = Tema.Yazi(Tema.Kalin, 11.5f, GraphicsUnit.Pixel);
            float en = g.MeasureString(durum, yazi).Width + 24;
            Kutu(g, new RectangleF(x, y, en, 22), 11, Color.FromArgb(28, renk));
            using (var firca = new SolidBrush(renk)) g.FillEllipse(firca, x + 8, y + 8, 6, 6);
            Yazi(g, durum, Tema.Kalin, 11.5f, renk, new RectangleF(x + 18, y + 3, en, 18));
        }
    }
}
