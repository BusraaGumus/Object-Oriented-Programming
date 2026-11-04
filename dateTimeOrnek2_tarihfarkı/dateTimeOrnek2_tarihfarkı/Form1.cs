namespace dateTimeOrnek2_tarihfarkı
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            TimeSpan gunfarki = DateTime.Today - dateTimePicker1.Value;
            int fark = gunfarki.Days;
            int yil = fark / 365;
            int gun = fark % 365;

            textBox1.Text = yil.ToString() + " yıl " + gun.ToString() + " gün";
        }
    }
}
