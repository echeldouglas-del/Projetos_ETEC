using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Rec4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void dtp_ValueChanged(object sender, EventArgs e)
        {
            MessageBox.Show(dtp.Value.ToString("dd/MM/yyyy"));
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
