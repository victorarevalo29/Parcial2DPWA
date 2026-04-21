<%@ Control Language="C#" AutoEventWireup="true" CodeFile="VentasChartPart.ascx.cs" Inherits="Controls_VentasChartPart" %>

<div class="widget-card">
    <h3>Gráfico de Ventas Mensuales</h3>
    <asp:GridView ID="gvVentas" runat="server" CssClass="table table-striped table-condensed" AutoGenerateColumns="false">
        <Columns>
            <asp:BoundField DataField="Mes" HeaderText="Mes" />
            <asp:BoundField DataField="Monto" HeaderText="Ventas (USD)" DataFormatString="{0:N0}" />
        </Columns>
    </asp:GridView>
</div>
