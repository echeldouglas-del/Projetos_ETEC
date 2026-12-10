<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebFormRecebeDados.aspx.cs" Inherits="Web_Exemplo4.WebFormRecebeDados" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link rel="stylesheet" href="https://stackpath.bootstrapcdn.com/bootstrap/4.1.3/css/bootstrap.min.css" integrity="sha384-MCw98/SFnGE8fJT3GXwEOngsV7Zt27NXFoaoApmYm81iuXoPkFOJwJ8ERdknLPMO" crossorigin="anonymous"/>
<script src="https://stackpath.bootstrapcdn.com/bootstrap/4.1.3/js/bootstrap.min.js" integrity="sha384-ChfqqxuZUCnJSK3+MXmPNIyE6ZbWh2IMqE241rYiqJxyMiZ6OW/JmZQ5stwEULTy" crossorigin="anonymous"></script>
    <script src="https://code.jquery.com/jquery-3.3.1.slim.min.js" integrity="sha384-q8i/X+965DzO0rT7abK41JStQIAqVgRVzpbzo5smXKp4YfRvH+8abtTE1Pi6jizo" crossorigin="anonymous"></script>
<script src="https://cdnjs.cloudflare.com/ajax/libs/popper.js/1.14.3/umd/popper.min.js" integrity="sha384-ZMP7rVo3mIykV+2+9J3UJ46jBk0WLaUAdn689aCwoqbBJiSnjAK/l8WvCWPIPm49" crossorigin="anonymous"></script>

    <title>Dados Recebidos</title>
</head>
<body>
    <div class="jumbotron jumbotron-fluid bg-dark text-light">
  <div class="container">
    <h1 class="display-4">Dados Recebidos</h1>
    <p class="lead">Programação Asp.Net</p>
  </div>
</div>
     <form id="form1" runat="server">
   
     <div class="container bg-dark text-light" style="max-width: 500px; margin-top: 20px;border-radius:10px">
         
         <!-- Formulário de Dados -->
        
         <asp:Label ID="Label1" runat="server" Text="Nome Completo"></asp:Label><br /><br />
         <asp:TextBox ID="txtNome" runat="server" class="form-control" placeholder="" ReadOnly="True"></asp:TextBox><br />

         <asp:Label ID="Label2" runat="server" Text="WhatsApp"></asp:Label><br /><br />
         <asp:TextBox ID="txtWhats" runat="server" class="form-control" placeholder="" ReadOnly="True"></asp:TextBox><br />

         <asp:Label ID="Label3" runat="server" Text="Idade"></asp:Label><br /><br />
         <asp:TextBox ID="txtidade" runat="server" class="form-control" placeholder="" ReadOnly="True"></asp:TextBox><br />
         <div class="text-center">
              <asp:Button ID="btnHome" runat="server" Text="Home"
                  class="btn btn-success" Width="100px" OnClick="btnHome_Click" />
            <br /> <br />
        </div>
         </div>
         </form>
</body>
</html>
