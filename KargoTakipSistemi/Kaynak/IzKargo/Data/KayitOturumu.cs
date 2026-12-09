using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;

namespace IzKargo.Data
{
    // Bir kayıt işleminin bağlantısını ve işlemini (transaction) taşır.
    // Kapanırken onaylanmamış değişiklikleri geri alır, bağlantıyı bırakır ve günlüğe yazar.
    public sealed class KayitOturumu : IDisposable
    {
        public static readonly string GunlukYolu = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "islem.log");

        private readonly string islemAdi;
        private SqlConnection baglanti;
        private SqlTransaction islem;
        private bool onaylandi;
        private bool kapandi;

        public KayitOturumu(SqlConnection acikBaglanti, string islemAdi)
        {
            this.islemAdi = islemAdi;
            baglanti = acikBaglanti;
            islem = baglanti.BeginTransaction();
        }

        public SqlCommand Komut(string sql, params SqlParameter[] parametreler)
        {
            if (kapandi) throw new ObjectDisposedException(nameof(KayitOturumu));
            var komut = new SqlCommand(sql, baglanti, islem);
            komut.Parameters.AddRange(parametreler);
            return komut;
        }

        public object Calistir(string sql, params SqlParameter[] parametreler)
        {
            using (var komut = Komut(sql, parametreler))
                return komut.ExecuteScalar();
        }

        public void Onayla()
        {
            islem.Commit();
            onaylandi = true;
        }

        public void Dispose()
        {
            Kapat(true);
            GC.SuppressFinalize(this);
        }

        // Dispose unutulursa en azından günlüğe iz düşer.
        ~KayitOturumu() => Kapat(false);

        private void Kapat(bool elle)
        {
            if (kapandi) return;
            kapandi = true;
            if (elle)
            {
                // Commit edilmemiş işlem Dispose ile geri alınır.
                islem?.Dispose();
                baglanti?.Dispose();
                islem = null;
                baglanti = null;
            }
            Yaz(islemAdi + " | " + (!elle ? "KAPATILMADI" : onaylandi ? "kaydedildi" : "geri alındı"));
        }

        // Günlük yazılamaması asıl işlemi bozmamalıdır.
        private static void Yaz(string satir)
        {
            try
            {
                File.AppendAllText(GunlukYolu, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " | " + satir + Environment.NewLine);
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
    }
}
