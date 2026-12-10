<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="Win_BD02.WebForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="bootstrap-4.1.3-dist/css/bootstrap.min.css" rel="stylesheet" />
    <script src="bootstrap-4.1.3-dist/js/bootstrap.min.js"></script>
    <script src="bootstrap-4.1.3-dist/js/popper.js"></script>
    <script src="bootstrap-4.1.3-dist/js/jquery-3.7.1.min.js"></script>
</head>
<body>
    <div class="jumbotron jumbotron-fluid">
        <div class="container">
            <h1 class="display-4">Relação de Produtos</h1>
            <p class="lead">SisProd - versão 1.0</p>
        </div>
    </div>
    <form id="form1" runat="server">
        <div class="container">
            <div class="row">
                <div class="col-sm"></div>

                <div class="col-sm">
                    <table>
                        <tr>
                            <td><asp:Label ID="Label1" runat="server" Text="Código:"></asp:Label></td>
                            <br />
                            <td><asp:TextBox ID="TextBox1" runat="server"></asp:TextBox></td>
                        </tr>
                        <tr>
                            <td><asp:Label ID="Label2" runat="server" Text="Produto:"></asp:Label></td>
                            <br />
                            <td><asp:Label ID="Produto" runat="server" Text=""></asp:Label></td>
                        </tr>
                        <tr>
                            <td><asp:Label ID="Label4" runat="server" Text="Descrição:"></asp:Label></td>
                            <br />
                            <td><asp:Label ID="Descrição" runat="server" Text=""></asp:Label></td>
                        </tr>
                         <tr>
                             <td><asp:Label ID="Label6" runat="server" Text="Valor:"></asp:Label></td>
                            <br />
                             <td><asp:Label ID="Valor" runat="server" Text=""></asp:Label></td>
                         </tr>
                         <tr>
                             <td><asp:Label ID="Label8" runat="server" Text="Fornecedor:"></asp:Label></td>
                            <br />
                             <td><asp:Label ID="Fornecedor" runat="server" Text=""></asp:Label></td>
                         </tr>
                    </table>
                </div>

                <div class="col-sm"></div>
            </div>
        </div>
    </form>
</body>
</html>
