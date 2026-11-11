namespace w7_DateTimeOrnekler2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            int baslangicYili = Convert.ToInt32(textBox1.Text);
            int bitisYili = Convert.ToInt32(textBox2.Text);

            for (int yil = baslangicYili; yil < bitisYili; yil++)
            {
                DateTime ilkgun = new DateTime(yil, 1, 1);
                if (ilkgun.DayOfWeek == DayOfWeek.Monday)
                {
                    listBox1.Items.Add(yil);
                }
            }
        }
        //doğruymuş kod

        private void button2_Click(object sender, EventArgs e)
        {
            // Kutuları temizle
            listBox2.Items.Clear();
            listBox3.Items.Clear();

            // Yılları kutulardan al
            int baslangicYili = Convert.ToInt32(textBox3.Text);
            int bitisYili = Convert.ToInt32(textBox4.Text);

            // Başlangıç ve bitiş tarihlerini oluştur (bitiş yılı son günü dahil)
            DateTime baslangic = new DateTime(baslangicYili, 1, 1);
            DateTime bitis = new DateTime(bitisYili, 12, 31);

            // İki tarih arasındaki pozitif toplam gün sayısını bul
            int toplamGun = (bitis - baslangic).Days;
            Random rnd = new Random();

            for (int i = 0; i < 10; i++)
            {
                // 0 ile toplamGun arasında rastgele sayı seç
                int eklenenGun = rnd.Next(0, toplamGun + 1);

                // Seçilen günü başlangıç tarihine ekleyerek yeni tarihi oluştur
                DateTime rastgeleTarih = baslangic.AddDays(eklenenGun);

                // 2. ListBox'a tarihi ekle (Örn: 10.10.1971)
                listBox2.Items.Add(rastgeleTarih.ToString("d.MM.yyyy"));

                // 3. ListBox'a gün adını ekle (Örn: Sunday)
                listBox3.Items.Add(rastgeleTarih.DayOfWeek.ToString());
            }
        }
    }
}
