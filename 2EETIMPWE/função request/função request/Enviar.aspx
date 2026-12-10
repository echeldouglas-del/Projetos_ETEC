<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Enviar.aspx.cs" Inherits="função_request.Enviar" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Enviar Dados</title>
    <link rel="stylesheet" href="https://stackpath.bootstrapcdn.com/bootstrap/4.1.3/css/bootstrap.min.css" integrity="sha384-MCw98/SFnGE8fJT3GXwEOngsV7Zt27NXFoaoApmYm81iuXoPkFOJwJ8ERdknLPMO" crossorigin="anonymous"/>
    <script src="https://code.jquery.com/jquery-3.3.1.slim.min.js" integrity="sha384-q8i/X+965DzO0rT7abK41JStQIAqVgRVzpbzo5smXKp4YfRvH+8abtTE1Pi6jizo" crossorigin="anonymous"></script>
<script src="https://cdnjs.cloudflare.com/ajax/libs/popper.js/1.14.3/umd/popper.min.js" integrity="sha384-ZMP7rVo3mIykV+2+9J3UJ46jBk0WLaUAdn689aCwoqbBJiSnjAK/l8WvCWPIPm49" crossorigin="anonymous"></script>
<script src="https://stackpath.bootstrapcdn.com/bootstrap/4.1.3/js/bootstrap.min.js" integrity="sha384-ChfqqxuZUCnJSK3+MXmPNIyE6ZbWh2IMqE241rYiqJxyMiZ6OW/JmZQ5stwEULTy" crossorigin="anonymous"></script>
    <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>
</head>
<body>
        <div class="jumbotron jumbotron-fluid bg-dark text-white">
  <div class="container">
    <h1 class="display-4 d-flex justify-content-center"><b>Enviar Dados</b></h1>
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
                    <asp:Label ID="Label2" runat="server" Text="Label">Código: </asp:Label>
                    <br />
                    <asp:TextBox ID="codigo" runat="server"></asp:TextBox>
                    <br />
                    <asp:Label qID="Label1" runat="server" Text="Label">Nome: </asp:Label>
                    <br />
                    <asp:TextBox ID="nome" runat="server"></asp:TextBox>
                    <br />
                    <asp:Label ID="Label3" runat="server" Text="Label">Email: </asp:Label>
                    <br />
                    <asp:TextBox ID="email" runat="server"></asp:TextBox>
                        </div>
                        <br /><br />
                    <asp:Button ID="enviar" runat="server" Text="Enviar" class="btn btn-success mx-2"/>
                    <asp:Button ID="limpa" runat="server" Text="Limpa" class="btn btn-danger mx-2"/>

                    </div>

                     <div class="col-sm">

                     </div>
            </div>
    </form>
</body>
</html>