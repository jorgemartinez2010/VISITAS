<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="default.aspx.cs" Inherits="ENCUESTAS._default" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml" lang="es-MX">
<head runat="server">
    <meta charset="UTF-8"/>
    <meta name="viewport" content="width=device-width, initial-scale=1.0"/>
    <title>PIC - Login</title>
    <link rel="shortcut icon" href="img/conecta_logo_corto.png"/>
    <meta name="Development" content="AchtoSoftware"/>
    <link href="css/bootstrap.min.css" rel="stylesheet"/>   
    
    <!--font-start-->
    <link rel="preconnect" href="https://fonts.googleapis.com"/>
    <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin/>
    <link href="https://fonts.googleapis.com/css2?family=Poppins:ital,wght@0,100;0,200;0,300;0,400;0,500;0,600;0,700;0,800;0,900;1,100;1,200;1,300;1,400;1,500;1,600;1,700;1,800;1,900&family=Roboto:ital,wght@0,100;0,300;0,400;0,500;0,700;0,900;1,100;1,300;1,400;1,500;1,700;1,900&display=swap" rel="stylesheet"/>
    <!--font-end-->

    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.css" integrity="sha384-tViUnnbYAV00FLIhhi3v/dWt3Jxw4gZQcNoSCxCIFNJVCx7/D55/wXsrNIRANwdD" crossorigin="anonymous"/>    
    <link rel="stylesheet" href="css/style.css"/>
    <script type="text/javascript" src="js/script.js"></script>

    <script
        src="https://code.jquery.com/jquery-3.7.1.js"
        integrity="sha256-eKhayi8LEQwp4NKxN+CfCh+3qOVUtJn3QNZ0TciWLP4="
        crossorigin="anonymous">
    </script>

    <script type="text/javascript">
        function ShowPopup() {
            var myModal = new bootstrap.Modal(document.getElementById('MyPopup'), { keyboard: false });
            myModal.show();
        }
    </script> 
</head>

<body class="bg-conecta">
        <div class="container">
            <!-- Modal Popup -->
            <div id="MyPopup" class="modal fade">
                <div class="modal-dialog">
                    <!-- Modal content-->
                    <div class="modal-content">
                        <div class="modal-header">
                            <h6 class="modal-title">Plataforma Integral Conecta</h6>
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
            <!-- Modal Popup -->

            <!-- Outer Row -->
            <form id="loginForm" runat="server">
                <div class="row justify-content-center">
                    <div class="col-xl-5 col-lg-5 col-md-6">
                        <div class="card o-hidden border-0 shadow-lg mt-5 mb-3">
                            <div class="card-body p-0">
                                <!-- Nested Row within Card Body -->
                                <div class="row">
                                    <div class="col-lg-12">
                                        <div class="p-5">
                                            <div class="text-center">
                                                <img class="mb-4" src="img/conecta_logo2.png" alt="Conecta Logo" width="200"/>
                                                <h1 class="h4 text-dark mb-4">Iniciar sesión</h1>
                                            </div>
                                        
                                            <div class="form-group">
                                                <asp:TextBox ID="txtUsuario" class="form-control form-control-user" CssClass="form-control" placeholder="Usuario" runat="server"></asp:TextBox>
                                            </div>
                                            <div class="form-group">
                                                <asp:TextBox ID="txtPasswd" type="password" CssClass="form-control form-control-user" placeholder="Contraseña" runat="server"></asp:TextBox>
                                            </div>
                                            <asp:Button ID="cmdAceptar" runat="server" class="btn btn-primary btn-user btn-block" type="submit" Text="Iniciar sesion" OnClick="cmdAceptar_Click" />
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <asp:LinkButton ID="LinkExoconecta" class="btn btn-danger bg-exo btn-user btn-block" runat="server" href="http://exoconecta.com.mx"> ExoConecta</asp:LinkButton>
                        </div>
                    </div>
                </div>
            </form>
        </div>

    <script>

        //function obtenerUbicacion() {

        //    if (navigator.geolocation) {
        //        navigator.geolocation.getCurrentPosition(function (position) {
        //            const latitude = position.coords.latitude;
        //            const longitude = position.coords.longitude;
        //            console.log(`Latitude: ${latitude}, Longitude: ${longitude}`);

        //            enviarUbicacionAlServidor(latitude, longitude);
        //        });
        //    } else {
        //        console.log("Geolocation is not supported by this browser.");
        //    }
        //}

        function obtenerUbicacion() {
            if (navigator.geolocation) {
                navigator.geolocation.getCurrentPosition(function (position) {
                    const latitude = position.coords.latitude;
                    const longitude = position.coords.longitude;

                    //window.alert(`Latitude: ${latitude}, Longitude: ${longitude}`);
                    console.log(`Latitude: ${latitude}, Longitude: ${longitude}`);

                    enviarUbicacionAlServidor(latitude, longitude);
                }, function (error) {
                    console.log("Error al obtener la ubicación: " + error.message);
                }, {
                    enableHighAccuracy: true,
                    timeout: 5000
                });
            } else {
                console.log("Geolocation is not supported by this browser.");
            }
        }

        function enviarUbicacionAlServidor(lat, lon) {

            var data = [];
            data.push({ Latitud: lat, Longitud: lon });

            var jsonData = JSON.stringify(data);
            console.log(jsonData);

            //window.alert('latitud: ' + jsonData);

            $.ajax({
                url: 'default.aspx/SendData',
                method: 'post',
                contentType: 'application/json',
                data: '{ "data": ' + jsonData + ' }',
                success: function () {
                    console.error("La geolocalización se ha enviado con éxito");
                },
                error: function (error) {
                    alert('Error al enviar la eolocalización: ' + error);
                    console.error(error);
                }
            });
        }

        obtenerUbicacion();
    </script>

</body>
</html>
