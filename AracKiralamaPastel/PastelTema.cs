using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace AracKiralama
{
    public partial class Form1
    {
        private static Color Ton(int rgb) => Color.FromArgb((rgb >> 16) & 255, (rgb >> 8) & 255, rgb & 255);

        private static void SekmeCiz(object sender, DrawItemEventArgs e)
        {
            var tabs = (TabControl)sender;
            bool secili = tabs.SelectedIndex == e.Index;
            var alan = Rectangle.Inflate(e.Bounds, -2, -2);
            using (var firca = new SolidBrush(secili ? Ton(0xE3ECDD) : Ton(0xF5E9ED)))
                e.Graphics.FillRectangle(firca, alan);
            if (secili)
            {
                using (var kalem = new Pen(Ton(0x23877C), 2))
                    e.Graphics.DrawLine(kalem, alan.Left + 8, alan.Bottom - 2, alan.Right - 8, alan.Bottom - 2);
            }
            TextRenderer.DrawText(e.Graphics, tabs.TabPages[e.Index].Text.Trim(), tabs.Font, alan, Ink,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            if ((e.State & DrawItemState.Focus) != 0)
                ControlPaint.DrawFocusRectangle(e.Graphics, Rectangle.Inflate(alan, -4, -4));
        }

        private static void DurumCiz(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || !(e.FormattedValue is string durum)) return;
            string sutun = ((DataGridView)sender).Columns[e.ColumnIndex].Name;
            if (sutun != "Durum" && sutun != "TeslimDurumu") return;

            e.Paint(e.ClipBounds, DataGridViewPaintParts.All & ~DataGridViewPaintParts.ContentForeground);
            bool aktif = durum == "Kirada";
            bool teslim = durum == "Teslim Edildi";
            Color zemin = aktif ? Ton(0xFFF0BD) : teslim ? Ton(0xF6E1E9) : Ton(0xDEEEE7);
            Color renk = aktif ? Ton(0x8A481D) : teslim ? Ton(0x704657) : Ton(0x285850);
            Size metin = TextRenderer.MeasureText(durum, e.CellStyle.Font);
            var alan = new Rectangle(e.CellBounds.Left + 7, e.CellBounds.Top + (e.CellBounds.Height - 23) / 2,
                Math.Min(metin.Width + 12, e.CellBounds.Width - 13), 23);
            if (alan.Width < 12) return;
            var onceki = e.Graphics.SmoothingMode;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var yol = Yuvarlak(alan, 10))
            using (var firca = new SolidBrush(zemin))
                e.Graphics.FillPath(firca, yol);
            e.Graphics.SmoothingMode = onceki;
            TextRenderer.DrawText(e.Graphics, durum, e.CellStyle.Font, alan, renk,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            e.Handled = true;
        }

        private static GraphicsPath Yuvarlak(Rectangle alan, int yaricap)
        {
            int cap = yaricap * 2;
            var yol = new GraphicsPath();
            yol.AddArc(alan.Left, alan.Top, cap, cap, 180, 90);
            yol.AddArc(alan.Right - cap, alan.Top, cap, cap, 270, 90);
            yol.AddArc(alan.Right - cap, alan.Bottom - cap, cap, cap, 0, 90);
            yol.AddArc(alan.Left, alan.Bottom - cap, cap, cap, 90, 90);
            yol.CloseFigure();
            return yol;
        }

        private static Image GorselYukle(string ad)
        {
            using (var kaynak = typeof(Form1).Assembly.GetManifestResourceStream(ad))
            {
                if (kaynak == null) return null;
                using (var resim = Image.FromStream(kaynak))
                    return new Bitmap(resim);
            }
        }

        private sealed class GelirKarti : TableLayoutPanel
        {
            public GelirKarti()
            {
                DoubleBuffered = true;
                ResizeRedraw = true;
            }

            protected override void OnPaintBackground(PaintEventArgs e)
            {
                base.OnPaintBackground(e);
                if (Width < 28 || Height < 28) return;
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var sekil = Yuvarlak(new Rectangle(1, 1, Width - 3, Height - 3), 12))
                using (var dolgu = new SolidBrush(Ton(0xFFF4D6)))
                using (var kenar = new Pen(Ton(0xEBD9AC)))
                {
                    e.Graphics.FillPath(dolgu, sekil);
                    e.Graphics.DrawPath(kenar, sekil);
                }
            }
        }

        private sealed class PastelDugme : Button
        {
            private readonly bool birincil;
            private readonly bool uyari;
            private bool uzerinde;
            private bool basili;

            public PastelDugme(bool birincil, bool uyari)
            {
                this.birincil = birincil;
                this.uyari = uyari;
                SetStyle(ControlStyles.Opaque | ControlStyles.OptimizedDoubleBuffer |
                    ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
                BackColor = Ton(0xFFFCFC);
                ForeColor = birincil ? Color.White : uyari ? Ton(0x8B4528) : Ink;
                FlatAppearance.BorderSize = 0;
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                e.Graphics.Clear(Ton(0xFFFCFC));
                if (Width < 20 || Height < 20) return;
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                Color zemin = !Enabled ? Ton(0xEEE8EC)
                    : birincil ? (basili ? Ton(0x1F4D45) : uzerinde ? Ton(0x24594F) : Accent)
                    : basili ? Ton(0xE9D4DF) : uzerinde ? Ton(0xF0DEE7) : Ton(0xF7EBF0);
                Color kenarRengi = birincil ? Ton(0x39988B) : uyari ? Ton(0xDFB397) : Ton(0xEAD9E2);
                using (var sekil = Yuvarlak(new Rectangle(1, 1, Width - 3, Height - 3), 8))
                using (var firca = new SolidBrush(zemin))
                {
                    e.Graphics.FillPath(firca, sekil);
                    if (Enabled)
                        using (var kenar = new Pen(kenarRengi))
                            e.Graphics.DrawPath(kenar, sekil);
                }
                TextRenderer.DrawText(e.Graphics, Text, Font, ClientRectangle, Enabled ? ForeColor : Muted,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                    TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
                if (Focused && ShowFocusCues)
                    ControlPaint.DrawFocusRectangle(e.Graphics, Rectangle.Inflate(ClientRectangle, -5, -5),
                        Enabled ? ForeColor : Muted, zemin);
            }

            protected override void OnMouseEnter(EventArgs e)
            {
                base.OnMouseEnter(e);
                uzerinde = true;
                Invalidate();
            }

            protected override void OnMouseLeave(EventArgs e)
            {
                base.OnMouseLeave(e);
                uzerinde = false;
                basili = false;
                Invalidate();
            }

            protected override void OnMouseDown(MouseEventArgs e)
            {
                base.OnMouseDown(e);
                basili = e.Button == MouseButtons.Left;
                Invalidate();
            }

            protected override void OnMouseUp(MouseEventArgs e)
            {
                base.OnMouseUp(e);
                basili = false;
                Invalidate();
            }
        }

        private sealed class BahceBasligi : TableLayoutPanel
        {
            private readonly Image bahce;

            public BahceBasligi()
            {
                DoubleBuffered = true;
                ResizeRedraw = true;
                bahce = GorselYukle("Bahce.png");
            }

            protected override void OnPaintBackground(PaintEventArgs e)
            {
                if (Width <= 0 || Height <= 0) return;
                var alan = ClientRectangle;
                using (var firca = new LinearGradientBrush(alan, Ton(0xFFF4F7), Ton(0xFCF1EC), 0f))
                    e.Graphics.FillRectangle(firca, alan);
                if (bahce != null)
                {
                    int genislik = Width * 57 / 100;
                    int yukseklik = genislik * bahce.Height / bahce.Width;
                    var resimAlani = new Rectangle(Width - genislik, -(yukseklik - Height) / 5, genislik, yukseklik);
                    e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    e.Graphics.DrawImage(bahce, resimAlani);
                    var gecis = new Rectangle(resimAlani.X, 0, Math.Max(1, genislik / 5), Height);
                    using (var firca = new LinearGradientBrush(gecis, Ton(0xFEF2F3), Color.FromArgb(0, Ton(0xFEF2F3)), 0f))
                        e.Graphics.FillRectangle(firca, gecis);
                }
                using (var kalem = new Pen(Ton(0xD6E6E0)))
                    e.Graphics.DrawLine(kalem, 0, Height - 1, Width, Height - 1);
            }

            protected override void Dispose(bool disposing)
            {
                if (disposing) bahce?.Dispose();
                base.Dispose(disposing);
            }
        }
    }
}

