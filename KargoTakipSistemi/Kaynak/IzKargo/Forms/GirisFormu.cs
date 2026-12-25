using System;
using System.Drawing;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;
using System.Windows.Forms;
using IzKargo.Data;
using IzKargo.Mobil;

namespace IzKargo.Forms
{
    // Tek yerel yönetici hesabı. Uygulama içinde yalnızca tuz ve parola türevi saklanır.
    internal static class Yonetici
    {
        // Windows CNG, .NET Framework üzerindeki yüksek yineleme maliyetini azaltır.
        [System.Runtime.InteropServices.DllImport("bcrypt.dll", CharSet = System.Runtime.InteropServices.CharSet.Unicode)]
        private static extern int BCryptOpenAlgorithmProvider(out IntPtr algoritma, string ad, string saglayici, int bayrak);

        [System.Runtime.InteropServices.DllImport("bcrypt.dll")]
        private static extern int BCryptDeriveKeyPBKDF2(IntPtr algoritma, byte[] parola, int uzunluk, byte[] tuz,
            int tuzBoyutu, ulong tekrar, [System.Runtime.InteropServices.Out] byte[] sonuc, int boyut, int bayrak);

        [System.Runtime.InteropServices.DllImport("bcrypt.dll")]
        private static extern int BCryptCloseAlgorithmProvider(IntPtr algoritma, int bayrak);

        public static bool Dogrula(string kullanici, string sifre)
        {
            byte[] tuz = Convert.FromBase64String("J3tPVkUn9scku03coVGOkA==");
            byte[] beklenen = Convert.FromBase64String("woiCksXbgKmDmayjzYT8p5XEbLZBBR4DsUDtvZ+yw04=");
            const int Hmac = 8;
            if (BCryptOpenAlgorithmProvider(out IntPtr algoritma, "SHA256", null, Hmac) != 0)
                throw new CryptographicException();
            byte[] parola = System.Text.Encoding.UTF8.GetBytes(sifre);
            byte[] sonuc = new byte[beklenen.Length];
            try
            {
                if (BCryptDeriveKeyPBKDF2(algoritma, parola, parola.Length, tuz, tuz.Length, 600000, sonuc, sonuc.Length, 0) != 0)
                    throw new CryptographicException();
                int fark = 0;
                for (int i = 0; i < sonuc.Length; i++) fark |= sonuc[i] ^ beklenen[i];
                return fark == 0 && string.Equals(kullanici, "admin", StringComparison.Ordinal);
            }
            finally
            {
                Array.Clear(parola, 0, parola.Length);
                Array.Clear(sonuc, 0, sonuc.Length);
                BCryptCloseAlgorithmProvider(algoritma, 0);
            }
        }
    }

    // Açılış ekranı: görevli oturum açar, müşteri takip numarasıyla telefonuna QR bağlantısı alır.
    internal sealed class GirisFormu : TemelForm
    {
        private readonly TextBox kullanici = Alan("Kullanıcı adı");
        private readonly TextBox sifre = Alan("Şifre");
        private readonly Label hata = Yazi("", 9.5f, Tema.Kalin, Tema.Uyari);
        private readonly Dugme giris;
        private readonly CheckBox goster = new CheckBox
        {
            Text = "Şifreyi göster", AutoSize = true, Anchor = AnchorStyles.Left, Margin = Padding.Empty,
            ForeColor = Tema.Petrol, Cursor = Cursors.Hand
        };

        private readonly TextBox takipNo = Alan("Takip numarası");
        private readonly TextBox telefonSonu = Alan("Telefonun son 4 hanesi");
        private readonly Label musteriHata = Yazi("", 9.5f, Tema.Kalin, Tema.Uyari);
        private readonly Label adresYazisi = Yazi("", 9.5f, Tema.Sabit, Tema.Murekkep);
        private readonly QrGorseli qr = new QrGorseli();
        private readonly Dugme bul;
        private readonly TableLayoutPanel rol, gorevli, musteri, baglanti;
        private int yanlisSayisi;
        private DateTime bekleme;

