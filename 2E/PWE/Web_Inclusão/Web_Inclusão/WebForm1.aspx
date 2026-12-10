<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="Web_Inclusão.WebForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Pesquisa de Produto</title>

     <!-- Links Externos CDN -->

   <!-- <link rel="stylesheet" href="https://stackpath.bootstrapcdn.com/bootstrap/4.1.3/css/bootstrap.min.css" integrity="sha384-MCw98/SFnGE8fJT3GXwEOngsV7Zt27NXFoaoApmYm81iuXoPkFOJwJ8ERdknLPMO" crossorigin="anonymous">
    <script src="https://stackpath.bootstrapcdn.com/bootstrap/4.1.3/js/bootstrap.min.js" integrity="sha384-ChfqqxuZUCnJSK3+MXmPNIyE6ZbWh2IMqE241rYiqJxyMiZ6OW/JmZQ5stwEULTy" crossorigin="anonymous"></script>
    <script src="https://code.jquery.com/jquery-3.3.1.slim.min.js" integrity="sha384-q8i/X+965DzO0rT7abK41JStQIAqVgRVzpbzo5smXKp4YfRvH+8abtTE1Pi6jizo" crossorigin="anonymous"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/popper.js/1.14.3/umd/popper.min.js" integrity="sha384-ZMP7rVo3mIykV+2+9J3UJ46jBk0WLaUAdn689aCwoqbBJiSnjAK/l8WvCWPIPm49" crossorigin="anonymous"></script>
    <script src="https://unpkg.com/sweetalert/dist/sweetalert.min.js"></script>  -->

      <!-- Links Locais -->
        <link rel="stylesheet" href="bootstrap-4.1.3-dist/css/bootstrap.min.css" />
        <script src="bootstrap-4.1.3-dist/js/bootstrap.min.js"></script>
        <script src="JQuery/jquery-3.7.1.min.js"></script>
        <script src="popper/popper.js"></script>
        <script src="sweetalert/sweetalert.min.js"></script>
</head>
<body>
   <div class="jumbotron jumbotron-fluid">
      <div class="container">
        <h1 class="display-4">Inclusão de Produto</h1>
        <p class="lead">SisProd - versão 1.0</p>
      </div>
    </div>
    <form class="font-weight-bold" id="form1" runat="server">
        <div class="container">
          <div class="row">

            <div class="col-6">
            <asp:Label ID="Label1" runat="server" Text="Código"></asp:Label>
            <asp:TextBox class="form-control font-weight-bold" ID="txtcodigo" runat="server"></asp:TextBox>
             
            <asp:Label ID="Label2" runat="server" Text="Produto"></asp:Label>
            <asp:TextBox class="form-control font-weight-bold" ID="txtprod" runat="server"></asp:TextBox>
             
            <asp:Label ID="Label3" runat="server" Text="Descrição" ></asp:Label>
            <asp:TextBox class="form-control font-weight-bold" ID="txtdesc" runat="server"></asp:TextBox>
            
            <asp:Label ID="Label4" runat="server" Text="Valor"></asp:Label>
                <asp:TextBox class="form-control font-weight-bold" ID="txtvalor" runat="server" OnTextChanged="TextBox3_TextChanged"></asp:TextBox>
                
            <asp:Label ID="Label5" runat="server" Text="Fornecedor"></asp:Label>
            <asp:TextBox class="form-control font-weight-bold" ID="txtfor" runat="server"></asp:TextBox>
                <div class="text-center">
                    <asp:Button class="btn btn-success" ID="Incluir" runat="server" Text="Incluir" OnClick="Incluir_Click" />
                    <asp:Button class="btn btn-danger" ID="btnCancelar" runat="server" Text="Cancelar" OnClick="btnCancelar_Click" />
            </div>
            </div>
              </div>
          </div>
    </form>
</body>
</html>
