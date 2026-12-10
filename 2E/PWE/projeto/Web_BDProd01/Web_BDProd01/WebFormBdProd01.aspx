<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebFormBdProd01.aspx.cs" Inherits="Web_BDProd01.WebForm1" %>

<!DOCTYPE html>


<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">

    <link rel="stylesheet" href="https://stackpath.bootstrapcdn.com/bootstrap/4.1.3/css/bootstrap.min.css" integrity="sha384-MCw98/SFnGE8fJT3GXwEOngsV7Zt27NXFoaoApmYm81iuXoPkFOJwJ8ERdknLPMO" crossorigin="anonymous">

    <script src="https://stackpath.bootstrapcdn.com/bootstrap/4.1.3/js/bootstrap.min.js" integrity="sha384-ChfqqxuZUCnJSK3+MXmPNIyE6ZbWh2IMqE241rYiqJxyMiZ6OW/JmZQ5stwEULTy" crossorigin="anonymous"></script>

    <script src="https://code.jquery.com/jquery-3.3.1.slim.min.js" integrity="sha384-q8i/X+965DzO0rT7abK41JStQIAqVgRVzpbzo5smXKp4YfRvH+8abtTE1Pi6jizo" crossorigin="anonymous"></script>

    <script src="https://cdnjs.cloudflare.com/ajax/libs/popper.js/1.14.3/umd/popper.min.js" integrity="sha384-ZMP7rVo3mIykV+2+9J3UJ46jBk0WLaUAdn689aCwoqbBJiSnjAK/l8WvCWPIPm49" crossorigin="anonymous"></script>

    <title>Produtos</title>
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

         <!--<div class="col-sm"></div>-->

         <div class="col-sm">
             <asp:GridView ID="GridView1" runat="server" class="table table-striped">
                 <Columns>
                     <asp:BoundField DataField="CODPROD" HeaderText="Código"></asp:BoundField>
                     <asp:BoundField DataField="NOMEPROD" HeaderText="Produto"></asp:BoundField>
                     <asp:BoundField DataField="DESCPROD" HeaderText="Descrição"></asp:BoundField>
                     <asp:BoundField DataField="VALOR" HeaderText="Valor"></asp:BoundField>
                     <asp:BoundField DataField="CODFOR" HeaderText="Código Fornecedor"></asp:BoundField>
                 </Columns>
             </asp:GridView>
         </div>

         <!--<div class="col-sm"></div>-->

       </div>

    </form>
</body>
</html>