using System;
using System.Collections.Generic;
using System.Text;

namespace IzKargo.Mobil
{
    // Kısa adresler için QR kod üreticisi: bayt kipi, M hata düzeltme, sürüm 1-6 (en çok 106 bayt).
    internal static class QrKod
    {
        // Sürüme göre veri sözcüğü, blok sayısı ve blok başına hata düzeltme sözcüğü
        private static readonly int[] Veri = { 16, 28, 44, 64, 86, 108 };
        private static readonly int[] Blok = { 1, 1, 1, 2, 2, 4 };
        private static readonly int[] Ek = { 10, 16, 26, 18, 24, 16 };

        // true: koyu kare. Dizin [x, y].
        public static bool[,] Uret(string metin)
        {
            byte[] bayt = Encoding.UTF8.GetBytes(metin);
            int surum = 0;
            while (surum < Veri.Length && bayt.Length > Veri[surum] - 2) surum++;
            if (surum == Veri.Length) throw new ArgumentException("Adres QR kod için çok uzun.");

            byte[] sozcukler = Sozcukler(bayt, surum);
            int boy = 21 + 4 * surum;
            var kare = new bool[boy, boy];
            var sabit = new bool[boy, boy];
            void Koy(int x, int y, bool koyu) { kare[x, y] = koyu; sabit[x, y] = true; }

            for (int i = 0; i < boy; i++) { Koy(6, i, i % 2 == 0); Koy(i, 6, i % 2 == 0); }
            foreach (var (mx, my) in new[] { (3, 3), (boy - 4, 3), (3, boy - 4) })
                for (int dy = -4; dy <= 4; dy++)
                    for (int dx = -4; dx <= 4; dx++)
                    {
                        int x = mx + dx, y = my + dy, uzak = Math.Max(Math.Abs(dx), Math.Abs(dy));
                        if (x >= 0 && x < boy && y >= 0 && y < boy) Koy(x, y, uzak != 2 && uzak != 4);
                    }
            if (surum > 0)
                for (int dy = -2; dy <= 2; dy++)
                    for (int dx = -2; dx <= 2; dx++)
                        Koy(boy - 7 + dx, boy - 7 + dy, Math.Max(Math.Abs(dx), Math.Abs(dy)) != 1);
            BicimYaz(Koy, boy, 0);

            // Veri, sağ alttan başlayarak iki sütunluk şeritler halinde yerleşir.
            int bit = 0;
            for (int sag = boy - 1; sag >= 1; sag -= 2)
            {
                if (sag == 6) sag = 5;
                for (int i = 0; i < boy; i++)
                    for (int j = 0; j < 2; j++)
                    {
                        int x = sag - j, y = ((sag + 1) & 2) == 0 ? boy - 1 - i : i;
                        if (sabit[x, y] || bit >= sozcukler.Length * 8) continue;
                        kare[x, y] = (sozcukler[bit >> 3] >> (7 - (bit & 7)) & 1) != 0;
                        bit++;
                    }
            }

            int enIyi = 0, enAz = int.MaxValue;
            for (int m = 0; m < 8; m++)
            {
                Maskele(kare, sabit, m);
                BicimYaz(Koy, boy, m);
                int ceza = Ceza(kare);
                if (ceza < enAz) { enAz = ceza; enIyi = m; }
                Maskele(kare, sabit, m);
            }
            Maskele(kare, sabit, enIyi);
            BicimYaz(Koy, boy, enIyi);
            return kare;
        }

        private static byte[] Sozcukler(byte[] bayt, int surum)
        {
            var bitler = new List<bool>();
            void Ekle(int deger, int adet) { for (int i = adet - 1; i >= 0; i--) bitler.Add((deger >> i & 1) != 0); }
            Ekle(4, 4);
            Ekle(bayt.Length, 8);
            foreach (byte b in bayt) Ekle(b, 8);
            Ekle(0, Math.Min(4, Veri[surum] * 8 - bitler.Count));
            while (bitler.Count % 8 != 0) bitler.Add(false);
            for (int dolgu = 0xEC; bitler.Count < Veri[surum] * 8; dolgu ^= 0xEC ^ 0x11) Ekle(dolgu, 8);

            var veri = new byte[Veri[surum]];
            for (int i = 0; i < bitler.Count; i++)
                if (bitler[i]) veri[i >> 3] |= (byte)(0x80 >> (i & 7));

            // Reed-Solomon bloklarını hesaplayıp sırayla harmanlar.
            int uzunluk = veri.Length / Blok[surum];
            byte[] bolen = Bolen(Ek[surum]);
            var sonuc = new List<byte>();
            var ekler = new byte[Blok[surum]][];
            for (int b = 0; b < Blok[surum]; b++)
            {
                var kalan = new byte[bolen.Length];
                for (int i = 0; i < uzunluk; i++)
                {
                    byte carpan = (byte)(veri[b * uzunluk + i] ^ kalan[0]);
                    Array.Copy(kalan, 1, kalan, 0, kalan.Length - 1);
                    kalan[kalan.Length - 1] = 0;
                    for (int j = 0; j < kalan.Length; j++) kalan[j] ^= Carp(bolen[j], carpan);
                }
                ekler[b] = kalan;
            }
            for (int i = 0; i < uzunluk; i++)
                for (int b = 0; b < Blok[surum]; b++) sonuc.Add(veri[b * uzunluk + i]);
            for (int i = 0; i < Ek[surum]; i++)
                for (int b = 0; b < Blok[surum]; b++) sonuc.Add(ekler[b][i]);
            return sonuc.ToArray();
        }

