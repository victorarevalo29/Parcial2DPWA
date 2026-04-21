<%@ Page Title="Configuración" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeFile="Configuracion.aspx.cs" Inherits="Configuracion" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="dashboard-header">
        <h1>Configuración de Widgets</h1>
        <p class="lead">Administración de visibilidad de indicadores por perfil de usuario.</p>
    </div>

    <div class="widget-card config-card">
        <div class="form-inline">
            <asp:Label ID="lblRolConfig" runat="server" AssociatedControlID="ddlRolConfig" Text="Rol a configurar:" CssClass="control-label" />
            <asp:DropDownList ID="ddlRolConfig" runat="server" AutoPostBack="true" CssClass="form-control" OnSelectedIndexChanged="ddlRolConfig_SelectedIndexChanged">
                <asp:ListItem Text="Analista" Value="Analista" />
                <asp:ListItem Text="Directivo" Value="Directivo" />
                <asp:ListItem Text="Administrador del Sistema" Value="Administrador del Sistema" />
            </asp:DropDownList>
        </div>

        <div class="checkbox-list">
            <asp:CheckBox ID="chkVentas" runat="server" Text="Mostrar widget de Ventas" />
            <asp:CheckBox ID="chkRendimiento" runat="server" Text="Mostrar widget de Rendimiento" />
            <asp:CheckBox ID="chkAusentismo" runat="server" Text="Mostrar widget de Ausentismo" />
            <asp:CheckBox ID="chkProyectos" runat="server" Text="Mostrar widget de Proyectos" />
        </div>

        <asp:Button ID="btnGuardar" runat="server" Text="Guardar configuración" CssClass="btn btn-success" OnClick="btnGuardar_Click" />
        <asp:Label ID="lblEstado" runat="server" CssClass="config-status" />
    </div>
</asp:Content>
