using KutuphaneOtomasyonu.Data;
using KutuphaneOtomasyonu.Models;

namespace KutuphaneOtomasyonu.Forms;

public sealed class KitapIslemleriForm : Form
{
    private readonly KitapRepository _repository;
    private readonly DataGridView _grid = UiTheme.Izgara();
    private readonly TextBox _arama = UiTheme.Giris("ISBN, kitap veya yazar ara...");
    private readonly TextBox _isbn = UiTheme.Giris();
    private readonly TextBox _ad = UiTheme.Giris();
    private readonly TextBox _yazar = UiTheme.Giris();
    private readonly TextBox _yayinEvi = UiTheme.Giris();
    private readonly NumericUpDown _basimYili = new() { Minimum = 1000, Maximum = DateTime.Now.Year, Value = 2020, Width = 260 };
    private readonly NumericUpDown _toplamAdet = new() { Minimum = 1, Maximum = 10000, Value = 1, Width = 260 };
    private int _seciliId;

    public KitapIslemleriForm()
    {
        _repository = new KitapRepository();
        UiTheme.TemelForm(this, "Kitap İşlemleri", new Size(1120, 700));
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
        form.Controls.Add(UiTheme.Baslik("Kitap Bilgileri"));
        AlanEkle(form, "ISBN", _isbn);
        AlanEkle(form, "Kitap Adı", _ad);
        AlanEkle(form, "Yazar", _yazar);
        AlanEkle(form, "Yayınevi", _yayinEvi);
        AlanEkle(form, "Basım Yılı", _basimYili);
        AlanEkle(form, "Toplam Adet", _toplamAdet);

        var ekle = UiTheme.Buton("Ekle", UiTheme.Yesil);
        var guncelle = UiTheme.Buton("Güncelle", UiTheme.Mavi);
        var sil = UiTheme.Buton("Sil", UiTheme.Kirmizi);
        var temizle = UiTheme.Buton("Temizle", Color.Gray);
        ekle.Click += (_, _) => Ekle();
        guncelle.Click += (_, _) => Guncelle();
        sil.Click += (_, _) => Sil();
        temizle.Click += (_, _) => Temizle();
        form.Controls.Add(ekle);
        form.Controls.Add(guncelle);
        form.Controls.Add(sil);
        form.Controls.Add(temizle);
        root.Controls.Add(UiTheme.Kart(form), 0, 0);

        var sag = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 3, Padding = new Padding(15) };
        sag.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
        sag.RowStyles.Add(new RowStyle(SizeType.Absolute, 45));
        sag.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        sag.Controls.Add(UiTheme.Baslik("Kitap Listesi"), 0, 0);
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

    private Kitap FormdanOku(int id = 0)
    {
        if (string.IsNullOrWhiteSpace(_isbn.Text) || string.IsNullOrWhiteSpace(_ad.Text) ||
            string.IsNullOrWhiteSpace(_yazar.Text) || string.IsNullOrWhiteSpace(_yayinEvi.Text))
            throw new InvalidOperationException("Lütfen bütün kitap alanlarını doldurun.");
        if (_isbn.Text.Trim().Length < 10)
            throw new InvalidOperationException("ISBN en az 10 karakter olmalıdır.");

        return new Kitap(id, _isbn.Text, _ad.Text, _yazar.Text, _yayinEvi.Text,
            (int)_basimYili.Value, (int)_toplamAdet.Value, (int)_toplamAdet.Value);
    }

    private void Ekle()
    {
        try { _repository.Ekle(FormdanOku()); Listele(); Temizle(); }
        catch (Exception ex) { UiTheme.Hata(ex); }
    }

    private void Guncelle()
    {
        if (_seciliId == 0) { MessageBox.Show("Güncellenecek kitabı listeden seçin."); return; }
        try { _repository.Guncelle(FormdanOku(_seciliId)); Listele(); Temizle(); }
        catch (Exception ex) { UiTheme.Hata(ex); }
    }

    private void Sil()
    {
        if (_seciliId == 0) { MessageBox.Show("Silinecek kitabı listeden seçin."); return; }
        if (MessageBox.Show("Seçili kitap silinsin mi?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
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
            if (_grid.Columns["Isbn"] is not null) _grid.Columns["Isbn"].HeaderText = "ISBN";
            if (_grid.Columns["YayinEvi"] is not null) _grid.Columns["YayinEvi"].HeaderText = "Yayınevi";
            if (_grid.Columns["BasimYili"] is not null) _grid.Columns["BasimYili"].HeaderText = "Basım Yılı";
            if (_grid.Columns["ToplamAdet"] is not null) _grid.Columns["ToplamAdet"].HeaderText = "Toplam";
            if (_grid.Columns["MevcutAdet"] is not null) _grid.Columns["MevcutAdet"].HeaderText = "Mevcut";
        }
        catch (Exception ex) { UiTheme.Hata(ex); }
    }

    private void SecimiDoldur()
    {
        if (_grid.CurrentRow?.DataBoundItem is not Kitap kitap) return;
        _seciliId = kitap.Id;
        _isbn.Text = kitap.Isbn;
        _ad.Text = kitap.Ad;
        _yazar.Text = kitap.Yazar;
        _yayinEvi.Text = kitap.YayinEvi;
        _basimYili.Value = Math.Clamp(kitap.BasimYili, (int)_basimYili.Minimum, (int)_basimYili.Maximum);
        _toplamAdet.Value = kitap.ToplamAdet;
    }

    private void Temizle()
    {
        _seciliId = 0;
        _isbn.Clear(); _ad.Clear(); _yazar.Clear(); _yayinEvi.Clear();
        _basimYili.Value = Math.Min(2020, _basimYili.Maximum);
        _toplamAdet.Value = 1;
        _grid.ClearSelection();
        _isbn.Focus();
    }
}
