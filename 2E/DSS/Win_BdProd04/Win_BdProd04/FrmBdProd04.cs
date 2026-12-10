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

namespace Win_BdProd04
{
    public partial class FrmBdProd04 : Form
    {
        ClassBanco bd = new ClassBanco();
        ClassProduto cp = new ClassProduto();
        MySqlDataReader objDados = null;

        public FrmBdProd04()
        {
            InitializeComponent();
        }

        public void Pesquisar()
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
                    cp.LimparControles(this);
                    txtCodigo.Focus();
                }
                else
                {
                    objDados.Read();
                    txtProd.Text = objDados["NomeProd"].ToString();
                    txtDesc.Text = objDados["DescProd"].ToString();
                    txtValor.Text = objDados["Valor"].ToString();
                    txtFor.Text = objDados["CodFor"].ToString();
                }
                if (!objDados.IsClosed) { objDados.Close(); }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,
                              "*** ERRO DE PROCESSAMENTO ***",
                               MessageBoxButtons.OK,
                               MessageBoxIcon.Error);
                cp.LimparControles(this);
                txtCodigo.Focus();
            }
        }

        public void Alterar()
        {
            try
            {
                cp.Produto = txtProd.Text;
                cp.Descricao = txtDesc.Text;
                cp.ValorProd = decimal.Parse(txtValor.Text);
                cp.Fornecedor = int.Parse(txtFor.Text);

                List<MySqlParameter> colParam = new List<MySqlParameter>();
                MySqlParameter pCodProd = new MySqlParameter("@cod", MySqlDbType.Int16);
                MySqlParameter pNomeProd = new MySqlParameter("@prod", MySqlDbType.VarChar);
                MySqlParameter pDescProd = new MySqlParameter("@descr", MySqlDbType.VarChar);
                MySqlParameter pValor = new MySqlParameter("@valor", MySqlDbType.Decimal);
                MySqlParameter pCodFor = new MySqlParameter("@codf", MySqlDbType.Int16);

                pCodProd.Value = cp.Codigo;
                pNomeProd.Value = cp.Produto;
                pDescProd.Value = cp.Descricao;
                pValor.Value = cp.ValorProd;
                pCodFor.Value = cp.Fornecedor;

                colParam.Add(pCodProd);
                colParam.Add(pNomeProd);
                colParam.Add(pDescProd);
                colParam.Add(pValor);
                colParam.Add(pCodFor);

                bd.ExecutaComandoAlteraParam(colParam);
                MessageBox.Show("Alteração Realizada com Sucesso!!!",
                "*** ALTERAÇÃO DE PRODUTO ***",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

                cp.LimparControles(this);
                txtCodigo.Focus();
            }
            catch (Exception erro)
            {
                throw erro;
            }

        }


        private void btnPesquisar_Click(object sender, EventArgs e)
        {
            this.Pesquisar();
        }

        private void bntAlterar_Click(object sender, EventArgs e)
        {
            this.Alterar();
        }
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            cp.LimparControles(this);
            txtCodigo.Focus();
        }

        private void btnFechar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

       
    }
}
