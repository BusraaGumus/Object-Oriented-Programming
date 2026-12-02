using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IzKargo.Forms
{
    // Bütün ekranların ortak görünümü, yerleşim yardımcıları ve hata yönetimi
    [System.ComponentModel.DesignerCategory("Code")]
    public class TemelForm : Form
    {
        private int sonYukleme;

        protected TemelForm(string baslik, int genislik, int yukseklik, bool sabit)
        {
            SuspendLayout();
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Font = new Font("Segoe UI", 10f);
            BackColor = Tema.Zemin;
            ForeColor = Tema.Murekkep;
            Text = "İz Kargo | " + baslik;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(genislik, yukseklik);
            ShowInTaskbar = false;
            MinimizeBox = false;
            using (var simge = typeof(TemelForm).Assembly.GetManifestResourceStream("IzKargo.ico"))
                Icon = new Icon(simge);
            if (sabit)
            {
                FormBorderStyle = FormBorderStyle.FixedDialog;
                MaximizeBox = false;
            }
            else MinimumSize = new Size(genislik * 4 / 5, yukseklik * 4 / 5);
        }

        // Formu ayrı pencere yerine ana penceredeki alanda açar.
        internal void Gom(Control alan)
        {
            MinimumSize = Size.Empty;
            TopLevel = false;
            FormBorderStyle = FormBorderStyle.None;
            Dock = DockStyle.Fill;
            alan.Controls.Add(this);
            Show();
        }

        // F5 ile ve bir kayıt değişince çağrılır.
        public virtual Task Yenile() => Task.CompletedTask;

        // İki sütunlu sayfa. Yüksekliği 0 verilen satır kalan alanı doldurur.
        protected TableLayoutPanel Sayfa(int etiketGenisligi, params int[] satirlar)
        {
            var sayfa = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, Padding = new Padding(24, 20, 24, 16),
                ColumnCount = 2, RowCount = satirlar.Length
            };
            sayfa.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, etiketGenisligi));
            sayfa.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            foreach (int yukseklik in satirlar)
                sayfa.RowStyles.Add(yukseklik == 0
                    ? new RowStyle(SizeType.Percent, 100) : new RowStyle(SizeType.Absolute, yukseklik));
            Controls.Add(sayfa);
            return sayfa;
        }

        protected static void Alan(TableLayoutPanel sayfa, int satir, string etiket, Control kutu)
        {
            sayfa.Controls.Add(new Label { Text = etiket, AutoSize = true, Anchor = AnchorStyles.Left,
                ForeColor = Tema.Soluk }, 0, satir);
            sayfa.Controls.Add(kutu, 1, satir);
        }

        protected static void TamSatir(TableLayoutPanel sayfa, int satir, Control kutu)
        {
            sayfa.Controls.Add(kutu, 0, satir);
            sayfa.SetColumnSpan(kutu, 2);
        }

        protected static FlowLayoutPanel Serit(params Control[] ogeler)
        {
            var serit = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, Margin = Padding.Empty };
            serit.Controls.AddRange(ogeler);
            return serit;
        }

        protected static TextBox Kutu(int uzunluk, string deger = "") => new TextBox
        {
            MaxLength = uzunluk, Text = deger ?? "", Anchor = AnchorStyles.Left | AnchorStyles.Right
        };

        protected static ComboBox Liste() => new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList, Anchor = AnchorStyles.Left | AnchorStyles.Right
        };

        // Şerit içindeki küçük etiket
        protected static Label Yazi(string metin) => new Label
        {
            Text = metin, AutoSize = true, ForeColor = Tema.Soluk, Margin = new Padding(0, 9, 6, 0)
        };

        // Eşit genişlikte yan yana kutular
        internal static TableLayoutPanel Kartlar(params Control[] kutular)
        {
            var satir = new TableLayoutPanel { Dock = DockStyle.Fill, Margin = Padding.Empty, RowCount = 1, ColumnCount = kutular.Length };
            satir.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            for (int i = 0; i < kutular.Length; i++)
            {
                satir.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / kutular.Length));
                satir.Controls.Add(kutular[i], i, 0);
            }
            return satir;
        }

        // Sayfa başlığı ve yanındaki kısa durum bilgisi
        protected static Control Baslik(string metin, Label bilgi)
        {
            bilgi.Margin = new Padding(6, 13, 0, 0);
            return Serit(new Label { Text = metin, AutoSize = true, Font = new Font("Segoe UI Semibold", 17f),
                Margin = new Padding(0, 0, 8, 0) }, bilgi);
        }

        internal static Button Dugme(string metin, int genislik, EventHandler tiklama, bool ana = false)
        {
            var dugme = new Button
            {
                Text = metin, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand,
                ForeColor = ana ? Color.White : Tema.Petrol, BackColor = ana ? Tema.Petrol : Color.White,
                Font = new Font("Segoe UI Semibold", 10f), Size = new Size(genislik, 36), Margin = new Padding(0, 0, 8, 0)
            };
            dugme.FlatAppearance.BorderSize = ana ? 0 : 1;
            dugme.FlatAppearance.BorderColor = Color.FromArgb(190, 210, 204);
            dugme.FlatAppearance.MouseOverBackColor = ana ? Tema.PetrolAcik : Tema.Nane;
            dugme.Click += tiklama;
            return dugme;
        }

        protected static DataGridView Tablo()
        {
            var tablo = new DataGridView
            {
                Dock = DockStyle.Fill, Margin = Padding.Empty, ReadOnly = true, MultiSelect = false,
                AllowUserToAddRows = false, AllowUserToDeleteRows = false, AllowUserToResizeRows = false,
                AutoGenerateColumns = false, RowHeadersVisible = false, EnableHeadersVisualStyles = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCells,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                BackgroundColor = Color.White, BorderStyle = BorderStyle.None, GridColor = Color.FromArgb(226, 232, 229)
            };
            var baslik = tablo.ColumnHeadersDefaultCellStyle;
            baslik.BackColor = baslik.SelectionBackColor = Tema.Petrol;
            baslik.ForeColor = baslik.SelectionForeColor = Color.White;
            baslik.Font = new Font("Segoe UI Semibold", 9.5f);
            baslik.Padding = new Padding(4, 6, 4, 6);
            tablo.DefaultCellStyle.Padding = new Padding(4, 5, 4, 5);
            tablo.DefaultCellStyle.SelectionBackColor = Color.FromArgb(190, 224, 214);
            tablo.DefaultCellStyle.SelectionForeColor = Tema.Murekkep;
            return tablo;
        }

        protected static void Sutun(DataGridView tablo, string alan, string baslik, int oran, string bicim = null)
        {
            var sutun = new DataGridViewTextBoxColumn
            {
                Name = alan, DataPropertyName = alan, HeaderText = baslik, FillWeight = oran, MinimumWidth = 40,
                SortMode = DataGridViewColumnSortMode.NotSortable
            };
            if (bicim != null) sutun.DefaultCellStyle.Format = bicim;
            if (bicim != null && bicim[0] == 'N')
                sutun.DefaultCellStyle.Alignment = sutun.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            tablo.Columns.Add(sutun);
        }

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

        private static bool Beklenen(Exception hata) =>
            hata is ArgumentException || hata is InvalidOperationException || hata is SqlException;

        private static string HataMetni(Exception hata)
        {
            if (!(hata is SqlException sql)) return hata.Message;
            if (sql.Number == 2627 || sql.Number == 2601) return "Bu kayıt zaten var. Aynı kod ikinci kez kullanılamaz.";
            if (sql.Number == 547) return "Bu kayıt başka kayıtlarda kullanıldığı için silinemez veya değiştirilemez.";
            if (sql.Class >= 20 || sql.Number == 4060 || sql.Number == 208)
                return "Veritabanına ulaşılamadı. SQL klasöründeki 01 ve 02 numaralı betiklerin çalıştırıldığından ve "
                    + "App.config içindeki Server değerinin doğru olduğundan emin olun.\n\nAyrıntı: " + sql.Message;
            return sql.Message;
        }
    }
}
