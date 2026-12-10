using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AtividadePratica_2Bimestre
{
    public partial class WebForm2 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            rnome.Text = Session["rnome"].ToString();
            rnumero.Text = Session["rnumero"].ToString();
            rnota1.Text = Session["rnota1"].ToString();
            rnota2.Text = Session["rnota2"].ToString();
            rMedia.Text = Session["rMedia"].ToString();
            rConceito.Text = Session["rConceito"].ToString();
        }

        protected void Home_Click(object sender, EventArgs e)
        {
            Response.Redirect("WebForm1.aspx");
        }
    }
}