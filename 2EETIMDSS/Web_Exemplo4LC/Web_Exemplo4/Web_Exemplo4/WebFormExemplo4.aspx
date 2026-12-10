<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebFormExemplo4.aspx.cs" Inherits="Web_Exemplo4.WebFormExemplo4"%>
.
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
    <div class="jumbotron jumbotron-fluid bg-dark text-light">
      <div class="container">
        <h1 class="display-4">Dados Pessoais</h1>
        <p class="lead">Programação Web II</p>
      </div>
    </div>

    <form id="form1" runat="server">
      
        <div class="container" style="max-width: 500px; margin-top: 20px;">
            
            <!-- Formulário de Dados -->
           
            <asp:Label ID="Label1" runat="server" Text="Nome Completo"></asp:Label><br /><br />
            <asp:TextBox ID="txtNome" runat="server" class="form-control" placeholder="Nome Completo"></asp:TextBox><br />

            <asp:Label ID="Label2" runat="server" Text="WhatsApp"></asp:Label><br /><br />
            <asp:TextBox ID="txtWhats" runat="server" class="form-control" placeholder="(99)99999-9999"></asp:TextBox><br />

            <asp:Label ID="Label3" runat="server" Text="Data de Nascimento"></asp:Label><br /><br />
          
            <div class="container">
                <div class="row">
                    <div class="col-sm">
                        <asp:DropDownList ID="Day" runat="server" class="form-control col-md-auto"></asp:DropDownList><br /><br />
                    </div>
                    <asp:Label ID="Label4" runat="server" Text="Label">/</asp:Label>
                    <div class="col-sm">
                        <asp:DropDownList ID="Mounth" runat="server" class="form-control col-md-auto"></asp:DropDownList>
                    </div>
                    <asp:Label ID="Label5" runat="server" Text="Label">/</asp:Label>
                    <div class="col-sm">
                        <asp:DropDownList ID="Year" runat="server" class="form-control col-md-auto"></asp:DropDownList>
                    </div>
                </div>
            </div>

            <!-- Botões perto do DropDownList -->
            <div class="d-flex justify-content-center mt-3">

                <asp:Button ID="btnEnviar" runat="server" Text="Enviar" 
                     class="btn btn-success mx-2" Width="100px" OnClick="btnEnviar_Click" />

                <asp:Button ID="btnCancelar" runat="server" Text="Cancelar"
                    class="btn btn-danger mx-2" Width="100px" OnClick="btnCancelar_Click" />
            </div>

        </div>
    </form>

</body>
</html>
