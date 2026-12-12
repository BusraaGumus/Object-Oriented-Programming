using KutuphaneOtomasyonu.Data;

namespace KutuphaneOtomasyonu.Forms;

public sealed class RaporlarForm : Form
{
    private readonly RaporRepository _repository;
    private readonly DataGridView _filtreGrid = UiTheme.Izgara();
    private readonly DataGridView _cokOkunanGrid = UiTheme.Izgara();
    private readonly DateTimePicker _baslangic = new() { Format = DateTimePickerFormat.Short, Width = 130 };
    private readonly DateTimePicker _bitis = new() { Format = DateTimePickerFormat.Short, Width = 130 };
    private readonly ComboBox _durum = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 150 };

    public RaporlarForm()
    {
        _repository = new RaporRepository();
        UiTheme.TemelForm(this, "Raporlar", new Size(1100, 680));
        _baslangic.Value = DateTime.Today.AddMonths(-1);
        _bitis.Value = DateTime.Today;
        _durum.Items.AddRange(["Tümü", "Ödünçte", "İade Edildi", "Gecikmiş"]);
        _durum.SelectedIndex = 0;
        BuildUi();
        Raporla();
    }

    private void BuildUi()
    {
        var root = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, Padding = new Padding(24) };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 68));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.Controls.Add(UiTheme.Baslik("Raporlar ve İstatistikler", 22), 0, 0);

        var tabs = new TabControl { Dock = DockStyle.Fill };
        var filtreTab = new TabPage("Filtreli Ödünç Raporu") { BackColor = UiTheme.ArkaPlan, Padding = new Padding(15) };
        var filtreLayout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2 };
        filtreLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
        filtreLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var filtreler = new FlowLayoutPanel { Dock = DockStyle.Fill };
        filtreler.Controls.Add(new Label { Text = "Başlangıç:", AutoSize = true, Margin = new Padding(0, 10, 5, 0) });
        filtreler.Controls.Add(_baslangic);
        filtreler.Controls.Add(new Label { Text = "Bitiş:", AutoSize = true, Margin = new Padding(15, 10, 5, 0) });
        filtreler.Controls.Add(_bitis);
        filtreler.Controls.Add(new Label { Text = "Durum:", AutoSize = true, Margin = new Padding(15, 10, 5, 0) });
        filtreler.Controls.Add(_durum);
        var getir = UiTheme.Buton("Filtrele", UiTheme.Mavi, 110);
        getir.Click += (_, _) => Raporla();
        filtreler.Controls.Add(getir);
        filtreLayout.Controls.Add(filtreler, 0, 0);
        filtreLayout.Controls.Add(_filtreGrid, 0, 1);
        filtreTab.Controls.Add(filtreLayout);

        var cokOkunanTab = new TabPage("En Çok Ödünç Alınan Kitaplar") { BackColor = UiTheme.ArkaPlan, Padding = new Padding(15) };
        var cokOkunanLayout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2 };
        cokOkunanLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
        cokOkunanLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var aciklama = new Label
        {
            Text = "Kitaplar toplam ödünç alınma sayısına göre sıralanır.",
            AutoSize = true, ForeColor = Color.DimGray, Margin = new Padding(0, 15, 0, 0)
        };
        cokOkunanLayout.Controls.Add(aciklama, 0, 0);
        cokOkunanLayout.Controls.Add(_cokOkunanGrid, 0, 1);
        cokOkunanTab.Controls.Add(cokOkunanLayout);

        tabs.TabPages.Add(filtreTab);
        tabs.TabPages.Add(cokOkunanTab);
        root.Controls.Add(tabs, 0, 1);
        Controls.Add(root);
    }

    private void Raporla()
    {
        if (_bitis.Value.Date < _baslangic.Value.Date)
        {
            MessageBox.Show("Bitiş tarihi başlangıç tarihinden önce olamaz.");
            return;
        }
        try
        {
            _filtreGrid.DataSource = _repository.Filtrele(
                _baslangic.Value.Date, _bitis.Value.Date,
                _durum.SelectedItem?.ToString() ?? "Tümü");
            if (_filtreGrid.Columns["Id"] is not null) _filtreGrid.Columns["Id"].Visible = false;
            _cokOkunanGrid.DataSource = _repository.EnCokOduncAlinanlar();
        }
        catch (Exception ex) { UiTheme.Hata(ex); }
    }
}
