namespace WindowsForms_2
{
    public partial class label_nome : Form
    {
        public label_nome()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            //MessageBox.Show($"Olá {textBox_nome.Text}");

            string name = textBox_nome.Text;
            MessageBox.Show($"Olá {name}", "Saudação!", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation);

        }
    }
}
