using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Web_BdProd01
{
    public partial class WebFormBdProd01 : System.Web.UI.Page
    {
        ClassBanco bd = new ClassBanco();
        protected void Page_Load(object sender, EventArgs e)
        {
            GridView1.DataMember = "tabprod";
            GridView1.DataSource = bd.RetornaDataSet();
            GridView1.DataBind();
        }
    }
}