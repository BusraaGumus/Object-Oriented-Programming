using System;
using System.Drawing;
using System.Windows.Forms;

namespace AracKiralama
{
    public partial class Form1
    {
        private static readonly Color Ink = Color.FromArgb(20, 32, 53);
        private static readonly Color Muted = Color.FromArgb(77, 93, 114);
        private static readonly Color Surface = Color.FromArgb(238, 243, 249);
        private static readonly Color Accent = Color.FromArgb(0, 110, 101);

        private readonly TextBox txtMarka = new TextBox { MaxLength = 50 };
        private readonly TextBox txtModel = new TextBox { MaxLength = 50 };
        private readonly TextBox txtRenk = new TextBox { MaxLength = 30 };
        private readonly NumericUpDown nudUretimYili = Sayi(1886, DateTime.Today.Year + 1, DateTime.Today.Year);
        private readonly NumericUpDown nudGunlukUcret = Sayi(0, 99999999.99m, 0, 2);
        private readonly NumericUpDown nudKapiSayisi = Sayi(2, 6, 4);
        private readonly ComboBox cmbYakitTuru = Secenek("Benzin", "Dizel", "Hibrit", "Elektrik");
        private readonly ComboBox cmbVitesTuru = Secenek("Manuel", "Otomatik");
        private readonly TextBox txtArama = new TextBox { MaxLength = 50 };
        private readonly CheckBox chkMusait = new CheckBox { Text = "Sadece müsait", AutoSize = true, Margin = new Padding(12, 11, 6, 0) };
        private readonly TextBox txtMusteri = new TextBox { MaxLength = 100 };
        private readonly TextBox txtTelefon = new TextBox { MaxLength = 20 };
        private readonly DateTimePicker dtpBaslangic = new DateTimePicker { Format = DateTimePickerFormat.Custom, CustomFormat = "dd.MM.yyyy" };
        private readonly NumericUpDown nudGunSayisi = Sayi(1, 365, 1);
        private readonly DataGridView dgvAraclar = Izgara();
        private readonly DataGridView dgvKiralamalar = Izgara();
        private readonly Label lblSecilen = Yazi("Araç seçilmedi", 13, Ink, true);
        private readonly Label lblAracDetay = Yazi("Kiralama için filodan bir araç seçin.", 10, Muted);
        private readonly Label lblToplamUcret = Yazi("— TL", 23, Accent, true);
        private readonly Label lblGelir = Yazi("— TL", 19, Color.White, true);
        private readonly Label lblDurum = Yazi("Veritabanı bağlantısı hazırlanıyor…", 10, Muted);
        private readonly Button btnAracEkle = Dugme("Aracı kaydet", true);
        private readonly Button btnKirala = Dugme("Kirala", true);
        private readonly Button btnTeslimAl = Dugme("Teslim al");
        private readonly Button btnHesapla = Dugme("Hesapla");
        private readonly Button btnAracSil = Dugme("Aracı sil");
        private readonly Button btnAra = Dugme("Ara");
        private readonly Button btnYenile = Dugme("Yenile");
        private readonly TabControl sekmeler = new TabControl();
        private readonly TabPage filoSayfasi = new TabPage("  Araç filosu  ");
        private readonly TabPage kiraSayfasi = new TabPage("  Kiralama ve geçmiş  ");

        private void InitializeComponent()
        {
            SuspendLayout();
            Text = "Rota | Araç Kiralama";
            Font = new Font("Segoe UI", 10f);
            ForeColor = Ink;
            BackColor = Surface;
            ClientSize = new Size(1210, 750);
            MinimumSize = new Size(1000, 650);
            StartPosition = FormStartPosition.CenterScreen;
            AutoScaleDimensions = new SizeF(96f, 96f); AutoScaleMode = AutoScaleMode.Dpi;

            var ana = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 3, ColumnCount = 1, Margin = Padding.Empty };
            ana.RowStyles.Add(new RowStyle(SizeType.Absolute, 105));
            ana.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            ana.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
            Controls.Add(ana);

