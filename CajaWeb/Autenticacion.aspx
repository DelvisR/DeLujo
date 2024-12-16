<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Autenticacion.aspx.cs" Inherits="CajaWeb.Autenticacion" %>
<link rel="shortcut icon" type="image/x-icon" href="Images/delujo.ico" />
<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Autenticación</title>
    <link href="Css/ModalWindow.css" rel="stylesheet" type="text/css" />
    
    <script type="text/javascript">
        window.onload = function () {
            pcLogin.Initialize();
            pcLogin.Show();
        }

        function OnCajaChanged(cmbCaja) {
            cmbTurno.PerformCallback(cmbCaja.GetValue().toString());
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
    <%--<telerik:RadScriptManager ID="RadScriptManager1" runat="server">
        <Scripts>
            <asp:ScriptReference Assembly="Telerik.Web.UI" Name="Telerik.Web.UI.Common.Core.js"></asp:ScriptReference>
            <asp:ScriptReference Assembly="Telerik.Web.UI" Name="Telerik.Web.UI.Common.jQuery.js"></asp:ScriptReference>
            <asp:ScriptReference Assembly="Telerik.Web.UI" Name="Telerik.Web.UI.Common.jQueryInclude.js"></asp:ScriptReference>
        </Scripts>
    </telerik:RadScriptManager>
    <telerik:RadCodeBlock ID="RadCodeBlock1" runat="server">
        <script type="text/javascript">
        // <![CDATA[
        window.$ = $telerik.$;

        $(document).ready(function () {
            pcLogin.Initialize();
            pcLogin.Show();
        });

        function OnCajaChanged(cmbCaja) {
            cmbTurno.PerformCallback(cmbCaja.GetValue().toString());
        }

        // ]]> 
    </script></telerik:RadCodeBlock>--%>
    <div>
        <dx:ASPxPopupControl ID="pcLogin" runat="server" CloseAction="None" Modal="True"
        PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" ClientInstanceName="pcLogin"
        HeaderText="Autenticación" AllowDragging="True" PopupAnimationType="Fade" EnableViewState="False" ShowCloseButton="False">
        <ClientSideEvents PopUp="function(s, e) { tbLogin.Focus(); }" />
        <ContentCollection>
            <dx:PopupControlContentControl runat="server">
                <dx:ASPxPanel ID="PanelContainer" runat="server" DefaultButton="btOK">
                    <PanelCollection>
                        <dx:PanelContent runat="server">
                            <table>
                                <tr>
                                    <td rowspan="7">
                                        <div class="pcmSideSpacer">
                                        </div>
                                    </td>
                                    <td class="pcmCellCaption">
                                        <dx:ASPxLabel ID="lblUsername1" runat="server" Text="Usuario:" AssociatedControlID="tbLogin">
                                        </dx:ASPxLabel>
                                    </td>
                                    <td class="pcmCellText">
                                        <dx:ASPxTextBox ID="tbLogin" runat="server" Width="180" ClientInstanceName="tbLogin">
                                            <ValidationSettings ValidationGroup="entryGroup" SetFocusOnError="True"
                                                ErrorDisplayMode="ImageWithText" ErrorTextPosition="Bottom">
                                                <RequiredField IsRequired="True" ErrorText="Usuario Requerido"/>
                                                <ErrorFrameStyle Font-Size="10px">
                                                    <ErrorTextPaddings PaddingLeft="0px" />
                                                </ErrorFrameStyle>
                                            </ValidationSettings>
                                        </dx:ASPxTextBox>
                                    </td>
                                    <td rowspan="7">
                                        <div class="pcmSideSpacer">
                                        </div>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="pcmCellCaption" >
                                        <dx:ASPxLabel ID="lblPass1" runat="server" Text="Contraseña:" AssociatedControlID="tbPassword">
                                        </dx:ASPxLabel>
                                    </td>
                                    <td class="pcmCellText">
                                        <dx:ASPxTextBox ID="tbPassword" runat="server" Width="180" Password="True" ClientInstanceName="tbPassword"
                                            OnValidation="tbPassword_OnValidation">
                                            <ValidationSettings ValidationGroup="entryGroup" SetFocusOnError="True" CausesValidation="True"
                                                ErrorDisplayMode="ImageWithText" ErrorTextPosition="Bottom" ErrorText="Usuario o Contraseña incorrecta.">
                                                <RequiredField IsRequired="True" ErrorText="Contraseña requerida" />
                                                <ErrorFrameStyle Font-Size="10px">
                                                    <ErrorTextPaddings PaddingLeft="0px" />
                                                </ErrorFrameStyle>
                                            </ValidationSettings>
                                        </dx:ASPxTextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="2"></td>
                                </tr>
                                <tr>
                                    <td>
                                        <dx:ASPxLabel runat="server" Text="Caja:" ID="CajaLabel" AssociatedControlID="CmbCaja" />
                                    </td>
                                    <td class="pcmCellText">
                                        <dx:ASPxLabel runat="server" Text="Turno:" ID="TurnoLabel" AssociatedControlID="CmbTurno" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <dx:ASPxComboBox runat="server" ID="CmbCaja" 
                                            DataSourceID="CajasLinqDataSource" TextField="NoCaja" ValueField="CajaId" TextFormatString="{0}"
                                            EnableSynchronization="False" Width="100%" ValueType="System.Int32">
                                            <ClientSideEvents SelectedIndexChanged="function(s, e) { OnCajaChanged(s); }" />
                                            <Columns>
                                                <dx:ListBoxColumn Caption="Caja" FieldName="NoCaja" />
                                                <dx:ListBoxColumn Caption="Nombre" FieldName="Descripcion" />
                                            </Columns>
                                            <ValidationSettings ErrorDisplayMode="None" SetFocusOnError="True" ValidationGroup="entryGroup">
                                                <RequiredField IsRequired="True" />
                                            </ValidationSettings>
                                        </dx:ASPxComboBox>
                                    </td>
                                    <td class="pcmCellText">
                                        <dx:ASPxComboBox runat="server" ID="CmbTurno" ClientInstanceName="cmbTurno" OnCallback="CmbTurno_Callback" TextField="Descripcion" TextFormatString="{0}"
                                            ValueField="TurnoId" EnableSynchronization="False" Width="180px" ValueType="System.Int32">
                                            <Columns>
                                                <dx:ListBoxColumn FieldName="Descripcion" Caption="Descripción"/>
                                                <dx:ListBoxColumn FieldName="FechaInicio" Caption="Fecha" />
                                            </Columns>
                                            <ValidationSettings ErrorDisplayMode="None" ValidationGroup="entryGroup">
                                                <RequiredField IsRequired="True" />
                                            </ValidationSettings>
                                        </dx:ASPxComboBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="pcmButton" colspan="2">
                                        <dx:ASPxButton ID="btOK" ClientInstanceName="btOK" runat="server" Text="Aceptar" Width="80px" style="float: right" ValidationGroup="entryGroup" OnClick="btOK_Click">
                                            <ClientSideEvents Click="function(s, e) { if(ASPxClientEdit.ValidateGroup('entryGroup')) pcLogin.Hide(); }" />
                                        </dx:ASPxButton>
                                    </td>
                                </tr>
                            </table>
                        </dx:PanelContent>
                    </PanelCollection>
                </dx:ASPxPanel>
            </dx:PopupControlContentControl>

        </ContentCollection>
        <ContentStyle>
            <Paddings PaddingBottom="10px" />
        </ContentStyle>
        </dx:ASPxPopupControl>
        <asp:LinqDataSource ID="CajasLinqDataSource" runat="server" ContextTypeName="CajaComun.Datos.CajaDataContext" EntityTypeName="" OrderBy="NoCaja" TableName="Caja" Where="EstadoRegistro == @EstadoRegistro">
            <WhereParameters>
                <asp:Parameter DefaultValue="1" Name="EstadoRegistro" Type="Byte" />
            </WhereParameters>
        </asp:LinqDataSource>
    </div>
    </form>
</body>
</html>
