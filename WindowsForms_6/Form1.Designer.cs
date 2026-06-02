namespace WindowsForms_6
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
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            textBox_nome = new TextBox();
            dateTime_dn = new DateTimePicker();
            maskedTextBox_telefone = new MaskedTextBox();
            groupBox1 = new GroupBox();
            radioButton_outros = new RadioButton();
            radioButton_feminino = new RadioButton();
            radioButton_masculino = new RadioButton();
            comboBox_estadoCivil = new ComboBox();
            checkBox_casaPropria = new CheckBox();
            checkBox_veiculo = new CheckBox();
            button_cadastrar_alterar = new Button();
            button_excluir = new Button();
            button_limpar = new Button();
            listBox_lista = new ListBox();
            dataGridView_pessoa = new DataGridView();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView_pessoa).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(30, 39);
            label1.Name = "label1";
            label1.Size = new Size(49, 17);
            label1.TabIndex = 0;
            label1.Text = "Nome:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(29, 68);
            label2.Name = "label2";
            label2.Size = new Size(137, 17);
            label2.TabIndex = 1;
            label2.Text = "Data de Nascimento:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(29, 97);
            label3.Name = "label3";
            label3.Size = new Size(84, 17);
            label3.TabIndex = 2;
            label3.Text = "Estado Civil:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(29, 129);
            label4.Name = "label4";
            label4.Size = new Size(65, 17);
            label4.TabIndex = 3;
            label4.Text = "Telefone:";
            // 
            // textBox_nome
            // 
            textBox_nome.Location = new Point(94, 35);
            textBox_nome.Name = "textBox_nome";
            textBox_nome.Size = new Size(342, 23);
            textBox_nome.TabIndex = 4;
            // 
            // dateTime_dn
            // 
            dateTime_dn.Location = new Point(183, 64);
            dateTime_dn.Name = "dateTime_dn";
            dateTime_dn.Size = new Size(253, 23);
            dateTime_dn.TabIndex = 5;
            // 
            // maskedTextBox_telefone
            // 
            maskedTextBox_telefone.Location = new Point(100, 129);
            maskedTextBox_telefone.Mask = "(99) 99999-9999";
            maskedTextBox_telefone.Name = "maskedTextBox_telefone";
            maskedTextBox_telefone.Size = new Size(336, 23);
            maskedTextBox_telefone.TabIndex = 7;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(radioButton_outros);
            groupBox1.Controls.Add(radioButton_feminino);
            groupBox1.Controls.Add(radioButton_masculino);
            groupBox1.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(30, 189);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(406, 100);
            groupBox1.TabIndex = 8;
            groupBox1.TabStop = false;
            groupBox1.Text = "Sexo";
            // 
            // radioButton_outros
            // 
            radioButton_outros.AutoSize = true;
            radioButton_outros.Location = new Point(306, 46);
            radioButton_outros.Name = "radioButton_outros";
            radioButton_outros.Size = new Size(75, 24);
            radioButton_outros.TabIndex = 2;
            radioButton_outros.TabStop = true;
            radioButton_outros.Text = "Outros";
            radioButton_outros.UseVisualStyleBackColor = true;
            // 
            // radioButton_feminino
            // 
            radioButton_feminino.AutoSize = true;
            radioButton_feminino.Location = new Point(153, 46);
            radioButton_feminino.Name = "radioButton_feminino";
            radioButton_feminino.Size = new Size(92, 24);
            radioButton_feminino.TabIndex = 1;
            radioButton_feminino.TabStop = true;
            radioButton_feminino.Text = "Feminino";
            radioButton_feminino.UseVisualStyleBackColor = true;
            // 
            // radioButton_masculino
            // 
            radioButton_masculino.AutoSize = true;
            radioButton_masculino.Location = new Point(15, 46);
            radioButton_masculino.Name = "radioButton_masculino";
            radioButton_masculino.Size = new Size(98, 24);
            radioButton_masculino.TabIndex = 0;
            radioButton_masculino.TabStop = true;
            radioButton_masculino.Text = "Masculino";
            radioButton_masculino.UseVisualStyleBackColor = true;
            // 
            // comboBox_estadoCivil
            // 
            comboBox_estadoCivil.FormattingEnabled = true;
            comboBox_estadoCivil.Location = new Point(119, 97);
            comboBox_estadoCivil.Name = "comboBox_estadoCivil";
            comboBox_estadoCivil.Size = new Size(317, 23);
            comboBox_estadoCivil.TabIndex = 9;
            // 
            // checkBox_casaPropria
            // 
            checkBox_casaPropria.AutoSize = true;
            checkBox_casaPropria.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            checkBox_casaPropria.Location = new Point(34, 160);
            checkBox_casaPropria.Name = "checkBox_casaPropria";
            checkBox_casaPropria.Size = new Size(164, 24);
            checkBox_casaPropria.TabIndex = 10;
            checkBox_casaPropria.Text = "Possui Casa Própria";
            checkBox_casaPropria.UseVisualStyleBackColor = true;
            // 
            // checkBox_veiculo
            // 
            checkBox_veiculo.AutoSize = true;
            checkBox_veiculo.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            checkBox_veiculo.Location = new Point(241, 160);
            checkBox_veiculo.Name = "checkBox_veiculo";
            checkBox_veiculo.Size = new Size(127, 24);
            checkBox_veiculo.TabIndex = 11;
            checkBox_veiculo.Text = "Possui Veículo";
            checkBox_veiculo.UseVisualStyleBackColor = true;
            // 
            // button_cadastrar_alterar
            // 
            button_cadastrar_alterar.FlatStyle = FlatStyle.Flat;
            button_cadastrar_alterar.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button_cadastrar_alterar.Location = new Point(30, 298);
            button_cadastrar_alterar.Name = "button_cadastrar_alterar";
            button_cadastrar_alterar.Size = new Size(195, 30);
            button_cadastrar_alterar.TabIndex = 12;
            button_cadastrar_alterar.Text = "Cadastrar | Alterar";
            button_cadastrar_alterar.UseVisualStyleBackColor = true;
            // 
            // button_excluir
            // 
            button_excluir.FlatStyle = FlatStyle.Flat;
            button_excluir.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button_excluir.Location = new Point(231, 298);
            button_excluir.Name = "button_excluir";
            button_excluir.Size = new Size(99, 30);
            button_excluir.TabIndex = 13;
            button_excluir.Text = "Excluir";
            button_excluir.UseVisualStyleBackColor = true;
            // 
            // button_limpar
            // 
            button_limpar.FlatStyle = FlatStyle.Flat;
            button_limpar.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button_limpar.Location = new Point(336, 298);
            button_limpar.Name = "button_limpar";
            button_limpar.Size = new Size(100, 30);
            button_limpar.TabIndex = 14;
            button_limpar.Text = "Limpar";
            button_limpar.UseVisualStyleBackColor = true;
            // 
            // listBox_lista
            // 
            listBox_lista.FormattingEnabled = true;
            listBox_lista.ItemHeight = 15;
            listBox_lista.Location = new Point(30, 339);
            listBox_lista.Name = "listBox_lista";
            listBox_lista.Size = new Size(406, 79);
            listBox_lista.TabIndex = 15;
            // 
            // dataGridView_pessoa
            // 
            dataGridView_pessoa.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView_pessoa.Location = new Point(30, 427);
            dataGridView_pessoa.Name = "dataGridView_pessoa";
            dataGridView_pessoa.Size = new Size(407, 98);
            dataGridView_pessoa.TabIndex = 16;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(462, 537);
            Controls.Add(dataGridView_pessoa);
            Controls.Add(listBox_lista);
            Controls.Add(button_limpar);
            Controls.Add(button_excluir);
            Controls.Add(button_cadastrar_alterar);
            Controls.Add(checkBox_veiculo);
            Controls.Add(checkBox_casaPropria);
            Controls.Add(comboBox_estadoCivil);
            Controls.Add(groupBox1);
            Controls.Add(maskedTextBox_telefone);
            Controls.Add(dateTime_dn);
            Controls.Add(textBox_nome);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView_pessoa).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox textBox_nome;
        private DateTimePicker dateTime_dn;
        private MaskedTextBox maskedTextBox_telefone;
        private GroupBox groupBox1;
        private ComboBox comboBox_estadoCivil;
        private RadioButton radioButton_outros;
        private RadioButton radioButton_feminino;
        private RadioButton radioButton_masculino;
        private CheckBox checkBox_casaPropria;
        private CheckBox checkBox_veiculo;
        private Button button_cadastrar_alterar;
        private Button button_excluir;
        private Button button_limpar;
        private ListBox listBox_lista;
        private DataGridView dataGridView_pessoa;
    }
}
