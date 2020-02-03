<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="CajaWeb._Default" EnableSessionState="true" %>
<%@ Import Namespace="CajaComun" %>

<link rel="shortcut icon" type="image/x-icon" href="Images/delujo.ico" />

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="Css/ModalWindow.css" rel="stylesheet" type="text/css" />
    <link href="Css/PaginaVenta.css" rel="stylesheet" type="text/css" />
</head>
<body>
<form id="form1" runat="server">
    <telerik:RadScriptManager ID="RadScriptManager1" runat="server" EnablePageMethods="True">
        <Scripts>
            <asp:ScriptReference Assembly="Telerik.Web.UI" Name="Telerik.Web.UI.Common.Core.js"></asp:ScriptReference>
            <asp:ScriptReference Assembly="Telerik.Web.UI" Name="Telerik.Web.UI.Common.jQuery.js"></asp:ScriptReference>
            <asp:ScriptReference Assembly="Telerik.Web.UI" Name="Telerik.Web.UI.Common.jQueryInclude.js"></asp:ScriptReference>
            <asp:ScriptReference Path="Scripts/jquery.signalR-1.1.3.min.js" />  
            <asp:ScriptReference Path="signalr/hubs" /> 
        </Scripts>
    </telerik:RadScriptManager>

    <script type="text/javascript">

        $.connection.hub.start();
        var hub = $.connection.notificationHub;

        hub.client.showAlert = function (msg) {
            ShowAlert(msg);
        };

    </script>

    <telerik:RadCodeBlock ID="RadCodeBlock1" runat="server">
    <script type="text/javascript">
        // <![CDATA[
        window.$ = $telerik.$;

        var cantidadAnterior = 1;   //Esto es para tener la ultima cantidad que tenía asignada el Ctrol de Cantidad
        var categoriaActual = "0";

        $(document).ready(function () { //oculto los tile cuando se carga la página
            $('.ProductoTileList').css({ display: "none" });
            //$('.ProductoTileList').first().css({ display: "block" });

            categoriaActual = categoriasImageSlider.GetItem(0).name;

            $("[id$=ProductosTileList_" + categoriaActual + "]").css({ display: "block" });
        });

        function Redondear(valor, tipo) {
            switch (tipo) {
                case 1: //superior
                    return Math.ceil(valor);
                case 2: //SuperiorCercano05
                    return Math.ceil(valor * 20) / 20;
                case 3: //Inferior
                    return Math.floor(valor);
                case 4: //InferiorCercano05
                    return Math.floor(valor * 20) / 20;
            }
            return valor;
        }

        function ResizeControls(s, e) {

            switch (e.pane.name) {
            case "GridSplitterPane":
                ResizeGrid();
                break;
            case "CategoriasSplitterPane":
                //$('.dxis-nbSlidePanelWrapper').css({ width: e.pane.GetClientWidth() });
                categoriasImageSlider.AdjustControl();
                break;
            case "ProductosSplitterPane":
                $('.ProductoTileList').each(function(index, element) {
                    element.control.set_height(e.pane.GetClientHeight());
                    element.control.set_width(e.pane.GetClientWidth());
                });
                break;
            }
        }

        function ResizeGrid() {
            ventaGridView.SetHeight(cajaASPxSplitter.GetPaneByName("GridSplitterPane").GetClientHeight());
        }

        //TAB de Vales mostrar el boton de personalización de Tab solo en el Tab activo
        function OnClientTabLoad(s, e) {
            s.get_selectedTab().get_element().getElementsByClassName("UsuarioButton")[0].style.display = 'table-cell';
            s.get_selectedTab().scrollIntoView();
        }

        function OnClientTabUnSelecting(s, e) {
            e.get_tab().get_element().getElementsByClassName("UsuarioButton")[0].style.display = 'none';
        }

        function OnClientTabSelecting(s, e) {
            e.get_tab().get_element().getElementsByClassName("UsuarioButton")[0].style.display = 'table-cell';
        }
        //TAB

        function OnClientTabSelected(s, e) {    //Cuando cambio de Tab debo refrescar los productos de grid
            hfVale.value = e.get_tab().get_value();
            //ventaGridView.PerformCallback();
            ventaGridView.Refresh();
        }

        function ConfirmarEliminacionVale(sender, args) {   //Eliminar un vale de venta
            var callBackFunction = Function.createDelegate(sender, function (ok) {
                if (ok) {
                    this.click();
                }
            });

            radconfirm("¿Confirma la Eliminación de este Vale de Venta?", callBackFunction, 440, 160, null, "Confirmar");
            args.set_cancel(true);
        }

        function EliminarRenglon(sender, args) {    //Eliminar registro del Grid
            var callBackFunction = Function.createDelegate(sender, function (ok) {
                if (ok) {
                    var index = ventaGridView.GetFocusedRowIndex();
                    ventaGridView.DeleteRow(index);
                }
            });

            radconfirm("¿Confirma la Eliminación de este Renglón?", callBackFunction, 440, 160, null, "Confirmar");
        }

        function ProcesarCobrarVale(sender, e) {    //Cerrar Vale 
            
            var callBackFunction = Function.createDelegate(sender, function (ok) {
                if (ok)
                    bCASH.SendPostBack('');
            });

            e.processOnServer = false;

            if (ventaGridView.InCallback()) return false;

            //if (ventaGridView.cpAlCosto)
            if (!ventaGridView.cpIngresaEfectivo) //No ingresa Efectivo por tanto no muestro Pantalla de Cobrar
                radconfirm("¿Esta seguro que desea Procesar y Cerrar este vale?", callBackFunction, 460, 160, null, "Confirmar");
            else {
                pcCobrar.Initialize();
                pcCobrar.Show();
                tbPagoCon.Focus();
            }
        }

        //function OnCategoriaTabSelecting(s, e) {  //esconde o muestra el tile de Productos según la categoría
        //    var prevCategoria = s.get_selectedTab().get_value();

        //    $("[id$=ProductosTileList_" + prevCategoria + "]").css({ display: "none" });
        //    $("[id$=ProductosTileList_" + e.get_tab().get_value() + "]").css({ display: "block" });
        //}

        function OnProductoTileclicked(s, e) {  //Se genera cuando se da clic a un producto en el tile
            AgregarProducto(e.get_tile().get_name());
            //AgregarProducto(s.get_name());
        }

        function AgregarProducto(productoId) {
            if (!ventaGridView.InCallback())
                ventaGridView.PerformCallback('{"Comando" : "AddProducto", "ProductoId" : ' + productoId + '}');
        }

        function ImprimirValeArea(s, e) {
            if ((s.get_commandName() == "ImprimirVale" || s.get_commandName() == "ImprimirArea") && !ventaGridView.InCallback())    //Llamo al del Grid para no tener que Refrescar el grid despues
                ventaGridView.PerformCallback('{"Comando" : "' + s.get_commandName() + '"}');                                       //y evitar otro callback al server
            else if (!cajaCallback.InCallback())
                    cajaCallback.PerformCallback('{"Comando" : "' + s.get_commandName() + '"}');
        }

        //function ImprimirValeArea(s, e) {
        //    if (s.get_commandName() == "ReImprimir" && !cajaCallback.InCallback())         
        //        cajaCallback.PerformCallback('{"Comando" : "' + s.get_commandName() + '"}'); 
        //    else if (!ventaGridView.InCallback())                                               //Llamo al del Grid para no tener que Refrescar el grid despues
        //        ventaGridView.PerformCallback('{"Comando" : "' + s.get_commandName() + '"}');   //y evitar otro callback al server
        //}

        function OnCajaCallbackComplete(s, e) {  //Resultado del llamado al callback
            //var parametro = (JSON && JSON.parse(e.parameter)) || $.parseJSON(e.parameter);
            //switch (parametro.Comando) {  //e.result
            switch (ventaGridView.cpComando) {  //e.result
                case 'AddProducto':
                    cantidadASPxSpinEdit.SetValue(1);
                    productoGridLookup.SetValue(null);
                    ActualizarACobrar();
                    break;
                case 'REFRESH':
                case 'DELETEROW':
                case 'CambiarVale':
                case 'ImprimirArea':
                    ActualizarACobrar();
                    break;
                case 'ReImprimir':
                    if (e.result && e.result != '')
                        ShowNotification("<font size='5'>" + e.result + "</font>", "info");
                    break;
            }
            delete ventaGridView.cpComando;
        }

        function OnCajaCallbackError(s, e) {
            ShowNotification("<font size='5'>" + e.message + "</font>", "info");
        }

        function ActualizarACobrar() {
            //totalACobrarLabel.SetText("$" + (ventaGridView.cpAlCosto ? '0.00' : ventaGridView.cpImporteTotal.toFixed(2)));
            totalACobrarLabel.SetText("$" + ventaGridView.cpImporteTotal.toFixed(2));
            //bCASH.SetText(ventaGridView.cpAlCosto ? 'Procesar' : 'Cobrar');
            bCASH.SetText(ventaGridView.cpIngresaEfectivo ? 'Cobrar' : 'Procesar');
            //bCASH.SetEnabled(ventaGridView.cpImporteTotal > 0);
            //bCASH.SetEnabled(ventaGridView.GetVisibleRowsOnPage() > 0);
            bCASH.SetEnabled(ventaGridView.cpCobrarButtonEnabled);

            var imprimirAreaButton = $find("<%=ImprimirAreaButton.ClientID %>");
            var imprimirValeButton = $find("<%=ImprimirValeButton.ClientID %>");

            imprimirAreaButton.set_enabled(ventaGridView.cpImprimirAreaButtonEnabled);
            imprimirValeButton.set_enabled(ventaGridView.cpImprimirValeButtonEnabled);
        }

        function ShowNotification(text, icon) {
            var notification = $find("<%=RadNotificationControl.ClientID %>");

            notification.set_value(text + '|' + icon);

            notification.show();
        }

        function ShowAlert(text) {
            var notification = $find("<%=RadNotificationAlert.ClientID %>");

            notification.set_text(text);

            notification.show();
        }

        // EDICIÓN DEL VALE - POPUT //

        function OnDatosValePoput(s, e) {
            cmbTipoMov.SetValue(ventaGridView.cpTipoMovimiento);
            tbVale.SetText($telerik.findElement($find("<%=ValesRadTabStrip.ClientID %>").get_selectedTab().get_element(), "NombreValeLbl").innerHTML);
            tbNotas.SetText(ventaGridView.cpNotas);
        }

        function ValidarNombreVale(s, e) {

            var tab = $find("<%=ValesRadTabStrip.ClientID %>").get_selectedTab();
            var nombreValeLbl = $telerik.findElement(tab.get_element(), "NombreValeLbl");

            if (nombreValeLbl.innerHTML.toLowerCase() != e.value.toLowerCase())
                PageMethods.ValidarNombreVale(tab.get_value(), e.value, cmbTipoMov.GetValue(), tbNotas.GetText(), onSucess, onError);
            else {
                if (cmbTipoMov.GetValue() != ventaGridView.cpTipoMovimiento || tbNotas.GetText() != ventaGridView.cpNotas)
                    ventaGridView.PerformCallback('{"Comando" : "CambiarVale", "TipoMovimientoId" : ' + cmbTipoMov.GetValue() + ',"Notas" : "' + tbNotas.GetText() + '"}');
                
                datosValePopup.Hide();
            }

            function onSucess(isValid) {

                tbVale.SetIsValid(isValid);

                if (isValid) {
                    nombreValeLbl.innerHTML = e.value;

                    if (cmbTipoMov.GetValue() != ventaGridView.cpTipoMovimiento)
                        ventaGridView.Refresh();

                    datosValePopup.Hide();
                }
            }

            function onError(result) {
                tbVale.SetIsValid(false);
                tbVale.SetErrorText(result.get_message());                                                        
            }
        }
        // ]]> 
    </script>
    </telerik:RadCodeBlock>
    <telerik:RadWindowManager ID="windowManager1" runat="server" Skin="MetroTouch"/>
    <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" Skin="MetroTouch" BackgroundTransparency="90"/>
    <telerik:RadAjaxManager ID="RadAjaxManager1" runat="server">
        <AjaxSettings>
            <telerik:AjaxSetting AjaxControlID="AddValeASPxButton">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="AddValeASPxButton" />
                    <telerik:AjaxUpdatedControl ControlID="ValesRadTabStrip" LoadingPanelID="RadAjaxLoadingPanel1" />
                    <telerik:AjaxUpdatedControl ControlID="VentaGridView" UpdatePanelCssClass="" />
                    <telerik:AjaxUpdatedControl ControlID="hfVale" UpdatePanelCssClass="" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="EliminarValeButton">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="ValesRadTabStrip" LoadingPanelID="RadAjaxLoadingPanel1" />
                    <telerik:AjaxUpdatedControl ControlID="EliminarValeButton" />
                    <telerik:AjaxUpdatedControl ControlID="VentaGridView" />
                    <telerik:AjaxUpdatedControl ControlID="hfVale" UpdatePanelCssClass="" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="bCASH">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="ValesRadTabStrip" LoadingPanelID="RadAjaxLoadingPanel1" UpdatePanelCssClass="" />
                    <telerik:AjaxUpdatedControl ControlID="VentaGridView" LoadingPanelID="RadAjaxLoadingPanel1" UpdatePanelCssClass="" />
                    <telerik:AjaxUpdatedControl ControlID="bCASH" UpdatePanelCssClass="" />
                    <telerik:AjaxUpdatedControl ControlID="hfVale" UpdatePanelCssClass="" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <dx:ASPxCallback ID="CajaASPxCallback" runat="server" ClientInstanceName="cajaCallback" OnCallback="CajaASPxCallback_Callback">
        <ClientSideEvents CallbackComplete="OnCajaCallbackComplete" CallbackError="OnCajaCallbackError" />
    </dx:ASPxCallback>
    <telerik:RadNotification ID="RadNotificationControl" runat="server" Width="400" Animation="Fade" Style="z-index: 35000" 
        LoadContentOn="EveryShow" OnCallbackUpdate="OnRadNotificationCallbackUpdate" Position="TopCenter"  TitleIcon="none" 
        Skin="MetroTouch" CloseButtonToolTip="Cerrar">
    </telerik:RadNotification>
    <telerik:RadNotification ID="RadNotificationAlert" runat="server" Skin="MetroTouch" CloseButtonToolTip="Cerrar" AutoCloseDelay="0" Width="40%"
        ContentIcon="deny" TitleIcon="deny" EnableRoundedCorners="True" EnableShadow="True" OffsetX="-10" OffsetY="-10" Title="Notificación" Animation="FlyIn">
    </telerik:RadNotification>
    <div>
        <dx:ASPxSplitter ID="cajaASPxSplitter" ClientInstanceName="cajaASPxSplitter" runat="server" FullscreenMode="True" Width="100%" Height="100%" Orientation="Vertical" SeparatorVisible="False">
            <Styles>
                <Pane>
                    <Paddings Padding="0px" />
                </Pane>
            </Styles>
            <panes>
                <dx:SplitterPane Size="40">
                        <Panes>
                            <dx:SplitterPane Size="48">
                                <ContentCollection>
                                    <dx:SplitterContentControl runat="server">
                                        <dx:ASPxButton ID="AddValeASPxButton" runat="server" EnableTheming="False" EnableDefaultAppearance="False" EnableViewState="False" 
                                            CssFilePath="Css/Appearance.css" ToolTip="Adicionar nuevo vale" AutoPostBack="False"
                                            OnClick="AddValeASPxButton_Click" UseSubmitBehavior="False">
                                            <Image>
                                                <SpriteProperties CssClass="blueBall" HottrackedCssClass="blueBallHottracked" PressedCssClass="blueBallPressed" /> 
                                            </Image> 
                                            <Paddings PaddingLeft="3px" PaddingRight="5px" />
                                        </dx:ASPxButton>
                                    </dx:SplitterContentControl>
                                </ContentCollection>
                            </dx:SplitterPane>
                            <dx:SplitterPane>
                                <ContentCollection>
                                    <dx:SplitterContentControl runat="server">
                                        <telerik:RadTabStrip runat="server" DataTextField="Documento" ID="ValesRadTabStrip" DataSourceID="ValesLinqDataSource" 
                                            ScrollChildren="true" Skin="MetroTouch"  SelectedIndex="0" DataValueField="MovimientoId" 
                                            OnClientTabSelecting="OnClientTabSelecting" OnClientTabSelected="OnClientTabSelected" 
                                            OnClientTabUnSelected="OnClientTabUnSelecting" OnClientLoad="OnClientTabLoad">
                                            <TabTemplate>
                                                <table>
                                                    <tr>
                                                        <td style="padding-right: 10px; height: 32px;">
                                                            <asp:Label runat="server" ID="NombreValeLbl" Text='<%# DataBinder.Eval(Container, "Text") %>'></asp:Label>
                                                        </td>
                                                        <td class="UsuarioButton" style="display: none">
                                                            <telerik:RadButton ID="UsuarioButton" runat="server" Visible="True" AutoPostBack="False"
                                                                CssClass="css3Circle" Height="30" Width="30" ButtonType="LinkButton" Skin="MetroTouch" 
                                                                OnClientClicked="function(s, e) { 
                                                                    if (!ventaGridView.InCallback())
                                                                        datosValePopup.ShowAtElementByID(s.get_id());
                                                                }">
                                                                <Icon PrimaryIconUrl="Images/usuario24x24.png" PrimaryIconLeft="3" PrimaryIconTop="3" PrimaryIconHeight="24" PrimaryIconWidth="24"></Icon>
                                                            </telerik:RadButton>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </TabTemplate>
                                        </telerik:RadTabStrip>
                                    </dx:SplitterContentControl>
                                </ContentCollection>
                            </dx:SplitterPane>
                            <dx:SplitterPane Size="45">
                                <ContentCollection>
                                    <dx:SplitterContentControl runat="server">
                                        <div style="padding-left: 8px; padding-top: 8px;">
                                            <telerik:RadButton ID="EliminarValeButton" runat="server" Text="X"
                                                OnClientClicking="ConfirmarEliminacionVale" OnClick="EliminarValeButton_Click"
                                                CssClass="css3Circle" Height="25px" Width="25px" ButtonType="LinkButton" Font-Bold="True" Font-Size="Large" 
                                                ToolTip="Cancelar Vale Seleccionado" UseSubmitBehavior="False">
                                            </telerik:RadButton>
                                        </div>
                                    </dx:SplitterContentControl>
                                </ContentCollection>
                            </dx:SplitterPane>
                        </Panes>
                    <ContentCollection>
                    </ContentCollection>
                </dx:SplitterPane>
                <dx:SplitterPane>
                    <Panes>
                        <dx:SplitterPane>
                            <Panes>
                                <dx:SplitterPane Name="GridSplitterPane">
                                    <ContentCollection>
                                        <dx:SplitterContentControl runat="server" BorderStyle="Ridge" BorderWidth="1" BorderColor="gray">
                                            <dx:ASPxGridView ID="VentaGridView" ClientInstanceName="ventaGridView" runat="server" OnDataBound="VentaGridView_OnDataBound" 
                                                DataSourceID="DetalleMovimientoLinqDataSource" AutoGenerateColumns="False" OnCustomCallback="VentaGridView_OnCustomCallback"
                                                KeyFieldName="MovimientoDetalleId" Theme="PlasticBlue" Width="100%">
                                                <ClientSideEvents BeginCallback="function(s, e) { ventaGridView.cpComando = e.command;}" EndCallback="OnCajaCallbackComplete" Init="function(s, e) { ActualizarACobrar(); ResizeGrid();}"/>
                                                <TotalSummary>
                                                    <dx:ASPxSummaryItem SummaryType="Sum" FieldName="Importe" ShowInColumn="CantidadProducto" />
                                                </TotalSummary>
                                                <Columns>
                                                    <dx:GridViewDataColumn  FieldName="Producto.Codigo" Caption="Código" Width="80">
                                                        <HeaderStyle HorizontalAlign="Center"></HeaderStyle>
                                                    </dx:GridViewDataColumn>
                                                    <dx:GridViewDataColumn FieldName="Producto.Abreviatura" Caption="Producto">
                                                        <HeaderStyle HorizontalAlign="Center"></HeaderStyle>
                                                        <CellStyle Wrap="False"></CellStyle>
                                                    </dx:GridViewDataColumn>
                                                    <dx:GridViewDataTextColumn FieldName="Precio" Width="85">
                                                        <PropertiesTextEdit DisplayFormatString="{0:0.00}" />
                                                        <HeaderStyle HorizontalAlign="Right"></HeaderStyle>
                                                    </dx:GridViewDataTextColumn>
                                                    <dx:GridViewDataTextColumn FieldName="CantidadProducto" Caption="Cantidad" Width="90">
                                                        <PropertiesTextEdit DisplayFormatString="{0:0.00}" />
                                                        <HeaderStyle HorizontalAlign="Right"></HeaderStyle>
                                                    </dx:GridViewDataTextColumn>
                                                    <dx:GridViewDataColumn Caption="" Width="45px">
                                                        <DataItemTemplate>
                                                            <dx:ASPxImage ID="ASPxImage1" runat="server" ImageUrl="Images/Borrar16x16.png" 
                                                                ClientSideEvents-Click="EliminarRenglon" 
                                                                Visible='<%# /*!((bool)Eval("Movimiento.Impreso")) &&*/ (Equals(Eval("EstadoRegistro"), (byte) EstadoRegistro.NoVisible) || Equals(Eval("EstadoRegistro"), (byte)EstadoRegistro.Pendiente)) %>'
                                                                ToolTip="Eliminar Renglón">
                                                            </dx:ASPxImage>
                                                        </DataItemTemplate>
                                                        <CellStyle HorizontalAlign="Center"></CellStyle>
                                                    </dx:GridViewDataColumn>
                                                    <dx:GridViewDataTextColumn FieldName="Importe" UnboundExpression="CantidadProducto*Precio" UnboundType="Decimal" Visible="False">
                                                        <PropertiesTextEdit ClientInstanceName="columnaImporte"/>
                                                    </dx:GridViewDataTextColumn>
                                                </Columns>
                                                <SettingsBehavior AllowFocusedRow="True" AllowGroup="False" AllowSort="False" ColumnResizeMode="NextColumn" ConfirmDelete="True" />
                                                <%--<SettingsPager Mode="EndlessPaging" />
                                                <Settings VerticalScrollBarStyle="Virtual" />--%>
                                                <%--<SettingsPager Mode="ShowAllRecords" />
                                                <Settings VerticalScrollBarMode="Auto" />--%>
                                                <Styles>
                                                    <Header Font-Bold="True" Font-Size="Large" BackColor="#FF9933">
                                                    </Header>
                                                    <Row Font-Bold="False" Font-Size="Large">
                                                    </Row>
                                                </Styles>
                                            </dx:ASPxGridView>
                                        </dx:SplitterContentControl>
                                    </ContentCollection>
                                </dx:SplitterPane>
                                <dx:SplitterPane>
                                    <Panes>
                                        <dx:SplitterPane Size="320" AutoHeight="True">
                                            <ContentCollection>
                                                <dx:SplitterContentControl runat="server">
                                                    <table>
                                                        <tr>
                                                        <td style="padding: 2px">
                                                            <dx:ASPxButton ID="b7" runat="server" AutoPostBack="False" Text="7" EnableTheming="True" Font-Bold="True" Font-Size="XX-Large" Theme="Aqua" UseSubmitBehavior="False" Width="60px" Height="50px">
                                                                <Paddings Padding="0px" />
                                                                <ClientSideEvents Click="function(s, e) { productoGridLookup.SetTextWithoutApply(productoGridLookup.GetText() + '7');}"/>
                                                            </dx:ASPxButton>
                                                        </td>
                                                        <td style="padding: 2px">
                                                            <dx:ASPxButton ID="b8" runat="server" AutoPostBack="False" EnableTheming="True" Font-Bold="True" Font-Size="XX-Large" Text="8" Theme="Aqua" UseSubmitBehavior="False" Width="60px" Height="50px">
                                                                <Paddings Padding="0px" />
                                                                <ClientSideEvents Click="function(s, e) { productoGridLookup.SetTextWithoutApply(productoGridLookup.GetText() + '8');}"/>
                                                            </dx:ASPxButton>
                                                        </td>
                                                        <td style="padding: 2px">
                                                            <dx:ASPxButton ID="b9" runat="server" AutoPostBack="False" EnableTheming="True" Font-Bold="True" Font-Size="XX-Large" Text="9" Theme="Aqua" UseSubmitBehavior="False" Width="60px" Height="50px">
                                                                <Paddings Padding="0px" />
                                                                <ClientSideEvents Click="function(s, e) { productoGridLookup.SetTextWithoutApply(productoGridLookup.GetText() + '9');}"/>
                                                            </dx:ASPxButton>
                                                        </td><td colspan="2" style="padding: 2px">
                                                            <dx:ASPxButton ID="bPLU" runat="server" AutoPostBack="False" EnableTheming="True" Font-Bold="True" Font-Size="XX-Large" Text="PLU" Theme="Aqua" UseSubmitBehavior="False" Width="124px" Height="50px" 
                                                                ClientInstanceName="bPLU">
                                                                <Paddings Padding="0px" />
                                                                <ClientSideEvents Click="function(s, e) { 
                                                                    productoGridLookup.SetValue(productoGridLookup.GetText()); 
                                                                    }"/>
                                                            </dx:ASPxButton>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td style="padding: 2px">
                                                            <dx:ASPxButton ID="b4" runat="server" AutoPostBack="False" EnableTheming="True" Font-Bold="True" Font-Size="XX-Large" Text="4" Theme="Aqua" UseSubmitBehavior="False" Width="60px" Height="50px">
                                                                <Paddings Padding="0px" />
                                                                <ClientSideEvents Click="function(s, e) { productoGridLookup.SetTextWithoutApply(productoGridLookup.GetText() + '4');}"/>
                                                            </dx:ASPxButton>
                                                        </td>
                                                        <td style="padding: 2px">
                                                            <dx:ASPxButton ID="b5" runat="server" AutoPostBack="False" EnableTheming="True" Font-Bold="True" Font-Size="XX-Large" Text="5" Theme="Aqua" UseSubmitBehavior="False" Width="60px" Height="50px">
                                                                <ClientSideEvents Click="function(s, e) { productoGridLookup.SetTextWithoutApply(productoGridLookup.GetText() + '5');}"/>
                                                                <Paddings Padding="0px" />
                                                            </dx:ASPxButton>
                                                        </td>
                                                        <td style="padding: 2px">
                                                            <dx:ASPxButton ID="b6" runat="server" AutoPostBack="False" EnableTheming="True" Font-Bold="True" Font-Size="XX-Large" Text="6" Theme="Aqua" UseSubmitBehavior="False" Width="60px" Height="50px">
                                                                <Paddings Padding="0px" />
                                                                <ClientSideEvents Click="function(s, e) { productoGridLookup.SetTextWithoutApply(productoGridLookup.GetText() + '6');}"/>
                                                            </dx:ASPxButton>
                                                        </td>
                                                        <td style="padding: 2px">
                                                            <dx:ASPxButton ID="bMENOS" runat="server" AutoPostBack="False" EnableTheming="True" Font-Bold="True" Font-Size="XX-Large" Text="-" Theme="Aqua" UseSubmitBehavior="False" Width="60px" Height="50px">
                                                                <Paddings Padding="0px" />
                                                                <ClientSideEvents Click="function(s, e) { productoGridLookup.SetTextWithoutApply(productoGridLookup.GetText() + '-');}"/>
                                                            </dx:ASPxButton>
                                                        </td>
                                                        <td style="padding: 2px">
                                                            <dx:ASPxButton ID="bPOR" runat="server" AutoPostBack="False" EnableTheming="True" Font-Bold="True" Font-Size="XX-Large" Text="*" Theme="Aqua" UseSubmitBehavior="False" Width="60px" Height="50px">
                                                                <ClientSideEvents Click="function(s, e) { if (productoGridLookup.GetText()) { cantidadASPxSpinEdit.SetValue(productoGridLookup.GetText()); productoGridLookup.SetTextWithoutApply(''); }}" />
                                                                <Paddings Padding="0px" />
                                                            </dx:ASPxButton>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td style="padding: 2px">
                                                            <dx:ASPxButton ID="b1" runat="server" AutoPostBack="False" EnableTheming="True" Font-Bold="True" Font-Size="XX-Large" Text="1" Theme="Aqua" UseSubmitBehavior="False" Width="60px" Height="50px">
                                                                <Paddings Padding="0px" />
                                                                <ClientSideEvents Click="function(s, e) { productoGridLookup.SetTextWithoutApply(productoGridLookup.GetText() + '1');}"/>
                                                            </dx:ASPxButton>
                                                        </td>
                                                        <td style="padding: 2px">
                                                            <dx:ASPxButton ID="b2" runat="server" AutoPostBack="False" EnableTheming="True" Font-Bold="True" Font-Size="XX-Large" Text="2" Theme="Aqua" UseSubmitBehavior="False" Width="60px" Height="50px">
                                                                <Paddings Padding="0px" />
                                                                <ClientSideEvents Click="function(s, e) { productoGridLookup.SetTextWithoutApply(productoGridLookup.GetText() + '2');}"/>
                                                            </dx:ASPxButton>
                                                        </td>
                                                        <td style="padding: 2px">
                                                            <dx:ASPxButton ID="b3" runat="server" AutoPostBack="False" EnableTheming="True" Font-Bold="True" Font-Size="XX-Large" Text="3" Theme="Aqua" UseSubmitBehavior="False" Width="60px" Height="50px">
                                                                <Paddings Padding="0px" />
                                                                <ClientSideEvents Click="function(s, e) { productoGridLookup.SetTextWithoutApply(productoGridLookup.GetText() + '3');}"/>
                                                            </dx:ASPxButton>
                                                        </td>
                                                        <td style="padding: 2px">
                                                            <dx:ASPxButton ID="bBACKSPACE" runat="server" AutoPostBack="False" EnableTheming="True" Font-Bold="True" Font-Size="X-Large" Text="&lt;-" Theme="Aqua" UseSubmitBehavior="False" Width="60px" Height="50px">
                                                                <Paddings Padding="0px" />
                                                                <ClientSideEvents Click="function(s, e) { productoGridLookup.SetTextWithoutApply(productoGridLookup.GetText().substring(0,productoGridLookup.GetText().length-1));}"/>
                                                            </dx:ASPxButton>
                                                        </td>
                                                        <td style="padding: 2px">
                                                            <dx:ASPxButton ID="bCL" runat="server" AutoPostBack="False" EnableTheming="True" Font-Bold="True" Font-Size="X-Large" Text="CL" Theme="Aqua" UseSubmitBehavior="False" Width="60px" Height="50px">
                                                                <Paddings Padding="0px" />
                                                                <ClientSideEvents Click="function(s, e) { cantidadASPxSpinEdit.SetValue(1); productoGridLookup.SetTextWithoutApply('');}"/>
                                                            </dx:ASPxButton>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td style="padding: 2px">
                                                            <dx:ASPxButton ID="b0" runat="server" AutoPostBack="False" EnableTheming="True" Font-Bold="True" Font-Size="XX-Large" Text="0" Theme="Aqua" UseSubmitBehavior="False" Width="60px" Height="50px">
                                                                <Paddings Padding="0px" />
                                                                <ClientSideEvents Click="function(s, e) { productoGridLookup.SetTextWithoutApply(productoGridLookup.GetText() + '0');}"/>
                                                            </dx:ASPxButton>
                                                        </td>
                                                        <td style="padding: 2px">
                                                            <dx:ASPxButton ID="b00" runat="server" AutoPostBack="False" EnableTheming="True" Font-Bold="True" Font-Size="X-Large" Text="00" Theme="Aqua" UseSubmitBehavior="False" Width="60px" Font-Overline="False" Height="50px">
                                                                <Paddings Padding="0px" />
                                                                <ClientSideEvents Click="function(s, e) { productoGridLookup.SetTextWithoutApply(productoGridLookup.GetText() + '00');}"/>
                                                            </dx:ASPxButton>
                                                        </td>
                                                        <td style="padding: 2px">
                                                            <dx:ASPxButton ID="bCOMA" runat="server" AutoPostBack="False" EnableTheming="True" Font-Bold="True" Font-Size="XX-Large" Text="," Theme="Aqua" UseSubmitBehavior="False" Width="60px" Height="50px">
                                                                <Paddings Padding="0px" />
                                                                <ClientSideEvents Click="function(s, e) { productoGridLookup.SetTextWithoutApply(productoGridLookup.GetText() + '.');}"/>
                                                            </dx:ASPxButton>
                                                        </td>
                                                        <td colspan="2" style="padding: 2px">
                                                            <dx:ASPxButton ID="bCASH" ClientInstanceName="bCASH" runat="server" EnableTheming="True" Font-Bold="True" Font-Size="X-Large" 
                                                                Text="Cobrar" Theme="Aqua" UseSubmitBehavior="False" Width="124px" Height="50px"
                                                                HorizontalAlign="Left" VerticalAlign="Bottom" AutoPostBack="False" OnClick="bCASH_OnClick">
                                                                <ClientSideEvents Click="ProcesarCobrarVale" />
                                                                <Paddings Padding="0px" />
                                                                <BackgroundImage HorizontalPosition="right" ImageUrl="Images/Monedas.png" Repeat="NoRepeat" VerticalPosition="top" />
                                                            </dx:ASPxButton>
                                                        </td>
                                                    </tr>
                                                </table>
                                                </dx:SplitterContentControl>
                                            </ContentCollection>
                                        </dx:SplitterPane> 
                                        <dx:SplitterPane>
                                            <PaneStyle HorizontalAlign="Center"></PaneStyle>
                                            <ContentCollection>
                                                <dx:SplitterContentControl runat="server" BorderStyle="Ridge" BorderWidth="1" BorderColor="gray">
                                                    <div style="Height: 212px;" class="button_backgroud">
                                                    <div>
                                                        <dx:ASPxLabel ID="TotalACobrarLabel" ClientInstanceName="totalACobrarLabel" runat="server" Text="$ 0.00" Font-Bold="True" Font-Size="XX-Large" ForeColor="#000099"></dx:ASPxLabel>
                                                    </div>
                                                    <div style="text-align: center; padding: 3px; display: inline-block">
                                                        <telerik:RadButton ID="ReImprimirButton" runat="server" ButtonType="LinkButton" CssClass="css3Cont" 
                                                            CommandName="ReImprimir" AutoPostBack="False" Height="40" Width="40" OnClientClicked="ImprimirValeArea"
                                                            ToolTip="Imprime el último vale cerrado">
                                                            <ContentTemplate>
                                                                <asp:Image ID="Image1" runat="server" ImageUrl="~/Images/impresoReOk.png" />
                                                            </ContentTemplate>
                                                        </telerik:RadButton>
                                                    </div>
                                                    <div style="text-align: center; padding: 3px; display: inline-block">
                                                        <telerik:RadButton ID="ImprimirAreaButton" runat="server" ButtonType="LinkButton" CssClass="css3Cont" AutoPostBack="False"
                                                                Height="40" Width="40" ToolTip="Imprime los productos del Vale actual a sus respectivas áreas" 
                                                                CommandName="ImprimirArea" OnClientClicked="ImprimirValeArea" Enabled="False">
                                                            <ContentTemplate>
                                                                <asp:Image ID="Image1" runat="server" ImageUrl="~/Images/impresoOk.png" />
                                                            </ContentTemplate>
                                                        </telerik:RadButton>
                                                    </div>
                                                    <div style="text-align: center; padding: 3px; display: inline-block">
                                                        <telerik:RadButton ID="ImprimirValeButton" runat="server" ButtonType="LinkButton" CssClass="css3Cont" AutoPostBack="False"
                                                                Height="40" Width="40" ToolTip="Imprime vale actual" CommandName="ImprimirVale" OnClientClicked="ImprimirValeArea" Enabled="False">
                                                            <ContentTemplate>
                                                                <asp:Image ID="Image1" runat="server" ImageUrl="~/Images/print-32x32.png" />
                                                            </ContentTemplate>
                                                        </telerik:RadButton>
                                                    </div>
                                                    </div>
                                                </dx:SplitterContentControl>
                                            </ContentCollection>
                                        </dx:SplitterPane>
                                    </Panes>    
                                    <ContentCollection>
                                    </ContentCollection>
                                </dx:SplitterPane>
                            </Panes>
                            <ContentCollection>
                            </ContentCollection>
                        </dx:SplitterPane>
                        <dx:SplitterPane Name="Cantidad_comboProducto_Categoria_Productos">
                            <Panes>
                                <dx:SplitterPane Size="55" Name="CantidadProducto">
                                    <ContentCollection>
                                        <dx:SplitterContentControl runat="server">
                                            <table>
                                                <tr>
                                                    <td style="width: 1%">
                                                        <dx:ASPxSpinEdit ID="CantidadASPxSpinEdit" ClientInstanceName="cantidadASPxSpinEdit" runat="server" Font-Bold="True" Font-Size="X-Large" HorizontalAlign="Center" 
                                                            MaxValue="10000" MinValue="-10000" Number="1" Width="150">
                                                            <SpinButtons HorizontalSpacing="15"/>
                                                            <ClientSideEvents Validation="function(s, e) {
	                                                                                            if (e.value == 0) {
		                                                                                            var minValue = s.GetMinValue();
		                                                                                            var increment = s.inc;
		                                                                                            if (cantidadAnterior &gt; 0)
			                                                                                            e.value = minValue &lt; 0 ? increment*-1 : minValue;
		                                                                                            else
			                                                                                            e.value = increment;
	                                                                                            }
																								cantidadAnterior = e.value;
                                                                                            }" />
                                                            <ValidationSettings Display="None">
                                                            </ValidationSettings>
                                                        </dx:ASPxSpinEdit>
                                                    </td>
                                                    <td>
                                                        <dx:ASPxGridLookup ID="ProductoGridLookup" runat="server" KeyFieldName="Codigo" 
                                                            DataSourceID="ProductosLinqDataSource" ClientInstanceName="productoGridLookup"  Width="100%"  
                                                            Font-Size="X-Large" Font-Bold="True" MaxLength="50" AutoGenerateColumns="False" TextFormatString="{0} - {1}">
                                                            <Columns>
                                                                <dx:GridViewDataTextColumn FieldName="Codigo" Caption="Código" Width="140"/> 
                                                                <dx:GridViewDataTextColumn FieldName="Abreviatura" Caption="Producto"  Width="300">
                                                                    <Settings AutoFilterCondition="Contains" />
                                                                </dx:GridViewDataTextColumn>
                                                                <dx:GridViewDataTextColumn FieldName="PrecioVenta" Caption="Precio" Width="120">
                                                                    <PropertiesTextEdit DisplayFormatString="{0:0.00}"></PropertiesTextEdit>
                                                                    <HeaderStyle HorizontalAlign="Right"></HeaderStyle>
                                                                </dx:GridViewDataTextColumn>
                                                            </Columns>
                                                            <GridViewProperties>
                                                                <Settings VerticalScrollBarStyle="Virtual"  UseFixedTableLayout="True" VerticalScrollableHeight="300" ShowFilterRow="True" ShowFilterRowMenu="True" />
                                                                <SettingsBehavior EnableRowHotTrack="True" />
                                                                <SettingsPager Visible="False" />
                                                            </GridViewProperties>                                                            
                                                            <ClientSideEvents BeginCallback="function(s, e) { hfCallbackCommandName.value = e.command; }" 
                                                                              EndCallback='function(s, e) {
	                                                                            var grid = s.GetGridView();
	                                                                            var cod = grid.GetRowKey(grid.GetFocusedRowIndex());
	                                                                            if (hfCallbackCommandName.value == "SELECTROWSKEY" &amp;&amp; cod == null)
		                                                                            ShowNotification("&lt;font color=&#039;red&#039; size=&#039;5&#039;&gt;Código incorrecto &lt;/font&gt;","deny");
	                                                                            if ((hfCallbackCommandName.value == "SELECTROWSKEY" || hfCallbackCommandName.value == "CUSTOMCALLBACK") &amp;&amp; cod)
		                                                                            grid.GetRowValues(grid.GetFocusedRowIndex(), "ProductoId", AgregarProducto);
                                                                            }' />
                                                        </dx:ASPxGridLookup>
                                                        </td>
                                                </tr>
                                            </table>
                                        </dx:SplitterContentControl>
                                    </ContentCollection>
                                </dx:SplitterPane>
                                <dx:SplitterPane AutoHeight="True" Name="CategoriasSplitterPane">
                                    <ContentCollection>
                                        <dx:SplitterContentControl runat="server">
                                            <%--<telerik:RadTabStrip ID="CategoriasRadTabStrip" runat="server" ScrollChildren="true" Skin="MetroTouch"
                                                DataTextField="Nombre" ScrollButtonsPosition="Middle" MultiPageID="ProductosRadMultiPage" SelectedIndex="0" 
                                                DataValueField="CategoriaId" OnClientTabSelecting="OnCategoriaTabSelecting">
                                                <TabTemplate>
                                                    <div class="image">
                                                        <dx:ASPxBinaryImage ID="CategoriaASPxBinaryImage" runat="server" Value='<%# Eval("Imagen") %>' ToolTip='<%# Eval("Descripcion") %>' StoreContentBytesInViewState="True" />
                                                        <h2><%# Eval("Nombre")%></h2>
                                                    </div>
                                                </TabTemplate>
                                            </telerik:RadTabStrip>--%>
                                            <dx:ASPxImageSlider ID="CategoriasImageSlider" runat="server" EnableViewState="False"  ShowImageArea="False" Theme="iOS"
                                                ClientInstanceName="categoriasImageSlider" NameField="CategoriaId" Width="100%">
                                                <ItemThumbnailTemplate>
                                                        <div title='<%#Container.EvalDataItem("Descripcion")%>'>
                                                        <dx:ASPxBinaryImage ID="CategoriaASPxBinaryImage" runat="server" Value='<%#Container.EvalDataItem("Imagen")%>' 
                                                            Width="85" Height="65" StoreContentBytesInViewState="True" />
                                                        <h2><%#Container.EvalDataItem("Nombre")%></h2>
                                                    </div>
                                                </ItemThumbnailTemplate>
                                                <SettingsNavigationBar ThumbnailsModeNavigationButtonVisibility="None" PagingMode="Single" />
                                                <ClientSideEvents ActiveItemChanged="function(s, e) { 
                                                    $(&quot;[id$=ProductosTileList_&quot; + categoriaActual+ &quot;]&quot;).css({ display: &quot;none&quot; });
			                                        categoriaActual = e.item.name;
                                                    $(&quot;[id$=ProductosTileList_&quot; + categoriaActual + &quot;]&quot;).css({ display: &quot;block&quot; }); 
                                                    }" />
                                                <Styles>
                                                    <Thumbnail BackColor="White" ImageWidth="85" ImageHeight="65"/>
                                                </Styles>
                                            </dx:ASPxImageSlider>
                                        </dx:SplitterContentControl>
                                    </ContentCollection>
                                </dx:SplitterPane>
                                <dx:SplitterPane Name="ProductosSplitterPane">
                                    <ContentCollection>
                                        <dx:SplitterContentControl runat="server" ID="TileSplitterContentControl">
                                            <%--<telerik:RadMultiPage ID="ProductosRadMultiPage" runat="server" SelectedIndex="0">
                                            </telerik:RadMultiPage>--%>
                                        </dx:SplitterContentControl>
                                    </ContentCollection>
                                </dx:SplitterPane>
                            </Panes>
                            <ContentCollection>
                            </ContentCollection>
                        </dx:SplitterPane>
                    </Panes>
                    <ContentCollection>
                    </ContentCollection>
                </dx:SplitterPane>
            </panes>
            <ClientSideEvents PaneResized="ResizeControls" />
        </dx:ASPxSplitter>
    </div>
    <dx:ASPxPopupControl ID="pcCobrar" runat="server" CloseAction="CloseButton"
        PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" ClientInstanceName="pcCobrar"
        HeaderText="Cobrar" AllowDragging="True" Modal="True" PopupAnimationType="Fade"
        EnableViewState="False" BackColor="ForestGreen">
        <ClientSideEvents PopUp="function(s, e) { 
	                                tbDescuento.SetMaxValue(ventaGridView.cpImporteTotal);
                                    tbACobrar.SetValue(ventaGridView.cpImporteTotal);
                                    tbPagoCon.SetValue(ventaGridView.cpImporteTotal);
 	                                tbPagoCon.SetMinValue(ventaGridView.cpImporteTotal);
	                                tbDescuento.SetValue(0);
                                    tbCambio.SetValue(0);
                                }" />
        <HeaderImage Url="~/Images/dinero.png">
        </HeaderImage>
        <SizeGripImage Width="11px" />
        <HeaderStyle BackColor="#91B90B" Font-Bold="True" Font-Size="X-Large" ForeColor="White" />
        <ContentCollection>
            <dx:PopupControlContentControl runat="server">
                <table>
                    <tr>
                        <td rowspan="6">
                            <div class="cobrarSideSpacer">
                            </div>
                        </td>
                        <td class="cobrarCellCaption" >
                            <dx:ASPxLabel ID="lblDescuento" runat="server" AssociatedControlID="tbDescuento" Text="Descuento:" Font-Bold="True" 
                                            Font-Size="X-Large" ForeColor="White"/>
                        </td>
                        <td class="cobrarCellText">
                            <dx:ASPxSpinEdit ID="tbDescuento" runat="server" BackColor="#C0FFC0" ClientInstanceName="tbDescuento" DecimalPlaces="2" 
                                DisplayFormatString="# ### ##0.00" Font-Size="25px" HorizontalAlign="Right" Increment="0.05" MaxValue="10000" 
                                Number="0" Width="230px" TabIndex="1">
                                <SpinButtons HorizontalSpacing="15"/>
                                <ClientSideEvents ValueChanged="function(s, e) { 
	                                tbACobrar.SetValue(Redondear(ventaGridView.cpImporteTotal - s.GetValue(), pcCobrar.cpRedondearEfectivo).toFixed(2)); 

	                                tbPagoCon.SetValue(Number(tbACobrar.GetValue()));
 	                                tbPagoCon.SetMinValue(Number(tbACobrar.GetValue()));

	                                tbPagoCon.RaiseValueChangedEvent();
                                }" />
                            </dx:ASPxSpinEdit>
                        </td>
                        <td rowspan="6">
                            <div class="cobrarSideSpacer">
                            </div>
                        </td>
                    </tr>
                    <tr>
                        <td class="cobrarCellCaption">
                            <dx:ASPxLabel ID="lblACobrar" runat="server" AssociatedControlID="tbACobrar" Text="A Cobrar:" Font-Bold="True" 
                                            Font-Size="X-Large" ForeColor="White"/>
                        </td>
                        <td class="cobrarCellText">
                            <dx:ASPxTextBox ID="tbACobrar" runat="server" ClientInstanceName="tbACobrar" Width="230px" BackColor="#FFFFC0" style="padding-right: 58px"
                                            DisplayFormatString="# ### ##0.00" Font-Size="XX-Large" HorizontalAlign="Right" Text="0" ReadOnly="True" TabIndex="2">
                            </dx:ASPxTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td class="cobrarCellCaption" >
                            <dx:ASPxLabel ID="lblConvertido" runat="server" Text="Convertido:" AssociatedControlID="tbConvertido" Font-Bold="True" 
                                            Font-Size="X-Large" ForeColor="White"/>
                        </td>
                        <td class="cobrarCellText">
                            <dx:ASPxTextBox ID="tbConvertido" runat="server" BackColor="#C0FFC0" ClientInstanceName="tbConvertido" style="padding-right: 58px"
                                            DisplayFormatString="# ### ##0.00" Font-Size="XX-Large" HorizontalAlign="Right" Text="0" Width="230px" ReadOnly="True" TabIndex="3"/>
                        </td>
                    </tr>
                    <tr>
                        <td class="cobrarCellCaption" >
                            <dx:ASPxLabel ID="lblPagoCon" runat="server" Text="Pagó con:" AssociatedControlID="tbPagoCon" Font-Bold="True" 
                                            Font-Size="X-Large" ForeColor="White"/>
                        </td>
                        <td class="cobrarCellText">
                            <dx:ASPxSpinEdit ID="tbPagoCon" runat="server" BackColor="#C0FFC0" ClientInstanceName="tbPagoCon" DecimalPlaces="2" 
                                DisplayFormatString="# ### ##0.00" Font-Size="XX-Large" HorizontalAlign="Right" Increment="5" MaxValue="10000" 
                                Number="0" Width="230px" TabIndex="4">
                                <SpinButtons HorizontalSpacing="15"/>
                                <ClientSideEvents ValueChanged="function(s, e) { tbCambio.SetValue(Redondear(s.GetValue() - tbACobrar.GetValue(), pcCobrar.cpRedondearVuelto).toFixed(2)); }" />
                            </dx:ASPxSpinEdit>
                        </td>
                    </tr>
                    <tr>
                        <td class="cobrarCellCaption" >
                            <dx:ASPxLabel ID="lblCambio" runat="server" Text="Cambio:" AssociatedControlID="tbCambio" Font-Bold="True" 
                                            Font-Size="X-Large" ForeColor="White"/>
                        </td>
                        <td class="cobrarCellText">
                            <dx:ASPxTextBox ID="tbCambio" runat="server" BackColor="#FFFFC0" ClientInstanceName="tbCambio" Text="0" Width="230px"
                                            DisplayFormatString="# ### ##0.00" Font-Size="XX-Large" HorizontalAlign="Right" ReadOnly="True" 
                                            style="padding-right: 58px" TabIndex="5">
                            </dx:ASPxTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <div class="cobrarButton">
                                <dx:ASPxButton ID="btCobrar" runat="server" Text="Aceptar" Width="80px" AutoPostBack="False" style="float: left" Font-Bold="False" Font-Size="X-Large" HorizontalAlign="Left" Theme="Office2003Olive" 
                                    TabIndex="6" ToolTip="Cobrar y cerrar" UseSubmitBehavior="False">
                                    <ClientSideEvents Click="function(s, e) { bCASH.SendPostBack(''); pcCobrar.Hide(); }" />
                                    <Image Url="~/Images/Aceptar.png">
                                    </Image>
                                </dx:ASPxButton>
                            </div>
                        </td>
                        <td>
                            <div class="cobrarButton">
                                <dx:ASPxButton ID="btCancelar" runat="server" Text="Cancelar" Width="80px" AutoPostBack="False" style="float: right" Font-Size="X-Large" HorizontalAlign="Left" Theme="Office2003Olive" TabIndex="7" 
                                    ToolTip="Cancelar la operación" UseSubmitBehavior="False">
                                    <ClientSideEvents Click="function(s, e) { pcCobrar.Hide(); }" />
                                    <Image Url="~/Images/Delete.png">
                                    </Image>
                                </dx:ASPxButton>
                            </div>
                        </td>
                    </tr>
                </table>
            </dx:PopupControlContentControl>
        </ContentCollection>
    </dx:ASPxPopupControl>
    <dx:ASPxPopupControl ID="DatosValePopup" runat="server" RenderMode="Lightweight" ClientInstanceName="datosValePopup" Modal="True" 
            HeaderText="" EnableViewState="False" EnableHotTrack="False" PopupHorizontalAlign="OutsideRight" PopupVerticalAlign="Below"
            EnableHierarchyRecreation="True" CloseAction="CloseButton" AllowDragging="True" PopupHorizontalOffset="-5" PopupVerticalOffset="-5">
            <ClientSideEvents PopUp="OnDatosValePoput" />
            <ContentCollection>
                <dx:PopupControlContentControl runat="server">
                    <table>
                        <tr>
                            <td class="pcmCellCaption">
                                <dx:ASPxLabel ID="lbTipoMov" runat="server" AssociatedControlID="CmbTipoMov" Text="Tipo Movimiento:"/>
                            </td>
                        </tr>
                        <tr>
                            <td class="pcmCellCaption">
                                <dx:ASPxComboBox ID="CmbTipoMov" runat="server" EnableSynchronization="False" TextField="Nombre" ValueField="TipoMovimientoId" 
                                                    ValueType="System.Int32" Width="250px" ToolTip="Tipo de Movimiento a realizar con el Vale" 
                                                    ClientInstanceName="cmbTipoMov" DataSourceID="TipoMovimientoLinqDataSource" TabIndex="1"/>                                        
                                    <asp:LinqDataSource ID="TipoMovimientoLinqDataSource" runat="server" ContextTypeName="CajaComun.Datos.CajaDataContext" EntityTypeName="" 
                                    TableName="TipoMovimiento" Where="EstadoRegistro == 1 &amp;&amp; EnCaja" Select="new (TipoMovimientoId, Nombre)"/>
                            </td>
                        </tr>
                        <tr>
                            <td class="pcmCellCaption">
                                <dx:ASPxLabel ID="lbVale" runat="server" AssociatedControlID="tbVale" Text="Nombre Vale:"/>
                            </td>
                        </tr>
                        <tr>
                            <td class="pcmCellCaption">
                                <dx:ASPxTextBox ID="tbVale" runat="server" Width="250px" MaxLength="50" ClientInstanceName="tbVale"
                                    ToolTip="Nombre Identificativo para el Vale" TabIndex="2">
                                    <ValidationSettings ErrorTextPosition="Bottom" SetFocusOnError="True" ValidationGroup="entryGroup" ErrorText="Nombre de Vale Repetido">
                                        <ErrorFrameStyle Font-Size="10px">
                                            <ErrorTextPaddings PaddingLeft="0px" />
                                        </ErrorFrameStyle>
                                        <RequiredField ErrorText="Se requiere un Nombre de Vale" IsRequired="True" />
                                    </ValidationSettings>
                                    <ClientSideEvents Validation="ValidarNombreVale" />
                                </dx:ASPxTextBox>
                            </td>
                        </tr>
                        <tr>
                            <td class="pcmCellCaption">
                                <dx:ASPxLabel ID="lblNota" runat="server" Text="Notas:" AssociatedControlID="tbNotas"/>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <dx:ASPxMemo ID="tbNotas" runat="server" ClientInstanceName="tbNotas" Height="71px" Width="250px" MaxLength="500" 
                                    ToolTip="Información adicional relacionada con el vale de venta. Nro de billete, direcciones, etc." TabIndex="3"/>
                            </td>
                        </tr>
                        <tr>
                            <td class="pcmButton">
                                <dx:ASPxButton ID="btOK" AutoPostBack="False" UseSubmitBehavior="False" TabIndex="4" runat="server" style="float: right" Text="Guardar" ValidationGroup="entryGroup" Width="80px" ToolTip="Guardar cambios y cerrar">
                                    <%--<ClientSideEvents Click="function(s, e) { tbVale.Validate(); }" />--%>
                                </dx:ASPxButton>
                            </td>
                        </tr>
                    </table>
                </dx:PopupControlContentControl>
            </ContentCollection>
        </dx:ASPxPopupControl>
    <asp:HiddenField ID="hfCallbackCommandName" runat="server" />
    <asp:HiddenField ID="hfVale" runat="server" />
    <asp:LinqDataSource ID="ValesLinqDataSource" runat="server" ContextTypeName="CajaComun.Datos.CajaDataContext" TableName="Movimiento" 
        OnSelecting="ValesLinqDataSource_Selecting" EntityTypeName="" 
        Select="new (MovimientoId, Documento)">
    </asp:LinqDataSource>
    <asp:LinqDataSource ID="ProductosCategoriaLinqDataSource" runat="server" ContextTypeName="CajaComun.Datos.CajaDataContext" TableName="Producto" EntityTypeName="" Where="ParaLaVenta == @ParaLaVenta &amp;&amp; EstadoRegistro == @EstadoRegistro">
        <WhereParameters>
            <asp:Parameter DefaultValue="True" Name="ParaLaVenta" Type="Boolean" />
            <asp:Parameter DefaultValue="1" Name="EstadoRegistro" Type="Byte" />
        </WhereParameters>
        </asp:LinqDataSource>
    <%--<asp:LinqDataSource ID="CategoriasLinqDataSource" runat="server" ContextTypeName="CajaComun.Datos.CajaDataContext" TableName="Categoria" OnSelecting="CategoriaLinqDataSource_Selecting"/>--%>
    <asp:LinqDataSource ID="ProductosLinqDataSource" runat="server" ContextTypeName="CajaComun.Datos.CajaDataContext" TableName="Producto" OnSelecting="ProductosLinqDataSource_Selecting"/>
    <asp:LinqDataSource ID="DetalleMovimientoLinqDataSource" runat="server" ContextTypeName="CajaComun.Datos.CajaDataContext" TableName="MovimientoDetalle" 
        EntityTypeName="" Where="MovimientoId == convert.ToInt32(@MovimientoId)" EnableDelete="True" StoreOriginalValuesInViewState="False" OrderBy="FechaCreado desc">
        <WhereParameters>
            <asp:ControlParameter ControlID="hfVale" Name="MovimientoId" PropertyName="Value" />
        </WhereParameters>
        </asp:LinqDataSource>
    
    </form>
</body>
</html>
