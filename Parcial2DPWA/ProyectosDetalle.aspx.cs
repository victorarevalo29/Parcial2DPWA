using System;
using System.Data;
using System.Web.UI;

public partial class ProyectosDetalle : Page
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
        table.Columns.Add("Proyecto", typeof(string));
        table.Columns.Add("Riesgo", typeof(string));
        table.Columns.Add("Impacto", typeof(string));
        table.Columns.Add("Accion", typeof(string));

        table.Rows.Add("BI Comercial", "Retraso en fuente de datos", "Alto", "Replanificar integración ETL");
        table.Rows.Add("Portal Proveedores", "Dependencia de proveedor externo", "Medio", "Acuerdo de SLA semanal");
        table.Rows.Add("Migración ERP", "Sobrecarga de pruebas", "Medio", "Asignar QA adicional");

        gvRiesgos.DataSource = table;
        gvRiesgos.DataBind();
    }
}
