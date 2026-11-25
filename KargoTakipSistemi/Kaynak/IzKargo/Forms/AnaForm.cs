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
    public partial class AnaForm : Form
    {
        public AnaForm()
        {
            InitializeComponent();
            using (var stream = typeof(AnaForm).Assembly.GetManifestResourceStream("IzKargo.ico"))
                Icon = new Icon(stream);
        }

        private void Ac(Form form)
        {
            using (form) form.ShowDialog(this);
        }

        private void YeniGonderiAc(object sender, EventArgs e) => Ac(new GonderiKabulFormu());
        private void GonderileriAc(object sender, EventArgs e) => Ac(new GonderiListeFormu());

        private void MusterileriAc(object sender, EventArgs e) => Ac(new TanimFormu<Musteri>("Müşteriler",
            VeriTabani.MusterileriGetir, m => new MusteriFormu(m), VeriTabani.MusteriSil,
            ("Ad", "Ad soyad", 110), ("Telefon", "Telefon", 80), ("Adres", "Adres", 200), ("Eposta", "E-posta", 130)));

        private void SubeleriAc(object sender, EventArgs e) => Ac(new TanimFormu<Sube>("Şubeler",
            VeriTabani.SubeleriGetir, s => new SubeFormu(s), VeriTabani.SubeSil,
            ("Kod", "Kod", 50), ("SubeAdi", "Şube adı", 90), ("Il", "İl", 70), ("Ilce", "İlçe", 80), ("Adres", "Adres", 200)));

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
    }
}