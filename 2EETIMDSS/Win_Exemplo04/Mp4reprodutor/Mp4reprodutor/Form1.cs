using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Mp4reprodutor
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }


        private void button1_Click(object sender, EventArgs e)
        {
            musica.Multiselect = false;
            musica.Filter = "Arquivo Formato MP4|*.mp4";
            musica.FileName = "*.mp4";
            if (musica.ShowDialog() == DialogResult.OK)
            {
                MediaPlayer1.URL = musica.FileName;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
