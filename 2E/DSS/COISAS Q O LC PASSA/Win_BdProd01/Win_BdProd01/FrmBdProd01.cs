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
    public partial class FrmBdProd01 : Form
    {
        public FrmBdProd01()
        {
            InitializeComponent();
        }

        ClassBanco bd =new ClassBanco();
        MySqlDataReader objDados;

        private void FrmBdProd01_Load(object sender, EventArgs e)
        {
            objDados = bd.RetornaDataSet();
            while (objDados.Read())
            {
                dgvDados.Rows.Add(objDados["CodProd"].ToString(),
                                  objDados["NomeProd"].ToString(),
                                  objDados["DescProd"].ToString(),
                                  objDados["Valor"].ToString(),
                                  objDados["CodFor"].ToString());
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

        private void btnExibir_Click(object sender, EventArgs e)
        {
            this.cancelar();
            FrmBdProd01_Load(sender, e);
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.cancelar();
        }

        private void btnFechar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
