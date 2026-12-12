using KutuphaneOtomasyonu.Data;

namespace KutuphaneOtomasyonu.Forms;

public sealed class AnaForm : Form
{
    private readonly RaporRepository _raporRepository;
    private readonly Label _kitapDeger = new();
    private readonly Label _uyeDeger = new();
    private readonly Label _oduncDeger = new();
    private readonly Label _gecikenDeger = new();

    public AnaForm()
    {
        _raporRepository = new RaporRepository();
        UiTheme.TemelForm(this, "Kütüphane Otomasyonu - Ana Form", new Size(980, 650));
        BuildUi();
        Activated += (_, _) => OzetiYenile();
    }

    private void BuildUi()
    {
        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(28),
            RowCount = 4,
            ColumnCount = 1
        };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 80));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 155));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));

        var baslikPanel = new Panel { Dock = DockStyle.Fill };
        var baslik = UiTheme.Baslik("📚 Kütüphane Otomasyonu", 24);
        var alt = new Label
        {
            Text = "Kitap, üye ve ödünç işlemlerini tek noktadan yönetin.",
            AutoSize = true,
            ForeColor = Color.DimGray,
            Location = new Point(2, 45)
        };
        baslikPanel.Controls.Add(baslik);
        baslikPanel.Controls.Add(alt);
        root.Controls.Add(baslikPanel, 0, 0);

        var ozet = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 1 };
        for (var i = 0; i < 4; i++) ozet.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        ozet.Controls.Add(OzetKarti("Toplam Kitap", _kitapDeger, UiTheme.Mavi), 0, 0);
        ozet.Controls.Add(OzetKarti("Toplam Üye", _uyeDeger, UiTheme.Yesil), 1, 0);
        ozet.Controls.Add(OzetKarti("Aktif Ödünç", _oduncDeger, Color.FromArgb(242, 153, 74)), 2, 0);
        ozet.Controls.Add(OzetKarti("Geciken", _gecikenDeger, UiTheme.Kirmizi), 3, 0);
        root.Controls.Add(ozet, 0, 1);

        var menu = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = true,
            Padding = new Padding(0, 34, 0, 0)
        };
        var kitap = UiTheme.Buton("Kitap İşlemleri", UiTheme.Mavi, 190);
        var uye = UiTheme.Buton("Üye İşlemleri", UiTheme.Yesil, 190);
        var odunc = UiTheme.Buton("Ödünç İşlemleri", Color.FromArgb(242, 153, 74), 190);
        var rapor = UiTheme.Buton("Raporlar", Color.FromArgb(155, 81, 224), 190);
        kitap.Height = uye.Height = odunc.Height = rapor.Height = 64;
        kitap.Click += (_, _) => new KitapIslemleriForm().ShowDialog(this);
        uye.Click += (_, _) => new UyeIslemleriForm().ShowDialog(this);
        odunc.Click += (_, _) => new OduncIslemleriForm().ShowDialog(this);
        rapor.Click += (_, _) => new RaporlarForm().ShowDialog(this);
        menu.Controls.AddRange([kitap, uye, odunc, rapor]);
        root.Controls.Add(UiTheme.Kart(menu), 0, 2);

        root.Controls.Add(new Label
        {
            Text = $"Veritabanı: SQLite  •  {Database.DatabasePath}",
            AutoSize = true,
            ForeColor = Color.Gray,
            Dock = DockStyle.Bottom
        }, 0, 3);

        Controls.Add(root);
    }

    private static Panel OzetKarti(string baslik, Label deger, Color renk)
    {
        var panel = new Panel { BackColor = Color.White, Dock = DockStyle.Fill, Margin = new Padding(7), Padding = new Padding(18) };
        deger.Text = "0";
        deger.AutoSize = true;
        deger.Font = new Font("Segoe UI Semibold", 28, FontStyle.Bold);
        deger.ForeColor = renk;
        deger.Location = new Point(18, 42);
        var ad = new Label { Text = baslik, AutoSize = true, ForeColor = Color.DimGray, Location = new Point(20, 18) };
        panel.Controls.Add(ad);
        panel.Controls.Add(deger);
        return panel;
    }

    private void OzetiYenile()
    {
        try
        {
            var ozet = _raporRepository.Ozet();
            _kitapDeger.Text = ozet.Kitap.ToString();
            _uyeDeger.Text = ozet.Uye.ToString();
            _oduncDeger.Text = ozet.AktifOdunc.ToString();
            _gecikenDeger.Text = ozet.Geciken.ToString();
        }
        catch (Exception ex) { UiTheme.Hata(ex); }
    }
}
