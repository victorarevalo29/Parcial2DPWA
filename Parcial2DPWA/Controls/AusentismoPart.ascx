<%@ Control Language="C#" AutoEventWireup="true" CodeFile="AusentismoPart.ascx.cs" Inherits="Controls_AusentismoPart" %>

<div class="widget-card">
    <h3>Panel de Ausentismo del Personal</h3>
    <asp:Repeater ID="rptAusentismo" runat="server">
        <HeaderTemplate>
            <div class="indicator-list">
        </HeaderTemplate>
        <ItemTemplate>
            <div class="indicator-item">
                <span><%# Eval("Area") %></span>
                <strong><%# Eval("Tasa") %></strong>
            </div>
        </ItemTemplate>
        <FooterTemplate>
            </div>
        </FooterTemplate>
    </asp:Repeater>
</div>
