using System;

namespace IzKargo.Models
{
    // Kilogram cinsinden ağırlık. Değeri değişmez; işlemler yeni nesne üretir.
    public sealed class Agirlik : IEquatable<Agirlik>
    {
        public static readonly Agirlik Sifir = new Agirlik(0m);

        public decimal Kg { get; }

        public Agirlik(decimal kg)
        {
            if (kg < 0) throw new ArgumentException("Ağırlık eksi olamaz.");
            Kg = kg;
        }

        public static Agirlik operator +(Agirlik a, Agirlik b) => new Agirlik(a.Kg + b.Kg);
        // Sonuç eksiye düşerse kurucu ArgumentException atar.
        public static Agirlik operator -(Agirlik a, Agirlik b) => new Agirlik(a.Kg - b.Kg);
        public static bool operator <(Agirlik a, Agirlik b) => a.Kg < b.Kg;
        public static bool operator >(Agirlik a, Agirlik b) => a.Kg > b.Kg;

        public static bool operator ==(Agirlik a, Agirlik b) => ReferenceEquals(a, null) ? ReferenceEquals(b, null) : a.Equals(b);
        public static bool operator !=(Agirlik a, Agirlik b) => !(a == b);

        public bool Equals(Agirlik diger) => !ReferenceEquals(diger, null) && diger.Kg == Kg;
        public override bool Equals(object nesne) => Equals(nesne as Agirlik);
        public override int GetHashCode() => Kg.GetHashCode();
        public override string ToString() => Kg.ToString("0.###") + " kg";
    }
}
