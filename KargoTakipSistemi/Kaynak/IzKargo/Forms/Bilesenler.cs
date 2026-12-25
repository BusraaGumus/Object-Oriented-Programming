using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using IzKargo.Models;

namespace IzKargo.Forms
{
    // Elle çizilen denetimlerin tabanı. Ciz metodu 96 DPI birimleriyle çalışır.
    [DesignerCategory("Code")]
    internal abstract class CizimAlani : Control
    {
        protected CizimAlani()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            TabStop = false;
            Margin = Padding.Empty;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Cizim.Hazirla(e.Graphics);
            float d = DeviceDpi / 96f;
            e.Graphics.ScaleTransform(d, d);
            Ciz(e.Graphics, Width / d, Height / d);
        }

        protected abstract void Ciz(Graphics g, float en, float boy);
    }

    // Düğme görünümleri
    internal enum Stil { Ana, Koyu, Cizgi, Tehlike, Sekme, Cip }

    // Uygulamanın bütün düğmeleri
    [DesignerCategory("Code")]
    internal sealed class Dugme : Button
    {
        private readonly Stil stil;
        private bool uzerinde, secili;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Simge Simge { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Secili
        {
            get => secili;
            set { secili = value; Invalidate(); }
        }

        public Dugme(string metin, int genislik, Stil stil, Action tiklama, Simge simge = Simge.Yok)
        {
            Text = metin;
            this.stil = stil;
            Simge = simge;
            Size = new Size(genislik, 38);
            Margin = new Padding(0, 0, 8, 0);
            Cursor = Cursors.Hand;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
            if (tiklama != null) Click += (s, e) => tiklama();
        }

        protected override void OnMouseEnter(EventArgs e) { uzerinde = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { uzerinde = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            Cizim.Hazirla(g);
            float d = DeviceDpi / 96f;
            g.ScaleTransform(d, d);
            float en = Width / d, boy = Height / d;
            g.Clear(Parent?.BackColor ?? Tema.Kagit);

            Color dolgu, yazi = Tema.Beyaz;
            Color? cerceve = null;
            switch (stil)
            {
                case Stil.Ana: dolgu = uzerinde ? Color.FromArgb(214, 88, 14) : Tema.Turuncu; break;
                case Stil.Koyu: dolgu = uzerinde ? Tema.Petrol : Tema.Gece; break;
                case Stil.Tehlike: dolgu = uzerinde ? Color.FromArgb(250, 230, 224) : Tema.Beyaz; yazi = Tema.Uyari; cerceve = Tema.Cizgi; break;
                case Stil.Sekme:
                    dolgu = Tema.Gece;
                    yazi = secili || uzerinde ? Tema.Beyaz : Color.FromArgb(150, 180, 176);
                    break;
                case Stil.Cip:
                    dolgu = secili ? Tema.Gece : uzerinde ? Tema.Secim : Tema.Beyaz;
                    yazi = secili ? Tema.Beyaz : Tema.Murekkep;
                    cerceve = secili ? Tema.Gece : Tema.Cizgi;
                    break;
                default: dolgu = uzerinde ? Tema.Secim : Tema.Beyaz; yazi = Tema.Gece; cerceve = Tema.Cizgi; break;
            }
            if (!Enabled) { dolgu = Tema.Cizgi; yazi = Tema.Soluk; cerceve = null; }

            var r = new RectangleF(0.5f, 0.5f, en - 1, boy - 1);
            Cizim.Kutu(g, r, stil == Stil.Cip ? r.Height / 2 : stil == Stil.Sekme ? 1 : 6, dolgu, cerceve);
            if (stil == Stil.Sekme && secili)
                using (var firca = new SolidBrush(Tema.Turuncu)) g.FillRectangle(firca, 14, boy - 4, en - 28, 4);

            var font = Tema.Yazi(Tema.Kalin, 13, GraphicsUnit.Pixel);
            float metinEni = g.MeasureString(Text, font).Width;
            float ikon = Simge == Simge.Yok ? 0 : Text.Length == 0 ? 18 : 24;
            float x = (en - metinEni - ikon) / 2;
            if (Simge != Simge.Yok) Cizim.Ikon(g, Simge, x, (boy - 18) / 2, 18, yazi);
            Cizim.Yazi(g, Text, Tema.Kalin, 13, yazi, new RectangleF(x + ikon, (boy - 18) / 2, metinEni + 4, 20));

            if (Focused && ShowFocusCues)
                using (var kalem = new Pen(Tema.Turuncu) { DashStyle = DashStyle.Dot })
                    g.DrawRectangle(kalem, 3, 3, en - 7, boy - 7);
        }
    }

    // Yeni gönderide tür kutusu. Klavyeyle de seçilebilir.
    [DesignerCategory("Code")]
    internal sealed class TurKutusu : RadioButton
    {
        private readonly string altBilgi;

        public TurKutusu(string tur, string altBilgi)
        {
            Text = tur;
            this.altBilgi = altBilgi;
            Dock = DockStyle.Fill;
            Margin = new Padding(0, 0, 8, 0);
            Cursor = Cursors.Hand;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            Cizim.Hazirla(g);
            float d = DeviceDpi / 96f;
            g.ScaleTransform(d, d);
            float en = Width / d, boy = Height / d;
            g.Clear(Parent?.BackColor ?? Tema.Kagit);
            Cizim.Kutu(g, new RectangleF(1, 1, en - 2, boy - 2), 8, Checked ? Tema.Secim : Tema.Beyaz, Checked ? Tema.Turuncu : Tema.Cizgi);
            Cizim.Ikon(g, Cizim.TurSimgesi(Text), 12, 12, 28, Checked ? Tema.Turuncu : Tema.Petrol);
            Cizim.Yazi(g, Text, Tema.Dar, 19, Tema.Murekkep, new RectangleF(48, 9, en - 52, 24));
            Cizim.Yazi(g, altBilgi, Tema.Govde, 11, Tema.Soluk, new RectangleF(48, 33, en - 52, 18));
            if (Focused && ShowFocusCues)
                using (var kalem = new Pen(Tema.Turuncu) { DashStyle = DashStyle.Dot })
                    g.DrawRectangle(kalem, 4, 4, en - 9, boy - 9);
        }
    }

    // İrsaliyede gösterilecek bilgiler. Kayıtlı gönderiden veya henüz eksik formdan doldurulur.
    internal sealed class IrsaliyeBilgisi
    {
        public string TakipNo, Tur, CikisKodu, CikisAdi, VarisKodu, VarisAdi, Gonderici, Alici, Adres, Olcu, Desi, Ucret, Durum, Not;

        public static IrsaliyeBilgisi Olustur(Gonderi g) => new IrsaliyeBilgisi
        {
            TakipNo = g.TakipNo, Tur = g.Tur, CikisKodu = g.Cikis.Kod, CikisAdi = g.Cikis.SubeAdi,
            VarisKodu = g.Varis.Kod, VarisAdi = g.Varis.SubeAdi, Gonderici = g.Gonderici.Ad, Alici = g.Alici.Ad,
            Adres = g.TeslimAdresi, Olcu = g.Agirlik.ToString(), Desi = (g as Koli)?.Desi.ToString("0.###"),
            Ucret = g.Ucret.ToString(), Durum = g.Durum
        };
    }

    // Uygulamanın imzası: şube kodlarıyla rota, kesik çizgi ve takip şeridi
    [DesignerCategory("Code")]
    internal sealed class Irsaliye : CizimAlani
    {
        private IrsaliyeBilgisi b;

        public Irsaliye()
        {
            Dock = DockStyle.Fill;
            BackColor = Tema.Kagit;
        }

        public void Goster(IrsaliyeBilgisi bilgi)
        {
            b = bilgi;
            AccessibleName = b == null ? "Seçili gönderi yok"
                : string.Join(", ", new[] { b.TakipNo, b.Tur, b.CikisAdi, b.VarisAdi, b.Ucret, b.Durum, b.Not }.Where(x => x != null));
            Invalidate();
        }

        protected override void Ciz(Graphics g, float en, float boy)
        {
            // Alan kısaysa irsaliye kesilmek yerine oranlı küçülür.
            float olcek = Math.Min(1, boy / 470);
            g.ScaleTransform(olcek, olcek);
            en /= olcek;
            boy /= olcek;
            var kagit = new RectangleF(0.5f, 0.5f, en - 1, Math.Min(boy - 1, 470));
            Cizim.Kutu(g, kagit, 10, Tema.Beyaz, Tema.Cizgi);
            if (b == null)
            {
                Cizim.Ikon(g, Simge.Koli, en / 2 - 24, 90, 48, Tema.Cizgi);
                Cizim.Yazi(g, "Bir gönderi seçin", Tema.Kalin, 14, Tema.Soluk, new RectangleF(0, 150, en, 24), StringAlignment.Center);
                return;
            }

            // Üst bant
            using (var yol = Cizim.Yuvarlak(new RectangleF(0, 0, en, 54), 10))
            using (var firca = new SolidBrush(Tema.Gece))
            {
                g.FillPath(firca, yol);
                g.FillRectangle(firca, 0, 40, en, 14);
            }
            if (b.Tur != null) Cizim.Ikon(g, Cizim.TurSimgesi(b.Tur), 16, 15, 24, Tema.Turuncu);
            Cizim.Yazi(g, (b.Tur ?? "Yeni gönderi").ToUpper(), Tema.Dar, 17, Tema.Beyaz, new RectangleF(48, 17, 120, 24));
            Cizim.Yazi(g, b.TakipNo ?? "Takip no kayıtta verilir", Tema.Sabit, b.TakipNo == null ? 11 : 14,
                Color.FromArgb(200, 220, 216), new RectangleF(en - 206, 19, 190, 20), StringAlignment.Far);

            // Rota
            float yarim = (en - 72) / 2;
            Cizim.Yazi(g, b.CikisKodu ?? "– – –", Tema.Dar, 36, Tema.Murekkep, new RectangleF(14, 66, yarim + 12, 44));
            Cizim.Yazi(g, b.VarisKodu ?? "– – –", Tema.Dar, 36, Tema.Murekkep, new RectangleF(en - yarim - 28, 66, yarim + 14, 44), StringAlignment.Far);
            Cizim.Ikon(g, Simge.Ok, en / 2 - 14, 74, 28, Tema.Turuncu);
            Cizim.Yazi(g, b.CikisAdi ?? "Çıkış", Tema.Govde, 12, Tema.Soluk, new RectangleF(16, 110, yarim + 8, 18));
            Cizim.Yazi(g, b.VarisAdi ?? "Varış", Tema.Govde, 12, Tema.Soluk, new RectangleF(en - yarim - 24, 110, yarim + 8, 18), StringAlignment.Far);

            Alan(g, "GÖNDEREN", b.Gonderici, 16, 140, en / 2 - 20);
            Alan(g, "ALICI", b.Alici, en / 2 + 4, 140, en / 2 - 20);
            Cizim.Yazi(g, "TESLİM ADRESİ", Tema.Dar, 11, Tema.Soluk, new RectangleF(16, 188, en - 32, 14));
            Cizim.Yazi(g, b.Adres ?? "–", Tema.Govde, 12.5f, Tema.Murekkep, new RectangleF(16, 204, en - 32, 36), satirKir: true);
            Alan(g, "AĞIRLIK", b.Olcu, 16, 248, en / 2 - 20);
            Alan(g, "DESİ", b.Desi, en / 2 + 4, 248, en / 2 - 20);

            // Koparma çizgisi
            using (var kalem = new Pen(Tema.Cizgi, 1.5f) { DashStyle = DashStyle.Dash }) g.DrawLine(kalem, 10, 300, en - 10, 300);
            using (var firca = new SolidBrush(Tema.Kagit))
            {
                g.FillEllipse(firca, -9, 291, 18, 18);
                g.FillEllipse(firca, en - 9, 291, 18, 18);
            }

            Cizim.Yazi(g, "ÜCRET", Tema.Dar, 11, Tema.Soluk, new RectangleF(16, 316, 80, 14));
            Cizim.Yazi(g, b.Ucret ?? "–", Tema.Dar, 30, b.Ucret == null ? Tema.Soluk : Tema.Deniz, new RectangleF(14, 330, en - 28, 38));
            if (b.Durum != null) Cizim.DurumHapi(g, b.Durum, 16, 374);
            if (b.Not != null)
                Cizim.Yazi(g, b.Not, Tema.Govde, 12, Tema.Uyari, new RectangleF(16, 374, en - 32, 54), satirKir: true);
            if (b.TakipNo != null) Serit(g, b.TakipNo, 16, 414, en - 32);
        }

        private static void Alan(Graphics g, string ad, string deger, float x, float y, float en)
        {
            Cizim.Yazi(g, ad, Tema.Dar, 11, Tema.Soluk, new RectangleF(x, y, en, 14));
            Cizim.Yazi(g, deger ?? "–", Tema.Kalin, 13.5f, Tema.Murekkep, new RectangleF(x, y + 16, en, 20));
        }

        // Takip numarasından üretilen süs şeridi (okunabilir barkod değildir)
        private static void Serit(Graphics g, string metin, float x, float y, float en)
        {
            using (var firca = new SolidBrush(Tema.Gece))
            {
                float konum = x;
                for (int i = 0; konum < x + en - 4; i++)
                {
                    int deger = metin[i % metin.Length] + i * 7;
                    float kalinlik = 1 + deger % 3;
                    g.FillRectangle(firca, konum, y, kalinlik, 34);
                    konum += kalinlik + 2 + deger % 2;
                }
            }
        }
    }

    // Takip geçmişi: gerçekleşen hareketler ve sırada bekleyen adımlar
    [DesignerCategory("Code")]
    internal sealed class ZamanCizelgesi : CizimAlani
    {
        private List<TakipKaydi> kayitlar = new List<TakipKaydi>();

        public ZamanCizelgesi()
        {
            Dock = DockStyle.Fill;
            BackColor = Tema.Kagit;
        }

        public int KayitSayisi => kayitlar.Count;

        public void Goster(List<TakipKaydi> liste)
        {
            kayitlar = liste;
            AccessibleName = string.Join(", ", liste.Select(k => k.Durum + " " + k.OlayZamani.ToString("dd.MM.yyyy HH:mm")));
            Invalidate();
        }

        protected override void Ciz(Graphics g, float en, float boy)
        {
            float adim = Math.Min(92, (boy - 8) / Gonderi.Durumlar.Length);
            for (int i = 0; i < Gonderi.Durumlar.Length; i++)
            {
                string durum = Gonderi.Durumlar[i];
                var k = kayitlar.FirstOrDefault(x => x.Durum == durum);
                float y = 6 + i * adim;
                if (i < Gonderi.Durumlar.Length - 1)
                    using (var kalem = new Pen(i + 1 < kayitlar.Count ? Tema.Deniz : Tema.Cizgi, 2)) g.DrawLine(kalem, 13, y + 24, 13, y + adim);

                Color renk = k == null ? Tema.Cizgi : Tema.DurumRengi(durum);
                using (var firca = new SolidBrush(renk)) g.FillEllipse(firca, 2, y + 2, 22, 22);
                if (k != null) Cizim.Ikon(g, Simge.Onay, 6, y + 6, 14, Tema.Beyaz);
                Cizim.Yazi(g, durum, Tema.Dar, 17, k == null ? Tema.Soluk : Tema.Murekkep, new RectangleF(36, y + 2, en - 180, 24));
                if (k == null)
                {
                    Cizim.Yazi(g, "Bekliyor", Tema.Govde, 12, Tema.Soluk, new RectangleF(36, y + 28, en - 40, 18));
                    continue;
                }
                Cizim.Yazi(g, k.OlayZamani.ToString("dd.MM.yyyy  HH:mm"), Tema.Sabit, 12, Tema.Soluk,
                    new RectangleF(en - 150, y + 6, 148, 18), StringAlignment.Far);
                Cizim.Yazi(g, k.Sube.SubeAdi + " şubesi", Tema.Kalin, 12, Tema.Petrol, new RectangleF(36, y + 28, en - 40, 18));
                Cizim.Yazi(g, k.Aciklama, Tema.Govde, 12, Tema.Soluk, new RectangleF(36, y + 46, en - 40, 18));
            }
        }
    }
}
