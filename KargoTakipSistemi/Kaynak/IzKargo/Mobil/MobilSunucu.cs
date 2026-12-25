using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using IzKargo.Data;
using IzKargo.Forms;
using IzKargo.Models;

namespace IzKargo.Mobil
{
    // Müşterinin telefonundan açtığı yerel takip sitesi. Yalnızca okur; uygulama açık kaldığı sürece çalışır.
    // Her bağlantı, tahmin edilemeyen ve 24 saat geçerli bir anahtarla tek bir gönderiyi gösterir.
    internal sealed class MobilSunucu : IDisposable
    {
        public const int VarsayilanPort = 8642;

        private readonly TcpListener dinleyici;
        private readonly SemaphoreSlim sira = new SemaphoreSlim(16);
        private readonly ConcurrentDictionary<string, (string TakipNo, DateTime Bitis)> anahtarlar =
            new ConcurrentDictionary<string, (string, DateTime)>();

        public int Port { get; }

        private static MobilSunucu ortak;

        // Uygulama boyunca tek sunucu; ilk müşteri sorgusunda başlar.
        public static MobilSunucu Ortak => ortak ?? (ortak = new MobilSunucu(AyarliAdres() ?? IPAddress.Any, VarsayilanPort));

        private static IPAddress AyarliAdres() =>
            IPAddress.TryParse(ConfigurationManager.AppSettings["MobilAdres"], out var adres) ? adres : null;

        public MobilSunucu(IPAddress adres, int port)
        {
            try
            {
                dinleyici = new TcpListener(adres, port);
                dinleyici.Start();
            }
            catch (SocketException)
            {
                // Port doluysa boş olan herhangi biri kullanılır.
                dinleyici = new TcpListener(adres, 0);
                dinleyici.Start();
            }
            Port = ((IPEndPoint)dinleyici.LocalEndpoint).Port;
            _ = Dinle();
        }

        // Telefonun bağlanabileceği yerel ağ adresi. App.config'de yazılı olan önceliklidir. Ağ yoksa null döner.
        public static IPAddress AgAdresi() => AyarliAdres() ?? NetworkInterface.GetAllNetworkInterfaces()
            .Where(a => a.OperationalStatus == OperationalStatus.Up && a.NetworkInterfaceType != NetworkInterfaceType.Loopback)
            .Select(a => a.GetIPProperties())
            .Where(p => p.GatewayAddresses.Any(g => g.Address.AddressFamily == AddressFamily.InterNetwork
                && !g.Address.Equals(IPAddress.Any)))
            .SelectMany(p => p.UnicastAddresses)
            .Select(u => u.Address)
            .FirstOrDefault(a => a.AddressFamily == AddressFamily.InterNetwork);

        // Gönderi için yeni bir bağlantı yolu üretir.
        public string YolUret(string takipNo)
        {
            var bayt = new byte[16];
            using (var rastgele = RandomNumberGenerator.Create()) rastgele.GetBytes(bayt);
            string anahtar = Convert.ToBase64String(bayt).TrimEnd('=').Replace('+', '-').Replace('/', '_');
            anahtarlar[anahtar] = (takipNo, DateTime.Now.AddHours(24));
            return "/t/" + anahtar;
        }

        private async Task Dinle()
        {
            while (true)
            {
                TcpClient istemci;
                try { istemci = await dinleyici.AcceptTcpClientAsync().ConfigureAwait(false); }
                catch (ObjectDisposedException) { return; }
                catch (SocketException) { return; }
                _ = Task.Run(() => Yanitla(istemci));
            }
        }

        private async Task Yanitla(TcpClient istemci)
        {
            await sira.WaitAsync().ConfigureAwait(false);
            try
            {
                using (istemci)
                using (var akis = istemci.GetStream())
                {
                    string istek = await IstekSatiri(akis).ConfigureAwait(false);
                    var (kod, govde) = Isle(istek);
                    byte[] icerik = Encoding.UTF8.GetBytes(govde);
                    byte[] baslik = Encoding.ASCII.GetBytes("HTTP/1.1 " + kod + "\r\nContent-Type: text/html; charset=utf-8\r\nContent-Length: "
                        + icerik.Length + "\r\nCache-Control: no-store\r\nReferrer-Policy: no-referrer\r\nX-Content-Type-Options: nosniff\r\n"
                        + "Content-Security-Policy: default-src 'none'; style-src 'unsafe-inline'; form-action 'self'\r\nConnection: close\r\n\r\n");
                    await akis.WriteAsync(baslik, 0, baslik.Length).ConfigureAwait(false);
                    await akis.WriteAsync(icerik, 0, icerik.Length).ConfigureAwait(false);
                }
            }
            catch (IOException) { }         // telefon bağlantıyı kapattı
            catch (SocketException) { }
            catch (ObjectDisposedException) { }
            finally { sira.Release(); }
        }

