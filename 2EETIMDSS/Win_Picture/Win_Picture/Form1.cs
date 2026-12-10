using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Win_Picture
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void imagem1_CheckedChanged(object sender, EventArgs e)
        {
            pcb.Image = Properties.Resources.SCCP;
        }

        private void Imagem2_CheckedChanged(object sender, EventArgs e)
        {
            pcb.Image = Properties.Resources.SP;
        }

        private void SemIMG_CheckedChanged(object sender, EventArgs e)
        {
            pcb.Image = Properties.Resources.camera;
        }

        private void Borda1_CheckedChanged(object sender, EventArgs e)
        {
            pcb.BorderStyle = BorderStyle.None;
        }

        private void Borda2_CheckedChanged(object sender, EventArgs e)
        {
            pcb.BorderStyle = BorderStyle.FixedSingle;
        }

        private void Borda3_CheckedChanged(object sender, EventArgs e)
        {
            pcb.BorderStyle = BorderStyle.Fixed3D;
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                pcb.Visible = false;
            }
            else
            {
                pcb.Visible = true;
            }
        }
    }
}
