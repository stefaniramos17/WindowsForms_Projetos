namespace WindowsForms_4
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            textBox1 = new TextBox();
            textBox_nome = new TextBox();
            label1 = new Label();
            label2 = new Label();
            comboBox_destino = new ComboBox();
            label3 = new Label();
            button_confirmar = new Button();
            dateTime = new DateTimePicker();
            button_limpar = new Button();
            button_calcular = new Button();
            button_sair = new Button();
            groupBox1 = new GroupBox();
            radioButton_onibus = new RadioButton();
            radioButton_aviao = new RadioButton();
            groupBox2 = new GroupBox();
            label_valorTotal = new Label();
            label_gastoDestino = new Label();
            label_gastoTransporte = new Label();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.SteelBlue;
            textBox1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBox1.ForeColor = SystemColors.ControlLightLight;
            textBox1.Location = new Point(-2, -2);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(525, 29);
            textBox1.TabIndex = 1;
            textBox1.Text = "Reserva de Passagem";
            textBox1.TextAlign = HorizontalAlignment.Center;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // textBox_nome
            // 
            textBox_nome.Location = new Point(73, 43);
            textBox_nome.Name = "textBox_nome";
            textBox_nome.Size = new Size(278, 23);
            textBox_nome.TabIndex = 2;
            textBox_nome.TextChanged += textBox2_TextChanged;
            textBox_nome.Leave += textBox_nome_Leave;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(10, 46);
            label1.Name = "label1";
            label1.Size = new Size(44, 15);
            label1.TabIndex = 3;
            label1.Text = "Nome:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(10, 80);
            label2.Name = "label2";
            label2.Size = new Size(53, 15);
            label2.TabIndex = 4;
            label2.Text = "Destino:";
            label2.Click += label2_Click;
            // 
            // comboBox_destino
            // 
            comboBox_destino.FormattingEnabled = true;
            comboBox_destino.Items.AddRange(new object[] { "São Paulo", "Minas Gerais" });
            comboBox_destino.Location = new Point(73, 77);
            comboBox_destino.Name = "comboBox_destino";
            comboBox_destino.Size = new Size(121, 23);
            comboBox_destino.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(10, 110);
            label3.Name = "label3";
            label3.Size = new Size(36, 15);
            label3.TabIndex = 6;
            label3.Text = "Data:";
            // 
            // button_confirmar
            // 
            button_confirmar.BackColor = Color.SteelBlue;
            button_confirmar.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button_confirmar.ForeColor = SystemColors.ControlLightLight;
            button_confirmar.Location = new Point(357, 43);
            button_confirmar.Name = "button_confirmar";
            button_confirmar.Size = new Size(76, 42);
            button_confirmar.TabIndex = 8;
            button_confirmar.Text = "Confirmar";
            button_confirmar.UseVisualStyleBackColor = false;
            button_confirmar.Click += button1_Click;
            // 
            // dateTime
            // 
            dateTime.Format = DateTimePickerFormat.Short;
            dateTime.Location = new Point(73, 110);
            dateTime.Name = "dateTime";
            dateTime.Size = new Size(121, 23);
            dateTime.TabIndex = 9;
            // 
            // button_limpar
            // 
            button_limpar.BackColor = SystemColors.ControlLightLight;
            button_limpar.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button_limpar.ForeColor = SystemColors.ActiveCaptionText;
            button_limpar.Location = new Point(439, 43);
            button_limpar.Name = "button_limpar";
            button_limpar.Size = new Size(73, 42);
            button_limpar.TabIndex = 10;
            button_limpar.Text = "Limpar";
            button_limpar.UseVisualStyleBackColor = false;
            button_limpar.Click += button_limpar_Click;
            // 
            // button_calcular
            // 
            button_calcular.BackColor = SystemColors.ControlLightLight;
            button_calcular.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button_calcular.ForeColor = SystemColors.ActiveCaptionText;
            button_calcular.Location = new Point(357, 91);
            button_calcular.Name = "button_calcular";
            button_calcular.Size = new Size(72, 39);
            button_calcular.TabIndex = 11;
            button_calcular.Text = "Calcular";
            button_calcular.UseVisualStyleBackColor = false;
            button_calcular.Click += button_calcular_Click;
            // 
            // button_sair
            // 
            button_sair.BackColor = SystemColors.ControlLightLight;
            button_sair.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button_sair.ForeColor = SystemColors.ActiveCaptionText;
            button_sair.Location = new Point(439, 91);
            button_sair.Name = "button_sair";
            button_sair.Size = new Size(73, 40);
            button_sair.TabIndex = 12;
            button_sair.Text = "Sair";
            button_sair.UseVisualStyleBackColor = false;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(radioButton_onibus);
            groupBox1.Controls.Add(radioButton_aviao);
            groupBox1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(200, 72);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(151, 61);
            groupBox1.TabIndex = 13;
            groupBox1.TabStop = false;
            groupBox1.Text = "Meios de Transportes";
            // 
            // radioButton_onibus
            // 
            radioButton_onibus.AutoSize = true;
            radioButton_onibus.Location = new Point(76, 27);
            radioButton_onibus.Name = "radioButton_onibus";
            radioButton_onibus.Size = new Size(63, 19);
            radioButton_onibus.TabIndex = 14;
            radioButton_onibus.TabStop = true;
            radioButton_onibus.Text = "Ônibus";
            radioButton_onibus.UseVisualStyleBackColor = true;
            // 
            // radioButton_aviao
            // 
            radioButton_aviao.AutoSize = true;
            radioButton_aviao.Location = new Point(13, 27);
            radioButton_aviao.Name = "radioButton_aviao";
            radioButton_aviao.Size = new Size(56, 19);
            radioButton_aviao.TabIndex = 14;
            radioButton_aviao.TabStop = true;
            radioButton_aviao.Text = "Avião";
            radioButton_aviao.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(label_valorTotal);
            groupBox2.Controls.Add(label_gastoDestino);
            groupBox2.Controls.Add(label_gastoTransporte);
            groupBox2.Controls.Add(label9);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(label4);
            groupBox2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox2.Location = new Point(73, 139);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(439, 90);
            groupBox2.TabIndex = 14;
            groupBox2.TabStop = false;
            groupBox2.Text = "Valores do Pacote";
            // 
            // label_valorTotal
            // 
            label_valorTotal.AutoSize = true;
            label_valorTotal.Location = new Point(322, 56);
            label_valorTotal.Name = "label_valorTotal";
            label_valorTotal.Size = new Size(38, 15);
            label_valorTotal.TabIndex = 8;
            label_valorTotal.Text = "00,00";
            // 
            // label_gastoDestino
            // 
            label_gastoDestino.AutoSize = true;
            label_gastoDestino.Location = new Point(168, 56);
            label_gastoDestino.Name = "label_gastoDestino";
            label_gastoDestino.Size = new Size(38, 15);
            label_gastoDestino.TabIndex = 7;
            label_gastoDestino.Text = "00,00";
            // 
            // label_gastoTransporte
            // 
            label_gastoTransporte.AutoSize = true;
            label_gastoTransporte.Location = new Point(32, 56);
            label_gastoTransporte.Name = "label_gastoTransporte";
            label_gastoTransporte.Size = new Size(38, 15);
            label_gastoTransporte.TabIndex = 6;
            label_gastoTransporte.Text = "00,00";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(288, 57);
            label9.Name = "label9";
            label9.Size = new Size(22, 15);
            label9.TabIndex = 5;
            label9.Text = "R$";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(140, 57);
            label8.Name = "label8";
            label8.Size = new Size(22, 15);
            label8.TabIndex = 4;
            label8.Text = "R$";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(6, 57);
            label7.Name = "label7";
            label7.Size = new Size(22, 15);
            label7.TabIndex = 3;
            label7.Text = "R$";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semilight", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(288, 29);
            label6.Name = "label6";
            label6.Size = new Size(61, 15);
            label6.TabIndex = 2;
            label6.Text = "Valor Total";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semilight", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(140, 29);
            label5.Name = "label5";
            label5.Size = new Size(105, 15);
            label5.TabIndex = 1;
            label5.Text = "Gasto com Destino";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semilight", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(6, 29);
            label4.Name = "label4";
            label4.Size = new Size(95, 15);
            label4.TabIndex = 0;
            label4.Text = "Gasto Transporte";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(520, 242);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(button_sair);
            Controls.Add(button_calcular);
            Controls.Add(button_limpar);
            Controls.Add(dateTime);
            Controls.Add(button_confirmar);
            Controls.Add(label3);
            Controls.Add(comboBox_destino);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(textBox_nome);
            Controls.Add(textBox1);
            Name = "Form1";
            Padding = new Padding(100, 6, 100, 0);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox textBox1;
        private TextBox textBox_nome;
        private Label label1;
        private Label label2;
        private ComboBox comboBox_destino;
        private Label label3;
        private Button button_confirmar;
        private DateTimePicker dateTime;
        private Button button_limpar;
        private Button button_calcular;
        private Button button_sair;
        private GroupBox groupBox1;
        private RadioButton radioButton_onibus;
        private RadioButton radioButton_aviao;
        private GroupBox groupBox2;
        private Label label5;
        private Label label4;
        private Label label_valorTotal;
        private Label label_gastoDestino;
        private Label label_gastoTransporte;
        private Label label9;
        private Label label8;
        private Label label7;
        private Label label6;
    }
}
