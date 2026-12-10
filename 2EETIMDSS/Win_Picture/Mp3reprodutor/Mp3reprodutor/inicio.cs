using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Mp3reprodutor
{
    public partial class inicio : Form
    {
        public inicio()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Musica.Multiselect = false;
            Musica.Filter = "Arquivo Formato MP3|*.mp3";
            Musica.FileName = "*.mp3";
            if (Musica.ShowDialog() == DialogResult.OK)
            {
                MediaPlayer1.URL = Musica.FileName;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
