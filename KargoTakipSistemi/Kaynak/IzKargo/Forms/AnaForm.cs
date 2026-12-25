using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace IzKargo.Forms
{
    // Üst menü ve seçilen sayfanın açıldığı alan
    [DesignerCategory("Code")]
    public partial class AnaForm : Form
    {
        private readonly ToolTip ipucu = new ToolTip();
        private TemelForm sayfa;

        internal bool OturumuKapatti { get; private set; }

        private void OturumuKapat()
        {
            OturumuKapatti = true;
            Close();
        }

        public AnaForm()
        {
            InitializeComponent();
            using (var stream = typeof(AnaForm).Assembly.GetManifestResourceStream("IzKargo.ico"))
                Icon = new Icon(stream);
            Load += (s, e) => Goster(0);
        }

        private void Goster(int no, string durumSuzgeci = null)
        {
            for (int i = 0; i < sekmeler.Length; i++) sekmeler[i].Secili = i == no;
            sayfa?.Dispose();
            sayfa = no == 0 ? new GenelBakisFormu(d => Goster(2, d))
                : no == 1 ? new TakipSorguFormu()
                : no == 2 ? new GonderiListeFormu(durumSuzgeci)
                : no == 3 ? new DurumFormu()
                : no == 4 ? new MusterilerFormu()
                : no == 5 ? (TemelForm)new SubelerFormu()
                : new RaporFormu();
            sayfa.Gom(icerik);
            (sayfa as TakipSorguFormu)?.Odakla();
        }

        // Kayıttan sonra liste açılır. Yeni gönderi ilk satırda seçili gelir.
        private void YeniGonderiAc()
        {
            using (var form = new GonderiKabulFormu())
                if (form.ShowDialog(this) == DialogResult.OK) Goster(2);
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.N)) YeniGonderiAc();
            else if (keyData == (Keys.Control | Keys.F)) Goster(1);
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
