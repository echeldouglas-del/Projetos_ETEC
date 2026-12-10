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

namespace Win_BdProd02
{
    public partial class FrmBdProd02 : Form
    {
        ClassBanco bd = new ClassBanco();
        ClassProduto cp = new ClassProduto();
        MySqlDataReader objDados = null;

        public FrmBdProd02()
        {
            InitializeComponent();
        }
        public void Pesq()
        {
            try
            {
                cp.Codigo = Convert.ToInt16(txtCodigo.Text);
                objDados = bd.RetornaDataSet(cp.Codigo);
                if (!objDados.HasRows)
                {
                    MessageBox.Show("Produto não Cadastrado!!!",
                               "*** PESQUISA PRODUTO ***",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Exclamation);
                    this.Limpar();
                }
                else
                {
                    objDados.Read();
                    lblProd.Text = objDados["NomeProd"].ToString();
                    lblDesc.Text = objDados["DescProd"].ToString();
                    lblValor.Text = objDados["Valor"].ToString();
                    lblFor.Text = objDados["CodFor"].ToString();
                }
                if (!objDados.IsClosed) { objDados.Close(); }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,
                              "*** ERRO DE PROCESSAMENTO ***",
                               MessageBoxButtons.OK,
                               MessageBoxIcon.Error);
            }
        }
        public void Limpar()
        {
            txtCodigo.Clear();
            lblProd.Text = string.Empty;
            lblDesc.Text = string.Empty;
            lblValor.Text = string.Empty;
            lblFor.Text = string.Empty;
            txtCodigo.Focus();
        }

        private void bntPesquisar_Click(object sender, EventArgs e)
        {
            this.Pesq();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Limpar();
        }

        private void btnFechar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
