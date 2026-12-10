<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebFormExemplo04.aspx.cs" Inherits="Web_Exemplo04.WebFormExemplo04" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link rel="stylesheet" href="https://stackpath.bootstrapcdn.com/bootstrap/4.1.3/css/bootstrap.min.css" integrity="sha384-MCw98/SFnGE8fJT3GXwEOngsV7Zt27NXFoaoApmYm81iuXoPkFOJwJ8ERdknLPMO" crossorigin="anonymous"/>
<script src="https://stackpath.bootstrapcdn.com/bootstrap/4.1.3/js/bootstrap.min.js" integrity="sha384-ChfqqxuZUCnJSK3+MXmPNIyE6ZbWh2IMqE241rYiqJxyMiZ6OW/JmZQ5stwEULTy" crossorigin="anonymous"></script>
    <script src="https://code.jquery.com/jquery-3.3.1.slim.min.js" integrity="sha384-q8i/X+965DzO0rT7abK41JStQIAqVgRVzpbzo5smXKp4YfRvH+8abtTE1Pi6jizo" crossorigin="anonymous"></script>
<script src="https://cdnjs.cloudflare.com/ajax/libs/popper.js/1.14.3/umd/popper.min.js" integrity="sha384-ZMP7rVo3mIykV+2+9J3UJ46jBk0WLaUAdn689aCwoqbBJiSnjAK/l8WvCWPIPm49" crossorigin="anonymous"></script>
    <title>Exemplo 4</title>

</head>
<body>
        <div class="jumbotron jumbotron-fluid bg-dark text-white">
  <div class="container">
    <h1 class="display-4">Dados Pessoais</h1>
    <p class="lead">Programação Web II
    </p>
  </div>
</div>
    <form id="form1" runat="server">
        <div class="container">
  <div class="row">
    <div class="col-sm">
     
    </div>
    <div class="col-sm">
        <asp:Label ID="Label1" runat="server" Text="Nome Completo"></asp:Label>
        <asp:TextBox runat="server" class="form-control" type="text" placeholder="Nome Completo"></asp:TextBox>
        <br /> 
        <asp:Label ID="Label2" runat="server" Text="Telefone"></asp:Label>
        <asp:TextBox runat="server" class="form-control" type="text" placeholder="Telefone"></asp:TextBox>
        <br />
        <asp:Label ID="Label3" runat="server" Text="Calendário"></asp:Label>
        <br />
        <div style="text-align: center;">
        <asp:DropDownList ID="DropDownList1" runat="server" OnSelectedIndexChanged="DropDownList1_SelectedIndexChanged">
        </asp:DropDownList>
        <asp:Label ID="Label4" runat="server" Text="Label"> / </asp:Label>
        <asp:DropDownList ID="DropDownList2" runat="server">
            <asp:ListItem runat="server" id="jan">Janeiro</asp:ListItem>
            <asp:ListItem runat="server" id="fev">Fevereiro</asp:ListItem>
            <asp:ListItem runat="server" id="mar">Março</asp:ListItem>
            <asp:ListItem runat="server" id="abr">Abril</asp:ListItem>
            <asp:ListItem runat="server" id="may">Maio</asp:ListItem>
            <asp:ListItem runat="server" id="jun">Junho</asp:ListItem>
            <asp:ListItem runat="server" id="jul">Julho</asp:ListItem>
            <asp:ListItem runat="server" id="ago">Agosto</asp:ListItem>
            <asp:ListItem runat="server" id="set">Setembro</asp:ListItem>
            <asp:ListItem runat="server" id="out">Outubro</asp:ListItem>
            <asp:ListItem runat="server" id="nov">Novembro</asp:ListItem>
            <asp:ListItem runat="server" id="dez">Dezembro</asp:ListItem>
        </asp:DropDownList>
        <asp:Label ID="Label5" runat="server" Text="Label"> / </asp:Label>
        <asp:DropDownList ID="DropDownList3" runat="server"></asp:DropDownList>
            </div>
        <br/>
        <br />
        <br />
        <asp:Button ID="Button1" runat="server" Text="Enviar" class="btn btn-success"/>
        <asp:Button ID="Button2" runat="server" Text="Enviar" class="btn btn-danger"/>

    </div>
    <div class="col-sm">
      
    </div>
  </div>
</div>
    </form>

</body>

</html>
