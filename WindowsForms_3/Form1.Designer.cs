namespace WindowsForms_3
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
            label1 = new Label();
            textBox_peso = new Label();
            textBox1 = new TextBox();
            textBox_altura = new Label();
            textBox2 = new TextBox();
            label_res_imc = new Label();
            label_situacao = new Label();
            label_res_situacao = new Label();
            label_res_sis = new Label();
            button1 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Swis721 Blk BT", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(39, 38);
            label1.Name = "label1";
            label1.Size = new Size(260, 32);
            label1.TabIndex = 0;
            label1.Text = "Calculadora IMC";
            // 
            // textBox_peso
            // 
            textBox_peso.AutoSize = true;
            textBox_peso.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBox_peso.Location = new Point(137, 94);
            textBox_peso.Name = "textBox_peso";
            textBox_peso.Size = new Size(42, 20);
            textBox_peso.TabIndex = 1;
            textBox_peso.Text = "Peso";
            textBox_peso.Click += label2_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(112, 117);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(100, 23);
            textBox1.TabIndex = 2;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // textBox_altura
            // 
            textBox_altura.AutoSize = true;
            textBox_altura.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBox_altura.Location = new Point(138, 165);
            textBox_altura.Name = "textBox_altura";
            textBox_altura.Size = new Size(53, 20);
            textBox_altura.TabIndex = 3;
            textBox_altura.Text = "Altura";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(112, 197);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(100, 23);
            textBox2.TabIndex = 4;
            textBox2.TextChanged += textBox2_TextChanged;
            // 
            // label_res_imc
            // 
            label_res_imc.AutoSize = true;
            label_res_imc.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label_res_imc.Location = new Point(142, 237);
            label_res_imc.Name = "label_res_imc";
            label_res_imc.Size = new Size(37, 20);
            label_res_imc.TabIndex = 5;
            label_res_imc.Text = "IMC";
            label_res_imc.Click += label4_Click;
            // 
            // label_situacao
            // 
            label_situacao.AutoSize = true;
            label_situacao.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label_situacao.Location = new Point(123, 303);
            label_situacao.Name = "label_situacao";
            label_situacao.Size = new Size(68, 20);
            label_situacao.TabIndex = 7;
            label_situacao.Text = "Situação";
            label_situacao.Click += label6_Click;
            // 
            // label_res_situacao
            // 
            label_res_situacao.AutoSize = true;
            label_res_situacao.BackColor = SystemColors.ButtonHighlight;
            label_res_situacao.Location = new Point(123, 270);
            label_res_situacao.Name = "label_res_situacao";
            label_res_situacao.Size = new Size(68, 15);
            label_res_situacao.TabIndex = 10;
            label_res_situacao.Text = "Resultado...";
            label_res_situacao.Click += label5_Click;
            // 
            // label_res_sis
            // 
            label_res_sis.AutoSize = true;
            label_res_sis.BackColor = SystemColors.ButtonHighlight;
            label_res_sis.Location = new Point(123, 332);
            label_res_sis.Name = "label_res_sis";
            label_res_sis.Size = new Size(68, 15);
            label_res_sis.TabIndex = 11;
            label_res_sis.Text = "Resultado...";
            label_res_sis.Click += label7_Click;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(104, 392);
            button1.Name = "button1";
            button1.Size = new Size(108, 29);
            button1.TabIndex = 12;
            button1.Text = "SAIR";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.AppWorkspace;
            ClientSize = new Size(338, 510);
            Controls.Add(button1);
            Controls.Add(label_res_sis);
            Controls.Add(label_res_situacao);
            Controls.Add(label_situacao);
            Controls.Add(label_res_imc);
            Controls.Add(textBox2);
            Controls.Add(textBox_altura);
            Controls.Add(textBox1);
            Controls.Add(textBox_peso);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label textBox_peso;
        private TextBox textBox1;
        private Label textBox_altura;
        private TextBox textBox2;
        private Label label_res_imc;
        private Label label_situacao;
        private Label label_res_situacao;
        private Label label_res_sis;
        private Button button1;
    }
}
