using System.Drawing;

namespace IzKargo.Forms
{
    // Logo: ileri atılan üç iz ve ad
    [System.ComponentModel.DesignerCategory("Code")]
    internal sealed class Marka : CizimAlani
    {
        public Marka() { BackColor = Tema.Gece; }

        protected override void Ciz(Graphics g, float en, float boy)
        {
            using (var firca = new SolidBrush(Tema.Turuncu))
                for (int i = 0; i < 3; i++)
                {
                    float x = 16 + i * 3, y = 21 + i * 9;
                    g.FillPolygon(firca, new[] { new PointF(x, y + 6), new PointF(x + 5, y),
                        new PointF(x + 30 - i * 7, y), new PointF(x + 25 - i * 7, y + 6) });
                }
            Cizim.Yazi(g, "İZ KARGO", Tema.Dar, 24, Tema.Beyaz, new RectangleF(54, 15, 130, 30));
            Cizim.Yazi(g, "kargo takip", Tema.Govde, 10, Color.FromArgb(150, 180, 176), new RectangleF(56, 42, 120, 16));
        }
    }
}
