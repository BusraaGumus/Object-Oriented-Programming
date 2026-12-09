namespace AracKiralama
{
    public abstract class Arac
    {
        public string Marka { get; }
        public string Model { get; }
        public string Renk { get; }
        public int UretimYili { get; }
        public decimal GunlukUcret { get; }

        protected Arac(string marka, string model, string renk, int uretimYili, decimal gunlukUcret)
        {
            this.Marka = marka;
            this.Model = model;
            this.Renk = renk;
            this.UretimYili = uretimYili;
            this.GunlukUcret = gunlukUcret;
        }

        public string AracBilgiGetir() => $"{UretimYili} {Marka} {Model} · {Renk}";
    }
}