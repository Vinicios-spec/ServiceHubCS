namespace ServiceHub
{
    partial class FrmComponentes
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            listBox1 = new ListBox();
            textBox1 = new TextBox();
            comboBox1 = new ComboBox();
            label2 = new Label();
            textBox2 = new TextBox();
            button1 = new Button();
            button2 = new Button();
            dgvServicos = new DataGridView();
            clnID = new DataGridViewTextBoxColumn();
            clnNome = new DataGridViewTextBoxColumn();
            clnDescricao = new DataGridViewTextBoxColumn();
            clnPreco = new DataGridViewTextBoxColumn();
            clnDescontinuado = new DataGridViewTextBoxColumn();
            dgvUsuarios = new DataGridView();
            cnID = new DataGridViewTextBoxColumn();
            cnNome = new DataGridViewTextBoxColumn();
            cnEmail = new DataGridViewTextBoxColumn();
            dgvsolicitacoes = new DataGridView();
            cID = new DataGridViewTextBoxColumn();
            clndescricao_problema = new DataGridViewTextBoxColumn();
            button3 = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvServicos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvUsuarios).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvsolicitacoes).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(30, 117);
            label1.Name = "label1";
            label1.Size = new Size(119, 15);
            label1.TabIndex = 1;
            label1.Text = "Digite o(s) número(s)";
            label1.Visible = false;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 15;
            listBox1.Location = new Point(238, 49);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(207, 109);
            listBox1.TabIndex = 4;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(30, 135);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(62, 23);
            textBox1.TabIndex = 5;
            textBox1.Visible = false;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Multiplicação", "Divisão", "Adição", "Subtração", "Esponenciação", "Tabuada", "Radiciação" });
            comboBox1.Location = new Point(49, 67);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(116, 23);
            comboBox1.TabIndex = 6;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(48, 49);
            label2.Name = "label2";
            label2.Size = new Size(58, 15);
            label2.TabIndex = 7;
            label2.Text = "Operação";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(116, 135);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(68, 23);
            textBox2.TabIndex = 8;
            textBox2.Visible = false;
            // 
            // button1
            // 
            button1.Location = new Point(30, 182);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 9;
            button1.Text = "Calcular";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(140, 182);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 10;
            button2.Text = "Cancelar";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // dgvServicos
            // 
            dgvServicos.AllowUserToAddRows = false;
            dgvServicos.AllowUserToDeleteRows = false;
            dgvServicos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvServicos.Columns.AddRange(new DataGridViewColumn[] { clnID, clnNome, clnDescricao, clnPreco, clnDescontinuado });
            dgvServicos.Location = new Point(12, 271);
            dgvServicos.Name = "dgvServicos";
            dgvServicos.ReadOnly = true;
            dgvServicos.RowHeadersVisible = false;
            dgvServicos.Size = new Size(647, 139);
            dgvServicos.TabIndex = 11;
            // 
            // clnID
            // 
            clnID.Frozen = true;
            clnID.HeaderText = "ID";
            clnID.Name = "clnID";
            clnID.ReadOnly = true;
            clnID.Width = 40;
            // 
            // clnNome
            // 
            clnNome.Frozen = true;
            clnNome.HeaderText = "Nome";
            clnNome.Name = "clnNome";
            clnNome.ReadOnly = true;
            clnNome.Width = 200;
            // 
            // clnDescricao
            // 
            clnDescricao.Frozen = true;
            clnDescricao.HeaderText = "Descrição";
            clnDescricao.Name = "clnDescricao";
            clnDescricao.ReadOnly = true;
            clnDescricao.Width = 206;
            // 
            // clnPreco
            // 
            clnPreco.Frozen = true;
            clnPreco.HeaderText = "Preço";
            clnPreco.Name = "clnPreco";
            clnPreco.ReadOnly = true;
            // 
            // clnDescontinuado
            // 
            clnDescontinuado.Frozen = true;
            clnDescontinuado.HeaderText = "Descontinuado";
            clnDescontinuado.Name = "clnDescontinuado";
            clnDescontinuado.ReadOnly = true;
            // 
            // dgvUsuarios
            // 
            dgvUsuarios.AllowUserToAddRows = false;
            dgvUsuarios.AllowUserToDeleteRows = false;
            dgvUsuarios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUsuarios.Columns.AddRange(new DataGridViewColumn[] { cnID, cnNome, cnEmail });
            dgvUsuarios.Location = new Point(12, 416);
            dgvUsuarios.Name = "dgvUsuarios";
            dgvUsuarios.ReadOnly = true;
            dgvUsuarios.RowHeadersVisible = false;
            dgvUsuarios.Size = new Size(443, 123);
            dgvUsuarios.TabIndex = 12;
            // 
            // cnID
            // 
            cnID.Frozen = true;
            cnID.HeaderText = "ID";
            cnID.Name = "cnID";
            cnID.ReadOnly = true;
            cnID.Width = 40;
            // 
            // cnNome
            // 
            cnNome.Frozen = true;
            cnNome.HeaderText = "Nome";
            cnNome.Name = "cnNome";
            cnNome.ReadOnly = true;
            cnNome.Width = 200;
            // 
            // cnEmail
            // 
            cnEmail.Frozen = true;
            cnEmail.HeaderText = "Email";
            cnEmail.Name = "cnEmail";
            cnEmail.ReadOnly = true;
            cnEmail.Width = 200;
            // 
            // dgvsolicitacoes
            // 
            dgvsolicitacoes.AllowUserToAddRows = false;
            dgvsolicitacoes.AllowUserToDeleteRows = false;
            dgvsolicitacoes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvsolicitacoes.Columns.AddRange(new DataGridViewColumn[] { cID, clndescricao_problema });
            dgvsolicitacoes.Location = new Point(470, 48);
            dgvsolicitacoes.Name = "dgvsolicitacoes";
            dgvsolicitacoes.ReadOnly = true;
            dgvsolicitacoes.RowHeadersVisible = false;
            dgvsolicitacoes.Size = new Size(304, 105);
            dgvsolicitacoes.TabIndex = 13;
            // 
            // cID
            // 
            cID.Frozen = true;
            cID.HeaderText = "ID";
            cID.Name = "cID";
            cID.ReadOnly = true;
            cID.Width = 150;
            // 
            // clndescricao_problema
            // 
            clndescricao_problema.Frozen = true;
            clndescricao_problema.HeaderText = "Descrição do Problema";
            clndescricao_problema.Name = "clndescricao_problema";
            clndescricao_problema.ReadOnly = true;
            clndescricao_problema.Width = 150;
            // 
            // button3
            // 
            button3.Location = new Point(572, 172);
            button3.Name = "button3";
            button3.Size = new Size(97, 25);
            button3.TabIndex = 14;
            button3.Text = "Solicitações";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // FrmComponentes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 551);
            Controls.Add(button3);
            Controls.Add(dgvsolicitacoes);
            Controls.Add(dgvUsuarios);
            Controls.Add(dgvServicos);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(textBox2);
            Controls.Add(label2);
            Controls.Add(comboBox1);
            Controls.Add(textBox1);
            Controls.Add(listBox1);
            Controls.Add(label1);
            Name = "FrmComponentes";
            Text = "FrmComponentes";
            Load += FrmComponentes_Load;
            ((System.ComponentModel.ISupportInitialize)dgvServicos).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvUsuarios).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvsolicitacoes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label1;
        private ListBox listBox1;
        private TextBox textBox1;
        private ComboBox comboBox1;
        private Label label2;
        private TextBox textBox2;
        private Button button1;
        private Button button2;
        private DataGridView dgvServicos;
        private DataGridViewTextBoxColumn clnID;
        private DataGridViewTextBoxColumn clnNome;
        private DataGridViewTextBoxColumn clnDescricao;
        private DataGridViewTextBoxColumn clnPreco;
        private DataGridViewTextBoxColumn clnDescontinuado;
        private DataGridView dgvUsuarios;
        private DataGridViewTextBoxColumn cnID;
        private DataGridViewTextBoxColumn cnNome;
        private DataGridViewTextBoxColumn cnEmail;
        private DataGridView dgvsolicitacoes;
        private DataGridViewTextBoxColumn cID;
        private DataGridViewTextBoxColumn clndescricao_problema;
        private Button button3;
    }
}