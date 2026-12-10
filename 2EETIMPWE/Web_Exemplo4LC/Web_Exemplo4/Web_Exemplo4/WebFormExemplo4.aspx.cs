using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Web_Exemplo4
{
    public partial class WebFormExemplo4 : System.Web.UI.Page
    {
        int i;
        string nome, whats;
        int ano;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                for (i = 1; i <= 31; i++)
                {
                    Day.Items.Add(i.ToString());
                }

                string[] meses = new string[]
                   {
                        "Janeiro", "Fevereiro", "Março", "Abril", "Maio", "Junho",
                        "Julho", "Agosto", "Setembro", "Outubro", "Novembro", "Dezembro"
                   };

                Mounth.DataSource = meses;
                Mounth.DataBind();

                for (i = 1900; i <= 2999; i++)
                {
                    Year.Items.Add(i.ToString());
                }
            }

        }

        protected void btnEnviar_Click(object sender, EventArgs e)
        {
            Session["Nome"] = txtNome.Text.ToUpper();
            Session["Whats"] = txtWhats.Text;
            Session["Ano"] = Year.Text;
            Response.Redirect("WebFormRecebeDados.aspx");
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            txtNome.Text = string.Empty;
            txtWhats.Text = string.Empty;
            Day.Items.Clear();
            Mounth.Items.Clear();
            Year.Items.Clear();
            Response.Redirect("WebFormExemplo4.aspx");
        }
    }
}