namespace dateTimeOrnek1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            string tarih = "";
            tarih = DateTime.Today.ToString();
            listBox1.Items.Add(tarih);
            tarih = DateTime.Now.ToString();
            listBox1.Items.Add(tarih); // anlık tarihi alıp yazdırdık
            tarih = DateTime.Today.Year.ToString();
            listBox1.Items.Add(tarih);
            tarih = DateTime.Today.Month.ToString();
            listBox1.Items.Add(tarih);
            tarih = DateTime.Today.Day.ToString();
            listBox1.Items.Add(tarih);
            tarih = DateTime.Today.Hour.ToString();
            listBox1.Items.Add(tarih);
            tarih = DateTime.Now.Hour.ToString();
            listBox1.Items.Add(tarih);
            tarih = DateTime.Today.AddDays(12).ToString();
            listBox1.Items.Add(tarih);
            DateTime dt = new DateTime();
            DateTime dt1 = new DateTime(1998, 2, 8);
            //textBox1.Text = dateTimePicker1.Value.AddDays(12).ToString(); // 12 gün sonrasını detaylı şekilde textboxa yazdırır
            textBox1.Text = dateTimePicker1.Value.ToString();
            textBox1.Text = dateTimePicker1.Value.DayOfWeek.ToString();
            TimeSpan fark = dateTimePicker2.Value - dateTimePicker4.Value;
        }
    }
}
