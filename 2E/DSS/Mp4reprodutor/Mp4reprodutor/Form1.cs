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

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Video.Multiselect = false;
            Video.Filter = "Arquivo Formato MP4|*.mp4";
            Video.FileName = "*.mp4";
            if (Video.ShowDialog() == DialogResult.OK)
            {
                Reprodutor.URL = Video.FileName;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
