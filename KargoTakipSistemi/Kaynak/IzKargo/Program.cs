using System;
using System.Globalization;
using System.Threading;
using System.Windows.Forms;
using IzKargo.Forms;

namespace IzKargo
{
    // Giriş ekranını, ardından ana pencereyi açar. Oturum kapatılınca giriş ekranına döner.
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Thread.CurrentThread.CurrentCulture = CultureInfo.DefaultThreadCurrentCulture = CultureInfo.GetCultureInfo("tr-TR");
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            while (true)
            {
                using (var giris = new GirisFormu())
                    if (giris.ShowDialog() != DialogResult.OK) return;

                using (var ana = new AnaForm())
                {
                    Application.Run(ana);
                    if (!ana.OturumuKapatti) return;
                }
            }
        }
    }
}
