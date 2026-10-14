namespace Ornek
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(listBox1.Items.Count==0)
            {
                MessageBox.Show(" Liste Boşken İşlem Yapamazsın");
                return;
            }

            int UzunKelime = 0; // i. indexteki kelimenin harf sayısının karşılaştırılıcağı değişken
            int UzunKelimeIndex = 0; // istenilen kelime bulunduğunda onun indexini tutacak değişken

            for (int i=0; i< listBox1.Items.Count; i++)
            {
                int harfAdeti = listBox1.Items[i].ToString().Length; //listenin i. indexindeki kelimenin harf sayısını buluyoruz

                if ( harfAdeti>UzunKelime)
                {
                    UzunKelime = harfAdeti;
                    UzunKelimeIndex = i;
                }
            }
            
            listBox1.SelectedIndex = UzunKelimeIndex;

        }
    }
}
