using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ServiceHub
{
    public partial class Cadastro_de_Produto : Form
    {
        public Cadastro_de_Produto()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }


        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            if (textBox1.Text != string.Empty)

            {

                int codBarras;

                codBarras = int.Parse(textBox1.Text);

                string descricao;

                descricao = textBox2.Text;

                double preco;

                preco = double.Parse(numericUpDown1.Text);

                string unidadeVenda;

                unidadeVenda = textBox3.Text;

                int estoqueMini;

                estoqueMini = int.Parse(numericUpDown2.Text);

                int classeDescon;

                classeDescon = int.Parse(numericUpDown3.Text);


                listBox1.Items.Add("");

                // Código de Barras

                listBox1.Items.Add($" Codigo de Barras: {codBarras}");

                // Descrição

                listBox1.Items.Add($" Descrição: {descricao}");

                // Preço

                listBox1.Items.Add($" Preço: {preco}");

                // Unidade Venda

                listBox1.Items.Add($" Unidade de Venda: {unidadeVenda}");


                // Estoque Minimo

                listBox1.Items.Add($" Estoque Minimo: {estoqueMini}");


                // Classe Desconto

                listBox1.Items.Add($" Desconto: {classeDescon}");



            }

        }

        private void Cadastro_de_Produto_Load(object sender, EventArgs e)
        {

        }
    }
}

