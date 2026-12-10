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
                cp.Codigo = int.Parse(txtCodigo.Text);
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
                    GridView1.DataMember = "tabprod";
                    GridView1.DataSource = bd.RetornaDataSet(cp.Codigo);
                    GridView1.DataBind();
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

        public void Limpar()
        {
            txtCodigo.Text = string.Empty;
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
    }
}