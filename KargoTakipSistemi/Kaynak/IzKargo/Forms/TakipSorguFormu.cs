using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using IzKargo.Data;
using IzKargo.Models;

namespace IzKargo.Forms
{
    // Takip numarasıyla sorgulama: gönderinin irsaliyesi ve durum geçmişi
    [System.ComponentModel.DesignerCategory("Code")]
    internal sealed class TakipSorguFormu : TemelForm
    {
        private readonly TextBox txtNo = new TextBox
        {
            MaxLength = 20, Font = Tema.Yazi(Tema.Sabit, 17), BorderStyle = BorderStyle.FixedSingle,
            BackColor = Tema.Beyaz, Anchor = AnchorStyles.Left | AnchorStyles.Right, AccessibleName = "Takip numarası"
        };
        private readonly Label bilgi = Yazi("");
        private readonly Label mesaj = Yazi("", 14, Tema.Govde);
        private readonly Label ozet = Yazi("", 17, Tema.Dar, Tema.Gece);
        private readonly Irsaliye irsaliye = new Irsaliye();
        private readonly ZamanCizelgesi cizelge = new ZamanCizelgesi();
        private readonly TableLayoutPanel sonuc;
        private Gonderi gonderi;
        private string sorgulanan;

        public TakipSorguFormu() : base("Takip sorgu", 1180, 600)
        {
            var sorgula = new Dugme("Sorgula", 130, Stil.Ana, () => _ = Sorgula()) { Anchor = AnchorStyles.Left, Margin = new Padding(12, 0, 0, 0) };
            var arama = Izgara(new[] { 360, 150, 0 }, new[] { 0 }, (txtNo, 0, 0), (sorgula, 1, 0));
            txtNo.HandleCreated += (s, e) => GonderiListeFormu.IpucuYaz(txtNo, "Takip numarası, örnek IZ26120001");
            txtNo.KeyDown += (s, e) =>
            {
                if (e.KeyCode != Keys.Enter) return;
                e.SuppressKeyPress = true;
                _ = Sorgula();
            };

            var ilerlet = new Dugme("Ayrıntılar ve durum işlemi", 230, Stil.Koyu, Ac, Simge.Ok);
            var sag = Izgara(new[] { 0 }, new[] { 34, 0, 46 }, (ozet, 0, 0), (cizelge, 0, 1), (Serit(ilerlet), 0, 2));
            sag.Margin = new Padding(32, 0, 0, 0);
            sonuc = Izgara(new[] { 340, 0 }, new[] { 0 }, (irsaliye, 0, 0), (sag, 1, 0));
            sonuc.Visible = false;

            mesaj.TextAlign = ContentAlignment.TopCenter;
            mesaj.AutoEllipsis = false;
            mesaj.Padding = new Padding(0, 60, 0, 0);
            var govde = new Panel { Dock = DockStyle.Fill, Margin = Padding.Empty };
            govde.Controls.Add(sonuc);
            govde.Controls.Add(mesaj);

            var sayfa = Izgara(new[] { 0 }, new[] { 66, 56, 0 }, (Baslik("Takip sorgu", bilgi), 0, 0), (arama, 0, 1), (govde, 0, 2));
            sayfa.Padding = new Padding(28, 16, 28, 20);
            Controls.Add(sayfa);

            MesajGoster("Takip numarasını yazıp Enter'a basın.\nGönderinin nerede olduğunu ve durum geçmişini görürsünüz.", false);
            bilgi.Text = "Gönderi sorgulama ve durum geçmişi";
            Shown += (s, e) => txtNo.Focus();
            ResumeLayout(true);
        }

        public void Odakla() => txtNo.Focus();

        // Boşluk ve Türkçe İ/ı farkı takip numarasını bozmasın.
        private static string Duzelt(string no) =>
            no.Replace(" ", "").Replace('İ', 'I').Replace('ı', 'i').ToUpperInvariant();

        private void MesajGoster(string metin, bool uyari)
        {
            gonderi = null;
            mesaj.Text = metin;
            mesaj.ForeColor = uyari ? Tema.Uyari : Tema.Soluk;
            mesaj.Visible = true;
            sonuc.Visible = false;
        }

        private Task Sorgula()
        {
            sorgulanan = Duzelt(txtNo.Text);
            if (sorgulanan.Length == 0)
            {
                MesajGoster("Sorgulamak için bir takip numarası yazın.", true);
                return Task.CompletedTask;
            }
            txtNo.Text = sorgulanan;
            txtNo.SelectAll();
            return Yenile();
        }

        public override Task Yenile()
        {
            string no = sorgulanan;
            if (string.IsNullOrEmpty(no)) return Task.CompletedTask;
            var okunamayan = new List<string>();
            return Yukle(bilgi, () =>
            {
                var g = VeriTabani.GonderiBul(no, okunamayan);
                return (g, g == null ? null : VeriTabani.GecmisGetir(g.Id));
            }, veri =>
            {
                bilgi.Text = "Son sorgu: " + no;
                if (veri.g == null)
                {
                    MesajGoster(okunamayan.Count > 0
                        ? no + " kaydı tür sınırlarına uymadığı için gösterilemiyor."
                        : no + " numaralı gönderi bulunamadı.\nNumarayı kontrol edip yeniden deneyin.", true);
                    return;
                }
                gonderi = veri.g;
                ozet.Text = gonderi.Durum + "   •   son hareket " + gonderi.SonHareket.ToString("dd.MM.yyyy HH:mm");
                ozet.ForeColor = Tema.DurumRengi(gonderi.Durum);
                irsaliye.Goster(IrsaliyeBilgisi.Olustur(gonderi));
                cizelge.Goster(veri.Item2);
                mesaj.Visible = false;
                sonuc.Visible = true;
            });
        }

        private void Ac()
        {
            if (gonderi == null) return;
            using (var form = new GonderiDetayFormu(gonderi))
            {
                form.ShowDialog(TopLevelControl);
                if (form.Degisti) _ = Yenile();
            }
        }
    }
}