        public GirisFormu() : base("Giriş", 960, 564)
        {
            StartPosition = FormStartPosition.CenterScreen;
            ShowInTaskbar = true;
            MinimizeBox = true;
            BackColor = Tema.Beyaz;
            sifre.UseSystemPasswordChar = true;
            goster.CheckedChanged += (s, e) => sifre.UseSystemPasswordChar = !goster.Checked;
            giris = new Dugme("Oturum aç", 320, Stil.Ana, () => _ = GirisYap(), Simge.Ok)
                { Dock = DockStyle.Fill, Margin = Padding.Empty, TabIndex = 3 };
            hata.AutoEllipsis = false;
            hata.AccessibleRole = AccessibleRole.Alert;
            kullanici.TabIndex = 0;
            sifre.TabIndex = 0;
            goster.TabIndex = 2;
            gorevli = Izgara(new[] { 0 }, new[] { 0, 50, 44, 28, 48, 18, 28, 48, 36, 36, 48, 48, 0 },
                (Yazi("Görevli girişi", 23, Tema.Dar, Tema.Gece), 0, 1), (Yazi("Kargo yönetimi için oturum açın.", 10.5f), 0, 2),
                (Yazi("Kullanıcı adı", 10, Tema.Kalin, Tema.Murekkep), 0, 3), (Cerceve(kullanici), 0, 4),
                (Yazi("Şifre", 10, Tema.Kalin, Tema.Murekkep), 0, 6), (Cerceve(sifre), 0, 7),
                (goster, 0, 8), (hata, 0, 9), (giris, 0, 10), (Geri(), 0, 11));

            var gorevliSec = Tam("Görevli girişi", Stil.Koyu, () => Goster(gorevli), Simge.Sube);
            var musteriSec = Tam("Kargomu takip et", Stil.Ana, () => Goster(musteri), Simge.Kurye);
            rol = Izgara(new[] { 0 }, new[] { 0, 50, 44, 20, 28, 54, 24, 28, 54, 0 },
                (Yazi("Hoş geldiniz", 23, Tema.Dar, Tema.Gece), 0, 1), (Yazi("Devam etmek için birini seçin.", 10.5f), 0, 2),
                (Yazi("Müşteri", 10, Tema.Kalin, Tema.Murekkep), 0, 4), (musteriSec, 0, 5),
                (Yazi("Şube görevlisi", 10, Tema.Kalin, Tema.Murekkep), 0, 7), (gorevliSec, 0, 8));

            bul = Tam("QR kodu göster", Stil.Ana, () => _ = KargoBul(), Simge.Ok);
            telefonSonu.MaxLength = 4;
            takipNo.MaxLength = 20;
            musteriHata.AutoEllipsis = false;
            musteriHata.AccessibleRole = AccessibleRole.Alert;
            musteri = Izgara(new[] { 0 }, new[] { 0, 50, 44, 28, 48, 18, 28, 48, 48, 48, 48, 0 },
                (Yazi("Kargo takibi", 23, Tema.Dar, Tema.Gece), 0, 1), (Yazi("Etiketteki takip numarasını girin.", 10.5f), 0, 2),
                (Yazi("Takip numarası", 10, Tema.Kalin, Tema.Murekkep), 0, 3), (Cerceve(takipNo), 0, 4),
                (Yazi("Gönderici veya alıcı telefonunun son 4 hanesi", 10, Tema.Kalin, Tema.Murekkep), 0, 6), (Cerceve(telefonSonu), 0, 7),
                (musteriHata, 0, 8), (bul, 0, 9), (Geri(), 0, 10));

            var aciklama = Yazi("Telefonunuz bu bilgisayarla aynı Wi-Fi ağında olmalı. Sayfa, uygulama açık kaldığı sürece çalışır.", 9.5f);
            aciklama.AutoEllipsis = false;
            adresYazisi.TextAlign = ContentAlignment.MiddleCenter;
            baglanti = Izgara(new[] { 0 }, new[] { 24, 44, 28, 0, 30, 44, 48, 16 },
                (Yazi("Telefonunuzla okutun", 21, Tema.Dar, Tema.Gece), 0, 1), (Yazi("Kamera uygulamasını QR koda tutun.", 10.5f), 0, 2),
                (qr, 0, 3), (adresYazisi, 0, 4), (aciklama, 0, 5), (Geri("Bitti"), 0, 6));

            var alan = new Panel { Dock = DockStyle.Fill, Margin = Padding.Empty };
            foreach (var p in new[] { rol, gorevli, musteri, baglanti })
            {
                p.Padding = new Padding(48, 0, 48, 0);
                p.Visible = p == rol;
                alan.Controls.Add(p);
            }
            Controls.Add(Izgara(new[] { 0, 420 }, new[] { 0 }, (new GirisGorseli(), 0, 0), (alan, 1, 0)));
            Shown += (s, e) => musteriSec.Focus();
            ResumeLayout(true);
        }

        private static Dugme Tam(string metin, Stil stil, Action tiklama, Simge simge) =>
            new Dugme(metin, 320, stil, tiklama, simge) { Dock = DockStyle.Fill, Margin = Padding.Empty };

