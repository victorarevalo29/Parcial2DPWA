<%@ Page Title="Detalle de Proyectos" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeFile="ProyectosDetalle.aspx.cs" Inherits="ProyectosDetalle" %>
<%@ Register Src="~/Controls/ProyectosPart.ascx" TagPrefix="uc" TagName="ProyectosPart" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="dashboard-header">
        <h1>Detalle de Proyectos</h1>
        <p class="lead">Estado operativo de iniciativas activas y su nivel de riesgo.</p>
    </div>

    <div class="row">
        <div class="col-md-8">
            <uc:ProyectosPart ID="wpProyectos" runat="server" />
        </div>
        <div class="col-md-4">
            <div class="widget-card">
                <h3>Indicadores de Gestión</h3>
                <ul class="admin-list">
                    <li>Tiempo promedio de entrega: 14.2 semanas</li>
                    <li>Proyectos en riesgo: 1</li>
                    <li>Proyectos completados en el año: 7</li>
                </ul>
            </div>
        </div>
    </div>

    <div class="widget-card">
        <h3>Matriz de Riesgos</h3>
        <asp:GridView ID="gvRiesgos" runat="server" CssClass="table table-bordered" AutoGenerateColumns="false">
            <Columns>
                <asp:BoundField DataField="Proyecto" HeaderText="Proyecto" />
                <asp:BoundField DataField="Riesgo" HeaderText="Riesgo" />
                <asp:BoundField DataField="Impacto" HeaderText="Impacto" />
                <asp:BoundField DataField="Accion" HeaderText="Acción" />
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
