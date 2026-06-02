namespace WindowsForms_5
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
            button_somar = new Button();
            button_subtrair = new Button();
            button_dividir = new Button();
            button_multiplicar = new Button();
            label2 = new Label();
            textBox_valor1 = new TextBox();
            textBox_valor2 = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 44);
            label1.Name = "label1";
            label1.Size = new Size(77, 15);
            label1.TabIndex = 0;
            label1.Text = "Digite o valor";
            label1.Click += label1_Click;
            // 
            // button_somar
            // 
            button_somar.Location = new Point(37, 130);
            button_somar.Name = "button_somar";
            button_somar.Size = new Size(52, 23);
            button_somar.TabIndex = 1;
            button_somar.Text = "+";
            button_somar.UseVisualStyleBackColor = true;
            button_somar.Click += button_somar_Click;
            // 
            // button_subtrair
            // 
            button_subtrair.Location = new Point(95, 130);
            button_subtrair.Name = "button_subtrair";
            button_subtrair.Size = new Size(47, 23);
            button_subtrair.TabIndex = 2;
            button_subtrair.Text = "-";
            button_subtrair.UseVisualStyleBackColor = true;
            button_subtrair.Click += button2_Click;
            // 
            // button_dividir
            // 
            button_dividir.Location = new Point(151, 130);
            button_dividir.Name = "button_dividir";
            button_dividir.Size = new Size(45, 23);
            button_dividir.TabIndex = 3;
            button_dividir.Text = "/";
            button_dividir.UseVisualStyleBackColor = true;
            button_dividir.Click += button_dividir_Click;
            // 
            // button_multiplicar
            // 
            button_multiplicar.Location = new Point(202, 130);
            button_multiplicar.Name = "button_multiplicar";
            button_multiplicar.Size = new Size(46, 23);
            button_multiplicar.TabIndex = 4;
            button_multiplicar.Text = "*";
            button_multiplicar.UseVisualStyleBackColor = true;
            button_multiplicar.Click += button_multiplicar_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 80);
            label2.Name = "label2";
            label2.Size = new Size(99, 15);
            label2.TabIndex = 5;
            label2.Text = "Digite outro valor";
            label2.Click += label2_Click;
            // 
            // textBox_valor1
            // 
            textBox_valor1.Location = new Point(123, 36);
            textBox_valor1.Name = "textBox_valor1";
            textBox_valor1.Size = new Size(125, 23);
            textBox_valor1.TabIndex = 6;
            textBox_valor1.TextChanged += textBox_valor1_TextChanged;
            // 
            // textBox_valor2
            // 
            textBox_valor2.Location = new Point(123, 77);
            textBox_valor2.Name = "textBox_valor2";
            textBox_valor2.Size = new Size(125, 23);
            textBox_valor2.TabIndex = 7;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(282, 172);
            Controls.Add(textBox_valor2);
            Controls.Add(textBox_valor1);
            Controls.Add(label2);
            Controls.Add(button_multiplicar);
            Controls.Add(button_dividir);
            Controls.Add(button_subtrair);
            Controls.Add(button_somar);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button button_somar;
        private Button button_subtrair;
        private Button button_dividir;
        private Button button_multiplicar;
        private Label label2;
        private TextBox textBox_valor1;
        private TextBox textBox_valor2;
    }
}
