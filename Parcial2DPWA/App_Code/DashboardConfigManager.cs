using System;
using System.Collections.Generic;
using System.Web;

[Serializable]
public class DashboardWidgetConfig
{
    public bool ShowVentas { get; set; }
    public bool ShowRendimiento { get; set; }
    public bool ShowAusentismo { get; set; }
    public bool ShowProyectos { get; set; }
}

public static class DashboardConfigManager
{
    public const string RolAnalista = "Analista";
    public const string RolDirectivo = "Directivo";
    public const string RolAdministrador = "Administrador del Sistema";

    private const string ConfigsSessionKey = "Dashboard.RoleConfigs";
    private const string ActiveRoleSessionKey = "Dashboard.ActiveRole";
    private const string ActiveUserSessionKey = "Dashboard.ActiveUser";

    private static Dictionary<string, DashboardWidgetConfig> RoleConfigs
    {
        get
        {
            var session = HttpContext.Current.Session;
            var configs = session[ConfigsSessionKey] as Dictionary<string, DashboardWidgetConfig>;
            if (configs == null)
            {
                configs = BuildDefaultConfigs();
                session[ConfigsSessionKey] = configs;
            }

            return configs;
        }
    }

    public static string GetActiveRole()
    {
        var session = HttpContext.Current.Session;
        var activeRole = session[ActiveRoleSessionKey] as string;

        if (String.IsNullOrWhiteSpace(activeRole))
        {
            activeRole = RolAnalista;
            session[ActiveRoleSessionKey] = activeRole;
        }

        return activeRole;
    }

    public static void SetActiveRole(string role)
    {
        if (!IsValidRole(role))
        {
            role = RolAnalista;
        }

        HttpContext.Current.Session[ActiveRoleSessionKey] = role;
    }

    public static string GetActiveUser()
    {
        var session = HttpContext.Current.Session;
        var activeUser = session[ActiveUserSessionKey] as string;

        if (String.IsNullOrWhiteSpace(activeUser))
        {
            activeUser = "Usuario Interno";
            session[ActiveUserSessionKey] = activeUser;
        }

        return activeUser;
    }

    public static DashboardWidgetConfig GetRoleConfig(string role)
    {
        if (!IsValidRole(role))
        {
            role = RolAnalista;
        }

        return RoleConfigs.ContainsKey(role) ? RoleConfigs[role] : BuildDefaultConfigs()[RolAnalista];
    }

    public static void SetRoleConfig(string role, DashboardWidgetConfig config)
    {
        if (!IsValidRole(role) || config == null)
        {
            return;
        }

        RoleConfigs[role] = config;
    }

    private static bool IsValidRole(string role)
    {
        return role == RolAnalista || role == RolDirectivo || role == RolAdministrador;
    }

    private static Dictionary<string, DashboardWidgetConfig> BuildDefaultConfigs()
    {
        return new Dictionary<string, DashboardWidgetConfig>
        {
            {
                RolAnalista,
                new DashboardWidgetConfig
                {
                    ShowVentas = true,
                    ShowRendimiento = true,
                    ShowAusentismo = true,
                    ShowProyectos = true
                }
            },
            {
                RolDirectivo,
                new DashboardWidgetConfig
                {
                    ShowVentas = true,
                    ShowRendimiento = true,
                    ShowAusentismo = false,
                    ShowProyectos = true
                }
            },
            {
                RolAdministrador,
                new DashboardWidgetConfig
                {
                    ShowVentas = true,
                    ShowRendimiento = true,
                    ShowAusentismo = true,
                    ShowProyectos = true
                }
            }
        };
    }
}
