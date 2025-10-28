using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Text;
using System.Security.Cryptography;
using System.Management;
using System.Globalization;
using System.Web.Services;
using MimeKit;

namespace ENCUESTAS
{
    public partial class _default : System.Web.UI.Page
    {
        public class UbicacionModel
        {
            public decimal Latitud { get; set; }
            public decimal Longitud { get; set; }
        }

        static decimal dLatitud;
        static decimal dLongitud;

        public bool Envia_Correo(string Usuario, string Nombre, decimal Latitud, decimal Longitud)
        {
            string strConnection = System.Web.Configuration.WebConfigurationManager.ConnectionStrings["ENCConn"].ConnectionString;
            string strSQL;
            string strServer = "";
            int lngPuerto = 0;
            long lngAutenticacion = 0;
            string strOrigen = "";
            string strPassword = "";
            string strUsuario = "";
            string strTitle = "";
            string strBody = "";
            string strEMail = "";

            SqlCommand cmd;
            SqlDataReader dr;

            try
            {

                using (SqlConnection SQLConn = new SqlConnection(strConnection))
                {
                    SQLConn.Open();

                    //Obtiene las opciones del servidor de correos
                    strSQL = "Select EMailServer, EMailPuerto, EMailOrigen, EMailAutenticacion, EMailUsuario, EMailPassword ";
                    strSQL = strSQL + "From Opciones ";

                    cmd = new SqlCommand(strSQL, SQLConn);
                    cmd.CommandType = System.Data.CommandType.Text;
                    dr = cmd.ExecuteReader();

                    if (dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            strServer = dr.GetString(0);
                            lngPuerto = dr.GetInt32(1);
                            strOrigen = dr.GetString(2);
                            lngAutenticacion = dr.GetInt32(3);
                            strUsuario = dr.GetString(4);
                            strPassword = dr.GetString(5);
                        }
                    }
                    dr.Close();
                    strEMail = "carlosz@achto.mx";

                    SQLConn.Close();
                }

                if (!strServer.Equals(""))
                {
                    if (!strEMail.Equals(""))
                    {

                        strTitle = "Usuario lejano. Usuario: " + Usuario + " ";
                        strBody = "Se ha detectado un usuario lejano.\n";
                        strBody = strBody + "Usuario: " + Usuario + "\n";
                        strBody = strBody + "Nombre: " + Nombre + "\n";
                        strBody = strBody + "Latitud: " + Latitud.ToString() + "\n";
                        strBody = strBody + "Longitud: " + Longitud.ToString() + "\n\n";

                        strBody = strBody + "Favor de darle seguimiento" + "\n" + "\n";

                        var from = new MailboxAddress(name: "Soporte", address: strOrigen);
                        var to = new MailboxAddress(name: "Usuario", address: strEMail);

                        var msj = new MimeMessage();
                        msj.From.Add(from);
                        msj.To.Add(to);
                        msj.Subject = strTitle;
                        msj.Body = new TextPart("plain") { Text = strBody };

                        var client = new MailKit.Net.Smtp.SmtpClient();

                        client.Connect(host: strServer,
                                       port: lngPuerto,
                                       options: MailKit.Security.SecureSocketOptions.SslOnConnect);

                        client.Authenticate(strUsuario, strPassword);
                        client.Send(msj);
                        client.Disconnect(true);
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                try
                {
                    if (Session["id_Usuario"] == null || Session["id_Usuario"].Equals(""))
                    {

                    }
                    else
                    {
                        Response.Redirect("Visitas.aspx", false);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }

        public string Desencriptar(string Input)
        {
            try
            {
                byte[] IV = ASCIIEncoding.ASCII.GetBytes("qualityi");
                byte[] EncryptionKey = Convert.FromBase64String("rpaSPvIvVLlrcmtzPU9/c67Gkj7yL1S5");
                byte[] buffer = Convert.FromBase64String(Input);

                TripleDESCryptoServiceProvider des = new TripleDESCryptoServiceProvider();
                des.Key = EncryptionKey;
                des.IV = IV;
                return Encoding.UTF8.GetString(des.CreateDecryptor().TransformFinalBlock(buffer, 0, buffer.Length));

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return "";
            }
        }

        protected void txtUsuario_TextChanged(object sender, EventArgs e)
        {

        }

        protected void cmdExoconecta_Click(object sender, EventArgs e)
        {
            Response.Redirect("https://exoconecta.com.mx", false);
        }

        [WebMethod]
        public static void SendData(List<UbicacionModel> data)
        {
            foreach (var punto in data)
            {
                dLatitud = punto.Latitud;
                dLongitud = punto.Longitud;
            }

        }

        public static double CalcularDistancia(double lat1, double lon1, double lat2, double lon2)
        {
            const double RadioTierra = 6371000; // Radio de la Tierra en metros

            double dLat = GradosARadianes(lat2 - lat1);
            double dLon = GradosARadianes(lon2 - lon1);

            double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                       Math.Cos(GradosARadianes(lat1)) * Math.Cos(GradosARadianes(lat2)) *
                       Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

            double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

            return RadioTierra * c; // Resultado en metros
        }

        private static double GradosARadianes(double grados)
        {
            return grados * (Math.PI / 180);
        }

        protected void cmdAceptar_Click(object sender, EventArgs e)
        {
            string strConnection = System.Web.Configuration.WebConfigurationManager.ConnectionStrings["ENCConn"].ConnectionString;
            string strPassword = "";
            string strPasswd = "";
            string strPassword2 = "";
            string strUserID = "";
            string strNombre = "";
            string strNivel = "";
            string strSQL = "";
            long lngid_usuario = 0;
            bool bFound = false;
            string strEstatus = "";
            string strUsuario = "";
            long lngActivo = 0;
            int wReturn = 0;
            bool bReturn = false;

            SqlConnection SQLConn;
            SqlCommand cmd;
            SqlDataReader dr;

            try
            {
                if (!txtUsuario.Text.Trim().Equals("") && !txtPasswd.Text.Trim().Equals(""))
                {
                    strUserID = txtUsuario.Text.Trim();
                    strPassword = txtPasswd.Text.Trim();

                    decimal dLatitud_Anterior = 0;
                    decimal dLongitud_Anterior = 0;

                    SQLConn = new SqlConnection();
                    SQLConn.ConnectionString = strConnection;
                    SQLConn.Open();

                    //Obtiene el Usuario
                    strSQL = "Select Usuario.id, Usuario.Passwd, Usuario.Nombre + ' ' + Usuario.Apellido_P as Nombre, Usuario.Nivel, Usuario.Activo, Usuario.Usuario, Latitud, Longitud ";
                    strSQL = strSQL + "From Usuario ";
                    strSQL = strSQL + "Where Usuario.Usuario = '" + strUserID + "' ";
                    strSQL = strSQL + "And Usuario.Nivel Not in ('PROVEEDOR') ";

                    cmd = new SqlCommand(strSQL, SQLConn);
                    cmd.CommandType = System.Data.CommandType.Text;
                    dr = cmd.ExecuteReader();

                    if (dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            bFound = true;
                            lngid_usuario = dr.GetInt32(0);
                            strPasswd = dr.GetString(1);
                            strNombre = dr.GetString(2);
                            strNivel = dr.GetString(3);
                            lngActivo = dr.GetInt32(4);
                            strUsuario = dr.GetString(5);

                            strNivel = strNivel.ToUpper();

                            if (dr.GetValue(6) != System.DBNull.Value)
                            {
                                dLatitud_Anterior = dr.GetDecimal(6);
                                dLongitud_Anterior = dr.GetDecimal(7);
                            }
                        }
                        if (lngActivo == 0)
                        {
                            Page.ClientScript.RegisterStartupScript(this.GetType(), "Scripts", "<script>alert('El Usuario No se encuentra activo');</script>");
                        }
                    }
                    else
                    {
                        Page.ClientScript.RegisterStartupScript(this.GetType(), "Scripts", "<script>alert('El Usuario No se encuentra registrado');</script>");
                    }
                    dr.Close();
                    SQLConn.Close();

                    if (bFound)
                    {
                        strPassword2 = Desencriptar(strPasswd);
                    }

                    bFound = false;
                    if (strPassword.Equals(strPassword2))
                    {
                        bFound = true;

                        SQLConn = new SqlConnection();
                        SQLConn.ConnectionString = strConnection;
                        SQLConn.Open();

                        //Actualiza la Fecha de Acceso al Sistema
                        strSQL = "Update Usuario Set Fecha_Acceso = GetDate(), Latitud = " + dLatitud.ToString() + ", Longitud = " + dLongitud.ToString() + " ";
                        strSQL = strSQL + "Where Usuario.Usuario = '" + strUserID + "' ";

                        cmd = new SqlCommand(strSQL, SQLConn);
                        cmd.CommandType = System.Data.CommandType.Text;
                        wReturn = cmd.ExecuteNonQuery();

                        SQLConn.Close();

                        if (!strNivel.Equals("SYSADMIN1") && !strNivel.Equals("SOFTWARE") && !strNivel.Equals("SOPORTE"))
                        {
                            if (dLatitud_Anterior > 0)
                            {
                                double distancia = CalcularDistancia(Convert.ToDouble(dLatitud_Anterior), Convert.ToDouble(dLongitud_Anterior), Convert.ToDouble(dLatitud), Convert.ToDouble(dLongitud));

                                if (Math.Abs(distancia) > 200)
                                {
                                    //bReturn = Envia_Correo(strUserID, strNombre, dLatitud, dLongitud);
                                }
                            }
                        }

                        Session["id_Usuario"] = lngid_usuario.ToString();
                        Session["Nombre_Usuario"] = strNombre;
                        Session["Nivel_Usuario"] = strNivel;
                        Session["Usuario"] = strUsuario;

                        //Inicializo las variables de sesión para búsquedas
                        Session["Filtro_Buscar"] = "";
                        Session["Filtro_BuscarPor"] = "";
                        Session["Filtro_FechaIni"] = "";
                        Session["Filtro_FechaFin"] = "";

                        Session["FILTRO_TIPO_ENCUESTA"] = "";
                        Session["FILTRO_FECHA_INICIO"] = "";
                        Session["FILTRO_FECHA_TERMINO"] = "";
                        Session["FILTRO_BUSCARPOR1"] = "";
                        Session["FILTRO_BUSCAR1"] = "";
                        Session["FILTRO_BUSCARPOR2"] = "";
                        Session["FILTRO_BUSCAR2"] = "";
                        Session["FILTRO_PERFIL"] = "";
                        Session["FILTRO_NIVEL"] = "";
                        Session["FILTRO_CRPLAZA"] = "";
                        Session["PD"] = "";
                        Session["id"] = "";

                        Response.Redirect("Visitas.aspx", false);
                    }
                    else
                    {
                        txtPasswd.Text = "";
                        Page.ClientScript.RegisterStartupScript(this.GetType(), "Scripts", "<script>alert('El Password es Incorrecto, favor de verificar');</script>");
                    }
                }
                else
                {
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "Scripts", "<script>alert('Favor de proporcionar un usuario y contraseña');</script>");
                }

            }
            catch (Exception ex)
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "Scripts", "<script>alert('Error:" + ex.Message + "');</script>");
            }
        }
    }
}