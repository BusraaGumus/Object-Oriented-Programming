using System.Diagnostics.Eventing.Reader;

namespace richtextBox_1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // textBox1.Text= richTextBox1.Lines.Count().ToString();
            richTextBox1.SelectionBackColor = Color.Pink;
            richTextBox1.SelectionColor = Color.YellowGreen;

            //richTextBox1.AppendText("\n" + textBox1.Text);
            richTextBox1.Font = new Font("Consolas", 8f, FontStyle.Bold);
            //textBox1.Text = richTextBox1.Find("sa").ToString();
            //textBox1.Text = richTextBox1.Size.Height.ToString();
            //textBox1.Text = richTextBox1.Text;
            //textBox1.Text = richTextBox1.SelectedText.Count().ToString();
            //textBox1.Text = richTextBox1.SelectedText.Insert(3, " Büşra");
            //textBox1.Text = richTextBox1.SelectedText.IndexOf('a').ToString();
            //textBox1.Text = richTextBox1.SelectedText.Replace('a', 'e');
            //textBox1.Text = richTextBox1.SelectedText.Remove(4);
            //textBox1.Text = richTextBox1.SelectedText.Remove(4, 4);

            richTextBox1.Select(0, richTextBox1.Lines[0].Length);
            //richTextBox1.SelectionBackColor = Color.Red;

            int index = 0;
            while ((index = richTextBox1.Find("sa", index, RichTextBoxFinds.None)) != -1)
            {
                richTextBox1.SelectionBackColor = Color.Yellow;
                index += 2; // Aranan kelimenin uzunluğu ("sa" = 2)
                if (index == 6)
                {
                    break;
                }
            }



        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {
        }
    }
}
