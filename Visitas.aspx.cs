using ClosedXML.Excel;
using DocumentFormat.OpenXml.Drawing;
using DocumentFormat.OpenXml.VariantTypes;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
namespace ENCUESTAS
{
    public partial class Visitas : System.Web.UI.Page
    {
        private readonly string strConnection = Environment.GetEnvironmentVariable("DB_CONN_VISITAS");

        private const string AttributeValue = "value";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (string.IsNullOrEmpty(strConnection))
                {
                    throw new InvalidOperationException("No se encontró la cadena de conexión en la variable de entorno.");
                }

                InicioSesion();
                HeaderTable.Visible = false;
                cboZona.Items.Insert(0, new ListItem(""));

                using (SqlConnection connection = new SqlConnection(strConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GET_ZONES_ENCUESTAS", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        try
                        {
                            connection.Open();
                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                if (reader.HasRows)
                                {
                                    while (reader.Read())
                                    {
                                        cboZona.Items.Add(reader["ZONA"].ToString());
                                    }
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine(ex);
                        }
                    }
                }
                txtRangoEnKm.Attributes["step"] = "any";
                rbOpcionSi.Attributes[AttributeValue] = "1";
                rbOpcionNo.Attributes[AttributeValue] = "2";
            }
            else
            {
                TbSearchTextBox.Text = hfLastSearch.Value;
            }
        }
        protected void InicioSesion()
        {
            string strNivel = "";
            string strUsuario = "";
            var Id_Usuario_Session = Session["id_Usuario"];
            try
            {

                if (Id_Usuario_Session == null || Id_Usuario_Session.Equals(""))
                {

                    Response.Redirect("errorsesion.aspx", false);
                }
                else
                {
                    strNivel = Session["Nivel_Usuario"].ToString();
                    strUsuario = Session["Nombre_Usuario"].ToString();

                    if (Session["PD"].ToString().Equals("1"))
                    {
                        Session["PD"] = "";
                        lblMensaje.Text = "Acceso denegado: No cuentas con los permisos necesarios para acceder a este módulo.";
                        ClientScript.RegisterStartupScript(this.GetType(), "Popup", "ShowPopup();", true);
                    }
                    else
                    {
                        txtNombre_Perfil.Text = strUsuario;
                        switch (strNivel.ToUpper())
                        {
                            case "SYSADMIN1":
                                txtNivel_Perfil.Text = "ADMIN";
                                break;
                            case "SYSADMIN2":
                                txtNivel_Perfil.Text = "STAFF";
                                break;
                            case "SYSADMIN3":
                                txtNivel_Perfil.Text = "CAPITAN";
                                break;
                            case "CONSULTA1":
                                txtNivel_Perfil.Text = "SUPERVISOR";
                                break;
                            case "CONSULTA2":
                                txtNivel_Perfil.Text = "PERFIL LIBRE";
                                break;
                        }
                    }
                }

                lblUsuario.Text = strUsuario;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        protected void cboZona_SelectedIndexChanged(object sender, EventArgs e)
        {
            cboStore.Items.Clear();
            cboPlaza.Items.Clear();
            cboRegion.Items.Clear();

            cboRegion.Items.Insert(0, new ListItem(""));

            using (SqlConnection connection = new SqlConnection(strConnection))
            {
                using (SqlCommand cmd = new SqlCommand($"GET_REGION_ENCUESTAS", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Zona", cboZona.Text);
                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                while (reader.Read())
                                {
                                    cboRegion.Items.Add(reader["AREA_NAME"].ToString());
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex);
                    }
                }
            }
            notifyPanelUpdate(UpdDp, "PanelFiltros");
        }
        protected void cboRegion_SelectedIndexChanged(object sender, EventArgs e)
        {
            cboPlaza.Items.Clear();
            cboStore.Items.Clear();
            cboPlaza.Items.Insert(0, new ListItem(""));

            using (SqlConnection connection = new SqlConnection(strConnection))
            {
                using (SqlCommand cmd = new SqlCommand($"GET_PLAZA_ENCUESTAS", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@zona", cboZona.Text);
                    cmd.Parameters.AddWithValue("@region", cboRegion.Text);
                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                while (reader.Read())
                                {
                                    cboPlaza.Items.Add(reader["REGION_NAME"].ToString());
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex);
                    }
                }
            }
            notifyPanelUpdate(UpdDp, "PanelFiltros");
        }
        protected void cboPlaza_SelectedIndexChanged(object sender, EventArgs e)
        {
            cboStore.Items.Clear();
            cboStore.Items.Insert(0, new ListItem(""));

            using (SqlConnection connection = new SqlConnection(strConnection))
            {
                using (SqlCommand cmd = new SqlCommand($"GET_TIENDA_ENCUESTAS", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Plaza", cboPlaza.Text);
                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                while (reader.Read())
                                {
                                    cboStore.Items.Add(reader["STORE_NAME"].ToString());
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex);
                    }
                }
            }
            notifyPanelUpdate(UpdDp, "PanelFiltros");
        }
        /// <summary>
        /// Funcion que a traves del ScripManager notifica que Update Panel tuvo una actualizacion (Esto para no hacer un PostBack completo a la pagina)
        /// </summary>
        /// <param name="panel"></param>
        /// <param name="panelName"></param>
        protected private void notifyPanelUpdate(UpdatePanel panel, string panelName)
        {
            try
            {
                ScriptManager scriptManager = ScriptManager.GetCurrent(Page);

                if (scriptManager.IsInAsyncPostBack)
                {
                    scriptManager.RegisterDataItem(panel, panelName);
                }
            }
            catch (Exception e)
            {
                Debug.WriteLine("Error en update panel: " + e.Message);
            }
        }
        protected void findNearbyStores_Click(object sender, EventArgs e)
        {
            string seleccion = "";
            //Lee el atributo value para ver que radioButton esta seleccionado
            if (rbOpcionSi.Checked)
                seleccion = rbOpcionSi.Attributes[AttributeValue];
            else if (rbOpcionNo.Checked)
                seleccion = rbOpcionNo.Attributes[AttributeValue];

            //Muestra el boton de limpiar filtros
            LimpiarFiltros.Visible = true;
            using (SqlConnection connection = new SqlConnection(strConnection))
            {
                using (SqlCommand command = new SqlCommand("SP_GET_VISITA_TIENDAS_CERCANAS", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@CantTiendas", txtCantidadTiendas.Text);
                    command.Parameters.AddWithValue("@RangoKm", txtRangoEnKm.Text);
                    command.Parameters.AddWithValue("@StoreName", cboStore.Text);
                    command.Parameters.AddWithValue("@MostrarTodasLasPlazas", seleccion);
                    command.Parameters.AddWithValue("@AreaName", cboRegion.Text);
                    command.Parameters.AddWithValue("@RegionName", cboPlaza.Text);
                    try
                    {
                        connection.Open();
                        using (SqlDataAdapter da = new SqlDataAdapter(command))
                        {
                            DataSet ds = new DataSet();
                            da.Fill(ds);

                            ViewState["TiendasCercanasGridData"] = ds.Tables[0];
                            gvTiendas.DataSource = ds.Tables[0];
                            gvTiendas.DataBind();


                            if (gvTiendas.HeaderRow != null)
                            {
                                for (int i = 0; i < gvTiendas.HeaderRow.Cells.Count; i++)
                                {
                                    gvTiendas.HeaderRow.Cells[i].CssClass = "sortable";
                                }
                            }
                            var ZeroOrOne = gvTiendas.Rows.Count > 0 ? 1 : 0;
                            lblTotalRegistros.Text = $"Mostrando {ZeroOrOne} a {gvTiendas.Rows.Count} de {gvTiendas.Rows.Count} registros";
                        }
                        HeaderTable.Visible = true;
                        TbSearchTextBox.Text = String.Empty;
                    }
                    catch (SqlException sqle)
                    {
                        Debug.WriteLine(sqle.Message);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                }
            }
        }
        protected void gvTiendas_Sorting(object sender, GridViewSortEventArgs e)
        {
            DataTable dt = ViewState["TiendasCercanasGridData"] as DataTable;
            if (dt != null)
            {
                DataView dv = new DataView(dt);
                string sortDirection = getSortDirection(e.SortExpression);
                dv.Sort = e.SortExpression + " " + sortDirection;
                gvTiendas.DataSource = dv;
                gvTiendas.DataBind();
                notifyPanelUpdate(updGrid, "PanelTabla");
            }
            else
            {
                findNearbyStores_Click(null, null);
            }
        }
        private string getSortDirection(string column)
        {
            string sortDirection = "ASC";
            string previousColumn = ViewState["SortExpression"] as string;

            if (previousColumn != null && previousColumn == column)
            {
                string lastDirection = ViewState["SortDirection"] as string;
                if (lastDirection != null && lastDirection == "ASC")
                    sortDirection = "DESC";
            }

            ViewState["SortDirection"] = sortDirection;
            ViewState["SortExpression"] = column;

            return sortDirection;
        }
        protected void gvTiendas_RowCreated(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                string sortExpression = ViewState["SortExpression"] as string;
                string sortDirection = ViewState["SortDirection"] as string;
                string activeClass = sortDirection == "ASC" ? "sortasc" : "sortdesc";

                for (int i = 0; i < gvTiendas.Columns.Count; i++)
                {
                    DataControlField column = gvTiendas.Columns[i];
                    string baseClass = "sortable";

                    e.Row.Cells[i].Attributes["class"] =
                        column.SortExpression == sortExpression
                        ? baseClass + " " + activeClass
                        : baseClass;
                }
            }
        }

        protected void exportToImage_Click(object sender, EventArgs e)
        {
            string formValue = Request.Form[hfImageData.UniqueID];

            if (string.IsNullOrEmpty(formValue) || !formValue.Contains(","))
            {
                // Mensaje estático, no refleja datos del usuario
                Response.StatusCode = 400;
                Response.Write("Datos inválidos");
                Response.End();
                return;
            }

            string base64 = formValue.Split(',')[1];
            try
            {
                // Validar que la cadena sea Base64
                byte[] bytes = Convert.FromBase64String(base64);

                Response.Clear();
                Response.ContentType = "image/jpeg";
                Response.AddHeader("Content-Disposition", $"attachment; filename=TIENDAS_CERCANAS_{DateTime.Now.ToString("yyyyMMdd")}_{DateTime.Now.ToString("HHmmss")}.jpg");
                Response.Buffer = true;
                Response.Cache.SetCacheability(HttpCacheability.NoCache);
                Response.BinaryWrite(bytes);
                Response.End();
            }
            catch (FormatException)
            {
                // Mensaje estático, sin reflejar datos del usuario
                Response.StatusCode = 400;
                Response.Write("Formato de imagen inválido");
                Response.End();
            }
        }
        protected void exportToXlsx_Click(object sender, EventArgs e)
        {
            string csv = hfVisibleIds.Value;
            DataTable dt = gridViewToDataTable(gvTiendas);
            if (!string.IsNullOrEmpty(csv))
            {
                var ids = csv.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                if (dt != null)
                {
                    dt = dt.AsEnumerable().Where(r => ids.Contains(r["CRTIENDA"].ToString())).CopyToDataTable();
                }
            }
            generateXlsx(dt);
        }
        /// <summary>
        /// Funcion que convierte el GridView en una DataTable (Funciona correctamente para GridView con AutoGeneratedColumns=false)
        /// </summary>
        /// <param name="gv"></param>
        /// <returns></returns>
        protected static DataTable gridViewToDataTable(GridView gv)
        {
            DataTable dt = new DataTable();

            for (int i = 0; i < gv.Columns.Count; i++)
            {
                dt.Columns.Add(gv.Columns[i].HeaderText);
            }

            foreach (GridViewRow row in gv.Rows)
            {
                DataRow dr = dt.NewRow();

                for (int i = 0; i < gv.Columns.Count; i++)
                {
                    string cellValue = string.Empty;

                    if (gv.Columns[i] is TemplateField)
                    {
                        var link = row.FindControl("lnkDireccion") as HyperLink;
                        if (link != null)
                        {
                            cellValue = link.Text;
                        }
                    }
                    else
                    {
                        var rawText = row.Cells[i].Text; cellValue = HttpUtility.HtmlDecode(rawText).Trim();
                    }
                    dr[i] = !string.IsNullOrWhiteSpace(cellValue) ? cellValue : "";
                }

                dt.Rows.Add(dr);
            }
            return dt;
        }
        /// <summary>
        /// Funcion que recibe una DataTable para generar un documento xlsx
        /// </summary>
        /// <param name="dt"></param>
        protected void generateXlsx(DataTable dt)
        {
            using (XLWorkbook wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt, "Datos");

                using (MemoryStream stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    byte[] content = stream.ToArray();

                    Response.Clear();
                    Response.ContentEncoding = System.Text.Encoding.UTF8;
                    Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    Response.AddHeader("content-disposition", $"attachment;filename=TIENDAS_CERCANAS_{DateTime.Now.ToString("yyyyMMdd")}_{DateTime.Now.ToString("HHmmss")}.xlsx");
                    Response.BinaryWrite(content);
                    Response.End();
                }
            }
        }
        protected void LimpiarFiltros_Click(object sender, EventArgs e)
        {
            Response.Redirect("Visitas.aspx");
        }
        protected void LinkPerfil_Click(object sender, EventArgs e)
        {
            ClientScript.RegisterStartupScript(this.GetType(), "Popup", "ShowModalPerfil();", true);
        }
        protected void LinkCerrarSesion_Click(object sender, EventArgs e)
        {
            Session["id_Usuario"] = "";
            Session["Nombre_Usuario"] = "";
            Session["Nivel_Usuario"] = "";

            Response.Redirect("default.aspx", false);
        }
    }
}
