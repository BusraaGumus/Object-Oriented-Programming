namespace KutuphaneOtomasyonu.Forms;

internal static class UiTheme
{
    public static readonly Color Lacivert = Color.FromArgb(25, 42, 86);
    public static readonly Color Mavi = Color.FromArgb(47, 128, 237);
    public static readonly Color Yesil = Color.FromArgb(39, 174, 96);
    public static readonly Color Kirmizi = Color.FromArgb(235, 87, 87);
    public static readonly Color ArkaPlan = Color.FromArgb(245, 247, 250);

    public static void TemelForm(Form form, string baslik, Size boyut)
    {
        form.Text = baslik;
        form.StartPosition = FormStartPosition.CenterScreen;
        form.MinimumSize = boyut;
        form.Size = boyut;
        form.BackColor = ArkaPlan;
        form.Font = new Font("Segoe UI", 10F);
    }

    public static Label Baslik(string metin, float boyut = 18F) => new()
    {
        Text = metin,
        AutoSize = true,
        Font = new Font("Segoe UI Semibold", boyut, FontStyle.Bold),
        ForeColor = Lacivert,
        Margin = new Padding(0, 0, 0, 14)
    };

    public static TextBox Giris(string ipucu = "") => new()
    {
        PlaceholderText = ipucu,
        Width = 260,
        Margin = new Padding(0, 3, 0, 10)
    };

    public static Button Buton(string metin, Color? renk = null, int genislik = 125) => new()
    {
        Text = metin,
        Width = genislik,
        Height = 38,
        FlatStyle = FlatStyle.Flat,
        BackColor = renk ?? Mavi,
        ForeColor = Color.White,
        Cursor = Cursors.Hand,
        Margin = new Padding(4),
        FlatAppearance = { BorderSize = 0 }
    };

    public static DataGridView Izgara() => new()
    {
        Dock = DockStyle.Fill,
        BackgroundColor = Color.White,
        BorderStyle = BorderStyle.None,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        MultiSelect = false,
        ReadOnly = true,
        AllowUserToAddRows = false,
        AllowUserToDeleteRows = false,
        RowHeadersVisible = false,
        AutoGenerateColumns = true
    };

    public static Panel Kart(Control icerik)
    {
        var panel = new Panel
        {
            BackColor = Color.White,
            Padding = new Padding(18),
            Dock = DockStyle.Fill,
            Margin = new Padding(8)
        };
        panel.Controls.Add(icerik);
        return panel;
    }

    public static void Hata(Exception ex)
    {
        var mesaj = ex.Message.Contains("UNIQUE constraint", StringComparison.OrdinalIgnoreCase)
            ? "Aynı ISBN veya e-posta ile kayıt zaten bulunuyor."
            : ex.Message.Contains("FOREIGN KEY constraint", StringComparison.OrdinalIgnoreCase)
                ? "Bu kayıt ödünç geçmişinde kullanıldığı için silinemez. Güncelleyebilirsiniz."
                : ex.Message;

        MessageBox.Show(mesaj, "İşlem tamamlanamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
