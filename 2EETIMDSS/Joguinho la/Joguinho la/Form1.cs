using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Joguinho_la
{
    public partial class Jogo_de_memoria : Form
    {
        public Jogo_de_memoria()
        {
            InitializeComponent();
        }

        private void Jogo_de_memoria_Load(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        /// <summary>
        /// Every label's Click event is handled by this event handler
        /// </summary>
        /// <param name="sender">The label that was clicked</param>
        /// <param name="e"></param>
        int contador;
        private void label1_Click(object sender, EventArgs e)
        {
            contador++;
            Label clickedLabel = sender as Label;

            if (clickedLabel != null)
            {
                // If the clicked label is black, the player clicked
                // an icon that's already been revealed --
                // ignore the click

                if (clickedLabel.ForeColor == Color.White)
                    return;

                clickedLabel.ForeColor = Color.White;
            }
            if (contador == 2 && label1.ForeColor == Color.White && label12.ForeColor == Color.White)
            {
                contador = 0;
                label1.Enabled = false;
                label12.Enabled = false;
            }else if (contador == 2 && label2.ForeColor == Color.White && label7.ForeColor == Color.White)
            {
                contador = 0;
                label2.Enabled = false;
                label7.Enabled = false;
            }
            else if (contador == 2 && label3.ForeColor == Color.White && label13.ForeColor == Color.White)
            {
                contador = 0;
                label3.Enabled = false;
                label13.Enabled = false;
            }
            else if (contador == 2 && label4.ForeColor == Color.White && label14.ForeColor == Color.White)
            {
                contador = 0;
                label4.Enabled = false;
                label14.Enabled = false;
            }
            else if (contador == 2 && label5.ForeColor == Color.White && label6.ForeColor == Color.White)
            {
                contador = 0;
                label5.Enabled = false;
                label6.Enabled = false;
            }
            else if (contador == 2 && label8.ForeColor == Color.White && label15.ForeColor == Color.White)
            {
                contador = 0;
                label8.Enabled = false;
                label15.Enabled = false;
            }
            else if (contador == 2 && label9.ForeColor == Color.White && label11.ForeColor == Color.White)
            {
                contador = 0;
                label9.Enabled = false;
                label11.Enabled = false;
            }
            else if (contador == 2 && label10.ForeColor == Color.White && label16.ForeColor == Color.White)
            {
                contador = 0;
                label10.Enabled = false;
                label16.Enabled = false;
            }
            else
            {
                contador = 0;
                label1 = 
                label2
                label3
                label4
                label5
                label6
                label7
                label8
                label9
                label10
                label11
                label12
                label13
                label14
                label15
                label16
            }

        }
    }
}
