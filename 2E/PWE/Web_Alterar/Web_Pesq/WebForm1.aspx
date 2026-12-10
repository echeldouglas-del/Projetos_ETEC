<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="Web_Pesq.WebForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Pesquisa de Produtos</title>
    <!--<link rel="stylesheet" href="https://stackpath.bootstrapcdn.com/bootstrap/4.1.3/css/bootstrap.min.css" integrity="sha384-MCw98/SFnGE8fJT3GXwEOngsV7Zt27NXFoaoApmYm81iuXoPkFOJwJ8ERdknLPMO" crossorigin="anonymous">
    <script src="https://code.jquery.com/jquery-3.3.1.slim.min.js" integrity="sha384-q8i/X+965DzO0rT7abK41JStQIAqVgRVzpbzo5smXKp4YfRvH+8abtTE1Pi6jizo" crossorigin="anonymous"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/popper.js/1.14.3/umd/popper.min.js" integrity="sha384-ZMP7rVo3mIykV+2+9J3UJ46jBk0WLaUAdn689aCwoqbBJiSnjAK/l8WvCWPIPm49" crossorigin="anonymous"></script>
    <script src="https://stackpath.bootstrapcdn.com/bootstrap/4.1.3/js/bootstrap.min.js" integrity="sha384-ChfqqxuZUCnJSK3+MXmPNIyE6ZbWh2IMqE241rYiqJxyMiZ6OW/JmZQ5stwEULTy" crossorigin="anonymous"></script>
    <script src="https://unpkg.com/sweetalert/dist/sweetalert.min.js"> </script>-->

    <link rel="stylesheet" href="bootstrap-4.1.3-dist/css/bootstrap.min.css" />
    <script src="bootstrap-4.1.3-dist/js/bootstrap.min.js"></script>
    <script src="JQuery/jquery-3.7.1.min.js"></script>
    <script src="popper/popper.js"></script>
    <script src="sweetalert/sweetalert.min.js"></script>
</head>
<body>
    <div class="jumbotron jumbotron-fluid">
        <div class="container">
            <h1 class="display-4">Atividade</h1>
            <p class="lead">
                Programação Web II
            </p>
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
                    <asp:TextBox class="form-control font-weight-bold" ID="txtProduto" runat="server"></asp:TextBox>
                    <asp:Label ID="Label3" runat="server" Text="Descrição"></asp:Label>
                    <asp:TextBox class="form-control font-weight-bold" ID="txtDesc" runat="server" Height="150px"></asp:TextBox>
                    <asp:Label ID="Label4" runat="server" Text="Valor"></asp:Label>
                    <asp:TextBox class="form-control font-weight-bold" ID="txtValor" runat="server"></asp:TextBox>
                    <asp:Label ID="Label5" runat="server" Text="Fornecedor"></asp:Label>
                    <asp:TextBox class="form-control font-weight-bold" ID="txtFor" runat="server"></asp:TextBox>
                           <div class="text-center">    
                               <br/> <br/>
                                <asp:Button class="btn btn-success" ID="btnPesquisar" runat="server" Text="Pesquisar" OnClick="btnPesquisar_Click" />
                               <asp:Button class="btn btn-info" ID="btnAtualizar" runat="server" Text="Atualizar" OnClick="btnAtualizar_Click" />
                                <asp:Button class="btn btn-danger" ID="btnCancelar" runat="server" Text="Cancelar" OnClick="btnCancelar_Click" />
                     </div>
                             </div>
                     <div class="col-sm"></div>
                         </div>
                    </div>

                    
         <div class="col-sm"></div>

    </form>
</body>
</html>
