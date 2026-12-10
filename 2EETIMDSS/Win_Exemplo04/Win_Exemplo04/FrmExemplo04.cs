using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Win_Exemplo04
{
    public partial class FrmExemplo04 : Form
    {
        public FrmExemplo04()
        {
            InitializeComponent();
        }

        private void programasToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            toolStripStatusLabel1.Text = DateTime.Now.ToShortDateString();
            toolStripStatusLabel2.Text = DateTime.Now.ToLongTimeString();
        }

        private void verificarNúmerosToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }
}
