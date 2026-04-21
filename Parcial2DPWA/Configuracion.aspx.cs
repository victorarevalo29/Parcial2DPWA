using System;
using System.Web.UI;

public partial class Configuracion : Page
{
    private const string ViewStateConfigKey = "Dashboard.ConfigViewState";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            ddlRolConfig.SelectedValue = DashboardConfigManager.GetActiveRole();
            LoadConfigToViewState();
            ApplyViewStateToControls();
            SetContext();
        }
    }

    protected void ddlRolConfig_SelectedIndexChanged(object sender, EventArgs e)
    {
        LoadConfigToViewState();
        ApplyViewStateToControls();
        lblEstado.Text = String.Empty;
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        var config = new DashboardWidgetConfig
        {
            ShowVentas = chkVentas.Checked,
            ShowRendimiento = chkRendimiento.Checked,
            ShowAusentismo = chkAusentismo.Checked,
            ShowProyectos = chkProyectos.Checked
        };

        ViewState[ViewStateConfigKey] = config;
        DashboardConfigManager.SetRoleConfig(ddlRolConfig.SelectedValue, config);
        DashboardConfigManager.SetActiveRole(ddlRolConfig.SelectedValue);
        SetContext();

        lblEstado.Text = "Configuración guardada correctamente.";
    }

    private void LoadConfigToViewState()
    {
        var config = DashboardConfigManager.GetRoleConfig(ddlRolConfig.SelectedValue);
        ViewState[ViewStateConfigKey] = config;
    }

    private void ApplyViewStateToControls()
    {
        var config = ViewState[ViewStateConfigKey] as DashboardWidgetConfig;
        if (config == null)
        {
            config = DashboardConfigManager.GetRoleConfig(ddlRolConfig.SelectedValue);
            ViewState[ViewStateConfigKey] = config;
        }

        chkVentas.Checked = config.ShowVentas;
        chkRendimiento.Checked = config.ShowRendimiento;
        chkAusentismo.Checked = config.ShowAusentismo;
        chkProyectos.Checked = config.ShowProyectos;
    }

    private void SetContext()
    {
        var master = Master as SiteMaster;
        if (master != null)
        {
            master.SetActiveContext(DashboardConfigManager.GetActiveUser(), DashboardConfigManager.RolAdministrador);
        }
    }
}
