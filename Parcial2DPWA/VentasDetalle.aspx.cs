using System;
using System.Data;
using System.Web.UI;

public partial class VentasDetalle : Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            BindData();
            SetContext();
        }
    }

    private void SetContext()
    {
        var master = Master as SiteMaster;
        if (master != null)
        {
            master.SetActiveContext(DashboardConfigManager.GetActiveUser(), DashboardConfigManager.GetActiveRole());
        }
    }

    private void BindData()
    {
        var table = new DataTable();
        table.Columns.Add("Region", typeof(string));
        table.Columns.Add("Monto", typeof(decimal));
        table.Columns.Add("Objetivo", typeof(string));

        table.Rows.Add("Centroamérica", 196000m, "98%");
        table.Rows.Add("Sudamérica", 164000m, "91%");
        table.Rows.Add("Norteamérica", 248000m, "103%");
        table.Rows.Add("Europa", 142000m, "89%");

        gvVentasRegion.DataSource = table;
        gvVentasRegion.DataBind();
    }
}
