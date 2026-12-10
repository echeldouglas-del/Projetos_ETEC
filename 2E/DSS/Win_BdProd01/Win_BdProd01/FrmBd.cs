using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Win_BdProd01
{
    public partial class FrmBd : Form
    {
        public FrmBd()
        {
            InitializeComponent();
        }

        ClassBanco bd = new ClassBanco();
        MySqlDataReader objDados;
        private void FrmBd_Load(object sender, EventArgs e)
        {
            objDados = bd.RetornaDataSet();
            while (objDados.Read())
            {
                dgvDados.Rows.Add(objDados["codprod"].ToString(),
                objDados["nomeprod"].ToString(),
                objDados["descprod"].ToString(),
                    objDados["valor"].ToString(),
                    objDados["codfor"].ToString());
            }
                if (!objDados.IsClosed)
                {
                    objDados.Close();
                }
            
        }
        public void cancelar()
        {
            dgvDados.Rows.Clear();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            this.cancelar();
            FrmBd_Load(sender, e );
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.cancelar();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
