using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Net.Mime;
using System.Web;
using System.Web.Services.Description;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AtividadePratica_2Bimestre
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Label5.Visible = false;
            Conceito.Visible = false;
            Label6.Visible = false;
            Media.Visible = false;
        }


        public void Calcular_Click(object sender, EventArgs e)
        {
            try
            {
                if (nome.Text == "" || numero.Text == "")
                {
                    string script = "Swal.fire({ title: 'Erro', text: 'Preencha todas as caixas de texto.', icon: 'error' });";
                    ClientScript.RegisterStartupScript(this.GetType(), "SweetAlert", script, true);
                }
                else
                {
                    double media = (double.Parse(nota1.Text) + double.Parse(nota2.Text)) / 2;
                    Label5.Visible = true;
                    Conceito.Visible = true;
                    Label6.Visible = true;
                    Media.Visible = true;
                    if (media < 0 || media > 10 || nota1.Text == "" || nota2.Text == "")
                    {
                        Label5.Visible = false;
                        Conceito.Visible = false;
                        Label6.Visible = false;
                        Media.Visible = false;
                        string script = "Swal.fire({ title: 'Erro', text: 'As notas devem estar entre 0 e 10', icon: 'error' });";
                        ClientScript.RegisterStartupScript(this.GetType(), "SweetAlert", script, true);
                    }
                    if (media < 5)
                    {
                        Media.ForeColor = Color.Red;
                        Media.Text = media.ToString();
                        Conceito.ForeColor = Color.Red;
                        Conceito.Text = "I - Insuficiente";
                    }
                    else if (media >= 5 && media < 7)
                    {
                        Media.ForeColor = Color.Green;
                        Media.Text = media.ToString();
                        Conceito.ForeColor = Color.Green;
                        Conceito.Text = "R - Regular";
                    }
                    else if (media >= 7 && media < 9)
                    {
                        Media.ForeColor = Color.Green;
                        Media.Text = media.ToString();
                        Conceito.ForeColor = Color.Green;
                        Conceito.Text = "B - Bom";
                    }
                    if(media >= 9)
                    {
                        Media.ForeColor = Color.Blue;
                        Media.Text = media.ToString();
                        Conceito.ForeColor = Color.Blue;
                        Conceito.Text = "MB - Muito Bom";
                    }
                    else if (media >= 9 && media <= 10)
                    {
                        Label5.Visible = false;
                        Conceito.Visible = false;
                        Label6.Visible = false;
                        Media.Visible = false;
                        string script = "Swal.fire({ title: 'Erro', text: 'A média deve estar entre 0 e 10.', icon: 'error' });";
                        ClientScript.RegisterStartupScript(this.GetType(), "SweetAlert", script, true);
                    }
                }
            }
            catch (FormatException ex)
            {
                    string script = "Swal.fire({ title: 'Erro', text: 'Preencha todas as caixas de texto.', icon: 'error' });";
                    ClientScript.RegisterStartupScript(this.GetType(), "SweetAlert", script, true);
            }
            }

        protected void Cancelar_Click(object sender, EventArgs e)
        {
            nome.Text = "";
            numero.Text = "";
            nota1.Text = "";
            nota2.Text = "";
        }

        protected void Imprimir_Click(object sender, EventArgs e)
        {
            try
            {
                if (nome.Text == "" || numero.Text == "")
                {
                    string script = "Swal.fire({ title: 'Erro', text: 'Preencha todas as caixas de texto.', icon: 'error' });";
                    ClientScript.RegisterStartupScript(this.GetType(), "SweetAlert", script, true);
                }
                else
                {
                    double media = (double.Parse(nota1.Text) + double.Parse(nota2.Text)) / 2;
                    Label5.Visible = true;
                    Conceito.Visible = true;
                    Label6.Visible = true;
                    Media.Visible = true;
                    if (media < 0 || media > 10 || nota1.Text == "" || nota2.Text == "")
                    {
                        Label5.Visible = false;
                        Conceito.Visible = false;
                        Label6.Visible = false;
                        Media.Visible = false;
                        string script = "Swal.fire({ title: 'Erro', text: 'As notas devem estar entre 0 e 10', icon: 'error' });";
                        ClientScript.RegisterStartupScript(this.GetType(), "SweetAlert", script, true);
                    }
                    if (media < 5)
                    {
                        Media.ForeColor = Color.Red;
                        Media.Text = media.ToString();
                        Conceito.ForeColor = Color.Red;
                        Conceito.Text = "I - Insuficiente";
                    }
                    else if (media >= 5 && media < 7)
                    {
                        Media.ForeColor = Color.Green;
                        Media.Text = media.ToString();
                        Conceito.ForeColor = Color.Green;
                        Conceito.Text = "R - Regular";
                    }
                    else if (media >= 7 && media < 9)
                    {
                        Media.ForeColor = Color.Green;
                        Media.Text = media.ToString();
                        Conceito.ForeColor = Color.Green;
                        Conceito.Text = "B - Bom";
                    }
                    if (media >= 9)
                    {
                        Media.ForeColor = Color.Blue;
                        Media.Text = media.ToString();
                        Conceito.ForeColor = Color.Blue;
                        Conceito.Text = "MB - Muito Bom";
                    }
                    else if (media >= 9 && media <= 10)
                    {
                        Label5.Visible = false;
                        Conceito.Visible = false;
                        Label6.Visible = false;
                        Media.Visible = false;
                        string script = "Swal.fire({ title: 'Erro', text: 'A média deve estar entre 0 e 10.', icon: 'error' });";
                        ClientScript.RegisterStartupScript(this.GetType(), "SweetAlert", script, true);
                    }
                    Session["rnome"] = nome.Text.ToUpper();
                    Session["rnumero"] = numero.Text;
                    Session["rnota1"] = nota1.Text;
                    Session["rnota2"] = nota2.Text;
                    Session["rMedia"] = Media.Text;
                    Session["rConceito"] = Conceito.Text;
                    Response.Redirect("WebForm2.aspx");
                }
                }catch (FormatException ex)
            {
                string script = "Swal.fire({ title: 'Erro', text: 'Preencha todas as caixas de texto.', icon: 'error' });";
                ClientScript.RegisterStartupScript(this.GetType(), "SweetAlert", script, true);
            } 
        }

        public void Creditos_Click(object sender, EventArgs e)
        {
            string script = "Swal.fire({ title: 'Créditos', text: 'Artur Borges de Carvalho - Nº08 e Danilo Henrique Bonini - Nº10', icon: 'info' });";
            ClientScript.RegisterStartupScript(this.GetType(), "SweetAlert", script, true);
        }
    }
}