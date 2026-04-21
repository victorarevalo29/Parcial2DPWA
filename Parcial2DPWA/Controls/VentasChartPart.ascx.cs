using System;
using System.Data;

public partial class Controls_VentasChartPart : System.Web.UI.UserControl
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
        table.Columns.Add("Mes", typeof(string));
        table.Columns.Add("Monto", typeof(decimal));

        table.Rows.Add("Enero", 125000m);
        table.Rows.Add("Febrero", 138500m);
        table.Rows.Add("Marzo", 149000m);
        table.Rows.Add("Abril", 158000m);
        table.Rows.Add("Mayo", 164500m);
        table.Rows.Add("Junio", 171000m);

        gvVentas.DataSource = table;
        gvVentas.DataBind();
    }
}
