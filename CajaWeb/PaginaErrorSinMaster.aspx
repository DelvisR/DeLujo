<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PaginaErrorSinMaster.aspx.cs" Inherits="CajaWeb.PaginaErrorSinMaster" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>CajaWeb | Error</title>

    <style type="text/css">
         .formTitle
         {
            font-weight:bold;
            color: Blue;
            padding: 4px !important;
         }
         #titleContEx
         {
             width: 100%;
             text-align: center;
             float:left;
             margin-bottom: 10px;
         }
         #innerTitle
         {
             margin-left: 20px;
             margin-right: 20px;
             border-bottom: 1px solid #9EB6CE;
             height: 38px;
         }
         #innerTitle h2
         {
             text-align: left;
             color: Navy;
             font-weight:bold;
             margin: 10px 0px 5px 0px !important;
             width: 700px;
         }
         img
         {
            padding: 3px !important;
         }
         body
         {
            background-image: none;
            background-color: White;
            color: black;
         }
    </style>

</head>

<body>
    <form id="form1" runat="server">
    <div id="titleContEx">
        <div id="innerTitle">
            <div style=" float:left;"><h2>Estado de Excepción en Sistema de Venta por Caja</h2></div>
        </div>
     </div>
    <div id="mainContainer" style="margin-top: 10px; width:97%; padding-left:20px;">
        <div id="exceptionTitle" style="color: navy !important; text-align: left"><h3>Descripción:</h3></div>
        <div style="color: red !important; border: 1px dotted black; padding: 10px; font-weight:bold;"><asp:Literal ID="errorLiteral" runat="server" ></asp:Literal></div>
    </div>
    </form>
</body>
</html>
