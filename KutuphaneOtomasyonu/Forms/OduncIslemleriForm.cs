using KutuphaneOtomasyonu.Data;
using KutuphaneOtomasyonu.Models;

namespace KutuphaneOtomasyonu.Forms;

public sealed class OduncIslemleriForm : Form
{
    private readonly OduncRepository _oduncRepository;
    private readonly KitapRepository _kitapRepository;
    private readonly UyeRepository _uyeRepository;
    private readonly DataGridView _grid = UiTheme.Izgara();
    private readonly ComboBox _kitap = new() { Width = 300, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox _uye = new() { Width = 300, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly DateTimePicker _alis = new() { Width = 300, Format = DateTimePickerFormat.Short };
    private readonly DateTimePicker _sonTeslim = new() { Width = 300, Format = DateTimePickerFormat.Short };
    private readonly ComboBox _durum = new() { Width = 180, DropDownStyle = ComboBoxStyle.DropDownList };

    public OduncIslemleriForm()
    {
        _oduncRepository = new OduncRepository();
        _kitapRepository = new KitapRepository();
        _uyeRepository = new UyeRepository();
        UiTheme.TemelForm(this, "Ödünç İşlemleri", new Size(1150, 700));
        _alis.Value = DateTime.Today;
        _sonTeslim.Value = DateTime.Today.AddDays(14);
        BuildUi();
        SecenekleriYenile();
        Listele();
    }

    private void BuildUi()
    {
        var root = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, Padding = new Padding(20) };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 235));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var ust = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
        ust.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 57));
        ust.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 43));

        var form = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown,
            WrapContents = true, AutoScroll = true, Padding = new Padding(15)
        };
        form.Controls.Add(UiTheme.Baslik("Yeni Ödünç Kaydı"));
        AlanEkle(form, "Kitap", _kitap);
        AlanEkle(form, "Üye", _uye);
        AlanEkle(form, "Alış Tarihi", _alis);
        AlanEkle(form, "Son Teslim Tarihi", _sonTeslim);
        var oduncVer = UiTheme.Buton("Ödünç Ver", Color.FromArgb(242, 153, 74), 150);
        oduncVer.Click += (_, _) => OduncVer();
        form.Controls.Add(oduncVer);
        ust.Controls.Add(UiTheme.Kart(form), 0, 0);

        var iadePanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown,
            WrapContents = false, Padding = new Padding(15)
        };
        iadePanel.Controls.Add(UiTheme.Baslik("İade İşlemi"));
        iadePanel.Controls.Add(new Label
        {
            Text = "Aşağıdaki listeden aktif bir ödünç kaydı seçin ve iade alın.",
            AutoSize = false, Width = 340, Height = 45, ForeColor = Color.DimGray
        });
        var iade = UiTheme.Buton("Seçili Kitabı İade Al", UiTheme.Yesil, 220);
        iade.Click += (_, _) => IadeAl();
        iadePanel.Controls.Add(iade);
        ust.Controls.Add(UiTheme.Kart(iadePanel), 1, 0);
        root.Controls.Add(ust, 0, 0);

        var alt = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, Padding = new Padding(15) };
        alt.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
        alt.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var filtre = new FlowLayoutPanel { Dock = DockStyle.Fill };
        filtre.Controls.Add(new Label { Text = "Durum:", AutoSize = true, Margin = new Padding(0, 9, 8, 0) });
        _durum.Items.AddRange(["Tümü", "Ödünçte", "İade Edildi"]);
        _durum.SelectedIndex = 0;
        _durum.SelectedIndexChanged += (_, _) => Listele();
        filtre.Controls.Add(_durum);
        var yenile = UiTheme.Buton("Yenile", UiTheme.Mavi, 100);
        yenile.Click += (_, _) => { SecenekleriYenile(); Listele(); };
        filtre.Controls.Add(yenile);
        alt.Controls.Add(filtre, 0, 0);
        alt.Controls.Add(_grid, 0, 1);
        root.Controls.Add(UiTheme.Kart(alt), 0, 1);
        Controls.Add(root);
    }

    private static void AlanEkle(FlowLayoutPanel panel, string ad, Control control)
    {
        panel.Controls.Add(new Label { Text = ad, AutoSize = true, ForeColor = UiTheme.Lacivert, Margin = new Padding(0, 4, 0, 0) });
        control.Margin = new Padding(0, 2, 15, 8);
        panel.Controls.Add(control);
    }

    private void SecenekleriYenile()
    {
        try
        {
            var kitaplar = _kitapRepository.Listele().Where(k => k.MevcutAdet > 0).ToList();
            _kitap.DataSource = kitaplar;
            _kitap.DisplayMember = "Ad";
            _kitap.ValueMember = "Id";
            _uye.DataSource = _uyeRepository.Listele();
            _uye.DisplayMember = "AdSoyad";
            _uye.ValueMember = "Id";
        }
        catch (Exception ex) { UiTheme.Hata(ex); }
    }

    private void OduncVer()
    {
        if (_kitap.SelectedItem is not Kitap kitap || _uye.SelectedItem is not Uye uye)
        {
            MessageBox.Show("Ödünç işlemi için uygun kitap ve üye seçin.");
            return;
        }
        if (_sonTeslim.Value.Date <= _alis.Value.Date)
        {
            MessageBox.Show("Son teslim tarihi alış tarihinden sonra olmalıdır.");
            return;
        }

        try
        {
            var odunc = new Odunc(kitap.Id, uye.Id, _alis.Value.Date, _sonTeslim.Value.Date);
            _oduncRepository.OduncVer(odunc);
            MessageBox.Show("Kitap başarıyla ödünç verildi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            SecenekleriYenile();
            Listele();
        }
        catch (Exception ex) { UiTheme.Hata(ex); }
    }

    private void IadeAl()
    {
        if (_grid.CurrentRow is null)
        {
            MessageBox.Show("İade alınacak kaydı listeden seçin.");
            return;
        }
        var id = Convert.ToInt32(_grid.CurrentRow.Cells["Id"].Value);
        if (MessageBox.Show("Seçili kitap iade alınsın mı?", "İade Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;
        try
        {
            _oduncRepository.IadeAl(id);
            MessageBox.Show("İade işlemi tamamlandı.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            SecenekleriYenile();
            Listele();
        }
        catch (Exception ex) { UiTheme.Hata(ex); }
    }

    private void Listele()
    {
        try
        {
            _grid.DataSource = _oduncRepository.Listele(_durum.SelectedItem?.ToString() ?? "Tümü");
            if (_grid.Columns["Id"] is not null) _grid.Columns["Id"].Visible = false;
        }
        catch (Exception ex) { UiTheme.Hata(ex); }
    }
}
