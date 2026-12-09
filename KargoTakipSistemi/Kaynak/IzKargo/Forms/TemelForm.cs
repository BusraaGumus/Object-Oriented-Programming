using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IzKargo.Forms
{
    // Bütün ekranların ortak görünümü, yerleşim yardımcıları ve hata yönetimi
    [System.ComponentModel.DesignerCategory("Code")]
    public class TemelForm : Form
    {
        private int sonYukleme;

        protected TemelForm(string baslik, int genislik, int yukseklik)
        {
            SuspendLayout();
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Font = Tema.Yazi(Tema.Govde, 10);
            BackColor = Tema.Kagit;
            ForeColor = Tema.Murekkep;
            Text = "İz Kargo | " + baslik;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(genislik, yukseklik);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = MinimizeBox = false;
            ShowInTaskbar = false;
            using (var simge = typeof(TemelForm).Assembly.GetManifestResourceStream("IzKargo.ico"))
                Icon = new Icon(simge);
        }

        // Formu ayrı pencere yerine ana penceredeki alanda açar.
        internal void Gom(Control alan)
        {
            TopLevel = false;
            FormBorderStyle = FormBorderStyle.None;
            Dock = DockStyle.Fill;
            alan.Controls.Add(this);
            Show();
        }

        // F5 ile ve bir kayıt değişince çağrılır.
        public virtual Task Yenile() => Task.CompletedTask;

        // Satır ve sütun ölçüsü: artı değer sabit piksel, 0 ve eksi değer kalan alandan pay (-2 iki pay).
        internal static TableLayoutPanel Izgara(int[] sutunlar, int[] satirlar, params (Control Oge, int Sutun, int Satir)[] ogeler)
        {
            var tablo = new TableLayoutPanel { Dock = DockStyle.Fill, Margin = Padding.Empty, ColumnCount = sutunlar.Length, RowCount = satirlar.Length };
            foreach (int s in sutunlar)
                tablo.ColumnStyles.Add(s > 0 ? new ColumnStyle(SizeType.Absolute, s) : new ColumnStyle(SizeType.Percent, s == 0 ? 100 : -100 * s));
            foreach (int s in satirlar)
                tablo.RowStyles.Add(s > 0 ? new RowStyle(SizeType.Absolute, s) : new RowStyle(SizeType.Percent, s == 0 ? 100 : -100 * s));
            foreach (var o in ogeler) tablo.Controls.Add(o.Oge, o.Sutun, o.Satir);
            return tablo;
        }

        internal static FlowLayoutPanel Serit(params Control[] ogeler)
        {
            var serit = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, Margin = Padding.Empty };
            serit.Controls.AddRange(ogeler);
            return serit;
        }

        internal static Label Yazi(string metin, float boyut = 10, string aile = Tema.Govde, Color? renk = null) => new Label
        {
            Text = metin, Font = Tema.Yazi(aile, boyut), ForeColor = renk ?? Tema.Soluk, Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft, Margin = Padding.Empty, AutoEllipsis = true, UseMnemonic = false
        };

        // Sayfa başlığı: büyük ad, altında durum bilgisi
        protected static TableLayoutPanel Baslik(string metin, Label bilgi) => Izgara(new[] { 0 }, new[] { 38, 22 },
            (Yazi(metin, 21, Tema.Dar, Tema.Gece), 0, 0), (bilgi, 0, 1));

        protected static TextBox Kutu(int uzunluk, string deger = "") => new TextBox
        {
            MaxLength = uzunluk, Text = deger ?? "", Anchor = AnchorStyles.Left | AnchorStyles.Right,
            Font = Tema.Yazi(Tema.Govde, 11), BorderStyle = BorderStyle.FixedSingle, BackColor = Tema.Beyaz
        };

        protected static ComboBox Liste() => new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList, Anchor = AnchorStyles.Left | AnchorStyles.Right,
            Font = Tema.Yazi(Tema.Govde, 11), FlatStyle = FlatStyle.Flat, BackColor = Tema.Beyaz
        };

        // İşlemi çalıştırır. Beklenen hataları anlaşılır bir iletiyle gösterir ve false döner.
        protected bool Dene(Action islem)
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                islem();
                return true;
            }
            catch (Exception hata) when (Beklenen(hata))
            {
                Cursor = Cursors.Default;
                MessageBox.Show(TopLevelControl, HataMetni(hata), "İşlem tamamlanamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        // Veriyi arka planda okur, pencere donmaz. Üst üste istekte yalnızca sonuncusu gösterilir.
        protected async Task Yukle<T>(Label bilgi, Func<T> oku, Action<T> goster, bool iletiGoster = true)
        {
            int sira = ++sonYukleme;
            bilgi.ForeColor = Tema.Soluk;
            bilgi.Text = "Yükleniyor…";
            UseWaitCursor = true;
            try
            {
                T veri = await Task.Run(oku);
                if (sira == sonYukleme && !IsDisposed) goster(veri);
            }
            catch (Exception hata) when (Beklenen(hata))
            {
                if (sira != sonYukleme || IsDisposed) return;
                bilgi.ForeColor = Tema.Uyari;
                bilgi.Text = "Veriler alınamadı. F5 ile yeniden deneyin.";
                if (iletiGoster)
                    MessageBox.Show(TopLevelControl, HataMetni(hata), "Veriler alınamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                if (sira == sonYukleme && !IsDisposed) UseWaitCursor = false;
            }
        }

        protected bool Onayla(string soru, string baslik) => MessageBox.Show(TopLevelControl, soru, baslik,
            MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes;

        private static bool Beklenen(Exception hata) =>
            hata is ArgumentException || hata is InvalidOperationException || hata is SqlException;

        private static string HataMetni(Exception hata)
        {
            if (!(hata is SqlException sql)) return hata.Message;
            if (sql.Number == 2627 || sql.Number == 2601) return "Bu kayıt zaten var. Kod ve sicil numarası ikinci kez kullanılamaz.";
            if (sql.Number == 547) return "Bu kayıt başka kayıtlarda kullanıldığı için silinemez veya değiştirilemez.";
            if (sql.Class >= 20 || sql.Number == 4060 || sql.Number == 208)
                return "Veritabanına ulaşılamadı. SQL klasöründeki 01 ve 02 numaralı betiklerin çalıştırıldığından ve "
                    + "App.config içindeki Server değerinin doğru olduğundan emin olun.\n\nAyrıntı: " + sql.Message;
            return sql.Message;
        }
    }
}
