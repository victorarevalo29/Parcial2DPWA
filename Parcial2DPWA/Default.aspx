<%@ Page Title="Dashboard Principal" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="_Default" %>
<%@ Register Src="~/Controls/VentasChartPart.ascx" TagPrefix="uc" TagName="VentasChartPart" %>
<%@ Register Src="~/Controls/RendimientoPart.ascx" TagPrefix="uc" TagName="RendimientoPart" %>
<%@ Register Src="~/Controls/AusentismoPart.ascx" TagPrefix="uc" TagName="AusentismoPart" %>
<%@ Register Src="~/Controls/ProyectosPart.ascx" TagPrefix="uc" TagName="ProyectosPart" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <div class="dashboard-header">
        <h1>Dashboard de Análisis de Datos</h1>
        <p class="lead">Monitoreo integral de ventas, rendimiento, ausentismo y estado de proyectos.</p>
    </div>

    <div class="dashboard-toolbar">
        <asp:Label ID="lblRol" runat="server" AssociatedControlID="ddlRol" Text="Vista activa:" CssClass="control-label" />
        <asp:DropDownList ID="ddlRol" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlRol_SelectedIndexChanged">
            <asp:ListItem Text="Analista" Value="Analista" />
            <asp:ListItem Text="Directivo" Value="Directivo" />
            <asp:ListItem Text="Administrador del Sistema" Value="Administrador del Sistema" />
        </asp:DropDownList>
        <a runat="server" href="~/Configuracion.aspx" class="btn btn-primary">Configurar widgets</a>
    </div>

    <asp:MultiView ID="mvDashboard" runat="server">
        <asp:View ID="vwAnalista" runat="server">
            <div class="row">
                <div class="col-md-6">
                    <uc:VentasChartPart ID="wpVentasAnalista" runat="server" />
                </div>
                <div class="col-md-6">
                    <uc:RendimientoPart ID="wpRendimientoAnalista" runat="server" />
                </div>
            </div>
            <div class="row">
                <div class="col-md-6">
                    <uc:AusentismoPart ID="wpAusentismoAnalista" runat="server" />
                </div>
                <div class="col-md-6">
                    <uc:ProyectosPart ID="wpProyectosAnalista" runat="server" />
                </div>
            </div>
        </asp:View>

        <asp:View ID="vwDirectivo" runat="server">
            <div class="row">
                <asp:Panel ID="pnlVentasResumen" runat="server" CssClass="col-md-4">
                    <div class="summary-card">
                        <h4>Ventas Trimestrales</h4>
                        <asp:Label ID="lblVentasResumen" runat="server" Text="USD 412,500" />
                    </div>
                </asp:Panel>
                <asp:Panel ID="pnlRendimientoResumen" runat="server" CssClass="col-md-4">
                    <div class="summary-card">
                        <h4>Rendimiento Promedio</h4>
                        <asp:Label ID="lblRendimientoResumen" runat="server" Text="92.5%" />
                    </div>
                </asp:Panel>
                <asp:Panel ID="pnlProyectosResumen" runat="server" CssClass="col-md-4">
                    <div class="summary-card">
                        <h4>Proyectos en curso</h4>
                        <asp:Label ID="lblProyectosResumen" runat="server" Text="4 activos" />
                    </div>
                </asp:Panel>
            </div>
            <div class="row">
                <div class="col-md-6">
                    <uc:VentasChartPart ID="wpVentasDirectivo" runat="server" />
                </div>
                <div class="col-md-6">
                    <uc:ProyectosPart ID="wpProyectosDirectivo" runat="server" />
                </div>
            </div>
        </asp:View>

        <asp:View ID="vwAdmin" runat="server">
            <div class="widget-card">
                <h3>Administración de Widgets</h3>
                <p>Desde esta vista se valida la disponibilidad de cada indicador y se habilita su configuración por rol.</p>
                <p><a runat="server" href="~/Configuracion.aspx" class="btn btn-primary">Ir a configuración de visibilidad</a></p>
                <asp:BulletedList ID="blEstadoWidgets" runat="server" CssClass="admin-list" />
            </div>
        </asp:View>
    </asp:MultiView>
</asp:Content>
