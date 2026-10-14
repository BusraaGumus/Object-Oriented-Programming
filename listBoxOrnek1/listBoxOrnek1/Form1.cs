namespace listboxornek1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string cumle = "Marmara Üniversitesi Yapay Zeka Operatörlüğü";
            textBox1.Text = cumle;
            listBox1.Items.Add(cumle.Substring(4));     //4. indexden sonrasını yazar.
            listBox1.Items.Add(cumle.Substring(8, 12)); // 8. indexden başlayarak 12 karakteri alır.
            listBox1.Items.Add(cumle.Trim());      // metinin sağ ve solundaki boşlukları siler(başlangıç bitişteki). Metin arası boşluklara dokunmaz.
            listBox1.Items.Add(cumle.TrimStart()); // metinin başındaki boşlukları siler metin arası boşluklara dokunmaz.
            listBox1.Items.Add(cumle.IndexOf('ü')); // 'ü' ile başlayan kelimenin indexini verir. büyük-küçük harf hassasiyeti vardır.
            listBox1.Items.Add(cumle.IndexOf("Üniversitesi")); // metinde "Üniversitesi" kelimesini arar ve ilk harfinin indexini yazdırır. 
            listBox1.Items.Add(cumle.ToLower());    // küçük harfe çevirir
            listBox1.Items.Add(cumle.ToUpper());    // büyük harfe çevirir
            listBox1.Items.Add(cumle.Remove(5));    // 5. indexden sonrasını siler.
            listBox1.Items.Add(cumle.Remove(5, 4)); // 5. indexden sonraki 4 karakteri siler.
            listBox1.Items.Add(cumle.Replace('a', 'z')); // harf değişikliği
            listBox1.Items.Add(cumle.Insert(10, "Fatih")); //10. indexden sonra "Fatih" metinini ekler.
            listBox1.Items.Add(cumle.Length);

        }

        private void button2_Click(object sender, EventArgs e)
        {
            /* string cumle = "marmara üniversitesi yapay zeka operatörlüğü";
            textBox1.Text = cumle;

            while (cumle.IndexOf(' ') != -1) //
            {
                int bosluk = cumle.IndexOf(' ');

                if (bosluk + 1 < cumle.Length)
                {
                    char BuyukHarf = char.ToUpper(cumle[bosluk + 1]);
                    cumle = cumle.Substring(0, bosluk + 1) + BuyukHarf + cumle.Substring(bosluk + 2);
                }
                cumle = cumle.Remove(bosluk, 1);
            }

            cumle = char.ToUpper(cumle[0]) + cumle.Substring(1);
            textBox2.Text = cumle;
            */

            textBox2.Clear();
            string[] kelime = textBox1.Text.Split(' ');

            for (int i = 0; i < kelime.Length; i++)
            {
                string ilkkKelime = kelime[i].Substring(0, 1).ToUpper();
                string gerisi = kelime[i].Substring(1, kelime[i].Length - 1);
                textBox2.Text += ilkkKelime + gerisi;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            listBox2.Items.Clear();

            // Kelimelere ayırır, uzunluğa göre sıralar (en kısadan en uzuna) ve listbox'a ekler
            foreach (var kelime in textBox3.Text.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).OrderBy(k => k.Length))
            {
                listBox2.Items.Add(kelime); 
            }
        }
    }
}
