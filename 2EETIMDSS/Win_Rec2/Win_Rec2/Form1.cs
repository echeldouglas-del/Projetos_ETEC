using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Win_Rec2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void adiciona_Click(object sender, EventArgs e)
        {
            listBox1.Items.Add(textBox1.Text);
            textBox1.Focus();
            textBox1.Clear();

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex != -1)
            {

                textBox2.Text = (1+listBox1.SelectedIndex).ToString();
                textBox3.Text = listBox1.SelectedItem.ToString();
                textBox4.Text = listBox1.Items.Count.ToString();
            }
        }

        private void elimina_Click(object sender, EventArgs e)
        {
            listBox1.Items.RemoveAt(listBox1.SelectedIndex);
            textBox1.Focus();
            textBox1.Clear();
        }

        private void limpatd_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            textBox1.Focus();
        }

        private void limpa_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            listBox1.SelectedIndex = -1;
            textBox1.Focus();
        }

        private void sair_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void creditos_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Artur Borges de Carvalho - Nº08\nDanilo Henrique Bonini - Nº10", "Nomes", MessageBoxButtons.OK);
        }
    }
}
