using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;
using IzKargo.Data;
using IzKargo.Models;

namespace IzKargo.Forms
{
    // Gönderi ayrıntıları: irsaliye, takip geçmişi ve sıradaki adım
    [System.ComponentModel.DesignerCategory("Code")]
    internal sealed class GonderiDetayFormu : TemelForm
    {
        private readonly Gonderi g;
        private readonly Label bilgi = Yazi("");
        private readonly Irsaliye irsaliye = new Irsaliye();
        private readonly ZamanCizelgesi cizelge = new ZamanCizelgesi();
        private readonly DurumPaneli panel = new DurumPaneli();

        public bool Degisti { get; private set; }

        public GonderiDetayFormu(Gonderi gonderi) : base("Gönderi " + gonderi.TakipNo, 980, 640)
        {
            g = gonderi;
            var kopyala = new Dugme("Etiketi kopyala", 160, Stil.Cizgi, () =>
            {
                // Pano başka bir programca tutuluyorsa kopyalama başarısız olabilir.
                try
                {
                    Clipboard.SetText(g.EtiketMetni());
                    bilgi.Text = "Etiket metni panoya kopyalandı.";
                }
                catch (System.Runtime.InteropServices.ExternalException)
                {
                    bilgi.Text = "Pano şu an meşgul. Yeniden deneyin.";
                }
            }, Simge.Kopya);
            var kapat = new Dugme("Kapat", 100, Stil.Cizgi, Close);
            CancelButton = kapat;

            var sag = Izgara(new[] { 0 }, new[] { 62, 0, 116 }, (Baslik("Takip geçmişi", bilgi), 0, 0), (cizelge, 0, 1), (panel, 0, 2));
            sag.Margin = new Padding(28, 0, 0, 0);
            var sol = Izgara(new[] { 0 }, new[] { 0, 46 }, (irsaliye, 0, 0), (Serit(kopyala, kapat), 0, 1));
            var sayfa = Izgara(new[] { 340, 0 }, new[] { 0 }, (sol, 0, 0), (sag, 1, 0));
            sayfa.Padding = new Padding(24);
            Controls.Add(sayfa);

            irsaliye.Goster(IrsaliyeBilgisi.Olustur(g));
            panel.Degisti += async () =>
            {
                Degisti = true;
                irsaliye.Goster(IrsaliyeBilgisi.Olustur(g));
                await Yenile();
            };
            Load += async (s, e) => await Yenile();
            ResumeLayout(true);
        }

        public override Task Yenile() => Yukle(bilgi,
            () => (VeriTabani.GecmisGetir(g.Id), VeriTabani.KuryeleriGetir()), veri =>
            {
                cizelge.Goster(veri.Item1);
                panel.Goster(g, veri.Item2);
                bilgi.Text = g.Gonderici.Ad + " → " + g.Alici.Ad;
            });
    }
}
