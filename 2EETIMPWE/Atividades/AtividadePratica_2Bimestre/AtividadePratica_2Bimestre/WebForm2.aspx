<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm2.aspx.cs" Inherits="AtividadePratica_2Bimestre.WebForm2" %>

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
    <h1 class="text-light display-4 d-flex justify-content-center">Dados Recebidos</h1>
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
                    <asp:TextBox ID="rnome" runat="server" Enabled="false"></asp:TextBox>
                    <br />
                    <asp:Label qID="Label1" runat="server" Text="Label">Número: </asp:Label>
                    <br />
                    <asp:TextBox ID="rnumero" runat="server" Enabled="false"></asp:TextBox>
                    <br />
                    <asp:Label ID="Label3" runat="server" Text="Label">1º Nota: </asp:Label>
                    <br />
                    <asp:TextBox ID="rnota1" runat="server" Enabled="false"></asp:TextBox>
                    <br />
                    <asp:Label ID="Label4" runat="server" Text="Label">2º Nota: </asp:Label>
                    <br />
                    <asp:TextBox ID="rnota2" runat="server" Enabled="false"></asp:TextBox>
                    
                    <br/>
                    <asp:Label ID="Label6" runat="server" Text="Label">Média: </asp:Label>
                    <br />
                    <asp:TextBox ID="rMedia" runat="server" Enabled="false"></asp:TextBox>
                    <br />
                    <asp:Label ID="Label5" runat="server" Text="Label">Conceito: </asp:Label>
                    <br />
                    <asp:TextBox ID="rConceito" runat="server" Enabled="false"></asp:TextBox>
                    <br /><br />
                    </div>
                    <asp:Button ID="Home" runat="server" Text="Home" class="btn btn-outline-success mx-2" OnClick="Home_Click" />
                    <br /><br /><br />

                    </div>

                     <div class="col-sm">

                     </div>
                </div>
            </div>
    </form>
</body>
</html>
