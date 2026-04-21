<%@ Page Title="Detalle de Ventas" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeFile="VentasDetalle.aspx.cs" Inherits="VentasDetalle" %>
<%@ Register Src="~/Controls/VentasChartPart.ascx" TagPrefix="uc" TagName="VentasChartPart" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="dashboard-header">
        <h1>Detalle de Ventas</h1>
        <p class="lead">Seguimiento mensual y por región del desempeño comercial.</p>
    </div>

    <div class="row">
        <div class="col-md-8">
            <uc:VentasChartPart ID="wpVentas" runat="server" />
        </div>
        <div class="col-md-4">
            <div class="widget-card">
                <h3>Resumen Comercial</h3>
                <ul class="admin-list">
                    <li>Crecimiento interanual: 11.4%</li>
                    <li>Meta trimestral: 94% alcanzada</li>
                    <li>Producto líder: Suite ERP</li>
                </ul>
            </div>
        </div>
    </div>

    <div class="widget-card">
        <h3>Ventas por Región</h3>
        <asp:GridView ID="gvVentasRegion" runat="server" CssClass="table table-striped" AutoGenerateColumns="false">
            <Columns>
                <asp:BoundField DataField="Region" HeaderText="Región" />
                <asp:BoundField DataField="Monto" HeaderText="Ventas" DataFormatString="{0:N0}" />
                <asp:BoundField DataField="Objetivo" HeaderText="Cumplimiento" />
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
