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

        protected void cmdAceptar_Click(object sender, EventArgs e)
        {
            string strPassword = "";
            string strPasswd = "";
            string strPassword2 = "";
            string strUserID = "";
            string strNombre = "";
            string strNivel = "";
            string strSQL = "";
            long lngid_usuario = 0;
            bool bFound = false;
            string strUsuario = "";
            long lngActivo = 0;
            int wReturn = 0;

            SqlConnection SQLConn;
            SqlCommand cmd;
            SqlDataReader dr;

            try
            {
                if (!txtUsuario.Text.Trim().Equals("") && !txtPasswd.Text.Trim().Equals(""))
                {
                    strUserID = txtUsuario.Text.Trim();
                    strPassword = txtPasswd.Text.Trim();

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

                        cmd = new SqlCommand(strSQL, SQLConn);
                        cmd.CommandType = System.Data.CommandType.Text;
                        wReturn = cmd.ExecuteNonQuery();

                        SQLConn.Close();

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