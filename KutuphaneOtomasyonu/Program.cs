using KutuphaneOtomasyonu.Data;
using KutuphaneOtomasyonu.Forms;

namespace KutuphaneOtomasyonu;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        try
        {
            Database.Initialize();
            Application.Run(new AnaForm());
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Uygulama başlatılamadı.\n\n{ex.Message}",
                "Kütüphane Otomasyonu",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
