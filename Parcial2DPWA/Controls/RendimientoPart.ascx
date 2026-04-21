<%@ Control Language="C#" AutoEventWireup="true" CodeFile="RendimientoPart.ascx.cs" Inherits="Controls_RendimientoPart" %>

<div class="widget-card">
    <h3>Indicador de Rendimiento por Producto</h3>
    <asp:GridView ID="gvRendimiento" runat="server" CssClass="table table-bordered table-condensed" AutoGenerateColumns="false">
        <Columns>
            <asp:BoundField DataField="Producto" HeaderText="Producto" />
            <asp:BoundField DataField="Cumplimiento" HeaderText="Cumplimiento" />
            <asp:BoundField DataField="Margen" HeaderText="Margen" />
        </Columns>
    </asp:GridView>
</div>
