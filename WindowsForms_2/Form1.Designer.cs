namespace WindowsForms_2
{
    partial class label_nome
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
            textBox_nome = new TextBox();
            button_exibe = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Location = new Point(126, 70);
            label1.Name = "label1";
            label1.Size = new Size(43, 15);
            label1.TabIndex = 0;
            label1.Text = "Nome:";
            label1.Click += label1_Click;
            // 
            // textBox_nome
            // 
            textBox_nome.Location = new Point(199, 67);
            textBox_nome.Name = "textBox_nome";
            textBox_nome.Size = new Size(100, 23);
            textBox_nome.TabIndex = 1;
            // 
            // button_exibe
            // 
            button_exibe.Location = new Point(199, 115);
            button_exibe.Name = "button_exibe";
            button_exibe.Size = new Size(100, 23);
            button_exibe.TabIndex = 2;
            button_exibe.Text = "&Clique aqui!";
            button_exibe.UseVisualStyleBackColor = true;
            button_exibe.Click += button1_Click;
            // 
            // label_nome
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.DarkSeaGreen;
            ClientSize = new Size(367, 189);
            Controls.Add(button_exibe);
            Controls.Add(textBox_nome);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "label_nome";
            Opacity = 0.7D;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Projeto 1 - Saudação";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox textBox_nome;
        private Button button_exibe;
    }
}
