using MySql.Data.MySqlClient;
using Mysqlx;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Web_Pesq
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        ClassBanco bd = new ClassBanco();
        ClassProduto cp = new ClassProduto();
        MySqlDataReader objdados = null;

        public void Pesq()
        {
            try
            {
                cp.Codigo = Convert.ToInt16(txtCodigo.Text);
                objdados = bd.RetornaDataSet(cp.Codigo);
                if (!objdados.HasRows)
                {
                    ClientScript.RegisterClientScriptBlock(this.GetType(),
                        "Pesquisa",
                        "swal('Pesquisa', " +
                        " 'Produto não Cadastrado!!!', 'error')",
                        true);
                    this.Limpar();
                }
                else
                {
                    objdados.Read();
                    txtProduto.Text = objdados["PRODUTO"].ToString();
                    txtDesc.Text = objdados["DESCRIÇÃO"].ToString();
                    txtValor.Text = objdados["PREÇO UNITÁRIO"].ToString();
                    txtFor.Text = objdados["FORNECEDOR"].ToString();
                }
                if (!objdados.IsClosed)
                {
                    objdados.Close();
                }
            }
            catch (Exception)
            {
                ClientScript.RegisterClientScriptBlock(this.GetType(),
                                "erго",
                                "swal('Erro de Processamento', " +
                                "'A cadeia de caracteres não está em um formato correto!!!', 'error')",
                true);
            }
        }

        public void Atualizar()
        {
            try
            {
                cp.Codigo = int.Parse(txtCodigo.Text);
                objdados = bd.RetornaDataSet(cp.Codigo);
                if (!objdados.HasRows)
                {
                    ClientScript.RegisterClientScriptBlock(this.GetType(),
                    "Pesquisa",
                    "swal('*** ATUALIZAÇÃO DE PRODUTO ***'," + " 'Produto Não Cadastrado!!!', 'error')",
                    true);
                }
                else
                {
                    cp.Produto = txtProduto.Text;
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

                    ClientScript.RegisterClientScriptBlock(this.GetType(),
                        "Inclusão",
                        "swal('*** ATUALIZAÇÃO DE PRODUTOS ***'," +
                        " 'Atualização Realizada com Sucesso!!!', 'success')",
                        true);

                    this.Limpar();
                    txtCodigo.Focus();
                }
                if (!objdados.IsClosed) { objdados.Close(); }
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
            txtProduto.Text = string.Empty;
            txtDesc.Text = string.Empty;
            txtValor.Text = string.Empty;
            txtFor.Text = string.Empty;
            txtCodigo.Focus();
        }
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnPesquisar_Click(object sender, EventArgs e)
        {
            this.Pesq();
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Limpar();
        }

        protected void btnCreditos_Click(object sender, EventArgs e)
        {
            ClientScript.RegisterClientScriptBlock(this.GetType(),
                        "info",
                        "swal('Créditos', " +
                        " 'Artur Borges de Carvalho n-08 e Douglas Santos Exel n-11', 'info')",
                        true);
        }

        protected void btnAtualizar_Click(object sender, EventArgs e)
        {
            this.Atualizar();
        }
    }
}