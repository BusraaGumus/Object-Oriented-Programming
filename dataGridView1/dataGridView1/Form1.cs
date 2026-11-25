using System.Text;

namespace dataGridView1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dataGridView1.Size = new Size(530, 300);

            dataGridView1.Columns.Add("adi", "Adı");
            dataGridView1.Columns.Add("soyadi", "Soyadı");
            dataGridView1.Columns.Add("tel", "Tel");

            dataGridView1.Columns["adi"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridView1.Rows.Add("Büşra", "Gümüş", "123456789");
            dataGridView1.Rows.Add("Gökay", "Durky", "123321123");
            dataGridView1.Rows.Add("Sümeyye", "Taşar", "123422234");
            //3 sütuna 4 veri eklemeye çalışırsan hata vermiyor.
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //Seçili Satırı SİL butonu
            dataGridView1.Rows.Remove(dataGridView1.CurrentRow);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //Seçili Hücreyi SİL butonu
            dataGridView1.CurrentCell.Value =string.Empty;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Add(textBox2.Text, textBox3.Text, textBoxTEL.Text);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            //textBoxa girilen index satırını SİL butonu
            dataGridView1.Rows.RemoveAt(Convert.ToInt32(textBox1.Text));
        }

        private void button5_Click(object sender, EventArgs e)
        {
            //Seçili Hücre Bilgisini Göster butonu
            MessageBox.Show(dataGridView1.CurrentCell.Value.ToString());
        }

        private void button6_Click(object sender, EventArgs e)
        {
            //Seçili Satır Bilgisini Göster butonu
            StringBuilder str = new StringBuilder();
            for(int i=0; i<dataGridView1.ColumnCount; i++)
            {
                str.Append(dataGridView1.Rows[dataGridView1.CurrentRow.Index].Cells[i].Value.ToString() + " ");
                str.Append(" ");
            }
            MessageBox.Show(str.ToString());

        }
    }
}