        // Başlıkların sonuna kadar (en çok 8 KB, 5 saniye) okur ve ilk satırı döner.
        private static async Task<string> IstekSatiri(NetworkStream akis)
        {
            var tampon = new byte[8192];
            int dolu = 0;
            var sure = Task.Delay(5000);
            while (dolu < tampon.Length)
            {
                var okuma = akis.ReadAsync(tampon, dolu, tampon.Length - dolu);
                if (await Task.WhenAny(okuma, sure).ConfigureAwait(false) != okuma) throw new IOException("Süre doldu.");
                if (okuma.Result == 0) break;
                dolu += okuma.Result;
                if (Encoding.ASCII.GetString(tampon, 0, dolu).Contains("\r\n\r\n")) break;
            }
            return Encoding.ASCII.GetString(tampon, 0, dolu).Split('\r')[0];
        }

        private (string Kod, string Govde) Isle(string istek)
        {
            var parca = istek.Split(' ');
            if (parca.Length < 2 || parca[0] != "GET") return ("405 Method Not Allowed", Hata("Bu istek desteklenmiyor."));

            var adres = parca[1].Split(new[] { '?' }, 2);
            if (!adres[0].StartsWith("/t/", StringComparison.Ordinal) || !anahtarlar.TryGetValue(adres[0].Substring(3), out var kayit)
                || kayit.Bitis < DateTime.Now)
                return ("404 Not Found", Hata("Bağlantı geçersiz ya da süresi dolmuş. Şubedeki ekrandan yeni QR kod alın."));

            string soru = null;
            if (adres.Length == 2)
                foreach (var alan in adres[1].Split('&'))
                    if (alan.StartsWith("s=", StringComparison.Ordinal))
                        soru = WebUtility.UrlDecode(alan.Substring(2));
            if (soru != null && soru.Length > 200) soru = soru.Substring(0, 200);

            try
            {
                var okunamayan = new List<string>();
                var g = VeriTabani.GonderiBul(kayit.TakipNo, okunamayan);
                if (g == null) return ("404 Not Found", Hata("Gönderi kaydı bulunamadı."));
                var gecmis = VeriTabani.GecmisGetir(g.Id);
                var tahmin = g.TeslimEdildiMi ? null : Asistan.TahminiTeslim(g, VeriTabani.GonderileriGetir(okunamayan));
                return ("200 OK", Sayfa(adres[0], g, gecmis, tahmin, soru));
            }
            catch (Exception e) when (e is SqlException || e is InvalidOperationException || e is ArgumentException)
            {
                return ("503 Service Unavailable", Hata("Bilgiler şu an alınamıyor. Biraz sonra sayfayı yenileyin."));
            }
        }

        private static string H(string metin) => WebUtility.HtmlEncode(metin);

        private static string Renk(Color c) => ColorTranslator.ToHtml(c);

        // Alıcı adları sitede kısaltılmış görünür: "Elif Sönmez" -> "E*** S***"
        private static string Gizle(string ad) =>
            string.Join(" ", ad.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Select(p => p[0] + "***"));

