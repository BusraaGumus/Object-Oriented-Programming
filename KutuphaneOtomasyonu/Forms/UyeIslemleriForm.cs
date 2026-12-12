using KutuphaneOtomasyonu.Data;
using KutuphaneOtomasyonu.Models;

namespace KutuphaneOtomasyonu.Forms;

public sealed class UyeIslemleriForm : Form
{
    private readonly UyeRepository _repository;
    private readonly DataGridView _grid = UiTheme.Izgara();
    private readonly TextBox _arama = UiTheme.Giris("Ad, telefon veya e-posta ara...");
    private readonly TextBox _adSoyad = UiTheme.Giris();
    private readonly TextBox _telefon = UiTheme.Giris();
    private readonly TextBox _eposta = UiTheme.Giris();
    private int _seciliId;
    private DateTime _kayitTarihi = DateTime.Today;

    public UyeIslemleriForm()
    {
        _repository = new UyeRepository();
        UiTheme.TemelForm(this, "Üye İşlemleri", new Size(1050, 650));
        BuildUi();
        Listele();
    }

    private void BuildUi()
    {
        var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(20) };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 330));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        var form = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown,
            WrapContents = false, AutoScroll = true, Padding = new Padding(15)
        };
        form.Controls.Add(UiTheme.Baslik("Üye Bilgileri"));
        AlanEkle(form, "Ad Soyad", _adSoyad);
        AlanEkle(form, "Telefon", _telefon);
        AlanEkle(form, "E-posta", _eposta);
        var ekle = UiTheme.Buton("Üye Kaydet", UiTheme.Yesil);
        var guncelle = UiTheme.Buton("Güncelle", UiTheme.Mavi);
        var sil = UiTheme.Buton("Sil", UiTheme.Kirmizi);
        var temizle = UiTheme.Buton("Temizle", Color.Gray);
        ekle.Click += (_, _) => Ekle();
        guncelle.Click += (_, _) => Guncelle();
        sil.Click += (_, _) => Sil();
        temizle.Click += (_, _) => Temizle();
        form.Controls.AddRange([ekle, guncelle, sil, temizle]);
        root.Controls.Add(UiTheme.Kart(form), 0, 0);

        var sag = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 3, Padding = new Padding(15) };
        sag.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
        sag.RowStyles.Add(new RowStyle(SizeType.Absolute, 45));
        sag.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        sag.Controls.Add(UiTheme.Baslik("Üye Listesi"), 0, 0);
        _arama.Dock = DockStyle.Fill;
        _arama.TextChanged += (_, _) => Listele();
        sag.Controls.Add(_arama, 0, 1);
        _grid.SelectionChanged += (_, _) => SecimiDoldur();
        sag.Controls.Add(_grid, 0, 2);
        root.Controls.Add(UiTheme.Kart(sag), 1, 0);
        Controls.Add(root);
    }

    private static void AlanEkle(FlowLayoutPanel panel, string ad, Control control)
    {
        panel.Controls.Add(new Label { Text = ad, AutoSize = true, ForeColor = UiTheme.Lacivert, Margin = new Padding(0, 4, 0, 0) });
        control.Margin = new Padding(0, 2, 0, 8);
        panel.Controls.Add(control);
    }

    private Uye FormdanOku(int id = 0)
    {
        if (string.IsNullOrWhiteSpace(_adSoyad.Text) || string.IsNullOrWhiteSpace(_telefon.Text) || string.IsNullOrWhiteSpace(_eposta.Text))
            throw new InvalidOperationException("Lütfen bütün üye alanlarını doldurun.");
        if (!_eposta.Text.Contains('@') || !_eposta.Text.Contains('.'))
            throw new InvalidOperationException("Geçerli bir e-posta adresi girin.");
        if (_telefon.Text.Count(char.IsDigit) < 10)
            throw new InvalidOperationException("Telefon numarası en az 10 rakam içermelidir.");
        return new Uye(id, _adSoyad.Text, _telefon.Text, _eposta.Text, _kayitTarihi);
    }

    private void Ekle()
    {
        try { _repository.Ekle(FormdanOku()); Listele(); Temizle(); }
        catch (Exception ex) { UiTheme.Hata(ex); }
    }

    private void Guncelle()
    {
        if (_seciliId == 0) { MessageBox.Show("Güncellenecek üyeyi listeden seçin."); return; }
        try { _repository.Guncelle(FormdanOku(_seciliId)); Listele(); Temizle(); }
        catch (Exception ex) { UiTheme.Hata(ex); }
    }

    private void Sil()
    {
        if (_seciliId == 0) { MessageBox.Show("Silinecek üyeyi listeden seçin."); return; }
        if (MessageBox.Show("Seçili üye silinsin mi?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;
        try { _repository.Sil(_seciliId); Listele(); Temizle(); }
        catch (Exception ex) { UiTheme.Hata(ex); }
    }

    private void Listele()
    {
        try
        {
            _grid.DataSource = _repository.Listele(_arama.Text);
            if (_grid.Columns["Id"] is not null) _grid.Columns["Id"].Visible = false;
            if (_grid.Columns["AdSoyad"] is not null) _grid.Columns["AdSoyad"].HeaderText = "Ad Soyad";
            if (_grid.Columns["Eposta"] is not null) _grid.Columns["Eposta"].HeaderText = "E-posta";
            if (_grid.Columns["KayitTarihi"] is not null) _grid.Columns["KayitTarihi"].HeaderText = "Kayıt Tarihi";
        }
        catch (Exception ex) { UiTheme.Hata(ex); }
    }

    private void SecimiDoldur()
    {
        if (_grid.CurrentRow?.DataBoundItem is not Uye uye) return;
        _seciliId = uye.Id;
        _kayitTarihi = uye.KayitTarihi;
        _adSoyad.Text = uye.AdSoyad;
        _telefon.Text = uye.Telefon;
        _eposta.Text = uye.Eposta;
    }

    private void Temizle()
    {
        _seciliId = 0;
        _kayitTarihi = DateTime.Today;
        _adSoyad.Clear(); _telefon.Clear(); _eposta.Clear();
        _grid.ClearSelection();
        _adSoyad.Focus();
    }
}
