<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Visitas.aspx.cs" Inherits="ENCUESTAS._Visitas" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml" lang="es-MX">
<head>
    <meta charset="utf-8" />
    <title>Visitas</title>
    <meta name="viewport" content="width=device-width, initial-scale=1, shrink-to-fit=no" />
    <meta name="Development" content="AchtoSoftware" />
    <link href="https://fonts.googleapis.com/css2?family=Nunito:ital,wght@0,200..1000;1,200..1000&display=swap" rel="stylesheet" />
    <link rel="stylesheet" href="https://stackpath.bootstrapcdn.com/font-awesome/4.7.0/css/font-awesome.min.css" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.0.2/dist/css/bootstrap.min.css" rel="stylesheet" integrity="sha384-EVSTQN3/azprG1Anm3QDgpJLIm9Nao0Yz1ztcQTwFspd3yD65VohhpuuCOmLASjC" crossorigin="anonymous" />
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.5.0/font/bootstrap-icons.css" />
    <link rel="stylesheet" href="css/style.css" />

    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.0.2/dist/js/bootstrap.bundle.min.js" integrity="sha384-MrcW6ZMFYlzcLA8Nl+NtUVF0sA7MsXsP1UyJoMp4YLEuNSfAP+JcXn/tWtIaxVXM" crossorigin="anonymous"></script>
    <script type="text/javascript" src="js/script.js"></script>

    <script src="https://ajax.googleapis.com/ajax/libs/jquery/3.7.1/jquery.min.js"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/select2/4.0.13/js/select2.min.js" integrity="sha512-2ImtlRlf2VVmiGZsjm9bEyhjGW4dU7B6TNwh/hx/iSByxNENtj3WVE6o/9Lj4TJeVXPi4bnOIMXFIJJAeufa0A==" crossorigin="anonymous" referrerpolicy="no-referrer"></script>
    <script src="https://cdn.jsdelivr.net/npm/html2canvas@1.4.1/dist/html2canvas.min.js" integrity="sha384-ZZ1pncU3bQe8y31yfZdMFdSpttDoPmOZg2wguVK9almUodir1PghgT0eY7Mrty8H" crossorigin="anonymous"></script>
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/select2/4.0.13/css/select2.min.css" integrity="sha512-nMNlpuaDPrqlEls3IX/Q56H36qvBASwb3ipuo3MxeWbsQB1881ox0cRv7UPTgBlriqoynt35KjEwgGUeUXIPnw==" crossorigin="anonymous" referrerpolicy="no-referrer" />

    <style>
        .lbl-Header {
            border: solid;
            border-radius: 6px;
            background-color: #e45f4c;
            border-color: #e45f4c;
            color: white;
            width: 100%;
            font-size: 28px;
            font-weight: 750;
            padding: 5px;
        }

        .ml-mr-Header {
            margin-left: 1rem;
            margin-right: 1rem;
        }

        .fila {
            display: flex;
            flex-wrap: wrap;
            gap: 30px;
            margin-left: 0%;
            margin-right: 0%;
        }

        .columna {
            flex: 1 1 45%;
            box-sizing: border-box;
        }

        @media (max-width: 600px) {
            .columna {
                flex-basis: 100%;
            }
        }

        body {
            height: 100%;
            overflow-y: auto;
        }

        th.sortable > a {
            position: relative;
            display: inline-block;
            padding-right: 1.5em;
        }

            th.sortable > a::after {
                content: "▲\A▼";
                position: absolute;
                right: 0;
                top: 50%;
                transform: translateY(-50%);
                font-size: 0.7em;
                color: #ccc;
                width: 1.5em;
                text-align: center;
                flex-wrap: wrap;
                pointer-events: none;
                white-space: pre;
                line-height: 0.9;
            }

        th.sortasc > a::after {
            content: "▲";
            color: black;
        }

        th.sortdesc > a::after {
            content: "▼";
            color: black;
        }

        table {
            margin-bottom: 8px !important;
        }

        .sortable {
            white-space: normal;
        }

        .searchTextBox {
            border-radius: 5px;
        }

        .GridView a {
            text-decoration: none;
        }

        .select2-selection.is-invalid {
            border: 1px solid #dc3545;
            box-shadow: 0 0 0 .2rem rgba(220,53,69,.25);
        }

        .field-error {
            display: block;
            margin-top: .25rem;
            font-size: 0.875em;
        }

        .trysort {
            display: grid;
            grid-template-columns: 90% 10%;
            grid-template-rows: 100% 100%;
        }

        .span-rows {
            grid-row: 1 / span 2;
        }

        .up-row {
            content: "▲";
            color: #ccc;
            grid-column: 2;
            grid-row: 1;
        }

        .down-row {
            content: "▲";
            color: #ccc;
            grid-column: 2;
            grid-row: 2;
        }
    </style>

    <script>
        function ShowModalPerfil() {
            var myModal = new bootstrap.Modal(document.getElementById('MiModalPerfil'), { keyboard: false });
            myModal.show();
        }
    </script>
