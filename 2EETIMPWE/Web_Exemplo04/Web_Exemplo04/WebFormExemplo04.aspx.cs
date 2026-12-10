using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Web_Exemplo04
{
    public partial class WebFormExemplo04 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            for (int i = 1; i < 32; i++) {
                DropDownList1.Items.Add(new ListItem(i.ToString()));
            }
            for (int i = 1899; i < 2100; i++)
            {
                DropDownList3.Items.Add(new ListItem(i.ToString()));
            }
        }
 
        protected void DropDownList1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}