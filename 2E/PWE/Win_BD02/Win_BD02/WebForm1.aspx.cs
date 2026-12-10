using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Win_BD02
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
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
                    "swal('Pesquisa", " +

                    "Produto não Cadastrado!!!', 'error')",
                    "true");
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
                if (lobjDados.IsClosed) { objDados.Close(); }
            }
            catch (Exception)
            {
                ClientScript.RegisterClientScriptBlock(this.GetType(),
                "erro",
                "swal('Erro de Processamento'," +
                "'A cadeia de caracteres não está em um formato correto!!!', 'error')",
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
        protected void Pesquisar_Click(object sender, EventArgs e)
        {

        }
    }
}