        private static string Kabuk(string govde) =>
            "<!doctype html><html lang=\"tr\"><head><meta charset=\"utf-8\"><meta name=\"viewport\" content=\"width=device-width,initial-scale=1\">"
            + "<title>İz Kargo takip</title><style>"
            + "*{box-sizing:border-box}body{margin:0;font:16px/1.45 system-ui,sans-serif;background:" + Renk(Tema.Kagit) + ";color:" + Renk(Tema.Murekkep) + "}"
            + "header{background:" + Renk(Tema.Gece) + ";color:#fff;padding:18px 20px;border-bottom:4px solid " + Renk(Tema.Turuncu) + "}"
            + "header b{font-size:20px;letter-spacing:1px}header div{opacity:.75;font-size:14px}"
            + "main{max-width:520px;margin:auto;padding:14px}section{background:#fff;border-radius:14px;padding:16px;margin-bottom:12px}"
            + "h1{font-size:26px;margin:0}h2{font-size:15px;margin:0 0 10px}.soluk{color:" + Renk(Tema.Soluk) + ";font-size:14px}"
            + ".rota{display:flex;justify-content:space-between;font-weight:600;margin:12px 0 4px}"
            + "ol{list-style:none;margin:0;padding:0}li{border-left:3px solid " + Renk(Tema.Deniz) + ";padding:0 0 14px 14px;position:relative}"
            + "li:before{content:'';position:absolute;left:-8px;top:4px;width:13px;height:13px;border-radius:50%;background:" + Renk(Tema.Deniz) + "}"
            + "li:last-child{border-color:transparent;padding-bottom:0}"
            + ".soru{display:inline-block;margin:0 6px 8px 0;padding:8px 12px;border:1px solid " + Renk(Tema.Cizgi) + ";border-radius:20px;text-decoration:none;color:inherit;font-size:14px}"
            + ".balon{padding:10px 14px;border-radius:14px;margin-bottom:8px}.ben{background:" + Renk(Tema.Secim) + ";margin-left:15%}"
            + ".asistan{background:" + Renk(Tema.Kagit) + ";margin-right:8%}"
            + "form{display:flex;gap:8px}input{flex:1;min-width:0;font:inherit;padding:10px 12px;border:1px solid " + Renk(Tema.Cizgi) + ";border-radius:10px}"
            + "button{font:inherit;font-weight:600;border:0;border-radius:10px;padding:10px 16px;color:#fff;background:" + Renk(Tema.Turuncu) + "}"
            + "</style></head><body><header><b>İZ KARGO</b><div>Gönderi takibi</div></header><main>" + govde + "</main></body></html>";

        private static string Hata(string metin) => Kabuk("<section><h2>Sayfa açılamadı</h2><p>" + H(metin) + "</p></section>");

        private static string Sayfa(string yol, Gonderi g, List<TakipKaydi> gecmis, DateTime? tahmin, string soru)
        {
            var tr = System.Globalization.CultureInfo.GetCultureInfo("tr-TR");
            var s = new StringBuilder();
            s.Append("<section><div class=\"soluk\">").Append(H(g.TakipNo)).Append(" · ").Append(H(g.Tur))
                .Append("</div><h1 style=\"color:").Append(Renk(Tema.DurumRengi(g.Durum))).Append("\">").Append(H(g.Durum))
                .Append("</h1><div class=\"rota\"><span>").Append(H(g.Cikis.SubeAdi)).Append("</span><span>→</span><span>")
                .Append(H(g.Varis.SubeAdi)).Append("</span></div><div class=\"soluk\">Alıcı: ").Append(H(Gizle(g.Alici.Ad)))
                .Append("</div><p>").Append(H(Asistan.TeslimYaniti(g, tahmin, DateTime.Now))).Append("</p></section>");

            s.Append("<section><h2>Hareketler</h2><ol>");
            foreach (var k in gecmis)
                s.Append("<li><b>").Append(H(k.Durum)).Append("</b><div class=\"soluk\">").Append(H(k.OlayZamani.ToString("d MMMM HH:mm", tr)))
                    .Append(" · ").Append(H(k.Sube.SubeAdi)).Append(" şubesi</div></li>");
            s.Append("</ol></section>");

            s.Append("<section id=\"asistan\"><h2>İz Asistan</h2>");
            if (!string.IsNullOrWhiteSpace(soru))
                s.Append("<div class=\"balon ben\">").Append(H(soru)).Append("</div><div class=\"balon asistan\">")
                    .Append(H(Asistan.Cevapla(soru, g, gecmis, tahmin, DateTime.Now))).Append("</div>");
            else
                s.Append("<div class=\"balon asistan\">Merhaba, kargonuzla ilgili bir soru seçin ya da yazın.</div>");
            foreach (var hazir in Asistan.HazirSorular)
                s.Append("<a class=\"soru\" href=\"").Append(H(yol)).Append("?s=").Append(Uri.EscapeDataString(hazir))
                    .Append("#asistan\">").Append(H(hazir)).Append("</a>");
            s.Append("<form method=\"get\" action=\"").Append(H(yol)).Append("#asistan\"><input name=\"s\" maxlength=\"200\" required ")
                .Append("placeholder=\"Sorunuzu yazın\" aria-label=\"Sorunuz\"><button>Sor</button></form></section>");
            return Kabuk(s.ToString());
        }

        public void Dispose() => dinleyici.Stop();
    }
}
