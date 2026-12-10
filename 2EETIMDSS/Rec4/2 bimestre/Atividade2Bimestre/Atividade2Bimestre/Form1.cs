using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Atividade2Bimestre
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void add_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Add(codigoo.Text, nomee.Text, pictureBox1.Image);
        }

        private void sair_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void fotoadd_Click(object sender, EventArgs e)
        {
            openFileDialog1.ShowDialog();
            if (openFileDialog1.FileName != "")
            {
                pictureBox1.Load(openFileDialog1.FileName);
            }
            else
            {
                pictureBox1.Image = null;
            }
        }

        private void eliminar_Click(object sender, EventArgs e)
        {
            int linha = dataGridView1.Rows.GetRowCount(DataGridViewElementStates.Selected);
            int reg = dataGridView1.RowCount;
            if (linha == 0)
            {
                MessageBox.Show("ATENÇÃO Selecione um item para excluir!!", "*** EXCLUIR ITEM ***", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            }else if (reg != 0){
                dataGridView1.Rows.RemoveAt(dataGridView1.CurrentRow.Cells[0].RowIndex);
            }
        }
        public void Limpar(Control con)
        {
            foreach (Control caixa in con.Controls)
            {
                if (caixa is TextBox)
                {
                    ((TextBox)caixa).Clear();
                }
                else
                {
                    Limpar(caixa);
                }
            }
            codigoo.Focus();
            pictureBox1.Image = null;
            openFileDialog1.FileName = "";
        }
        
        private void limpar_Click(object sender, EventArgs e)
        {
            this.Limpar(this);
            openFileDialog1.FileName = "";
            dataGridView1.Rows.Clear();
        }
        private void inserir_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Insert(0, codigoo.Text, nomee.Text, pictureBox1.Image);
            this.Limpar(this);
        }

    }
}
