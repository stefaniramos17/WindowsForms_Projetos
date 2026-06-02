namespace WindowsForms_3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {
            double altura, peso, imc;

            peso = Convert.ToDouble(textBox_peso.Text);
            altura = Convert.ToDouble(textBox_altura.Text);

            imc = peso / (altura * altura);

            label_res_imc.Text = imc.ToString("F2");

            if (imc < 19)
            {
                label_res_situacao.Text = "Abaixo do Peso";
            }
            else if (imc >= 19 && imc < 25)
            {
                label_res_situacao.Text = "Peso ideal";
            }
            else
            {
                label_res_situacao.Text = "Acima do peso";
            }

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Deseja sair?", 
                "Confirmaçaõ",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2) == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}
