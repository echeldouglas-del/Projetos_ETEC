using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Web_Exclusão
{
    public partial class Web_Exclui : System.Web.UI.Page
    {
        ClassBanco bd = new ClassBanco();
        ClassProduto cp = new ClassProduto();
        MySqlDataReader objdados = null;
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        

        protected void btnExcluir_Click(object sender, EventArgs e)
        {
            Exclusao();
        }
        
        protected void btnCancelar_Click(object sender, EventArgs e)
        {

        }
        public void Exclusao()
        {
            MySqlParameter aCodprod = new MySqlParameter("@cod", MySqlDbType.Int16);
            bd.ExecutaComandoExcluirParam(aCodprod);
        }
        public void Limpar()
        {
            txtCodigo.Text = string.Empty;
            txtCodigo.Focus();
        }
    }
}