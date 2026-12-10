<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebFormBdProd02.aspx.cs" Inherits="Web_BdProd02.WebFormBdProd02" %>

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
    </div>
   <div class="jumbotron jumbotron-fluid">
      <div class="container">
        <h1 class="display-4">Pesquisa de Produto</h1>
        <p class="lead">SisProd - versão 1.0</p>
      </div>
    </div>
    <form class="font-weight-bold" id="form1" runat="server">
        <div class="container">
          <div class="row">
            <div class="col-sm"></div>

            <div class="col-6">
             
                     <asp:Label ID="Label1" runat="server" Text="Código"></asp:Label>
                     <asp:TextBox class="form-control font-weight-bold" ID="txtCodigo" runat="server"></asp:TextBox>
             
                     <asp:Label ID="Label2" runat="server" Text="Produto"></asp:Label>
                     <asp:Label class="form-control"  ID="lblProd" runat="server" Text=""></asp:Label>
             
                     <asp:Label ID="Label3" runat="server" Text="Descrição" ></asp:Label>
                     <asp:Label class="form-control" ID="lblDesc" runat="server" Text="" Height="150px"></asp:Label>
            
                     <asp:Label ID="Label4" runat="server" Text="Valor"></asp:Label>
                     <asp:Label class="form-control" ID="lblValor" runat="server" Text=""></asp:Label>
                
                     <asp:Label ID="Label5" runat="server" Text="Fornecedor"></asp:Label>
                     <asp:Label class="form-control" ID="lblFor" runat="server" Text=""></asp:Label>
                  
                     <div class="text-center"><br /><br />
                     <asp:Button class="btn btn-success" ID="btnPesquisar" runat="server" Text="Pesquisar" OnClick="btnPesquisar_Click" />
                     <asp:Button class="btn btn-danger" ID="btnCancelar" runat="server" Text="Cancelar" OnClick="btnCancelar_Click" />
                    </div>
            </div>

            <div class="col-sm"></div>
          </div>
        </div>
    </form>
</body>
</html>
