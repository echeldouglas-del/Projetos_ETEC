using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Win_Exemplo02
{
    public partial class FrmWinExemplo02 : Form
    {
        public FrmWinExemplo02()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnsair_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void toolStripStatusLabel3_Click(object sender, EventArgs e)
        {

        }
       
        public void btnverificar_Click(object sender, EventArgs e)
        {
            
            ClassProc p = new ClassProc();
            int n = int.Parse(txtnumero.Text);
            try
            {
              
                if (p.n == 0)
                {
                    lbl2.Text = "Número Par";
                }
                else if (p.n != 0)
                {
                    lbl2.Text = "Número Impar";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void btncancelar_Click(object sender, EventArgs e)
        {
            lbl2.Text = "";
        }
    }
}
