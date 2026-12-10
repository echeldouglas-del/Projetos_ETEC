<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebFormRevisao.aspx.cs" Inherits="Web_Revisao29072025.WebFormRevisao" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">

    <link rel="stylesheet" href="https://stackpath.bootstrapcdn.com/bootstrap/4.1.3/css/bootstrap.min.css" integrity="sha384-MCw98/SFnGE8fJT3GXwEOngsV7Zt27NXFoaoApmYm81iuXoPkFOJwJ8ERdknLPMO" crossorigin="anonymous">

    <script src="https://stackpath.bootstrapcdn.com/bootstrap/4.1.3/js/bootstrap.min.js" integrity="sha384-ChfqqxuZUCnJSK3+MXmPNIyE6ZbWh2IMqE241rYiqJxyMiZ6OW/JmZQ5stwEULTy" crossorigin="anonymous"></script>

    <script src="https://code.jquery.com/jquery-3.3.1.slim.min.js" integrity="sha384-q8i/X+965DzO0rT7abK41JStQIAqVgRVzpbzo5smXKp4YfRvH+8abtTE1Pi6jizo" crossorigin="anonymous"></script>

    <script src="https://cdnjs.cloudflare.com/ajax/libs/popper.js/1.14.3/umd/popper.min.js" integrity="sha384-ZMP7rVo3mIykV+2+9J3UJ46jBk0WLaUAdn689aCwoqbBJiSnjAK/l8WvCWPIPm49" crossorigin="anonymous"></script>
    <link href="BOOTSTRAP/css/bootstrap.min.css" />
    <script src="BOOTSTRAP/js/bootstrap.min.js"></script>
    <script src="JQUERY/jquery-3.7.1.min.js"></script>
    <script src="POPPER/popper.min.js"></script>
    <title>Revisão</title>
</head>
<body>
        <div class="jumbotron jumbotron-fluid">
          <div class="container">
            <h1 class="display-4">Dados Pessoais</h1>
            <p class="lead">Cadastro de informações básicas</p>
          </div>
        </div>
    <form id="formrevisao" runat="server">
        <div class="container">
            <div class="row">
                <div class="col-sm">

                </div>
                <div class="col-sm">
                    <asp:Label ID="Label1" runat="server" Text="Número"></asp:Label>
                    <br />
                    <asp:TextBox ID="Número" runat="server"></asp:TextBox>
                    <br />
                    <asp:Label ID="Label2" runat="server" Text="Nome"></asp:Label>
                    <br />
                    <asp:TextBox ID="Nome" runat="server"></asp:TextBox>
                    <br />
                    <asp:Label ID="Label3" runat="server" Text="E-mail"></asp:Label>
                    <br />
                    <asp:TextBox ID="Email" runat="server"></asp:TextBox>
                    <br />
                    <asp:Label ID="Label4" runat="server" Text="Nascimento"></asp:Label>
                    <br />
                    <asp:TextBox ID="Nascimento" runat="server"></asp:TextBox>
                    <br /><br />
                    <button type="button" class="btn btn-success">Enviar</button>
                    <button type="button" class="btn btn-danger">Cancelar</button>
                </div>
                <div class="col-sm">
    </div>
  </div>
</div>
    </form>
</body>
</html>
