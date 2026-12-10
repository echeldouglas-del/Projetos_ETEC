using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Win_Rec
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            
        }


        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void adiciona_Click(object sender, EventArgs e)
        {
            comboBox1.Items.Add(textBox1.Text);
            textBox1.Clear();
            textBox1.Focus();
        }

        private void elimina_Click(object sender, EventArgs e)
        {
            comboBox1.Items.RemoveAt(comboBox1.SelectedIndex);
            textBox1.Clear();
            textBox1.Focus();
        }

        private void limpatd_Click(object sender, EventArgs e)
        {
            comboBox1.Items.Clear();
        }

        private void sair_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void creditos_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Artur Borges de Carvalho - Nº08\nDanilo Henrique Bonini - Nº10", "Nomes", MessageBoxButtons.OK);
            
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(comboBox1.SelectedIndex != -1)
            {
                textBox2.Text = comboBox1.SelectedIndex.ToString();
                textBox3.Text = comboBox1.SelectedItem.ToString();
                textBox4.Text = comboBox1.Items.Count.ToString();
            }
        }

        private void limpar_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            comboBox1.SelectedIndex = -1;
            textBox1.Focus();
        }
    }
}
