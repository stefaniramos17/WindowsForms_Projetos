namespace WindowsForms_4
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

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button_limpar_Click(object sender, EventArgs e)
        {
            // Limpar 

            // textBox_nome.Clear();
            textBox_nome.Text = "";
            radioButton_aviao.Checked = false;
            radioButton_onibus.Checked = false;
            comboBox_destino.Text = "";
            dateTime.Value = DateTime.Now;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.ClientSize = new System.Drawing.Size(536, 281);
            groupBox2.Visible = false;
        }

        private void button_calcular_Click(object sender, EventArgs e)
        {
            double gastoDestino, gastoTransporte, valorTotal;

            // Destino
            switch (comboBox_destino.Text.ToUpper())
            {
                case "SP":
                    gastoDestino = 100;
                    break;
                case "RJ":
                    gastoDestino = 1500;
                    break;
                case "SC":
                    gastoDestino = 2000;
                    break;
                case "MG":
                    gastoDestino = 2500;
                    break;
                default:
                    gastoDestino = 0;
                    break;
            }

            // Meio de transporte
            if (radioButton_aviao.Checked == true)
            {
                gastoTransporte = 1000;
            }
            else
            {
                gastoTransporte = 100;
            }
            // Valor Total
            valorTotal = gastoTransporte + gastoDestino;

            //Redimensionamento
            this.ClientSize = new System.Drawing.Size(536, 281);
            groupBox2.Visible = true;

            // Exibir
            label_gastoDestino.Text = gastoDestino.ToString();
            label_gastoTransporte.Text = gastoTransporte.ToString();
            label_valorTotal.Text = valorTotal.ToString();

        }

        private void textBox_nome_Leave(object sender, EventArgs e)
        {
            textBox_nome.Text = textBox_nome.Text.ToUpper();
        }
    }
}
