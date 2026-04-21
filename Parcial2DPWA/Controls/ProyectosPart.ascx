<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ProyectosPart.ascx.cs" Inherits="Controls_ProyectosPart" %>

<div class="widget-card">
    <h3>Estado de Proyectos Activos</h3>
    <asp:GridView ID="gvProyectos" runat="server" CssClass="table table-hover table-condensed" AutoGenerateColumns="false">
        <Columns>
            <asp:BoundField DataField="Proyecto" HeaderText="Proyecto" />
            <asp:BoundField DataField="Responsable" HeaderText="Responsable" />
            <asp:BoundField DataField="Estado" HeaderText="Estado" />
            <asp:BoundField DataField="Avance" HeaderText="Avance" />
        </Columns>
    </asp:GridView>
</div>
