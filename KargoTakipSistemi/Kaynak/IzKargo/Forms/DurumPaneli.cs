using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using IzKargo.Data;
using IzKargo.Models;

namespace IzKargo.Forms
{
    // Sıradaki adımı gösterir ve uygular: gerekiyorsa kurye seçilir, not yazılır.
    [System.ComponentModel.DesignerCategory("Code")]
    internal sealed class DurumPaneli : TableLayoutPanel
    {
        private readonly Label baslik = TemelForm.Yazi("", 13, Tema.Dar, Tema.Gece);
        private readonly Label aciklama = TemelForm.Yazi("", 9.5f);
        private readonly ComboBox kurye = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList, Anchor = AnchorStyles.Left | AnchorStyles.Right,
            Font = Tema.Yazi(Tema.Govde, 10.5f), AccessibleName = "Kurye"
        };
        private readonly TextBox not = new TextBox
        {
            MaxLength = 200, Anchor = AnchorStyles.Left | AnchorStyles.Right, Font = Tema.Yazi(Tema.Govde, 10.5f),
            BorderStyle = BorderStyle.FixedSingle, AccessibleName = "Açıklama"
        };
        private readonly Dugme uygula;
        private List<Kurye> kuryeler = new List<Kurye>();
        private Gonderi gonderi;

        public event Action Degisti;

        public DurumPaneli()
        {
            Dock = DockStyle.Fill;
            Margin = Padding.Empty;
            Padding = new Padding(16, 8, 16, 8);
            BackColor = Tema.Beyaz;
            ColumnCount = 3;
            RowCount = 3;
            ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));
            ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58));
            ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 172));
            RowStyles.Add(new RowStyle(SizeType.Absolute, 26));
            RowStyles.Add(new RowStyle(SizeType.Absolute, 22));
            RowStyles.Add(new RowStyle(SizeType.Absolute, 42));

            uygula = new Dugme("İlerlet", 164, Stil.Ana, Uygula, Simge.Ok) { Margin = Padding.Empty, Anchor = AnchorStyles.Right };
            Controls.Add(baslik, 0, 0);
            Controls.Add(aciklama, 0, 1);
            Controls.Add(kurye, 0, 2);
            Controls.Add(not, 1, 2);
            Controls.Add(uygula, 2, 2);
            SetColumnSpan(baslik, 3);
            SetColumnSpan(aciklama, 3);
            not.HandleCreated += (s, e) => GonderiListeFormu.IpucuYaz(not, "Açıklama (isteğe bağlı)");
            Goster(null, kuryeler);
        }

        public void Goster(Gonderi g, List<Kurye> tumKuryeler)
        {
            gonderi = g;
            kuryeler = tumKuryeler;
            string hedef = g?.SonrakiDurum;
            bool yolaCikacak = hedef == Gonderi.Yolda;

            kurye.Items.Clear();
            if (yolaCikacak) kurye.Items.AddRange(kuryeler.Where(k => k.SubeId == g.Varis.Id).ToArray<object>());
            if (kurye.Items.Count > 0) kurye.SelectedIndex = 0;
            kurye.Visible = yolaCikacak;
            not.Visible = uygula.Visible = hedef != null;
            not.Clear();

            baslik.Text = g == null ? "Durum değiştirmek için bir gönderi seçin"
                : hedef == null ? g.TakipNo + " teslim edildi" : g.TakipNo + ":  " + g.Durum + " → " + hedef;
            aciklama.Text = g == null ? "" : hedef == null ? "Bu gönderinin geçmişi kapandı."
                : !yolaCikacak ? "Teslimat " + g.Varis.SubeAdi + " şubesinde kaydedilir."
                : kurye.Items.Count == 0 ? g.Varis.SubeAdi + " şubesinde kurye yok. Şubeler ekranından ekleyin."
                : "Teslim edecek kuryeyi seçin (" + g.Varis.SubeAdi + ").";
            uygula.Text = hedef == Gonderi.Yolda ? "Yola çıkar" : "Teslim et";
            uygula.Enabled = !yolaCikacak || kurye.Items.Count > 0;
        }

        private void Uygula()
        {
            if (gonderi?.SonrakiDurum == null) return;
            try
            {
                Cursor = Cursors.WaitCursor;
                VeriTabani.DurumIlerlet(gonderi, kurye.SelectedItem as Kurye, not.Text);
            }
            catch (Exception hata) when (hata is ArgumentException || hata is InvalidOperationException
                || hata is System.Data.SqlClient.SqlException)
            {
                MessageBox.Show(FindForm()?.TopLevelControl, hata.Message, "Durum değiştirilemedi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            finally
            {
                Cursor = Cursors.Default;
            }
            Degisti?.Invoke();
        }
    }
}
