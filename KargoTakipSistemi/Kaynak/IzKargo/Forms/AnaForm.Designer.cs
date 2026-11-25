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
            ClientSize = new Size(1040, 722);
            MinimumSize = new Size(930, 690);
            var sayfa = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, Padding = new Padding(32, 0, 32, 0),
                ColumnCount = 1, RowCount = 5, Margin = Padding.Empty
            };
            sayfa.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            sayfa.RowStyles.Add(new RowStyle(SizeType.Absolute, 76));
            sayfa.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
            sayfa.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            sayfa.RowStyles.Add(new RowStyle(SizeType.Absolute, 214));
            sayfa.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
            Controls.Add(sayfa);

            var ust = new TableLayoutPanel { ColumnCount = 2, RowCount = 1, Dock = DockStyle.Fill, Margin = Padding.Empty };
            ust.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            ust.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 175));
            ust.Controls.Add(new Marka { Dock = DockStyle.Fill, Margin = Padding.Empty, AccessibleName = "İz Kargo" }, 0, 0);
            var yeni = TemelForm.Dugme("Yeni gönderi", 130, YeniGonderiAc, true);
            yeni.Anchor = AnchorStyles.Right;
            yeni.Margin = Padding.Empty;
            ust.Controls.Add(yeni, 1, 0);
            sayfa.Controls.Add(ust, 0, 0);

            var menu = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, Margin = Padding.Empty };
            menu.Controls.Add(TemelForm.Dugme("Gönderiler", 110, GonderileriAc));
            menu.Controls.Add(TemelForm.Dugme("Müşteriler", 110, MusterileriAc));
            menu.Controls.Add(TemelForm.Dugme("Şubeler", 90, SubeleriAc));
            menu.Controls.Add(TemelForm.Dugme("Proje raporu", 120, RaporAc));
            sayfa.Controls.Add(menu, 0, 1);
            sayfa.Controls.Add(new RotaGorseli { Dock = DockStyle.Fill, Margin = Padding.Empty,
                AccessibleName = "Kadıköy’den Çankaya’ya örnek koli gönderisi, IZ26120001" }, 0, 2);
            sayfa.Controls.Add(new TakipAkisi { Dock = DockStyle.Fill, Margin = new Padding(0, 18, 0, 0),
                AccessibleName = "14 Aralık 2026. 08.20 hazırlanıyor, 09.10 yolda, 17.45 teslim edildi." }, 0, 3);
            var alt = new Label { Text = "Nesne Yönelimli Programlama     /     Proje 14     /     2. hafta",
                Font = new Font("Segoe UI", 9f), ForeColor = Tema.Soluk, Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft, Margin = Padding.Empty };
            sayfa.Controls.Add(alt, 0, 4);
            ResumeLayout(true);
        }
    }
}