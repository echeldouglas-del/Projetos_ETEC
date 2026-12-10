using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Win_Exemplo01
{
    public partial class FrmExemplo01 : Form
    {
        public FrmExemplo01()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                int n = int.Parse(txtn1.Text);
                if (n % 2 == 0)
                {
                    label2.Text = "Número Par";
                }
                else if (n % 2 != 0)
                {
                    label2.Text = "Número Impar";
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            txtn1.Clear();
            label2.Text = String.Empty;
            txtn1.Focus();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            //this.Close();
            //Close();
            //OncLOSE para criar o próprio botão assim especificando o botão
            Application.Exit();
        }

        private void txtn1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
