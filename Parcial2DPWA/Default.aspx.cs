using System;
using System.Web.UI;

public partial class _Default : Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            var requestedRole = Request.QueryString["rol"];
            if (!String.IsNullOrWhiteSpace(requestedRole))
            {
                DashboardConfigManager.SetActiveRole(requestedRole);
            }

            ddlRol.SelectedValue = DashboardConfigManager.GetActiveRole();
        }

        ApplyRoleView();
    }

    protected void ddlRol_SelectedIndexChanged(object sender, EventArgs e)
    {
        DashboardConfigManager.SetActiveRole(ddlRol.SelectedValue);
        ApplyRoleView();
    }

    private void ApplyRoleView()
    {
        var role = ddlRol.SelectedValue;
        DashboardConfigManager.SetActiveRole(role);

        var master = Master as SiteMaster;
        if (master != null)
        {
            master.SetActiveContext(DashboardConfigManager.GetActiveUser(), role);
        }

        var config = DashboardConfigManager.GetRoleConfig(role);

        wpVentasAnalista.Visible = config.ShowVentas;
        wpRendimientoAnalista.Visible = config.ShowRendimiento;
        wpAusentismoAnalista.Visible = config.ShowAusentismo;
        wpProyectosAnalista.Visible = config.ShowProyectos;

        pnlVentasResumen.Visible = config.ShowVentas;
        pnlRendimientoResumen.Visible = config.ShowRendimiento;
        pnlProyectosResumen.Visible = config.ShowProyectos;
        wpVentasDirectivo.Visible = config.ShowVentas;
        wpProyectosDirectivo.Visible = config.ShowProyectos;

        blEstadoWidgets.Items.Clear();
        blEstadoWidgets.Items.Add("Ventas: " + (config.ShowVentas ? "Activo" : "Oculto"));
        blEstadoWidgets.Items.Add("Rendimiento: " + (config.ShowRendimiento ? "Activo" : "Oculto"));
        blEstadoWidgets.Items.Add("Ausentismo: " + (config.ShowAusentismo ? "Activo" : "Oculto"));
        blEstadoWidgets.Items.Add("Proyectos: " + (config.ShowProyectos ? "Activo" : "Oculto"));

        if (role == DashboardConfigManager.RolAnalista)
        {
            mvDashboard.SetActiveView(vwAnalista);
            return;
        }

        if (role == DashboardConfigManager.RolDirectivo)
        {
            mvDashboard.SetActiveView(vwDirectivo);
            return;
        }

        mvDashboard.SetActiveView(vwAdmin);
    }
}
