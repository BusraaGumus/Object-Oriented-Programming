using System;

namespace IzKargo.Models
{
    // Türk lirası tutarı. Her zaman kuruşa yuvarlanır.
    public sealed class Ucret
    {
        public static readonly Ucret Sifir = new Ucret(0m);

        public decimal Tutar { get; }

        public Ucret(decimal tutar)
        {
            if (tutar < 0) throw new ArgumentException("Ücret eksi olamaz.");
            Tutar = Math.Round(tutar, 2, MidpointRounding.AwayFromZero);
        }

        public static Ucret operator +(Ucret a, Ucret b) => new Ucret(a.Tutar + b.Tutar);
        // Birim ücret × miktar (kg veya desi)
        public static Ucret operator *(Ucret birim, decimal carpan) => new Ucret(birim.Tutar * carpan);

        public override string ToString() => Tutar.ToString("N2") + " TL";
    }
}