        private static byte[] Bolen(int derece)
        {
            var sonuc = new byte[derece];
            sonuc[derece - 1] = 1;
            byte kok = 1;
            for (int i = 0; i < derece; i++)
            {
                for (int j = 0; j < derece; j++)
                {
                    sonuc[j] = Carp(sonuc[j], kok);
                    if (j + 1 < derece) sonuc[j] ^= sonuc[j + 1];
                }
                kok = Carp(kok, 2);
            }
            return sonuc;
        }

        // GF(256) çarpımı
        private static byte Carp(byte x, byte y)
        {
            int z = 0;
            for (int i = 7; i >= 0; i--)
            {
                z = (z << 1) ^ ((z >> 7) * 0x11D);
                z ^= ((y >> i) & 1) * x;
            }
            return (byte)z;
        }

        // Hata düzeltme düzeyi (M) ve maske numarası, iki ayrı yere yazılır.
        private static void BicimYaz(Action<int, int, bool> koy, int boy, int maske)
        {
            int kalan = maske;
            for (int i = 0; i < 10; i++) kalan = (kalan << 1) ^ ((kalan >> 9) * 0x537);
            int deger = ((maske << 10) | kalan) ^ 0x5412;
            bool B(int i) => (deger >> i & 1) != 0;

            for (int i = 0; i <= 5; i++) koy(8, i, B(i));
            koy(8, 7, B(6));
            koy(8, 8, B(7));
            koy(7, 8, B(8));
            for (int i = 9; i < 15; i++) koy(14 - i, 8, B(i));
            for (int i = 0; i < 8; i++) koy(boy - 1 - i, 8, B(i));
            for (int i = 8; i < 15; i++) koy(8, boy - 15 + i, B(i));
            koy(8, boy - 8, true);
        }

        private static void Maskele(bool[,] kare, bool[,] sabit, int maske)
        {
            int boy = kare.GetLength(0);
            for (int y = 0; y < boy; y++)
                for (int x = 0; x < boy; x++)
                {
                    bool ters;
                    switch (maske)
                    {
                        case 0: ters = (x + y) % 2 == 0; break;
                        case 1: ters = y % 2 == 0; break;
                        case 2: ters = x % 3 == 0; break;
                        case 3: ters = (x + y) % 3 == 0; break;
                        case 4: ters = (x / 3 + y / 2) % 2 == 0; break;
                        case 5: ters = x * y % 2 + x * y % 3 == 0; break;
                        case 6: ters = (x * y % 2 + x * y % 3) % 2 == 0; break;
                        default: ters = ((x + y) % 2 + x * y % 3) % 2 == 0; break;
                    }
                    if (ters && !sabit[x, y]) kare[x, y] = !kare[x, y];
                }
        }

        // Okumayı zorlaştıran desenlere puan verir; en düşük puanlı maske seçilir.
        private static int Ceza(bool[,] kare)
        {
            int boy = kare.GetLength(0), ceza = 0, koyu = 0;
            for (int yon = 0; yon < 2; yon++)
                for (int a = 0; a < boy; a++)
                {
                    var satir = new StringBuilder("0000");
                    for (int b = 0; b < boy; b++) satir.Append((yon == 0 ? kare[b, a] : kare[a, b]) ? '1' : '0');
                    string s = satir.Append("0000").ToString();
                    for (int i = 4, seri = 1; i < 4 + boy; i++, seri++)
                        if (i == 3 + boy || s[i] != s[i + 1])
                        {
                            if (seri >= 5) ceza += seri - 2;
                            seri = 0;
                        }
                    for (int i = 0; i + 11 <= s.Length; i++)
                        if (string.CompareOrdinal(s, i, "10111010000", 0, 11) == 0
                            || string.CompareOrdinal(s, i, "00001011101", 0, 11) == 0) ceza += 40;
                }
            for (int y = 0; y < boy; y++)
                for (int x = 0; x < boy; x++)
                {
                    if (kare[x, y]) koyu++;
                    if (x + 1 < boy && y + 1 < boy && kare[x, y] == kare[x + 1, y]
                        && kare[x, y] == kare[x, y + 1] && kare[x, y] == kare[x + 1, y + 1]) ceza += 3;
                }
            return ceza + Math.Abs(koyu * 100 / (boy * boy) - 50) / 5 * 10;
        }
    }
}
