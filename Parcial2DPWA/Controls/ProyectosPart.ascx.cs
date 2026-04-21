using System;
using System.Data;

public partial class Controls_ProyectosPart : System.Web.UI.UserControl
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
        table.Columns.Add("Proyecto", typeof(string));
        table.Columns.Add("Responsable", typeof(string));
        table.Columns.Add("Estado", typeof(string));
        table.Columns.Add("Avance", typeof(string));

        table.Rows.Add("Migración ERP", "Laura Pérez", "En curso", "78%");
        table.Rows.Add("Portal Proveedores", "Jorge Díaz", "Planificación", "35%");
        table.Rows.Add("Automatización RRHH", "Ana Mejía", "En curso", "64%");
        table.Rows.Add("BI Comercial", "Carlos Rojas", "En riesgo", "52%");

        gvProyectos.DataSource = table;
        gvProyectos.DataBind();
    }
}
