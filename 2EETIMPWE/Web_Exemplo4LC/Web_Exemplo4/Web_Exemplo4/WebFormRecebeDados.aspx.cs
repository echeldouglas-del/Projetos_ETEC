using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Web_Exemplo4
{
    public partial class WebFormRecebeDados : System.Web.UI.Page
    {
        int ano;
        protected void Page_Load(object sender, EventArgs e)
        {
            txtNome.Text = Session["Nome"].ToString();
            txtWhats.Text = Session["Whats"].ToString();
            this.ano = int.Parse(Session["Ano"].ToString());
            txtidade.Text = (2025 - ano).ToString() + " Anos";
        }
        protected void btnHome_Click(object sender, EventArgs e)
        {
            Response.Redirect("WebFormExemplo4.aspx");
        }
    }
}