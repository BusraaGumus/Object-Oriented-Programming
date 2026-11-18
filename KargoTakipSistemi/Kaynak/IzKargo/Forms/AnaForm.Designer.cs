using System.Drawing;
using System.Windows.Forms;

namespace IzKargo.Forms
{
    public partial class AnaForm
    {
        private void InitializeComponent()
        {
            SuspendLayout();
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(247, 248, 245);
            Font = new Font("Segoe UI", 10f);
            ForeColor = Tema.Murekkep;
            Text = "İz Kargo | Kargo Takip Sistemi";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(1040, 670);
            MinimumSize = new Size(905, 630);
            var sayfa = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, Padding = new Padding(32, 0, 32, 0),
                ColumnCount = 1, RowCount = 4, Margin = Padding.Empty
            };
            sayfa.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            sayfa.RowStyles.Add(new RowStyle(SizeType.Absolute, 76));
            sayfa.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            sayfa.RowStyles.Add(new RowStyle(SizeType.Absolute, 214));
            sayfa.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
            Controls.Add(sayfa);

            var ust = new TableLayoutPanel { ColumnCount = 2, RowCount = 1, Dock = DockStyle.Fill, Margin = Padding.Empty };
            ust.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            ust.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 175));
            ust.Controls.Add(new Marka { Dock = DockStyle.Fill, Margin = Padding.Empty, AccessibleName = "İz Kargo" }, 0, 0);
            var rapor = new Button
            {
                Text = "Proje raporunu aç", FlatStyle = FlatStyle.Flat, ForeColor = Color.White,
                BackColor = Tema.Petrol, Cursor = Cursors.Hand, Font = new Font("Segoe UI Semibold", 10f),
                Size = new Size(160, 38), Anchor = AnchorStyles.Right, Margin = Padding.Empty
            };
            rapor.FlatAppearance.BorderSize = 0;
            rapor.FlatAppearance.MouseOverBackColor = Color.FromArgb(12, 92, 87);
            rapor.Click += RaporAc;
            ust.Controls.Add(rapor, 1, 0);
            sayfa.Controls.Add(ust, 0, 0);
            sayfa.Controls.Add(new RotaGorseli { Dock = DockStyle.Fill, Margin = Padding.Empty,
                AccessibleName = "Kadıköy’den Çankaya’ya örnek koli gönderisi, IZ26120001" }, 0, 1);
            sayfa.Controls.Add(new TakipAkisi { Dock = DockStyle.Fill, Margin = new Padding(0, 18, 0, 0),
                AccessibleName = "14 Aralık 2026. 08.20 hazırlanıyor, 09.10 yolda, 17.45 teslim edildi." }, 0, 2);
            var alt = new Label { Text = "Nesne Yönelimli Programlama     /     Proje 14     /     1. hafta",
                Font = new Font("Segoe UI", 9f), ForeColor = Tema.Soluk, Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft, Margin = Padding.Empty };
            sayfa.Controls.Add(alt, 0, 3);
            ResumeLayout(true);
        }
    }
}