using System.Drawing;
using System.Windows.Forms;

namespace IzKargo.Forms
{
    public partial class AnaForm
    {
        private Panel icerik;
        private Dugme[] sekmeler;
        private TextBox txtTakip;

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
                new Dugme("Gönderiler", 104, Stil.Sekme, () => Goster(1)),
                new Dugme("Durum yönetimi", 132, Stil.Sekme, () => Goster(2)),
                new Dugme("Müşteriler", 100, Stil.Sekme, () => Goster(3)),
                new Dugme("Şubeler", 86, Stil.Sekme, () => Goster(4))
            };
            var menu = TemelForm.Serit(sekmeler);
            foreach (var s in sekmeler) { s.Margin = Padding.Empty; s.Height = 64; }

            txtTakip = new TextBox
            {
                Anchor = AnchorStyles.Left | AnchorStyles.Right, Font = Tema.Yazi(Tema.Sabit, 11), MaxLength = 20,
                BorderStyle = BorderStyle.FixedSingle,
                AccessibleName = "Takip numarasıyla gönderi aç", Margin = new Padding(0, 0, 12, 0)
            };
            txtTakip.HandleCreated += (s, e) => SendMessage(txtTakip.Handle, 0x1501, (System.IntPtr)1, "Takip no + Enter");
            txtTakip.KeyDown += (s, e) =>
            {
                if (e.KeyCode != Keys.Enter) return;
                e.SuppressKeyPress = true;
                TakipAc();
            };

            var yeni = new Dugme("Yeni gönderi", 136, Stil.Ana, YeniGonderiAc, Simge.Arti) { Anchor = AnchorStyles.Right, Margin = Padding.Empty };
            ipucu.SetToolTip(yeni, "Ctrl+N");

            var ust = TemelForm.Izgara(new[] { 172, 0, 172, 136 }, new[] { 0 },
                (new Marka { Dock = DockStyle.Fill, AccessibleName = "İz Kargo" }, 0, 0),
                (menu, 1, 0), (txtTakip, 2, 0), (yeni, 3, 0));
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
