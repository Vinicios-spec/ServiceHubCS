namespace ServiceHub
{
    partial class FrmServico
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmServico));
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            checkBox1 = new CheckBox();
            txtID = new TextBox();
            txtNome = new TextBox();
            txtDescricao = new TextBox();
            label5 = new Label();
            nudPreco = new NumericUpDown();
            btnAdicionar = new Button();
            btnEditar = new Button();
            btnPesquisar = new Button();
            btnExcluir = new Button();
            btnCancelar = new Button();
            label4 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            ((System.ComponentModel.ISupportInitialize)nudPreco).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F);
            label1.Location = new Point(56, 62);
            label1.Name = "label1";
            label1.Size = new Size(23, 19);
            label1.TabIndex = 5;
            label1.Text = "ID";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F);
            label2.Location = new Point(34, 114);
            label2.Name = "label2";
            label2.Size = new Size(46, 19);
            label2.TabIndex = 6;
            label2.Text = "Nome";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F);
            label3.Location = new Point(16, 166);
            label3.Name = "label3";
            label3.Size = new Size(67, 19);
            label3.TabIndex = 7;
            label3.Text = "Descrição";
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(254, 218);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(106, 19);
            checkBox1.TabIndex = 3;
            checkBox1.Text = "Descontinuado";
            checkBox1.UseVisualStyleBackColor = true;
            // 
            // txtID
            // 
            txtID.Font = new Font("Segoe UI", 10F);
            txtID.Location = new Point(81, 59);
            txtID.Name = "txtID";
            txtID.ReadOnly = true;
            txtID.Size = new Size(100, 25);
            txtID.TabIndex = 13;
            // 
            // txtNome
            // 
            txtNome.Font = new Font("Segoe UI", 10F);
            txtNome.Location = new Point(81, 111);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(100, 25);
            txtNome.TabIndex = 0;
            // 
            // txtDescricao
            // 
            txtDescricao.Font = new Font("Segoe UI", 10F);
            txtDescricao.Location = new Point(81, 163);
            txtDescricao.Name = "txtDescricao";
            txtDescricao.Size = new Size(279, 25);
            txtDescricao.TabIndex = 1;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10F);
            label5.Location = new Point(37, 218);
            label5.Name = "label5";
            label5.Size = new Size(43, 19);
            label5.TabIndex = 8;
            label5.Text = "Preço";
            // 
            // nudPreco
            // 
            nudPreco.DecimalPlaces = 2;
            nudPreco.Font = new Font("Segoe UI", 10F);
            nudPreco.Location = new Point(81, 215);
            nudPreco.Name = "nudPreco";
            nudPreco.Size = new Size(120, 25);
            nudPreco.TabIndex = 2;
            // 
            // btnAdicionar
            // 
            btnAdicionar.FlatAppearance.BorderSize = 0;
            btnAdicionar.FlatAppearance.MouseDownBackColor = Color.LightGreen;
            btnAdicionar.FlatAppearance.MouseOverBackColor = Color.LightGray;
            btnAdicionar.FlatStyle = FlatStyle.Flat;
            btnAdicionar.Font = new Font("Ebrima", 9F);
            btnAdicionar.ForeColor = SystemColors.ActiveCaptionText;
            btnAdicionar.Image = Properties.Resources.Add;
            btnAdicionar.Location = new Point(29, 270);
            btnAdicionar.Name = "btnAdicionar";
            btnAdicionar.Size = new Size(71, 56);
            btnAdicionar.TabIndex = 4;
            btnAdicionar.Text = "&Adicionar";
            btnAdicionar.TextImageRelation = TextImageRelation.ImageAboveText;
            btnAdicionar.UseVisualStyleBackColor = true;
            btnAdicionar.Click += btnAdicionar_Click;
            // 
            // btnEditar
            // 
            btnEditar.FlatAppearance.BorderSize = 0;
            btnEditar.FlatAppearance.MouseDownBackColor = Color.LemonChiffon;
            btnEditar.FlatAppearance.MouseOverBackColor = Color.LightGray;
            btnEditar.FlatStyle = FlatStyle.Flat;
            btnEditar.Font = new Font("Ebrima", 9F);
            btnEditar.ForeColor = SystemColors.ActiveCaptionText;
            btnEditar.Image = Properties.Resources.Edit;
            btnEditar.Location = new Point(244, 269);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(71, 56);
            btnEditar.TabIndex = 6;
            btnEditar.Text = "&Editar";
            btnEditar.TextImageRelation = TextImageRelation.ImageAboveText;
            btnEditar.UseVisualStyleBackColor = true;
            btnEditar.Click += btnEditar_Click;
            // 
            // btnPesquisar
            // 
            btnPesquisar.FlatAppearance.BorderSize = 0;
            btnPesquisar.FlatAppearance.MouseDownBackColor = Color.LightBlue;
            btnPesquisar.FlatAppearance.MouseOverBackColor = Color.LightGray;
            btnPesquisar.FlatStyle = FlatStyle.Flat;
            btnPesquisar.Font = new Font("Ebrima", 9F);
            btnPesquisar.ForeColor = SystemColors.ActiveCaptionText;
            btnPesquisar.Image = Properties.Resources.Search;
            btnPesquisar.Location = new Point(139, 269);
            btnPesquisar.Name = "btnPesquisar";
            btnPesquisar.Size = new Size(71, 56);
            btnPesquisar.TabIndex = 5;
            btnPesquisar.Text = "&Pesquisar";
            btnPesquisar.TextImageRelation = TextImageRelation.ImageAboveText;
            btnPesquisar.UseVisualStyleBackColor = true;
            btnPesquisar.Click += btnPesquisar_Click;
            // 
            // btnExcluir
            // 
            btnExcluir.FlatAppearance.BorderSize = 0;
            btnExcluir.FlatAppearance.MouseDownBackColor = Color.IndianRed;
            btnExcluir.FlatAppearance.MouseOverBackColor = Color.LightGray;
            btnExcluir.FlatStyle = FlatStyle.Flat;
            btnExcluir.Font = new Font("Ebrima", 9F);
            btnExcluir.ForeColor = SystemColors.ActiveCaptionText;
            btnExcluir.Image = Properties.Resources.Delete;
            btnExcluir.Location = new Point(346, 269);
            btnExcluir.Name = "btnExcluir";
            btnExcluir.Size = new Size(71, 56);
            btnExcluir.TabIndex = 7;
            btnExcluir.Text = "E&xcluir";
            btnExcluir.TextImageRelation = TextImageRelation.ImageAboveText;
            btnExcluir.UseVisualStyleBackColor = true;
            // 
            // btnCancelar
            // 
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.FlatAppearance.MouseDownBackColor = Color.IndianRed;
            btnCancelar.FlatAppearance.MouseOverBackColor = Color.LightGray;
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.Font = new Font("Ebrima", 9F);
            btnCancelar.ForeColor = SystemColors.ActiveCaptionText;
            btnCancelar.Image = (Image)resources.GetObject("btnCancelar.Image");
            btnCancelar.Location = new Point(450, 269);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(71, 56);
            btnCancelar.TabIndex = 8;
            btnCancelar.Text = "&Cancelar";
            btnCancelar.TextImageRelation = TextImageRelation.ImageAboveText;
            btnCancelar.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10F);
            label4.Location = new Point(52, 62);
            label4.Name = "label4";
            label4.Size = new Size(23, 19);
            label4.TabIndex = 9;
            label4.Text = "ID";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10F);
            label6.Location = new Point(30, 114);
            label6.Name = "label6";
            label6.Size = new Size(46, 19);
            label6.TabIndex = 10;
            label6.Text = "Nome";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10F);
            label7.Location = new Point(12, 166);
            label7.Name = "label7";
            label7.Size = new Size(67, 19);
            label7.TabIndex = 11;
            label7.Text = "Descrição";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 10F);
            label8.Location = new Point(33, 218);
            label8.Name = "label8";
            label8.Size = new Size(43, 19);
            label8.TabIndex = 12;
            label8.Text = "Preço";
            // 
            // FrmServico
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnCancelar);
            Controls.Add(btnExcluir);
            Controls.Add(btnPesquisar);
            Controls.Add(btnEditar);
            Controls.Add(btnAdicionar);
            Controls.Add(nudPreco);
            Controls.Add(label8);
            Controls.Add(label5);
            Controls.Add(txtDescricao);
            Controls.Add(txtNome);
            Controls.Add(txtID);
            Controls.Add(checkBox1);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label3);
            Controls.Add(label4);
            Controls.Add(label2);
            Controls.Add(label1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FrmServico";
            Text = "FrmServiço";
            ((System.ComponentModel.ISupportInitialize)nudPreco).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private CheckBox checkBox1;
        private TextBox txtID;
        private TextBox txtNome;
        private TextBox txtDescricao;
        private Label label5;
        private NumericUpDown nudPreco;
        private Button btnAdicionar;
        private Button btnEditar;
        private Button btnPesquisar;
        private Button btnExcluir;
        private Button btnCancelar;
        private Label label4;
        private Label label6;
        private Label label7;
        private Label label8;
    }
}