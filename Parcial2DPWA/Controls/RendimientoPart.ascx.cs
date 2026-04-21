using System;
using System.Data;

public partial class Controls_RendimientoPart : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            BindData();
        }
    }

    private void BindData()
    {
        var table = new DataTable();
        table.Columns.Add("Producto", typeof(string));
        table.Columns.Add("Cumplimiento", typeof(string));
        table.Columns.Add("Margen", typeof(string));

        table.Rows.Add("Suite ERP", "97%", "32%");
        table.Rows.Add("App Móvil", "91%", "28%");
        table.Rows.Add("Portal B2B", "88%", "24%");
        table.Rows.Add("Servicio Soporte", "94%", "41%");

        gvRendimiento.DataSource = table;
        gvRendimiento.DataBind();
    }
}