</head>
<body style="background-color: #f4f4f4">
    <div style="width: 100%; overflow: auto;">
        <form id="formVisitas" runat="server">
            <div id="lateralNav" class="wrapper d-flex align-items-stretch zIndexLateral">
                <div class="w-100">
                    <nav class="navbar superiorNav navbar-expand-lg navbar-light bg-conecta" style="max-height:66px;">
                        <%--<div class="container-fluid my-a">
                            <div class="d-flex justify-content-between w-100">
                                <button class="btn rounded-circle me-3" style="background-color: transparent;" id="sidebarCollapse" type="button" onclick="onClickMenu()">
                                    <i class="fa fa-bars" style="color: rgba(255,255,255,.8);"></i>
                                </button>

                                <ul class="navbar-nav ml-auto">
                                    <li class="nav-item dropdown ml-auto">
                                        <a class="nav-link text-light" href="#" id="navbarDropdown" role="button" data-bs-toggle="dropdown" aria-expanded="false">
                                            <asp:Label ID="Label2" class="mr-2 d-none d-lg-inline text-gray-300 small" runat="server">Usuario </asp:Label>
                                            <img src="img/undraw_profile.svg" class="img-profile rounded-circle" />
                                        </a>
                                        <ul class="dropdown-menu dropdown-menu-dark" aria-labelledby="navbarDropdown" style="position: absolute; inset: 0px auto auto 0px; margin: 0px; transform: translate(-50px, 55px);">
                                            <li>
                                                <asp:LinkButton ID="LinkButton1" class="dropdown-item" runat="server" OnClick="LinkPerfil_Click"><i class="bi bi-person-circle"></i><small> Perfil</small></asp:LinkButton></li>
                                            <li>
                                                <hr class="dropdown-divider" />
                                            </li>
                                            <li>
                                                <asp:LinkButton ID="LinkButton2" class="dropdown-item" runat="server" OnClick="LinkCerrarSesion_Click"><i class="bi bi-power"></i><small> Cerrar Sesión</small></asp:LinkButton></li>
                                        </ul>
                                    </li>
                                </ul>
                            </div>
                        </div>--%>
                        <div style="display: flex; justify-content: space-between; align-items: center; width: 100%;">
                            <a href="https://exoconecta.com.mx">
                                <img src="img/logo_conecta_amarillo_blanco.png" style="width: 160px;" />
                            </a>
                            <div>
                                <div class="d-flex justify-content-between w-100">
                                    <ul class="navbar-nav ml-auto">
                                        <li class="nav-item dropdown ml-auto">
                                            <a class="nav-link text-light" href="#" id="navbarDropdown" role="button" data-bs-toggle="dropdown" aria-expanded="false">
                                                <asp:Label ID="lblUsuario" class="mr-2 d-none d-lg-inline text-gray-300 small" runat="server">Usuario </asp:Label>
                                                <img src="img/undraw_profile.svg" class="img-profile rounded-circle" />
                                            </a>
                                            <ul class="dropdown-menu dropdown-menu-dark" aria-labelledby="navbarDropdown" style="position: absolute; inset: 0px auto auto 0px; margin: 0px; transform: translate(-50px, 55px);">
                                                <li>
                                                    <asp:LinkButton ID="LinkPerfil" class="dropdown-item" runat="server" OnClick="LinkPerfil_Click"><i class="bi bi-person-circle"></i><small> Perfil</small></asp:LinkButton></li>
                                                <li>
                                                    <hr class="dropdown-divider" />
                                                </li>
                                                <li>
                                                    <asp:LinkButton ID="LinkCerrar" class="dropdown-item" runat="server" OnClick="LinkCerrarSesion_Click"><i class="bi bi-power"></i><small> Cerrar Sesión</small></asp:LinkButton></li>
                                            </ul>
                                        </li>
                                    </ul>
                                </div>
                            </div>
                        </div>
                    </nav>
                </div>
            </div>
            <div id="header" class="ml-mr-Header">
                <h3 class="col-12 p-1 mt-2">
                    Herramienta de visitas con propósito a tiendas aleatoria
                </h3>
            </div>
            <section class="m-3">

                <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePageMethods="true" />
                <script src="js/visitas.js"></script>
                <div class="container-fluid fila px-0">
                    <div class="container-fluid columna" style="min-width: 200px; max-width: 500px; border: solid; border-color: #ebebeb; max-height: min-content">
                        <div class="col-lg-12 p-1">
                            <asp:UpdatePanel runat="server" ID="UpdDp" UpdateMode="Conditional" CssClass="panels">
                                <ContentTemplate>
                                    <div class="p-1 col-auto">
                                        <asp:Label ID="lblZona" runat="server" Text="Selecciona Zona*" ForeColor="Black" Font-Bold="true" Font-Size="Small"></asp:Label>
                                        <asp:DropDownList ID="cboZona" ClientIDMode="Static" class="form-select" CssClass="select2" placeholder="Zona" runat="server" Style="width: 100%; position: relative" Font-Size="Small" OnSelectedIndexChanged="cboZona_SelectedIndexChanged" AutoPostBack="True" required></asp:DropDownList>
                                    </div>
                                    <div class="p-1 col-auto">
                                        <asp:Label ID="lblRegion" runat="server" Text="Selecciona Región*" ForeColor="Black" Font-Bold="true" Font-Size="Small"></asp:Label>
                                        <asp:DropDownList ID="cboRegion" DataValueField="cboDataRegion" class="form-select" CssClass="select2" placeholder="Región" runat="server" Style="width: 100%; position: relative" Font-Size="Small" OnSelectedIndexChanged="cboRegion_SelectedIndexChanged" AutoPostBack="True" required></asp:DropDownList>
                                    </div>
                                    <div class="p-1 col-auto">
                                        <asp:Label ID="lblPlaza" runat="server" Text="Selecciona Plaza*" ForeColor="Black" Font-Bold="true" Font-Size="Small"></asp:Label>
                                        <asp:DropDownList ID="cboPlaza" class="form-select" CssClass="select2" placeholder="Plaza" runat="server" Style="width: 100%; position: relative" Font-Size="Small" OnSelectedIndexChanged="cboPlaza_SelectedIndexChanged" AutoPostBack="True" required></asp:DropDownList>
                                    </div>
                                    <div class="p-1 col-auto">
                                        <asp:Label ID="lblStore" runat="server" Text="Selecciona Tienda*" ForeColor="Black" Font-Bold="true" Font-Size="Small"></asp:Label>
                                        <asp:DropDownList ID="cboStore" class="form-select" CssClass="select2" placeholder="Tienda" runat="server" Style="width: 100%; position: relative" Font-Size="Small" AutoPostBack="True" required></asp:DropDownList>
                                    </div>
                                </ContentTemplate>
                            </asp:UpdatePanel>

                            <div class="p-1 col-auto">
                                <asp:Label ID="lblRangoEnKm" runat="server" Text="Rango en kilómetros*" ForeColor="Black" Font-Bold="true" Font-Size="Small"></asp:Label>
                                <asp:TextBox ID="txtRangoEnKm" TextMode="Number" class="form-control flex-grow-1" placeholder="Kilometros" runat="server" Font-Size="Small" required></asp:TextBox>
                            </div>
                            <div class="p-1 col-auto">
                                <asp:Label ID="lblCantidadTiendas" runat="server" Text="Número de tiendas a mostrar*" ForeColor="Black" Font-Bold="true" Font-Size="Small"></asp:Label>
                                <asp:TextBox ID="txtCantidadTiendas" TextMode="Number" class="form-control flex-grow-1" placeholder="Tiendas" runat="server" Font-Size="Small" required></asp:TextBox>
                            </div>
                            <div class="p-1 col-auto mt-1">
                                <asp:Label ID="Label1" runat="server" Text="Mostrar otras plazas:" ForeColor="Black" Font-Bold="true" Font-Size="Small"></asp:Label>
                                <asp:RadioButton ID="rbOpcionSi" runat="server" Checked="true" GroupName="Opciones" Text="Si" CssClass="p-1" ForeColor="Black" Font-Size="Medium" />
                                <asp:RadioButton ID="rbOpcionNo" runat="server" GroupName="Opciones" Text="No" CssClass="p-1" ForeColor="Black" Font-Size="Medium" />
                            </div>
                        </div>
                        <div class="row mt-3 mb-3" style="padding-left: 0.5rem">
                            <div class="col-auto">
                                <asp:Button ID="BuscarTiendasCercanas" runat="server" UsUseSubmitBehavior="true" class="btn" Text="Seleccionar Tiendas Cercanas" OnClick="findNearbyStores_Click" Font-Size="Small" BackColor="#2D3B48" ForeColor="White" />
                                <asp:Button ID="LimpiarFiltros" runat="server" UsUseSubmitBehavior="true" class="btn" Text="Limpiar filtros" Font-Size="Small" Visible="false" OnClick="LimpiarFiltros_Click" BackColor="#2D3B48" ForeColor="White" />
                            </div>
                        </div>
                    </div>
                    <div class="container-fluid columna gx-0" style="max-width: 100%;">
                        <div runat="server" id="HeaderTable">
                            <div class="row mt-3 mb-3" style="padding-left: 0.5rem">
                                <div class="col-auto">
                                    <asp:Button ID="SaveTableImage" UseSubmitBehavior="false" OnClick="exportToImage_Click" OnClientClick="return ConvertToImage(this)" runat="server" class="btn" Text="Guardar Imagen" Font-Size="Small" BackColor="#2D3B48" ForeColor="White" />
                                    <asp:HiddenField ID="hfVisibleIds" ClientIDMode="Static" runat="server" />
                                    <asp:HiddenField ID="hfLastSearch" ClientIDMode="Static" runat="server" />
                                    <asp:Button ID="SaveTableXlsx" OnClick="exportToXlsx_Click" runat="server" class="btn" Text="Guardar Excel" Font-Size="Small" BackColor="#2D3B48" ForeColor="White" />
                                </div>
                            </div>
                            <div style="text-align: right;">
                                <asp:Label ID="BuscadorGvTiendas" runat="server" ForeColor="Black" Font-Bold="true"> Buscar: </asp:Label>
                                <asp:TextBox ID="TbSearchTextBox" ClientIDMode="Static" onkeyup="filtrarGridview(this, 'gvTiendas')" runat="server"></asp:TextBox>
                            </div>
                        </div>
                        <div class="table-responsive">
                            <asp:UpdatePanel runat="server" ID="updGrid" UpdateMode="Always" CssClass="panels">
                                <ContentTemplate>
                                    <asp:GridView ID="gvTiendas" runat="server"
                                        ClientIDMode="Static"
                                        CssClass="gx-0 sortable table table-hover mt-2 GridView table-responsive"
                                        AutoGenerateColumns="false"
                                        BackColor="White"
                                        GridLines="Horizontal"
                                        BorderStyle="None"
                                        BorderWidth="0px"
                                        CellPadding="3"
                                        CellSpacing="5"
                                        Font-Size="Small"
                                        EmptyDataText="No se encontraron registros"
                                        AllowSorting="true"
                                        OnSorting="gvTiendas_Sorting"
                                        OnRowCreated="gvTiendas_RowCreated">
                                        <AlternatingRowStyle BackColor="Transparent" />
                                        <Columns>
                                            <asp:BoundField DataField="CRPLAZA" HeaderText="CRPLAZA" SortExpression="CRPLAZA" HtmlEncode="false"></asp:BoundField>
                                            <asp:BoundField DataField="CRTIENDA" HeaderText="CRTIENDA" SortExpression="CRTIENDA" HtmlEncode="false"></asp:BoundField>
                                            <asp:BoundField DataField="STORE_NAME" HeaderText="STORE_NAME" SortExpression="STORE_NAME" HtmlEncode="false"></asp:BoundField>
                                            <asp:BoundField DataField="DISTANCIA" HeaderText="DISTANCIA" SortExpression="DISTANCIA" HtmlEncode="false"></asp:BoundField>
                                            <asp:BoundField DataField="SEGMENTO" HeaderText="SEGMENTO" SortExpression="SEGMENTO" HtmlEncode="false"></asp:BoundField>
                                            <asp:BoundField DataField="AT_RO" HeaderText="AT/RO" SortExpression="AT_RO" HtmlEncode="false"></asp:BoundField>
                                            <asp:BoundField DataField="LIDER" HeaderText="LIDER" SortExpression="LIDER" HtmlEncode="false"></asp:BoundField>
                                            <asp:BoundField DataField="CLASIF" HeaderText="CLASIF" SortExpression="CLASIF" HtmlEncode="false"></asp:BoundField>
                                            <asp:BoundField DataField="DIRECCION" HeaderText="DIRECCION" SortExpression="DIRECCION" HtmlEncode="false"></asp:BoundField>
                                        </Columns>
                                        <EmptyDataRowStyle BackColor="#464646" ForeColor="White" />
                                        <FooterStyle BackColor="#CCCCCC" ForeColor="Black" />
                                        <HeaderStyle Width="100%" BackColor="#f4f4f4" ForeColor="Black" BorderColor="#999999" Font-Underline="false" />
                                        <RowStyle BackColor="#f4f4f4" ForeColor="Black" />
                                        <SelectedRowStyle BackColor="#6699FF" Font-Bold="False" ForeColor="White" />
                                    </asp:GridView>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                        <div class="mb-3 mt-2">
                            <asp:Label ID="lblTotalRegistros" runat="server" ClientIDMode="Static" ForeColor="Black" />
                        </div>
                    </div>
                    <asp:HiddenField ID="hfImageData" runat="server" />
                </div>

            </section>

            <div id="MyPopup" class="modal fade" role="dialog">
                <div class="modal-dialog">
                    <!-- Modal content-->
                    <div class="modal-content">
                        <div class="modal-header">
                            <h6 class="modal-title">Plataforma analíticos Conecta</h6>
                            <button type="button" class="close" data-bs-dismiss="modal">
                                &times;</button>
                        </div>
                        <div class="modal-body">
                            <asp:Label ID="lblMensaje" runat="server" class="text-muted" ForeColor="Black" />
                        </div>
                        <div class="modal-footer">
                            <button type="button" class="btn btn-danger" data-bs-dismiss="modal">
                                Cerrar</button>
                        </div>
                    </div>
                </div>
            </div>
            <div class="modal fade" id="MiModalPerfil" tabindex="-1" aria-labelledby="exampleModalLabel" aria-hidden="true">
                <div class="modal-dialog">
                    <div class="modal-content">
                        <div class="modal-header">
                            <h5 class="modal-title">Plataforma Integral Conecta</h5>
                            <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                        </div>
                        <div class="modal-body">
                            <div class="row">
                                <div class="col-xl-12 col-lg-12">
                                    <asp:Label ID="lblNombre_Perfil" runat="server" Text="Nombre:" class="text-muted" Font-Size="Small"></asp:Label>
                                    <asp:TextBox ID="txtNombre_Perfil" class="form-control flex-grow-1" runat="server" Font-Size="Small" ReadOnly="true"></asp:TextBox>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-xl-12 col-lg-12">
                                    <asp:Label ID="lblNivel_Perfil" runat="server" Text="Nivel:" class="text-muted" Font-Size="Small"></asp:Label>
                                    <asp:TextBox ID="txtNivel_Perfil" class="form-control flex-grow-1" runat="server" Font-Size="Small" ReadOnly="true"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="modal-footer">
                            <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Cerrar</button>
                        </div>
                    </div>
                </div>
            </div>
        </form>
    </div>
</body>
</html>
