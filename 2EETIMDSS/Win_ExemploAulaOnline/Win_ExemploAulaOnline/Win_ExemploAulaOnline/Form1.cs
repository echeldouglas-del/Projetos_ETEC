using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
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
            dataGridView1.Rows.Insert(0, txtcod.Text, txtnome.Text);
        }

        private void Sair_Click(object sender, EventArgs e)
        {
            string mensagem = "Você realmente quer sair da aplicação?";
            string titulo = "Sair";
            MessageBoxIcon icone = MessageBoxIcon.Question;
            MessageBoxButtons buttons = MessageBoxButtons.YesNo;
            DialogResult result;
            result = MessageBox.Show(mensagem, titulo, buttons,icone);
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
            txtcod.Focus();
        }

        private void txtcod_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(e.KeyChar == 13)
            {
                txtnome.Focus();
            }
        }

        private void txtnome_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                enviar_Click(sender, e);
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            toolStripStatusLabel1.Text = DateTime.Now.ToShortDateString();
            toolStripStatusLabel2.Text = DateTime.Now.ToLongTimeString();
        }
    }
}