            var ust = new TableLayoutPanel { Dock = DockStyle.Fill, BackColor = Ink, Padding = new Padding(25, 14, 25, 10),
                Margin = Padding.Empty, ColumnCount = 2, RowCount = 2 };
            ust.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            ust.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 245));
            ust.RowStyles.Add(new RowStyle(SizeType.Absolute, 31));
            ust.RowStyles.Add(new RowStyle(SizeType.Absolute, 43));
            ust.Controls.Add(Yazi("ROTA  /  FİLO YÖNETİMİ", 10, Color.FromArgb(139, 224, 208), true), 0, 0);
            ust.Controls.Add(Yazi("Araç kiralama", 25, Color.White, true), 0, 1);
            ust.Controls.Add(Yazi("BUGÜN BAŞLAYAN KİRALAMALAR", 9, Color.FromArgb(191, 206, 226), true), 1, 0);
            ust.Controls.Add(lblGelir, 1, 1);
            ana.Controls.Add(ust, 0, 0);

            sekmeler.Dock = DockStyle.Fill;
            sekmeler.Margin = new Padding(16, 14, 16, 0);
            sekmeler.Padding = new Point(14, 7);
            sekmeler.TabPages.AddRange(new[] { filoSayfasi, kiraSayfasi });
            ana.Controls.Add(sekmeler, 0, 1);
            lblDurum.AutoSize = false;
            lblDurum.Dock = DockStyle.Fill;
            lblDurum.TextAlign = ContentAlignment.MiddleLeft;
            lblDurum.Margin = new Padding(20, 0, 18, 0);
            ana.Controls.Add(lblDurum, 0, 2);

            var filoForm = Kart("Yeni otomobil", "Araç bilgilerini girin.");
            Alan(filoForm, "Marka", txtMarka);
            Alan(filoForm, "Model", txtModel);
            Alan(filoForm, "Renk", txtRenk);
            Alan(filoForm, "Üretim yılı", nudUretimYili);
            Alan(filoForm, "Günlük ücret (TL)", nudGunlukUcret);
            Alan(filoForm, "Kapı sayısı", nudKapiSayisi);
            Alan(filoForm, "Yakıt türü", cmbYakitTuru);
            Alan(filoForm, "Vites türü", cmbVitesTuru);
            Satir(filoForm, Cubuk(btnAracEkle), 46);

            var seciliAraciKirala = Dugme("Kiralama aç", true);
            seciliAraciKirala.Click += (_, __) =>
            {
                if (Secim == null) { Uyar("Önce listeden bir araç seçin."); return; }
                sekmeler.SelectedTab = kiraSayfasi;
                txtMusteri.Focus();
            };
            txtArama.Width = 148;
            txtArama.Margin = new Padding(0, 7, 6, 0);
            txtArama.AccessibleName = "Marka veya model";
            var aramaEtiket = Yazi("Marka / model", 9, Muted, true);
            aramaEtiket.Margin = new Padding(0, 11, 8, 0);
            var filoListe = ListeKarti("Kayıtlı araçlar",
                Cubuk(aramaEtiket, txtArama, btnAra, chkMusait), dgvAraclar, Cubuk(seciliAraciKirala, btnAracSil, btnYenile));
            IkiKolon(filoSayfasi, filoForm, filoListe);
            Sutun(dgvAraclar, "AracId", "ID", 45);
            Sutun(dgvAraclar, "Marka", "Marka", 105);
            Sutun(dgvAraclar, "Model", "Model", 153);
            Sutun(dgvAraclar, "Durum", "Durum", 95);
            Sutun(dgvAraclar, "GunlukUcret", "Günlük (TL)", 105, "N2");
            Sutun(dgvAraclar, "UretimYili", "Yıl", 58);
            Sutun(dgvAraclar, "Renk", "Renk", 75);
            Sutun(dgvAraclar, "YakitTuru", "Yakıt", 82);
            Sutun(dgvAraclar, "VitesTuru", "Vites", 90);
            Sutun(dgvAraclar, "KapiSayisi", "Kapı", 55);

            var kiraForm = Kart("Kiralama işlemi", null);
            lblSecilen.MaximumSize = new Size(304, 0);
            lblSecilen.AutoEllipsis = true;
            lblAracDetay.MaximumSize = new Size(304, 0);
            Satir(kiraForm, lblSecilen, 32);
            Satir(kiraForm, lblAracDetay, 51);
            Alan(kiraForm, "Müşteri adı soyadı", txtMusteri);
            Alan(kiraForm, "Telefon", txtTelefon);
            Alan(kiraForm, "Başlangıç tarihi", dtpBaslangic);
            Alan(kiraForm, "Gün sayısı", nudGunSayisi);
            Satir(kiraForm, Yazi("TOPLAM ÜCRET", 9, Muted, true), 28);
            Satir(kiraForm, lblToplamUcret, 44);
            Satir(kiraForm, Cubuk(btnHesapla, btnKirala, btnTeslimAl), 46);
            var filoDon = Dugme("Araç filosuna dön");
            filoDon.Click += (_, __) => sekmeler.SelectedTab = filoSayfasi;
            var kiraListe = ListeKarti("Kiralama geçmişi",
                Yazi("Teslim almak için aktif bir kiralamayı veya filodaki aracı seçin.", 10, Muted),
                dgvKiralamalar, Cubuk(filoDon));
            IkiKolon(kiraSayfasi, kiraForm, kiraListe);
            Sutun(dgvKiralamalar, "KiralamaId", "ID", 45);
            Sutun(dgvKiralamalar, "Arac", "Araç", 145);
            Sutun(dgvKiralamalar, "MusteriAdSoyad", "Müşteri", 143);
            Sutun(dgvKiralamalar, "BaslangicTarihi", "Başlangıç", 100, "dd.MM.yyyy");
            Sutun(dgvKiralamalar, "GunSayisi", "Gün", 52);
            Sutun(dgvKiralamalar, "ToplamUcret", "Toplam (TL)", 105, "N2");
            Sutun(dgvKiralamalar, "TeslimDurumu", "Durum", 108);
            Sutun(dgvKiralamalar, "Telefon", "Telefon", 125);
            ResumeLayout();
        }

        private static void IkiKolon(TabPage sayfa, Control sol, Control sag)
        {
            sayfa.BackColor = Surface;
            var duzen = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(0, 12, 0, 0), ColumnCount = 2, RowCount = 1 };
            duzen.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 344));
            duzen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            sol.Margin = new Padding(0, 0, 12, 0);
            sag.Margin = Padding.Empty;
            duzen.Controls.Add(sol, 0, 0);
            duzen.Controls.Add(sag, 1, 0);
            sayfa.Controls.Add(duzen);
        }

        private static TableLayoutPanel Kart(string baslik, string aciklama)
        {
            var kart = new TableLayoutPanel { ColumnCount = 1, Dock = DockStyle.Fill, BackColor = Color.White,
                Padding = new Padding(16, 13, 16, 10), AutoScroll = true };
            kart.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            Satir(kart, Yazi(baslik, 16, Ink, true), 35);
            if (aciklama != null) Satir(kart, Yazi(aciklama, 10, Muted), 27);
            return kart;
        }

        private static Control ListeKarti(string baslik, Control araclar, DataGridView tablo, Control alt)
        {
            var kart = Kart(baslik, null);
            Satir(kart, araclar, 43);
            int sira = kart.RowCount++;
            kart.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            kart.Controls.Add(tablo, 0, sira);
            Satir(kart, alt, 45);
            return kart;
        }

        private static void Satir(TableLayoutPanel kart, Control kontrol, int yukseklik)
        {
            int sira = kart.RowCount++;
            kart.RowStyles.Add(new RowStyle(SizeType.Absolute, yukseklik));
            kart.Controls.Add(kontrol, 0, sira);
        }

        private static void Alan(TableLayoutPanel kart, string etiket, Control kontrol)
        {
            var satir = new TableLayoutPanel { Dock = DockStyle.Fill, Margin = Padding.Empty, ColumnCount = 2, RowCount = 1 };
            satir.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 131));
            satir.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            var yazi = Yazi(etiket, 10, Muted);
            yazi.Anchor = AnchorStyles.Left;
            kontrol.AccessibleName = etiket;
            kontrol.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            satir.Controls.Add(yazi, 0, 0);
            satir.Controls.Add(kontrol, 1, 0);
            Satir(kart, satir, 42);
        }

        private static Label Yazi(string metin, float boyut, Color renk, bool kalin = false) =>
            new Label { Text = metin, ForeColor = renk, AutoSize = true, Margin = Padding.Empty,
                Font = new Font("Segoe UI", boyut, kalin ? FontStyle.Bold : FontStyle.Regular) };

        private static FlowLayoutPanel Cubuk(params Control[] kontroller)
        {
            var panel = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, Margin = Padding.Empty };
            panel.Controls.AddRange(kontroller);
            return panel;
        }

        private static Button Dugme(string metin, bool birincil = false)
        {
            var dugme = new Button { Text = metin, AutoSize = true, Height = 34, MinimumSize = new Size(66, 34),
                Padding = new Padding(8, 0, 8, 0), Margin = new Padding(0, 4, 6, 3), FlatStyle = FlatStyle.Flat,
                BackColor = birincil ? Accent : Surface, ForeColor = birincil ? Color.White : Ink, Cursor = Cursors.Hand };
            dugme.FlatAppearance.BorderSize = 0;
            dugme.FlatAppearance.MouseOverBackColor = birincil ? Color.FromArgb(0, 88, 81) : Color.FromArgb(218, 230, 244);
            return dugme;
        }

        private static NumericUpDown Sayi(decimal min, decimal max, decimal deger, int basamak = 0) =>
            new NumericUpDown { Minimum = min, Maximum = max, Value = deger, DecimalPlaces = basamak,
                ThousandsSeparator = basamak > 0, Increment = basamak > 0 ? 50 : 1 };

        private static ComboBox Secenek(params string[] degerler)
        {
            var kutu = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            kutu.Items.AddRange(degerler);
            kutu.SelectedIndex = 0;
            return kutu;
        }

        private static DataGridView Izgara()
        {
            var tablo = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true, MultiSelect = false, RowHeadersVisible = false,
                AutoGenerateColumns = false, AllowUserToAddRows = false, AllowUserToDeleteRows = false, AllowUserToResizeRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None, CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                GridColor = Surface, EnableHeadersVisualStyles = false, ColumnHeadersHeight = 39 };
            tablo.RowTemplate.Height = 36;
            tablo.ColumnHeadersDefaultCellStyle.BackColor = Ink;
            tablo.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            tablo.ColumnHeadersDefaultCellStyle.Padding = new Padding(5, 0, 4, 0);
            tablo.DefaultCellStyle.ForeColor = Ink;
            tablo.DefaultCellStyle.Padding = new Padding(5, 0, 4, 0);
            tablo.DefaultCellStyle.SelectionBackColor = Color.FromArgb(205, 237, 231);
            tablo.DefaultCellStyle.SelectionForeColor = Ink;
            tablo.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 253);
            return tablo;
        }

        private static void Sutun(DataGridView tablo, string alan, string baslik, int genislik, string format = null)
        {
            var sutun = new DataGridViewTextBoxColumn { Name = alan, DataPropertyName = alan, HeaderText = baslik, Width = genislik,
                SortMode = DataGridViewColumnSortMode.Automatic };
            if (format != null) sutun.DefaultCellStyle.Format = format;
            tablo.Columns.Add(sutun);
        }
    }
}