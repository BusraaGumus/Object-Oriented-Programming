using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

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