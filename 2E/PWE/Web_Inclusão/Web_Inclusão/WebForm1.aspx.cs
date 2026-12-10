using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Web_Inclusão
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        ClassBanco bd = new ClassBanco();
        ClassProduto cp = new ClassProduto();
        MySqlDataReader objdados = null;
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        public void incluir()
        {
            try
            {
                cp.Codigo = int.Parse(txtcodigo.Text);
                objdados = bd.RetornaDataSet(cp.Codigo);
                if (objdados.HasRows)
                {
                    ClientScript.RegisterClientScriptBlock(this.GetType(),
                    "Pesquisa",
                    "swal('*** INCLUSÃO DE PRODUTO ***'," + " 'Produto já Cadastrado!!!', 'error')",
                    true);
                }
                else
                {
                    cp.Produto = txtprod.Text;
                    cp.Descricao = txtdesc.Text;
                    cp.ValorProd = decimal.Parse(txtvalor.Text);
                    cp.Fornecedor = int.Parse(txtfor.Text);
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
                    txtcodigo.Focus();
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
            txtcodigo.Text = string.Empty;
            txtprod.Text = string.Empty;
            txtdesc.Text = string.Empty;
            txtvalor.Text = string.Empty;
            txtfor.Text = string.Empty;
            txtcodigo.Focus();


        }

        protected void TextBox3_TextChanged(object sender, EventArgs e)
        {

        }

        protected void Incluir_Click(object sender, EventArgs e)
        {
            this.incluir();
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Limpar();
        }
    }
}