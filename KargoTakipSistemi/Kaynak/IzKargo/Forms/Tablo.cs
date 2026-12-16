using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace IzKargo.Forms
{
    // DataGridView'in ortak görünümü. "TakipNo", "Durum" ve "Basharf" adlı sütunlar özel çizilir.
    internal static class Tablo
    {
        public static DataGridView Olustur(params (string Alan, string Baslik, int En, string Bicim)[] sutunlar)
        {
            var t = new DataGridView
            {
                Dock = DockStyle.Fill, Margin = Padding.Empty, ReadOnly = true, MultiSelect = false,
                AllowUserToAddRows = false, AllowUserToDeleteRows = false, AllowUserToResizeRows = false,
                AutoGenerateColumns = false, RowHeadersVisible = false, EnableHeadersVisualStyles = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                BackgroundColor = Tema.Beyaz, BorderStyle = BorderStyle.None, GridColor = Tema.Cizgi
            };
            float d = t.DeviceDpi / 96f;
            t.RowTemplate.Height = (int)(40 * d);
            t.ColumnHeadersHeight = (int)(36 * d);

            var baslik = t.ColumnHeadersDefaultCellStyle;
            baslik.BackColor = baslik.SelectionBackColor = Tema.Beyaz;
            baslik.ForeColor = baslik.SelectionForeColor = Tema.Soluk;
            baslik.Font = Tema.Yazi(Tema.Dar, 9.5f);
            var hucre = t.DefaultCellStyle;
            hucre.BackColor = Tema.Beyaz;
            hucre.ForeColor = Tema.Murekkep;
            hucre.SelectionBackColor = Tema.Secim;
            hucre.SelectionForeColor = Tema.Murekkep;
            hucre.Padding = new Padding(4, 0, 4, 0);

            foreach (var s in sutunlar)
            {
                var sutun = new DataGridViewTextBoxColumn
                {
                    Name = s.Alan, DataPropertyName = s.Alan, HeaderText = s.Baslik.ToUpper(),
                    SortMode = DataGridViewColumnSortMode.NotSortable
                };
                // En artı ise sabit genişlik, eksi ise kalan alandan pay
                if (s.En > 0) { sutun.AutoSizeMode = DataGridViewAutoSizeColumnMode.None; sutun.Width = (int)(s.En * d); }
                else { sutun.FillWeight = -s.En; sutun.MinimumWidth = (int)(90 * d); }
                if (s.Bicim != null)
                {
                    sutun.DefaultCellStyle.Format = s.Bicim;
                    sutun.DefaultCellStyle.Alignment = sutun.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                if (s.Alan == "TakipNo") sutun.DefaultCellStyle.Font = Tema.Yazi(Tema.Sabit, 10);
                t.Columns.Add(sutun);
            }
            t.CellPainting += Ciz;
            return t;
        }

        private static void Ciz(object gonderen, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            var t = (DataGridView)gonderen;
            string ad = t.Columns[e.ColumnIndex].Name;
            if (ad != "Durum" && ad != "Basharf" && ad != "Pay") return;

            e.Paint(e.CellBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.Border | DataGridViewPaintParts.SelectionBackground);
            var g = e.Graphics;
            var onceki = g.Save();
            Cizim.Hazirla(g);
            float d = t.DeviceDpi / 96f;
            g.TranslateTransform(e.CellBounds.X, e.CellBounds.Y);
            g.ScaleTransform(d, d);
            float boy = e.CellBounds.Height / d;
            string deger = e.Value as string ?? "";
            if (ad == "Pay")
            {
                float en = e.CellBounds.Width / d - 24, oran = (float)(e.Value as decimal? ?? 0);
                using (var zemin = new SolidBrush(Tema.Kagit)) g.FillRectangle(zemin, 8, boy / 2 - 5, en - 34, 10);
                using (var dolu = new SolidBrush(Tema.Turuncu)) g.FillRectangle(dolu, 8, boy / 2 - 5, (en - 34) * oran, 10);
                Cizim.Yazi(g, "%" + Math.Round(oran * 100), Tema.Govde, 12, Tema.Soluk, new RectangleF(en - 20, boy / 2 - 9, 40, 18), StringAlignment.Far);
            }
            else if (ad == "Durum") Cizim.DurumHapi(g, deger, 4, (boy - 22) / 2);
            else
            {
                using (var firca = new SolidBrush(Tema.Gece)) g.FillEllipse(firca, 8, (boy - 30) / 2, 30, 30);
                Cizim.Yazi(g, deger, Tema.Kalin, 12, Tema.Beyaz, new RectangleF(4, (boy - 17) / 2, 38, 20), StringAlignment.Center);
            }
            g.Restore(onceki);
            e.Handled = true;
        }

        // Teslim edilmemiş gönderilerin satırı sarıya boyanır.
        public static void BekleyenleriRenklendir(DataGridView t) => t.CellFormatting += (s, e) =>
        {
            if (e.RowIndex < 0 || !(t.Rows[e.RowIndex].DataBoundItem is GonderiSatiri satir) || satir.Gonderi.TeslimEdildiMi) return;
            e.CellStyle.BackColor = Tema.Bekleyen;
            e.CellStyle.SelectionBackColor = Tema.BekleyenSecim;
        };

        public static string Basharfler(string ad) =>
            new string(ad.Split(' ').Where(p => p.Length > 0).Take(2).Select(p => char.ToUpper(p[0])).ToArray());
    }
}