        private Dugme Geri(string metin = "Geri") => new Dugme(metin, 110, Stil.Cizgi, () => Goster(rol))
            { Anchor = AnchorStyles.Left, Margin = new Padding(0, 8, 0, 0) };

        private void Goster(TableLayoutPanel secilen)
        {
            foreach (var p in new[] { rol, gorevli, musteri, baglanti }) p.Visible = p == secilen;
            hata.Text = musteriHata.Text = "";
            if (secilen == rol)
            {
                foreach (var kutu in new[] { sifre, takipNo, telefonSonu }) kutu.Clear();
                qr.Goster(null);
            }
            AcceptButton = secilen == gorevli ? giris : secilen == musteri ? bul : null;
            (secilen == gorevli ? kullanici : secilen == musteri ? takipNo : secilen.Controls.OfType<Dugme>().First() as Control).Focus();
        }

        // Numara ve telefon birlikte doğruysa gönderiye özel bir bağlantı üretir.
        private async Task KargoBul()
        {
            if (!bul.Enabled) return;
            string no = takipNo.Text.Replace(" ", "").Replace('ı', 'I').Replace('İ', 'I').ToUpperInvariant(), son = telefonSonu.Text.Trim();
            if (no.Length == 0 || son.Length != 4 || !son.All(char.IsDigit))
            {
                musteriHata.Text = no.Length == 0 ? "Takip numarasını yazın." : "Telefonun son 4 hanesini yazın.";
                (no.Length == 0 ? takipNo : telefonSonu).Focus();
                return;
            }
            if (DateTime.Now < bekleme)
            {
                musteriHata.Text = "Çok fazla deneme yapıldı. Kısa süre sonra yeniden deneyin.";
                return;
            }

            bul.Enabled = false;
            try
            {
                var g = await Task.Run(() => VeriTabani.GonderiBul(no, new List<string>()));
                if (IsDisposed || !musteri.Visible) return;
                if (g == null || !new[] { g.Gonderici.Telefon, g.Alici.Telefon }.Any(t => t.EndsWith(son, StringComparison.Ordinal)))
                {
                    if (++yanlisSayisi % 5 == 0) bekleme = DateTime.Now.AddSeconds(30);
                    musteriHata.Text = "Takip numarası ile telefon eşleşmedi.";
                    return;
                }
                yanlisSayisi = 0;
                var ip = MobilSunucu.AgAdresi();
                if (ip == null)
                {
                    musteriHata.Text = "Bilgisayar bir ağa bağlı değil. Wi-Fi bağlantısını kontrol edin.";
                    return;
                }
                string adres = "http://" + ip + ":" + MobilSunucu.Ortak.Port + MobilSunucu.Ortak.YolUret(g.TakipNo);
                qr.Goster(adres);
                adresYazisi.Text = g.TakipNo;
                Goster(baglanti);
            }
            catch (Exception e) when (e is SqlException || e is InvalidOperationException || e is ArgumentException)
            {
                if (!IsDisposed) musteriHata.Text = "Kargo bilgisine şu an ulaşılamıyor.";
            }
            catch (System.Net.Sockets.SocketException)
            {
                if (!IsDisposed) musteriHata.Text = "Mobil sayfa başlatılamadı.";
            }
            finally
            {
                if (!IsDisposed) bul.Enabled = true;
            }
        }

        private static TextBox Alan(string ad) => new TextBox
        {
            AccessibleName = ad, MaxLength = 128, BorderStyle = BorderStyle.None, BackColor = Tema.Beyaz,
            Font = Tema.Yazi(Tema.Govde, 12), Dock = DockStyle.Top
        };

        private Panel Cerceve(TextBox alan)
        {
            var panel = new Panel { Dock = DockStyle.Fill, Margin = Padding.Empty, Padding = new Padding(14, 12, 14, 6) };
            panel.Controls.Add(alan);
            panel.Paint += (s, e) =>
            {
                Cizim.Hazirla(e.Graphics);
                float d = panel.DeviceDpi / 96f;
                using (var yol = Cizim.Yuvarlak(new RectangleF(d, d, panel.Width - 2*d, panel.Height - 2*d), 8*d))
                using (var kalem = new Pen(alan.Focused ? Tema.Deniz : Tema.Cizgi, d * (alan.Focused ? 2 : 1)))
                    e.Graphics.DrawPath(kalem, yol);
            };
            panel.Click += (s, e) => alan.Focus();
            alan.Enter += (s, e) => panel.Invalidate();
            alan.Leave += (s, e) => panel.Invalidate();
            alan.TextChanged += (s, e) => hata.Text = musteriHata.Text = "";
            return panel;
        }

