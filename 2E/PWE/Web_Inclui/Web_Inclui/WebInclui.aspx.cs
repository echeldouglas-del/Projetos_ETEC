using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Web_Inclui
{
    public partial class WebInclui : System.Web.UI.Page
    {
        ClassBanco bd = new ClassBanco();
        ClassProduto cp = new ClassProduto();
        MySqlDataReader objDados = null;

        public void Inclui()
        {
            try
            {
                cp.Codigo = int.Parse(txtCodigo.Text);
                objDados = bd.RetornaDataSet(cp.Codigo);
                if (objDados.HasRows)
                {
                    ClientScript.RegisterClientScriptBlock(this.GetType(),
                    "Pesquisa",
                    "swal('*** INCLUSÃO DE PRODUTO ***'," + " 'Produto já Cadastrado!!!', 'error')",
                    true);
                }
                else
                {
                    cp.Produto = txtProd.Text;
                    cp.Descricao = txtDesc.Text;
                    cp.ValorProd = decimal.Parse(TxtValor.Text);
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

                    bd.ExecutaComandoIncluiParam(colParam);

                    ClientScript.RegisterClientScriptBlock(this.GetType(),
                        "Inclusão",
                        "swal('*** CADASTRO DE PRODUTOS ***'," +
                        " 'Cadastro Realizado com Sucesso!!!', 'success')", 
                        true);

                    this.Limpar();
                    txtCodigo.Focus();
                }
                if (!objDados.IsClosed) { objDados.Close(); }
            }
            catch (MySqlException)
            {
                ClientScript.RegisterClientScriptBlock(this.GetType(),
                "erro",
                "swal('CONEXÃO'," +
                "'Erro de Conexão no Servidor', 'error')",
                true);

            }
        }

        public void Limpar()
        {
            txtCodigo.Text = string.Empty;
            txtProd.Text = string.Empty;
            txtDesc.Text = string.Empty;
            TxtValor.Text = string.Empty;
            txtFor.Text = string.Empty;
            txtCodigo.Focus();
        }

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void txtCodigo_TextChanged(object sender, EventArgs e)
        {

        }

        protected void btnPesquisar_Click(object sender, EventArgs e)
        {
            this.Inclui();
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Limpar();
        }
    }
}