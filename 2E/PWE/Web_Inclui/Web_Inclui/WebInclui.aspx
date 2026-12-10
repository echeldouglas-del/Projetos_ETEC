<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebInclui.aspx.cs" Inherits="Web_Inclui.WebInclui" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link rel="stylesheet" href="bootstrap-4.1.3-dist/css/bootstrap.min.css" />
    <script src="bootstrap-4.1.3-dist/js/bootstrap.min.js"></script>
    <script src="JQuery/jquery-3.7.1.min.js"></script>
    <script src="popper/popper.js"></script>
    <script src="sweetalert/sweetalert.min.js"></script>
    <title>Cadastro de Produtos</title>
</head>
<body>
    <div class="jumbotron jumbotron-fluid">
        <div class="container">
            <h1 class="display-4">Relação de Produto</h1>
            <p class="lead">
                SisProd - versão 1.0
            </p>
        </div>

    </div>

    <form class="font-weight-bold" id="form1" runat="server">
        <div class="container">
            <div class="row">
                <div class="col-3"></div>
                <div class="container">
                    <div class="row">
                        <div class="col-sm"></div>

                        <div class="col-6">
                            <asp:Label ID="Label1" runat="server" Text="Código"></asp:Label>
                            <asp:TextBox class="form-control font-weight-bold" ID="txtCodigo" runat="server" OnTextChanged="txtCodigo_TextChanged"></asp:TextBox>
                            <br />

                            <asp:Label ID="Label2" runat="server" Text="Produto"></asp:Label>
                            <asp:TextBox ID="txtProd" runat="server"></asp:TextBox>
                            <br />

                            <asp:Label ID="Label3" runat="server" Text="Descricao"></asp:Label>
                            <asp:TextBox ID="txtDesc" runat="server"></asp:TextBox>
                            <br />
                            <asp:Label ID="Label4" runat="server" Text="Valor"></asp:Label>
                            <asp:TextBox ID="TxtValor" runat="server"></asp:TextBox>
                            <br />

                            <asp:Label ID="Label5" runat="server" Text="Fornecedor"></asp:Label>
                            <asp:TextBox ID="txtFor" runat="server"></asp:TextBox>
                            <br />

                            <div class="text-center">
                                <asp:Button class="btn btn-success" ID="btnPesquisar" runat="server" Text="Cadastar" OnClick="btnPesquisar_Click" />
                                <asp:Button class="btn btn-danger" ID="btnCancelar" runat="server" Text="Cancelar" OnClick="btnCancelar_Click" />
                            </div>

                        </div>



                    </div>

                </div>
            </div>

        </div>
    </form>

</body>
</html>