        private async Task GirisYap()
        {
            if (!giris.Enabled) return;
            if (string.IsNullOrWhiteSpace(kullanici.Text) || sifre.Text.Length == 0)
            {
                hata.Text = "Kullanıcı adı ve şifre zorunludur.";
                (string.IsNullOrWhiteSpace(kullanici.Text) ? kullanici : sifre).Focus();
                return;
            }

            string ad = kullanici.Text.Trim(), parola = sifre.Text;
            goster.Checked = false;
            giris.Enabled = kullanici.Enabled = sifre.Enabled = goster.Enabled = false;
            giris.Text = "Kontrol ediliyor…";
            try
            {
                bool uygun = await Task.Run(() => Yonetici.Dogrula(ad, parola));
                if (IsDisposed || !Visible) return;
                sifre.Clear();
                goster.Checked = false;
                if (uygun) DialogResult = DialogResult.OK;
                else hata.Text = "Kullanıcı adı veya şifre hatalı.";
            }
            catch (CryptographicException)
            {
                if (!IsDisposed) hata.Text = "Oturum doğrulanamadı. Tekrar deneyin.";
            }
            finally
            {
                if (!IsDisposed && Visible)
                {
                    giris.Text = "Oturum aç";
                    giris.Enabled = kullanici.Enabled = sifre.Enabled = goster.Enabled = true;
                    sifre.Focus();
                }
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                if (rol.Visible) DialogResult = DialogResult.Cancel;
                else Goster(rol);
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }

    // QR kodu, okuyucuların istediği dört karelik boşlukla birlikte çizer.
    internal sealed class QrGorseli : CizimAlani
    {
        private bool[,] kare;

        public string Adres { get; private set; }

        public QrGorseli()
        {
            Dock = DockStyle.Fill;
            BackColor = Color.White;
        }

        public void Goster(string adres)
        {
            Adres = adres;
            kare = adres == null ? null : QrKod.Uret(adres);
            AccessibleName = adres == null ? "" : "QR kod: " + adres;
            Invalidate();
        }

        protected override void Ciz(Graphics g, float en, float boy)
        {
            if (kare == null) return;
            int n = kare.GetLength(0);
            float k = (float)Math.Floor(Math.Min(en, boy) / (n + 8)), sol = (float)Math.Floor((en - k * n) / 2), ust = (float)Math.Floor((boy - k * n) / 2);
            g.SmoothingMode = SmoothingMode.None;
            using (var koyu = new SolidBrush(Tema.Gece))
                for (int y = 0; y < n; y++)
                    for (int x = 0; x < n; x++)
                        if (kare[x, y]) g.FillRectangle(koyu, sol + x * k, ust + y * k, k, k);
        }
    }

    // Giriş ekranının sol yarısı: marka ve rota görseli
    internal sealed class GirisGorseli : CizimAlani
    {
        private readonly Bitmap rota;

        public GirisGorseli()
        {
            Dock = DockStyle.Fill;
            BackColor = Tema.Gece;
            AccessibleName = "İz Kargo";
            using (var kaynak = typeof(GirisGorseli).Assembly.GetManifestResourceStream("Rota.png"))
            using (var resim = Image.FromStream(kaynak)) rota = new Bitmap(resim);
        }

        protected override void Ciz(Graphics g, float en, float boy)
        {
            if (en < 10 || boy < 10) return;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            float h = en * .62f, y = boy - h;
            g.DrawImage(rota, new RectangleF(en - h * rota.Width / rota.Height, y, h * rota.Width / rota.Height, h));
            using (var gecis = new LinearGradientBrush(new RectangleF(0, y - 1, en, 62), Tema.Gece, Color.FromArgb(0, Tema.Gece), 90f))
                g.FillRectangle(gecis, 0, y - 1, en, 61);
            using (var iz = new SolidBrush(Tema.Turuncu))
                for (int i = 0; i < 3; i++)
                {
                    int x = 46 + i*4, t = 47 + i*12;
                    iz.Color = Tema.Turuncu;
                    g.FillPolygon(iz, new[] { new Point(x,t+8), new Point(x+7,t), new Point(x+42-i*9,t), new Point(x+35-i*9,t+8) });
                }
            Cizim.Yazi(g, "İZ KARGO", Tema.Dar, 31, Tema.Beyaz, new RectangleF(96, 44, en - 110, 44));
            Cizim.Yazi(g, "Gönderi yönetimi", Tema.Dar, 35, Tema.Beyaz, new RectangleF(42, 135, en - 62, 50));
            Cizim.Yazi(g, "Kabul, takip ve teslimat", Tema.Govde, 17, Tema.Kagit, new RectangleF(44, 187, en - 65, 32));
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) rota?.Dispose();
            base.Dispose(disposing);
        }
    }
}
