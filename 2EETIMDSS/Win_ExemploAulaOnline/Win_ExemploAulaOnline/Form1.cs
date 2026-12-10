using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Win_ExemploAulaOnline
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void enviar_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Add(txtcod.Text, txtnome.Text);
        }

        private void inserir_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Insert(1, txtcod.Text, txtnome.Text);
        }

        private void Sair_Click(object sender, EventArgs e)
        {
            string mensagem = "Você realmente quer sair da aplicação?";
            string titulo = "Sair";
            MessageBoxButtons buttons = MessageBoxButtons.YesNo;
            DialogResult result;
            result = MessageBox.Show(mensagem, titulo, buttons);
            if(result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void Elimina_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.RemoveAt(dataGridView1.CurrentRow.Cells[0].RowIndex);
        }

        private void Limpar_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Clear();
            txtcod.Text = "";
            txtnome.Text = "";
        }
    }
}
