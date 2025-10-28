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

namespace ENCUESTAS
{
    public partial class errorsesion : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                try
                {

                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }

        protected void cmdAceptar_Click(object sender, EventArgs e)
        {
            Session["id_Usuario"] = "";
            Session["Nombre_Usuario"] = "";
            Session["Nivel_Usuario"] = "";

            Response.Redirect("default.aspx", false);
        }
    }
}