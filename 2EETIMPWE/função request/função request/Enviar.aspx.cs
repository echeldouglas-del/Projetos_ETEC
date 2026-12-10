using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace função_request
{
    public partial class Enviar : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Calcular_Click(object sender, EventArgs e)
        {
            if (codigo.Text == "")
            {
                string script = "Swal.fire({ title: 'Erro', text: 'Campo Código está vazio.', icon: 'error' });";
                ClientScript.RegisterStartupScript(this.GetType(), "SweetAlert", script, true);
                codigo.Focus();
            }

        }
    }
}