<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="AtividadePratica_2Bimestre.WebForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link rel="stylesheet" href="https://stackpath.bootstrapcdn.com/bootstrap/4.1.3/css/bootstrap.min.css" integrity="sha384-MCw98/SFnGE8fJT3GXwEOngsV7Zt27NXFoaoApmYm81iuXoPkFOJwJ8ERdknLPMO" crossorigin="anonymous"/>
    <script src="https://code.jquery.com/jquery-3.3.1.slim.min.js" integrity="sha384-q8i/X+965DzO0rT7abK41JStQIAqVgRVzpbzo5smXKp4YfRvH+8abtTE1Pi6jizo" crossorigin="anonymous"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/popper.js/1.14.3/umd/popper.min.js" integrity="sha384-ZMP7rVo3mIykV+2+9J3UJ46jBk0WLaUAdn689aCwoqbBJiSnjAK/l8WvCWPIPm49" crossorigin="anonymous"></script>
    <script src="https://stackpath.bootstrapcdn.com/bootstrap/4.1.3/js/bootstrap.min.js" integrity="sha384-ChfqqxuZUCnJSK3+MXmPNIyE6ZbWh2IMqE241rYiqJxyMiZ6OW/JmZQ5stwEULTy" crossorigin="anonymous"></script>
    <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>
</head>
<body>
    <div class="jumbotron jumbotron-fluid bg-dark ">
  <div class="container">
    <h1 class="text-light display-4 d-flex justify-content-center">Cálculo de Média</h1>
  </div>
</div>
    <br />
    <form id="form1" runat="server">
         <div class="container">
             <div class="row">
                  <div class="col-sm">

                  </div>
                <div class="col-sm">
                    <div class="d-flex flex-column">
                    <asp:Label ID="Label2" runat="server" Text="Label">Nome: </asp:Label>
                    <br />
                    <asp:TextBox ID="nome" runat="server"></asp:TextBox>
                    <br />
                    <asp:Label qID="Label1" runat="server" Text="Label">Número: </asp:Label>
                    <br />
                    <asp:TextBox ID="numero" runat="server"></asp:TextBox>
                    <br />
                    <asp:Label ID="Label3" runat="server" Text="Label">1º Nota: </asp:Label>
                    <br />
                    <asp:TextBox ID="nota1" runat="server"></asp:TextBox>
                    <br />
                    <asp:Label ID="Label4" runat="server" Text="Label">2º Nota: </asp:Label>
                    <br />
                    <asp:TextBox ID="nota2" runat="server"></asp:TextBox>
                    
                    <br/>
                    <asp:Label ID="Label6" runat="server" Text="Label">Média: </asp:Label>
                    <br />
                    <asp:TextBox ID="Media" runat="server" Enabled="false"></asp:TextBox>
                    <br />
                    <asp:Label ID="Label5" runat="server" Text="Label">Conceito: </asp:Label>
                    <br />
                    <asp:TextBox ID="Conceito" runat="server" Enabled="false"></asp:TextBox>
                    <br /><br />
                    </div>
                    <asp:Button ID="Calcular" runat="server" Text="Calcular" class="btn btn-success mx-2" OnClick="Calcular_Click" />
                    <asp:Button ID="Cancelar" runat="server" Text="Cancelar" class="btn btn-warning mx-2" OnClick="Cancelar_Click" />
                    <asp:Button ID="Imprimir" runat="server" Text="Imprimir" class="btn btn-primary mx-2"  OnClick="Imprimir_Click"/>
                    <br /><br />
                    <asp:Button ID="Creditos" runat="server" Text="Créditos" class="btn btn-danger mx-2" OnClick="Creditos_Click" />
                    <br /><br /><br />

                    </div>

                     <div class="col-sm">

                     </div>
                </div>
            </div>
    </form>
</body>
</html>
