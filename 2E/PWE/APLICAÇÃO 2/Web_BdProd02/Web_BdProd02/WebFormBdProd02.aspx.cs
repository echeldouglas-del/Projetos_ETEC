using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;


namespace Web_BdProd02
{
    public partial class WebFormBdProd02 : System.Web.UI.Page 
    {
        ClassBanco bd = new ClassBanco();
        ClassProduto cp = new ClassProduto();
        MySqlDataReader objDados = null;

        public void Pesq()
        {
            try
            {
                cp.Codigo = Convert.ToInt16(txtCodigo.Text);
                objDados = bd.RetornaDataSet(cp.Codigo);
                if (!objDados.HasRows)
                {
                    ClientScript.RegisterClientScriptBlock(this.GetType(),
                          "Pesquisa",
                          "swal('Pesquisa'," +
                          " 'Produto não Cadastrado!!!', 'error')",
                          true);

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
            catch (MySqlException)
            {
                    ClientScript.RegisterClientScriptBlock(this.GetType(),
                         "erro",
                         "swal('CONEXÃO'," +
                         " 'Erro de Conexão no Servidor', 'error')",
                         true);

            }
            catch(Exception)
            {
                ClientScript.RegisterClientScriptBlock(this.GetType(),
                         "erro",
                         "swal('Erro de Processamento'," +
                         " 'A cadeia de caracteres não está em um formato correto!!!', 'error')",
                         true);
            }
        }
        public void Limpar()
        {
            txtCodigo.Text = string.Empty;
            lblProd.Text = string.Empty;
            lblDesc.Text = string.Empty;
            lblValor.Text = string.Empty;
            lblFor.Text = string.Empty;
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
    }
}






