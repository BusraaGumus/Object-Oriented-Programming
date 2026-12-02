using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using IzKargo.Data;
using IzKargo.Models;

namespace IzKargo.Forms
{
    // Sol menü ve seçilen sayfanın açıldığı alan
    [DesignerCategory("Code")]
    public partial class AnaForm : Form
    {
        private readonly ToolTip ipucu = new ToolTip();
        private TemelForm sayfa;

        public AnaForm()
        {
            InitializeComponent();
            using (var stream = typeof(AnaForm).Assembly.GetManifestResourceStream("IzKargo.ico"))
                Icon = new Icon(stream);
            Load += GenelBakisAc;
        }

        private void Goster(TemelForm yeni, Button secilen)
        {
            foreach (var dugme in new[] { btnGenel, btnGonderiler, btnMusteriler, btnSubeler })
                dugme.BackColor = dugme == secilen ? Tema.PetrolAcik : Tema.Petrol;
            sayfa?.Dispose();
            sayfa = yeni;
            yeni.Gom(icerik);
        }

        private void GenelBakisAc(object sender, EventArgs e) => Goster(new GenelBakisFormu(), btnGenel);
        private void GonderileriAc(object sender, EventArgs e) => Goster(new GonderiListeFormu(), btnGonderiler);

        private void MusterileriAc(object sender, EventArgs e) => Goster(new TanimFormu<Musteri>("Müşteriler",
            VeriTabani.MusterileriGetir, m => new MusteriFormu(m), VeriTabani.MusteriSil,
            ("Ad", "Ad soyad", 110), ("Telefon", "Telefon", 80), ("Adres", "Adres", 200), ("Eposta", "E-posta", 130)), btnMusteriler);

        private void SubeleriAc(object sender, EventArgs e) => Goster(new TanimFormu<Sube>("Şubeler",
            VeriTabani.SubeleriGetir, s => new SubeFormu(s), VeriTabani.SubeSil,
            ("Kod", "Kod", 50), ("SubeAdi", "Şube adı", 90), ("Il", "İl", 70), ("Ilce", "İlçe", 80), ("Adres", "Adres", 200)), btnSubeler);

        // Kayıttan sonra liste açılır. Yeni gönderi ilk satırda seçili gelir.
        private void YeniGonderiAc(object sender, EventArgs e)
        {
            using (var form = new GonderiKabulFormu())
                if (form.ShowDialog(this) == DialogResult.OK) GonderileriAc(sender, e);
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.N)) YeniGonderiAc(this, EventArgs.Empty);
            else if (keyData == Keys.F5) sayfa?.Yenile();
            else return base.ProcessCmdKey(ref msg, keyData);
            return true;
        }

        private void RaporAc(object sender, EventArgs e)
        {
            const string dosya = "IzKargo-Hafta1.pdf";
            string dizin = AppDomain.CurrentDomain.BaseDirectory;
            string yol = Path.Combine(dizin, dosya);
            if (!File.Exists(yol))
                yol = Path.GetFullPath(Path.Combine(dizin, "..", "Belgeler", dosya));

            if (!File.Exists(yol))
            {
                MessageBox.Show(this, "Raporu açmak için proje paketinin tamamını aynı klasöre çıkarın.",
                    "Rapor bulunamadı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            try
            {
                Process.Start(new ProcessStartInfo(yol) { UseShellExecute = true });
            }
            catch (Win32Exception)
            {
                MessageBox.Show(this, "PDF dosyasını Belgeler klasöründen bir PDF okuyucuyla açabilirsiniz.",
                    "Rapor açılamadı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) ipucu.Dispose();
            base.Dispose(disposing);
        }
    }
}
