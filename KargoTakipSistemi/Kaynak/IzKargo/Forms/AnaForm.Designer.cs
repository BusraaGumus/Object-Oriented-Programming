using System.Drawing;
using System.Windows.Forms;

namespace IzKargo.Forms
{
    public partial class AnaForm
    {
        private Panel icerik;
        private Dugme[] sekmeler;

        private void InitializeComponent()
        {
            SuspendLayout();
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Tema.Kagit;
            Font = Tema.Yazi(Tema.Govde, 10);
            ForeColor = Tema.Murekkep;
            Text = "İz Kargo | Kargo Takip Sistemi";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(1280, 700);
            MinimumSize = new Size(1180, 680);
            WindowState = FormWindowState.Maximized;

            sekmeler = new[]
            {
                new Dugme("Genel bakış", 108, Stil.Sekme, () => Goster(0)),
                new Dugme("Takip sorgu", 108, Stil.Sekme, () => Goster(1)),
                new Dugme("Gönderiler", 104, Stil.Sekme, () => Goster(2)),
                new Dugme("Durum yönetimi", 132, Stil.Sekme, () => Goster(3)),
                new Dugme("Müşteriler", 100, Stil.Sekme, () => Goster(4)),
                new Dugme("Şubeler", 86, Stil.Sekme, () => Goster(5)),
                new Dugme("Raporlar", 90, Stil.Sekme, () => Goster(6))
            };
            var menu = TemelForm.Serit(sekmeler);
            foreach (var s in sekmeler) { s.Margin = Padding.Empty; s.Height = 64; }

            var yeni = new Dugme("Yeni gönderi", 136, Stil.Ana, YeniGonderiAc, Simge.Arti) { Anchor = AnchorStyles.Right, Margin = Padding.Empty };
            ipucu.SetToolTip(yeni, "Ctrl+N");

            var cikis = new Dugme("Çıkış", 64, Stil.Sekme, OturumuKapat) { Anchor = AnchorStyles.Right, Margin = Padding.Empty };
            ipucu.SetToolTip(cikis, "Oturumu kapat");
            var ust = TemelForm.Izgara(new[] { 172, 0, 136, 68 }, new[] { 0 },
                (new Marka { Dock = DockStyle.Fill, AccessibleName = "İz Kargo" }, 0, 0),
                (menu, 1, 0), (yeni, 2, 0), (cikis, 3, 0));
            ust.Dock = DockStyle.Top;
            ust.Height = 64;
            ust.BackColor = Tema.Gece;
            ust.Padding = new Padding(0, 0, 16, 0);

            icerik = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 0, 0, 0) };
            Controls.Add(icerik);
            Controls.Add(ust);
            ResumeLayout(true);
        }
    }
}
