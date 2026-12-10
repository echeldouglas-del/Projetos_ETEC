using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace Rec3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            label1.Text = DateTime.Now.ToString("HH:mm:ss");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void creditos_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Artur Borges de Carvalho - Nº08\nDanilo Henrique Bonini - Nº10", "Nomes", MessageBoxButtons.OK);
        }
    }
}
