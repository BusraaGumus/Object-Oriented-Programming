using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using IzKargo.Data;
using IzKargo.Models;

namespace IzKargo.Forms
{
    // Üst menü ve seçilen sayfanın açıldığı alan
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
            Load += (s, e) => Goster(0);
        }

        // Metin kutusunda silik yol gösterici yazı
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr kontrol, int ileti, IntPtr w, string l);

        private void Goster(int no, string durumSuzgeci = null)
        {
            for (int i = 0; i < sekmeler.Length; i++) sekmeler[i].Secili = i == no;
            sayfa?.Dispose();
            sayfa = no == 0 ? new GenelBakisFormu(d => Goster(1, d))
                : no == 1 ? new GonderiListeFormu(durumSuzgeci)
                : no == 2 ? new DurumFormu()
                : no == 3 ? (TemelForm)new MusterilerFormu()
                : new SubelerFormu();
            sayfa.Gom(icerik);
        }

        // Kayıttan sonra liste açılır. Yeni gönderi ilk satırda seçili gelir.
        private void YeniGonderiAc()
        {
            using (var form = new GonderiKabulFormu())
                if (form.ShowDialog(this) == DialogResult.OK) Goster(1);
        }

        private void TakipAc()
        {
            // Türkçe İ/ı, takip numarasındaki I ile eşleşsin diye dönüştürülür.
            string no = txtTakip.Text.Trim().Replace('İ', 'I').Replace('ı', 'i').ToUpperInvariant();
            if (no.Length == 0) return;
            try
            {
                Cursor = Cursors.WaitCursor;
                var gonderi = VeriTabani.GonderileriGetir(new System.Collections.Generic.List<string>())
                    .FirstOrDefault(g => g.TakipNo == no);
                if (gonderi == null)
                {
                    MessageBox.Show(this, no + " numaralı gönderi bulunamadı.", "Takip", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                using (var form = new GonderiDetayFormu(gonderi))
                {
                    form.ShowDialog(this);
                    if (form.Degisti) sayfa?.Yenile();
                }
                txtTakip.Clear();
            }
            catch (Exception hata) when (hata is System.Data.SqlClient.SqlException || hata is InvalidOperationException)
            {
                MessageBox.Show(this, "Veritabanına ulaşılamadı.\n\n" + hata.Message, "Takip", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.N)) YeniGonderiAc();
            else if (keyData == (Keys.Control | Keys.F)) txtTakip.Focus();
            else if (keyData == Keys.F5) sayfa?.Yenile();
            else return base.ProcessCmdKey(ref msg, keyData);
            return true;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) ipucu.Dispose();
            base.Dispose(disposing);
        }
    }
}
