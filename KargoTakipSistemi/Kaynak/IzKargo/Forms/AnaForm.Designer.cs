using System;
using System.Drawing;
using System.Windows.Forms;

namespace IzKargo.Forms
{
    public partial class AnaForm
    {
        private Panel icerik;
        private Button btnGenel, btnGonderiler, btnMusteriler, btnSubeler;

        private void InitializeComponent()
        {
            SuspendLayout();
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Tema.Zemin;
            Font = new Font("Segoe UI", 10f);
            ForeColor = Tema.Murekkep;
            Text = "İz Kargo | Kargo Takip Sistemi";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(1280, 700);
            WindowState = FormWindowState.Maximized;
            MinimumSize = new Size(1100, 650);

            icerik = new Panel { Dock = DockStyle.Fill };
            var menu = new TableLayoutPanel
            {
                Dock = DockStyle.Left, Width = 216, BackColor = Tema.Petrol, ColumnCount = 1, RowCount = 8
            };
            menu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            foreach (int yukseklik in new[] { 88, 60, 46, 46, 46, 46, 0, 58 })
                menu.RowStyles.Add(yukseklik == 0
                    ? new RowStyle(SizeType.Percent, 100) : new RowStyle(SizeType.Absolute, yukseklik));

            var yeni = TemelForm.Dugme("Yeni gönderi", 184, YeniGonderiAc, true);
            yeni.BackColor = Tema.Turuncu;
            yeni.ForeColor = Tema.Murekkep;
            yeni.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 160, 84);
            yeni.Margin = new Padding(16, 0, 16, 0);
            ipucu.SetToolTip(yeni, "Ctrl+N");

            menu.Controls.Add(new Marka { Dock = DockStyle.Fill, Margin = Padding.Empty, AccessibleName = "İz Kargo" }, 0, 0);
            menu.Controls.Add(yeni, 0, 1);
            menu.Controls.Add(btnGenel = MenuDugmesi("Genel bakış", GenelBakisAc), 0, 2);
            menu.Controls.Add(btnGonderiler = MenuDugmesi("Gönderiler", GonderileriAc), 0, 3);
            menu.Controls.Add(btnMusteriler = MenuDugmesi("Müşteriler", MusterileriAc), 0, 4);
            menu.Controls.Add(btnSubeler = MenuDugmesi("Şubeler", SubeleriAc), 0, 5);
            menu.Controls.Add(MenuDugmesi("Proje raporu", RaporAc), 0, 7);

            Controls.Add(icerik);
            Controls.Add(menu);
            ResumeLayout(true);
        }

        private static Button MenuDugmesi(string metin, EventHandler tiklama)
        {
            var dugme = TemelForm.Dugme(metin, 216, tiklama, true);
            dugme.Dock = DockStyle.Fill;
            dugme.Margin = Padding.Empty;
            dugme.Padding = new Padding(16, 0, 0, 0);
            dugme.TextAlign = ContentAlignment.MiddleLeft;
            return dugme;
        }
    }
}
