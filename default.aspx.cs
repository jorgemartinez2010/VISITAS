using DocumentFormat.OpenXml.Office.Word;
using MimeKit;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Management;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ENCUESTAS
{
    public partial class _default : System.Web.UI.Page
    {
        private readonly string strConnection = Environment.GetEnvironmentVariable("DB_CONN_VISITAS");

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (string.IsNullOrEmpty(strConnection))
                {
                    throw new InvalidOperationException("No se encontró la cadena de conexión en la variable de entorno.");
                }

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


        public static string Desencriptar(string Input)
        {
            try
            {
                byte[] IV = ASCIIEncoding.ASCII.GetBytes("qualityi");
                byte[] EncryptionKey = Convert.FromBase64String("rpaSPvIvVLlrcmtzPU9/c67Gkj7yL1S5");
                byte[] buffer = Convert.FromBase64String(Input);

#pragma warning disable S5547
                TripleDESCryptoServiceProvider des = new TripleDESCryptoServiceProvider();
#pragma warning restore S5547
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

        protected void cmdExoconecta_Click(object sender, EventArgs e)
        {
            Response.Redirect("https://exoconecta.com.mx", false);
        }

        //protected void cmdAceptar_Click(object sender, EventArgs e)
        //{
        //    string strPassword = "";
        //    string strPasswd = "";
        //    string strPassword2 = "";
        //    string strUserID = "";
        //    string strNombre = "";
        //    string strNivel = "";
        //    string strSQL = "";
        //    long lngid_usuario = 0;
        //    bool bFound = false;
        //    string strUsuario = "";
        //    long lngActivo = 0;
        //    int wReturn = 0;

        //    SqlConnection SQLConn;
        //    SqlCommand cmd;
        //    SqlDataReader dr;

        //    try
        //    {
        //        if (!txtUsuario.Text.Trim().Equals("") && !txtPasswd.Text.Trim().Equals(""))
        //        {
        //            strUserID = txtUsuario.Text.Trim();
        //            strPassword = txtPasswd.Text.Trim();

        //            SQLConn = new SqlConnection();
        //            SQLConn.ConnectionString = strConnection;
        //            SQLConn.Open();

        //            strSQL = string.Format(CultureInfo.InvariantCulture, "Select Usuario.id, Usuario.Passwd, Usuario.Nombre + ' ' + Usuario.Apellido_P as Nombre, Usuario.Nivel, Usuario.Activo, Usuario.Usuario, Latitud, Longitud From Usuario Where Usuario.Usuario = '{0}' And Usuario.Nivel Not in ('PROVEEDOR')", strUserID);
        //            cmd = new SqlCommand(strSQL, SQLConn);
        //            cmd.CommandType = System.Data.CommandType.Text;
        //            dr = cmd.ExecuteReader();

        //            if (dr.HasRows)
        //            {
        //                while (dr.Read())
        //                {
        //                    bFound = true;
        //                    lngid_usuario = dr.GetInt32(0);
        //                    strPasswd = dr.GetString(1);
        //                    strNombre = dr.GetString(2);
        //                    strNivel = dr.GetString(3);
        //                    lngActivo = dr.GetInt32(4);
        //                    strUsuario = dr.GetString(5);

        //                    strNivel = strNivel.ToUpper();
        //                }
        //                if (lngActivo == 0)
        //                {
        //                    Page.ClientScript.RegisterStartupScript(this.GetType(), "Scripts", "<script>alert('El Usuario No se encuentra activo');</script>");
        //                }
        //            }
        //            else
        //            {
        //                Page.ClientScript.RegisterStartupScript(this.GetType(), "Scripts", "<script>alert('El Usuario No se encuentra registrado');</script>");
        //            }
        //            dr.Close();
        //            SQLConn.Close();

        //            if (bFound)
        //            {
        //                strPassword2 = Desencriptar(strPasswd);
        //            }

        //            bFound = false;
        //            if (strPassword.Equals(strPassword2))
        //            {
        //                bFound = true;

        //                SQLConn = new SqlConnection();
        //                SQLConn.ConnectionString = strConnection;
        //                SQLConn.Open();

        //                cmd = new SqlCommand(strSQL, SQLConn);
        //                cmd.CommandType = System.Data.CommandType.Text;
        //                wReturn = cmd.ExecuteNonQuery();

        //                SQLConn.Close();

        //                Session["id_Usuario"] = lngid_usuario.ToString();
        //                Session["Nombre_Usuario"] = strNombre;
        //                Session["Nivel_Usuario"] = strNivel;
        //                Session["Usuario"] = strUsuario;

        //                //Inicializo las variables de sesión para búsquedas
        //                Session["Filtro_Buscar"] = "";
        //                Session["Filtro_BuscarPor"] = "";
        //                Session["Filtro_FechaIni"] = "";
        //                Session["Filtro_FechaFin"] = "";

        //                Session["FILTRO_TIPO_ENCUESTA"] = "";
        //                Session["FILTRO_FECHA_INICIO"] = "";
        //                Session["FILTRO_FECHA_TERMINO"] = "";
        //                Session["FILTRO_BUSCARPOR1"] = "";
        //                Session["FILTRO_BUSCAR1"] = "";
        //                Session["FILTRO_BUSCARPOR2"] = "";
        //                Session["FILTRO_BUSCAR2"] = "";
        //                Session["FILTRO_PERFIL"] = "";
        //                Session["FILTRO_NIVEL"] = "";
        //                Session["FILTRO_CRPLAZA"] = "";
        //                Session["PD"] = "";
        //                Session["id"] = "";

        //                Response.Redirect("Visitas.aspx", false);
        //            }
        //            else
        //            {
        //                txtPasswd.Text = "";
        //                Page.ClientScript.RegisterStartupScript(this.GetType(), "Scripts", "<script>alert('El Password es Incorrecto, favor de verificar');</script>");
        //            }
        //        }
        //        else
        //        {
        //            Page.ClientScript.RegisterStartupScript(this.GetType(), "Scripts", "<script>alert('Favor de proporcionar un usuario y contraseña');</script>");
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        Page.ClientScript.RegisterStartupScript(this.GetType(), "Scripts", "<script>alert('Error:" + ex.Message + "');</script>");
        //    }
        //}
        protected void CmdAceptar_Click(object sender, EventArgs e)
        {
            string strUserID = txtUsuario.Text.Trim();
            string strPassword = txtPasswd.Text.Trim();
            const string ValueScripts = "Scripts";

            if (strUserID.Equals("") && strPassword.Equals(""))
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), ValueScripts, "<script>alert('Favor de proporcionar un usuario y contraseña');</script>");
            }

            string strPasswd = "";
            string strPassword2 = "";
            string strNombre = "";
            string strNivel = "";
            long lngid_usuario = 0;
            bool bFound = false;
            string strUsuario = "";
            long lngActivo = 0;

            using (SqlConnection connection = new SqlConnection(strConnection))
            {
                using (SqlCommand cmd = new SqlCommand("Select Usuario.id, Usuario.Passwd, Usuario.Nombre + ' ' + Usuario.Apellido_P as Nombre, Usuario.Nivel, Usuario.Activo, Usuario.Usuario, Latitud, Longitud From Usuario Where Usuario.Usuario = @Usuario And Usuario.Nivel Not in ('PROVEEDOR')", connection))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.AddWithValue("@Usuario", txtUsuario.Text.Trim());
                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                while (reader.Read())
                                {
                                    bFound = true;
                                    lngid_usuario = reader.GetInt32(0);
                                    strPasswd = reader.GetString(1);
                                    strNombre = reader.GetString(2);
                                    strNivel = reader.GetString(3);
                                    lngActivo = reader.GetInt32(4);
                                    strUsuario = reader.GetString(5);

                                    strNivel = strNivel.ToUpper();
                                }
                                if (lngActivo == 0)
                                {
                                    Page.ClientScript.RegisterStartupScript(this.GetType(), ValueScripts, "<script>alert('El Usuario No se encuentra activo');</script>");
                                }
                            }
                            else
                            {
                                Page.ClientScript.RegisterStartupScript(this.GetType(), ValueScripts, "<script>alert('El Usuario No se encuentra registrado');</script>");
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex);
                    }
                }
            }
            if (bFound)
            {
                strPassword2 = Desencriptar(strPasswd);
            }

            if (strPassword.Equals(strPassword2))
            {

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
                Page.ClientScript.RegisterStartupScript(this.GetType(), ValueScripts, "<script>alert('El Password es Incorrecto, favor de verificar');</script>");
            }
        }
    }
}